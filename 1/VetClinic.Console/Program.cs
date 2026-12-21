using System.Text;
using VetClinic.Common;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Лабораторна робота №1. Вострецов Назар, група 405-ТН");
Console.WriteLine($"Ветеринарна клініка «{Animal.ClinicName}»");

// Створення CRUD сервісів
var owners = new CrudService<Owner>();
var vets = new CrudService<Veterinarian>();
var animals = new CrudService<Animal>();
var appointments = new CrudService<Appointment>();

PrintTitle("1. Create: додавання об'єктів");

var olena = new Owner("Олена", "Коваль", "+380501112233", "olena@example.com", "вул. Садова, 5");
var andrii = new Owner("Андрій", "Мельник", "+380672223344", "andrii@example.com", "вул. Лугова, 12");
owners.Create(olena);
owners.Create(andrii);

var doctor = new Veterinarian("Ірина", "Шевченко", "терапевт", 8, "VET-0142");
vets.Create(doctor);

var rex = new Dog("Рекс", new DateTime(2021, 4, 15), olena.Id, "німецька вівчарка", false, 3);
var murchyk = new Cat("Мурчик", new DateTime(2019, 9, 2), andrii.Id, "рудий", true, true);
var bim = new Dog("Бім", new DateTime(2024, 1, 20), andrii.Id, "бігль", false, 2);
animals.Create(rex);
animals.Create(murchyk);
animals.Create(bim);

Console.WriteLine("Власники:");
foreach (var owner in owners.ReadAll())
{
    var phoneStatus = Owner.IsValidPhone(owner.Phone) ? "номер коректний" : "номер некоректний";
    Console.WriteLine($"  {owner.GetInfo()} ({phoneStatus})");
}

Console.WriteLine("Ветеринари:");
foreach (var vet in vets.ReadAll())
{
    Console.WriteLine($"  {vet.GetInfo()}");
}

PrintTitle("2. ReadAll: усі тварини");
PrintAnimals(animals.ReadAll());
Console.WriteLine($"Створено об'єктів тварин: {Animal.CreatedCount}");

PrintTitle("3. Read: пошук за Id");
Console.WriteLine($"Знайдено: {animals.Read(murchyk.Id).GetInfo()}");

PrintTitle("4. Update: Рекс пройшов дресирування");
rex.IsTrained = true;
animals.Update(rex);
Console.WriteLine(animals.Read(rex.Id).GetInfo());

PrintTitle("5. Remove: видалення тварини Бім");
animals.Remove(bim);
PrintAnimals(animals.ReadAll());

PrintTitle("6. Обробка помилки: читання видаленого об'єкта");
try
{
    animals.Read(bim.Id);
}
catch (KeyNotFoundException ex)
{
    Console.WriteLine(ex.Message);
}

PrintTitle("7. Делегати та події: завершення прийому");
var visit = new Appointment(rex.Id, doctor.Id, new DateTime(2026, 12, 21, 10, 30, 0), "щорічна вакцинація", 650m);
appointments.Create(visit);

// Підписка на подію
visit.Completed += (appointment, message) =>
{
    var animal = animals.Read(appointment.AnimalId);
    var vet = vets.Read(appointment.VeterinarianId);
    Console.WriteLine($"Подія: {message}");
    Console.WriteLine($"Пацієнт: {animal.Name}, лікар: {vet.FirstName} {vet.LastName}, дата: {appointment.Date:dd.MM.yyyy HH:mm}");
};

visit.Complete();
appointments.Update(visit);

PrintTitle("8. Save та Load: серіалізація у файл");
const string filePath = "animals.json";
animals.Save(filePath);
Console.WriteLine($"Дані збережено у файл {filePath}:");
Console.WriteLine(File.ReadAllText(filePath));

var loadedAnimals = new CrudService<Animal>();
loadedAnimals.Load(filePath);
Console.WriteLine("Дані, завантажені з файлу в новий сервіс:");
PrintAnimals(loadedAnimals.ReadAll());

// Локальний метод для заголовків
static void PrintTitle(string title)
{
    Console.WriteLine();
    Console.WriteLine($"--- {title} ---");
}

// Локальний метод для виведення списку тварин (поліморфізм + метод розширення)
static void PrintAnimals(IEnumerable<Animal> list)
{
    foreach (var animal in list)
    {
        Console.WriteLine($"  {animal.GetInfo()}");
        Console.WriteLine($"    вік (повних років): {animal.GetAgeInYears()}, голос: {animal.MakeSound()}");
    }
}
