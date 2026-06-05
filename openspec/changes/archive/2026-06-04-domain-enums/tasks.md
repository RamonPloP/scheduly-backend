# Tasks: domain-enums

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~45-60 |
| 400-line budget risk | Low |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | ask-on-risk |
| Chain strategy | pending |

Decision needed before apply: No
Chained PRs recommended: No
Chain strategy: pending
400-line budget risk: Low

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Reemplazar `string Status` por `AppointmentStatus` enum | PR 1 | Un solo PR — cambio localizado, <60 líneas |

## Fase 1: RED — Tests fallan (compilación) con el nuevo enum

- [x] 1.1 Actualizar `DomainEntityTests.cs` línea 83: `appt.Status.Should().Be("Confirmed")` → `appt.Status.Should().Be(AppointmentStatus.Confirmed)`
- [x] 1.2 Actualizar `DomainEntityTests.cs` línea 92: `appt.Status.Should().Be("Cancelled")` → `appt.Status.Should().Be(AppointmentStatus.Cancelled)`
- [x] 1.3 Actualizar `DomainEntityTests.cs` línea 100: `appt.Status.Should().Be("NoShow")` → `appt.Status.Should().Be(AppointmentStatus.NoShow)`
- [x] 1.4 Actualizar `DomainEntityTests.cs` línea 109: `appt.Status.Should().Be("Cancelled")` → `appt.Status.Should().Be(AppointmentStatus.Cancelled)`
- [x] 1.5 Verificar: `dotnet test` falla con error de compilación por `AppointmentStatus` no encontrado

## Fase 2: GREEN — Implementar enum y actualizar entidad

- [x] 2.1 Crear `src/Domain/Enums/AppointmentStatus.cs` con `Confirmed`, `Cancelled`, `NoShow`
- [x] 2.2 En `Appointment.cs`: cambiar `string Status` → `AppointmentStatus Status` e importar namespace
- [x] 2.3 En `Appointment.cs` constructor público: `Status = "Confirmed"` → `Status = AppointmentStatus.Confirmed`
- [x] 2.4 En `Appointment.cs` método `Cancel()`: comparar con `AppointmentStatus.Confirmed`
- [x] 2.5 En `Appointment.cs` método `MarkNoShow()`: comparar con `AppointmentStatus.Confirmed`
- [x] 2.6 En `Appointment.cs` constructor privado EF Core: `Status = null!` → `Status = default`
- [x] 2.7 Verificar: `dotnet test` pasa todos los tests (compilación + 4 assertions actualizadas)

## Fase 3: REFACTOR — Verificación y consistencia

- [x] 3.1 Verificar que `AppointmentConfiguration.cs` no requiere cambios (ya tiene `.HasConversion<string>()`)
- [x] 3.2 Ejecutar `dotnet build` completo sin warnings
- [x] 3.3 Ejecutar `dotnet test` completo (toda la suite, no solo DomainTests)
- [x] 3.4 Buscar referencias remanentes a `"Confirmed"`, `"Cancelled"`, `"NoShow"` como string en el proyecto

## Archivos involucrados

| Archivo | Acción | Tipo |
|---------|--------|------|
| `src/Domain/Enums/AppointmentStatus.cs` | Crear | Nuevo |
| `src/Domain/Entities/Appointment.cs` | Modificar | Propiedad + 4 cambios |
| `tests/Scheduly.Architecture.Tests/DomainEntityTests.cs` | Modificar | 4 assertions |
| `src/Infrastructure/Data/EntityConfigurations/AppointmentConfiguration.cs` | Verificar | Sin cambios necesarios |
