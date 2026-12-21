# Лабораторна робота №3 (.NET / Entity Framework Core)

**Студент:** Вострецов Н. В., група 405 ТН  
**Гілка:** `lab3` (містить код із `lab2` + `VetClinic.Infrastructure`, `VetClinic.Nosql`, оновлений `VetClinic.Console`)

## Міграції та запуск
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project VetClinic.Infrastructure --startup-project VetClinic.Infrastructure
dotnet ef database update --project VetClinic.Infrastructure --startup-project VetClinic.Infrastructure
dotnet run --project VetClinic.Console
```

Для перевірки таблиць відкрийте згенерований `vetclinic.db` у DB Browser for SQLite або DBeaver і зробіть скріншоти таблиць + ERD-діаграми для PDF-звіту.
