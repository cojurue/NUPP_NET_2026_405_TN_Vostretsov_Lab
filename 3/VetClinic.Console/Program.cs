using System.Text;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure;
using VetClinic.Infrastructure.Models;
using VetClinic.Infrastructure.Repositories;
using VetClinic.Infrastructure.Services;

Console.OutputEncoding = Encoding.UTF8;

string dbPath = Path.Combine(AppContext.BaseDirectory, "vetclinic.db");
var options = new DbContextOptionsBuilder<VetClinicContext>()
    .UseSqlite($"Data Source={dbPath}")
    .Options;

await using var context = new VetClinicContext(options);
await context.Database.EnsureCreatedAsync();

var animalRepo = new Repository<AnimalModel>(context);
var vetRepo = new Repository<VeterinarianModel>(context);
var serviceRepo = new Repository<ServiceModel>(context);
var appointmentRepo = new Repository<AppointmentModel>(context);

var animalService = new DbCrudServiceAsync<AnimalModel>(animalRepo, context);
var vetService = new DbCrudServiceAsync<VeterinarianModel>(vetRepo, context);
var clinicService = new DbCrudServiceAsync<ServiceModel>(serviceRepo, context);
var appointmentService = new DbCrudServiceAsync<AppointmentModel>(appointmentRepo, context);

Console.WriteLine("=== Лабораторна робота №3: VetClinic + EF Core (SQLite) ===");
Console.WriteLine($"Файл бази даних: {dbPath}");

if (!context.Animals.Any())
{
    var dog = new DogModel
    {
        Name = "Рекс",
        Age = 4,
        WeightKg = 28.5,
        Breed = "Німецька вівчарка",
        IsVaccinated = true,
        TrainingLevel = "Просунутий",
        MedicalCard = new MedicalCardModel
        {
            CardNumber = "MC-0001",
            BloodType = "DEA 1.1+",
            IssuedAt = DateTime.UtcNow
        }
    };

    var cat = new CatModel
    {
        Name = "Мурка",
        Age = 2,
        WeightKg = 4.1,
        CoatColor = "Рудий",
        IsIndoor = true,
        FavoriteToy = "Лазерна указка",
        MedicalCard = new MedicalCardModel
        {
            CardNumber = "MC-0002",
            BloodType = "A",
            IssuedAt = DateTime.UtcNow
        }
    };

    var vet = new VeterinarianModel
    {
        FullName = "Коваленко Олена Ігорівна",
        Specialization = "Хірург-терапевт",
        YearsOfExperience = 9
    };

    var exam = new ServiceModel { Title = "Первинний огляд", BasePrice = 400.0 };
    var vaccine = new ServiceModel { Title = "Вакцинація", BasePrice = 550.0 };

    await animalService.CreateAsync(dog);
    await animalService.CreateAsync(cat);
    await vetService.CreateAsync(vet);
    await clinicService.CreateAsync(exam);
    await clinicService.CreateAsync(vaccine);

    var appointment = new AppointmentModel
    {
        AnimalModelId = dog.Id,
        VeterinarianModelId = vet.Id,
        VisitDate = DateTime.UtcNow,
        Diagnosis = "Плановий огляд та щеплення",
        Cost = 950.0,
        Services = new List<ServiceModel> { exam, vaccine }
    };

    await appointmentService.CreateAsync(appointment);
}

var animals = (await animalService.ReadAllAsync()).ToList();
Console.WriteLine($"
Тварини у БД ({animals.Count}):");
foreach (var a in animals)
{
    Console.WriteLine($"  Id={a.Id}, Тип={a.GetType().Name}, Ім'я={a.Name}, Вік={a.Age}, Вага={a.WeightKg:F1} кг");
}

var firstPage = await animalService.ReadAllAsync(page: 1, amount: 1);
Console.WriteLine($"
Пагінація (page=1, amount=1): {firstPage.First().Name}");

var sample = animals.First();
var readByExternal = await animalService.ReadAsync(sample.ExternalId);
Console.WriteLine($"Читання через ExternalId: {readByExternal.Name}");

var appointments = await context.Appointments
    .Include(a => a.Animal)
    .Include(a => a.Veterinarian)
    .Include(a => a.Services)
    .ToListAsync();

Console.WriteLine($"
Записи на прийом ({appointments.Count}):");
foreach (var ap in appointments)
{
    string servicesList = string.Join(", ", ap.Services.Select(s => s.Title));
    Console.WriteLine($"  Id={ap.Id}, Тварина={ap.Animal.Name}, Лікар={ap.Veterinarian.FullName}, Послуги=[{servicesList}], Вартість={ap.Cost:F2} грн");
}

var cards = await context.MedicalCards.Include(c => c.Animal).ToListAsync();
Console.WriteLine($"
Медичні картки 1:1 ({cards.Count}):");
foreach (var card in cards)
{
    Console.WriteLine($"  {card.CardNumber} -> {card.Animal.Name} (група крові: {card.BloodType})");
}

Console.WriteLine("
=== Роботу завершено успішно ===");
