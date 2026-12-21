using System.Text;
using VetClinic.Common.Extensions;
using VetClinic.Common.Models;
using VetClinic.Common.Services;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine($"=== Лабораторна робота №2: {Animal.ClinicName} ===");
Console.WriteLine();

// 1. Паралельне створення >= 1000 об'єктів через Parallel.For та CreateNew()
const int totalCount = 1200;
string animalsFile = Path.Combine(AppContext.BaseDirectory, "animals_async.json");
string appointmentsFile = Path.Combine(AppContext.BaseDirectory, "appointments_async.json");

var animalService = new CrudServiceAsync<Animal>(animalsFile);
var appointmentService = new CrudServiceAsync<Appointment>(appointmentsFile);

Console.WriteLine($"1. Паралельне створення {totalCount} тварин та {totalCount} записів на прийом (Parallel.For):");
Parallel.For(0, totalCount, i =>
{
    Animal animal = (i % 2 == 0) ? Dog.CreateNew() : Cat.CreateNew();
    animalService.CreateAsync(animal).GetAwaiter().GetResult();
    appointmentService.CreateAsync(Appointment.CreateNew()).GetAwaiter().GetResult();
});

Console.WriteLine($"   Створено тварин у потокобезпечному сервісі: {animalService.Count}");
Console.WriteLine($"   Створено записів на прийом: {appointmentService.Count}");
Console.WriteLine();

// 2. Обчислення Min, Max, Average за допомогою LINQ
var allAnimals = await animalService.ReadAllAsync();
var allAppointments = await appointmentService.ReadAllAsync();

int minAge = allAnimals.Min(a => a.Age);
int maxAge = allAnimals.Max(a => a.Age);
double avgAge = allAnimals.Average(a => a.Age);

double minWeight = allAnimals.Min(a => a.WeightKg);
double maxWeight = allAnimals.Max(a => a.WeightKg);
double avgWeight = allAnimals.Average(a => a.WeightKg);

double minCost = allAppointments.Min(a => a.Cost);
double maxCost = allAppointments.Max(a => a.Cost);
double avgCost = allAppointments.Average(a => a.Cost);

Console.WriteLine("2. Статистика LINQ (Min / Max / Average):");
Console.WriteLine($"   Вік тварин (р.):        min = {minAge}, max = {maxAge}, avg = {avgAge:F2}");
Console.WriteLine($"   Вага тварин (кг):       min = {minWeight:F1}, max = {maxWeight:F1}, avg = {avgWeight:F2}");
Console.WriteLine($"   Вартість прийому (грн): min = {minCost.FormatUah()}, max = {maxCost.FormatUah()}, avg = {avgCost.FormatUah()}");
Console.WriteLine();

// 3. Пагінація та IEnumerable<T>
Console.WriteLine("3. Пагінація ReadAllAsync(page: 1, amount: 5):");
var firstPage = await animalService.ReadAllAsync(page: 1, amount: 5);
foreach (var animal in firstPage)
{
    Console.WriteLine($"   - {animal.ToShortSummary()}");
}
Console.WriteLine($"   Перебір через IEnumerable (foreach) — елементів у сервісі: {animalService.Count()}");
Console.WriteLine();

// 4. Асинхронне збереження у файл
bool savedAnimals = await animalService.SaveAsync();
bool savedAppointments = await appointmentService.SaveAsync();
Console.WriteLine("4. Асинхронне збереження у JSON-файли (SaveAsync):");
Console.WriteLine($"   animals_async.json збережено: {savedAnimals} ({animalsFile})");
Console.WriteLine($"   appointments_async.json збережено: {savedAppointments} ({appointmentsFile})");
Console.WriteLine();

// 5. Демонстрація примітивів синхронізації
Console.WriteLine("5. Примітиви синхронізації:");
int lockCount = SyncPrimitivesDemo.RunLockDemo(1000);
int maxInside = await SyncPrimitivesDemo.RunSemaphoreDemoAsync(totalTasks: 8, maxConcurrent: 2);
string eventMessage = SyncPrimitivesDemo.RunAutoResetEventDemo();

Console.WriteLine($"   lock: очікувано 1000, отримано {lockCount}");
Console.WriteLine($"   SemaphoreSlim (ліміт 2): максимум одночасно у секції = {maxInside}");
Console.WriteLine($"   AutoResetEvent: "{eventMessage}"");
Console.WriteLine();

Console.WriteLine("=== Роботу завершено успішно ===");
