# Лабораторна робота №5 (.NET / ASP.NET Core Identity & JWT)

**Студент:** Вострецов Н. В., група 405 ТН  
**Гілка:** `lab5`

## Що додано
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` у `VetClinic.Infrastructure`
- `ApplicationUser : IdentityUser` та `VetClinicContext : IdentityDbContext<ApplicationUser>`
- `AuthController` (`POST /api/auth/register`, `POST /api/auth/login`) із генерацією JWT Bearer токенів
- 3 ролі (`Admin`, `Veterinarian`, `Client`), що автоматично створюються при старті
- Розмежування доступу:
  - Публічні (`[AllowAnonymous]`): `GET /api/services`, `GET /api/veterinarians`, `/api/auth/*`
  - Авторизовані (`[Authorize]`): `GET /api/dogs`, `POST /api/dogs` (`Admin,Veterinarian,Client`)
  - Обмежені роллю: `PUT /api/dogs/{id}` (`Admin,Veterinarian`), `DELETE /api/dogs/{id}` (`Admin`), зміна послуг і лікарів (`Admin`)

## Запуск
```bash
dotnet run --project VetClinic.REST
```
