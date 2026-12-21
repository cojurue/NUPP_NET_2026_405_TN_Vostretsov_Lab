# Лабораторна робота №4 (.NET / ASP.NET Core REST API & MVC)

**Студент:** Вострецов Н. В., група 405 ТН  
**Гілка:** `lab4`

## Нові проєкти
- `VetClinic.REST` — ASP.NET Core Web API зі Swagger (`/swagger`), окремими моделями у `Models/`, контролерами `DogsController`, `VeterinariansController`, `ServicesController` та Dependency Injection для `VetClinicContext`, `IRepository<T>` і `ICrudServiceAsync<T>`.
- `VetClinic.MVC` — ASP.NET Core MVC вебзастосунок, який повторно використовує `VetClinicContext` та `DogModel` із `VetClinic.Infrastructure`.

## Запуск
```bash
dotnet run --project VetClinic.REST
dotnet run --project VetClinic.MVC
```
