# Лабораторна робота №2 (.NET / C#)

**Студент:** Вострецов Н. В., група 405 ТН  
**Тематика:** `VetClinic` (ветеринарна клініка, .NET 8.0)  
**Гілка:** `lab2` (містить код із `lab1` + асинхронний CRUD, паралелізм, LINQ, синхронізація та unit-тести)

## Що додано у ЛР №2
- `ICrudServiceAsync<T> : IEnumerable<T>` та потокобезпечна реалізація `CrudServiceAsync<T>` (`ConcurrentDictionary`, `SemaphoreSlim`, пагінація, `SaveAsync`/`LoadAsync`).
- Статичні фабричні методи `CreateNew()` у класах `Dog`, `Cat`, `Veterinarian`, `Appointment`.
- Демонстрація `lock`, `SemaphoreSlim`, `AutoResetEvent` у `SyncPrimitivesDemo`.
- Паралельна генерація 1200 тварин і 1200 записів (`Parallel.For`), LINQ-статистика (`Min`, `Max`, `Average`), пагінація та асинхронне збереження у `VetClinic.Console`.
- Додаткове завдання: модульні тести xUnit у проєкті `VetClinic.Tests`.

## Запуск
```bash
dotnet run --project VetClinic.Console
dotnet test
```
