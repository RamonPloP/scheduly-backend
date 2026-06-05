# Proposal: domain-enums

## Intent

Eliminar stringly-typed `Status` en `Appointment` reemplazándolo con un enum del dominio. Gana type safety, elimina magic strings, y hace que el modelo sea autodocumentado sin cambiar el almacenamiento en BD.

## Scope

### In Scope
- Crear `src/Domain/Enums/AppointmentStatus.cs` con `Confirmed`, `Cancelled`, `NoShow`
- Cambiar `Appointment.Status` de `string` a `AppointmentStatus`
- Actualizar constructor, `Cancel()`, `MarkNoShow()`, y constructor privado EF Core
- Actualizar 4 assertions en `DomainEntityTests.cs` para usar el enum
- Verificar `AppointmentConfiguration.cs` (ya incluye `.HasConversion<string>().HasMaxLength(20)` — sin cambios necesarios)

### Out of Scope
- Migraciones de BD (store type sigue siendo string, check constraint no cambia)
- Otros enums del dominio (DayOfWeek, IDs, etc.)
- Cambios en Application, Infrastructure (fuera de config), o Web layers
- Refactors no relacionados al tipado de Status

## Capabilities

### New Capabilities
- `appointment-status-enum`: enum con los 3 estados del appointment, usado como tipo fuerte en el dominio

### Modified Capabilities
- None (pure refactor — comportamiento en BD no cambia)

## Approach

1. Crear `src/Domain/Enums/` directory y `AppointmentStatus.cs`
2. Actualizar `Appointment.cs`: tipo de `Status`, constructor, y guards
3. Actualizar `AppointmentConfiguration.cs` si hiciera falta (ya está correcto)
4. Actualizar tests de arquitectura
5. Verificar build y tests pasan

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `src/Domain/Enums/AppointmentStatus.cs` | New | Enum con Confirmed, Cancelled, NoShow |
| `src/Domain/Entities/Appointment.cs` | Modified | Property type + comparaciones |
| `tests/Scheduly.Architecture.Tests/DomainEntityTests.cs` | Modified | 4 assertions de string a enum |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Migración no detectada en otros lugares que usen `Appointment.Status` como string | Low | Buscar referencias a `.Status` en todo el codebase |
| Check constraint en BD incompatible | Low | Store type y valores se mantienen idénticos |

## Rollback Plan

Revertir los 3 archivos a su estado anterior vía `git checkout` — el cambio es localizado y no toca BD.

## Dependencies

- Ninguna

## Success Criteria

- [ ] `dotnet build` pasa sin warnings
- [ ] `dotnet test` pasa (todos los tests, incluyendo arquitectura)
- [ ] Ninguna referencia a `"Confirmed"`, `"Cancelled"`, `"NoShow"` como string literal en el dominio
