# Guía de Retroalimentación y Errores Comunes (Examen URBANFOOD)

Esta es una compilación de los errores técnicos con los que nos topamos construyendo el Bounded Context de Logistics, y sus respectivas soluciones. Repasa esta lista antes de tu examen para programar mucho más rápido y evitar bloqueos.

---

## 1. Problemas de Inyección de Dependencias (Program.cs)

### ❌ El error del Localizer
**Error:** `AddSingleton<IStringLocalizer<RiderMessages>, StringLocalizer<ProfilesMessages>>()`
**Consecuencia:** La aplicación explota en tiempo de ejecución porque la interfaz no coincide con la implementación.
**Regla de oro:** Siempre revisa que los tipos genéricos `<T>` coincidan a ambos lados del registro (Ej. `RiderMessages` con `RiderMessages`).

### ❌ El error de la "s" faltante
**Error:** Registrar `RiderQueryService` cuando la clase se llamaba `RiderQueryServices`.
**Regla de oro:** Cuidado con los typos en plural/singular al registrar tus dependencias. El compilador no lo encontrará si la clase con "s" no se importa.

### ❌ La colisión del `ProblemDetailsFactory`
**Error:** `Cannot instantiate implementation type 'Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory'`
**Por qué pasó:** Importaste el namespace `Microsoft.AspNetCore.Mvc.Infrastructure` que contenía una clase abstracta con el mismo nombre que la tuya. EF Core intentó instanciarla y explotó.
**Regla de oro:** Cuando registres tu `ProblemDetailsFactory` en `Program.cs`, asegúrate de usar siempre el `using` de tu carpeta compartida: 
`using Urbanfood.Platform.Shared.Interfaces.Rest.ProblemDetails;`

---

## 2. Entity Framework Core y DDD

### ❌ El "Constructor Error" en los Agregados
**Error:** `No suitable constructor was found for the type 'Rider'`
**Por qué pasó:** EF Core necesita un constructor vacío para poder leer datos de la base de datos y recrear el objeto en memoria.
**Regla de oro:** TODOS tus Aggregate Roots y Entidades (Rider, Delivery, Customer, etc.) deben tener obligatoriamente este constructor:
```csharp
// Requerido por EF Core
protected MiEntidad() { }
```

### ❌ Value Objects de 1 propiedad: ¿`OwnsOne` o `HasConversion`?
**El Problema:** Usar `OwnsOne` para un Value Object simple (como `VehiclePlate` que solo tiene un string) causó bugs de colisión de llaves primarias (`p_k_riders`).
**Regla de oro para el Examen:** 
* Si tu Value Object tiene **1 solo campo**: NO uses `OwnsOne`. Usa `.HasConversion(...)`. Es menos código y nunca falla.
* Si tu Value Object tiene **2 o más campos** (ej. una Dirección): Estás obligado a usar `OwnsOne`, pero NUNCA olvides amarrar la llave foránea fantasma para evitar bugs:
```csharp
a.WithOwner().HasForeignKey("Id"); 
a.Property<int>("Id").HasColumnName("id");
```

### ❌ Índices Únicos dentro de OwnsOne
**Error:** Escribir `builder.Entity<Rider>().HasIndex(r => r.VehiclePlate).IsUnique();` DENTRO del bloque `vp => {}`.
**Regla de oro:** Si estás configurando un Value Object adentro de su bloque (ej. `vp =>`), todo debe empezar por `vp.` (ej. `vp.HasIndex(...)`). No llames de nuevo al padre (`builder.Entity`).

### ❌ Comparación de Value Objects en LINQ
**Error:** `r => r.VehiclePlate == plate` (Lanzó: *No backing field could be found for property VehiclePlate.Id*)
**Por qué pasó:** Cuando usas `OwnsOne`, EF Core no puede traducir `==` entre dos objetos complejos porque intenta comparar la llave primaria fantasma.
**Regla de oro:** En tus Repositorios (`FindById`, etc.), NUNCA compares el Value Object entero si usaste `OwnsOne`. Compara siempre su propiedad interna primitiva:
```csharp
r => r.VehiclePlate.Plate == plate.Plate
```

---

## 3. Configuración y Examen (Cuidado con los puntos)

* **¡Cuidado con el Copy-Paste!:** En tu `appsettings.json` dejaste la base de datos como `learning-center-wa`. En el examen te descontarán puntos si no usas el esquema correcto (`urbanfood`).
* **Swagger (OpenAPI):** Al copiar el `Program.cs`, el Swagger se llamaba "Acme Center". Revísalo siempre y cámbialo al nombre de tu examen.
* **CORS:** La rúbrica excluye el CORS. Si dejas `app.UseCors(...)` sin haberlo configurado arriba con `AddCors`, tu API crasheará. Mejor bórralo.
* **Flujo de Migraciones:** Si cambias algo en tus ModelBuilderExtensions, recuerda detener `dotnet run`, borrar tu carpeta de `Migrations`, hacer Drop a tu BD (o borrarla manualmente), y luego generar la migración nueva. No pruebes sin reiniciar el servidor.
