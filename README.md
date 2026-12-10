# 💰 Finanzas Personales – Trabajo Práctico Final (Desarrollo de Back End)

Aplicación web **ASP.NET Core MVC** para registrar y controlar **gastos personales**, agrupados por **categorías**.
Usa **Entity Framework Core** conectado a una base de datos **SQL Server local (LocalDB)** y está organizada en capas
siguiendo **SOLID** y los patrones **Service, Repository, DTO y Mapper**.

---

## 📋 Índice

1. [¿Qué hace la aplicación?](#1-qué-hace-la-aplicación)
2. [Cómo cumple cada requisito del TP](#2-cómo-cumple-cada-requisito-del-tp)
3. [Tecnologías usadas](#3-tecnologías-usadas)
4. [Cómo abrirlo y ejecutarlo en Visual Studio](#4-cómo-abrirlo-y-ejecutarlo-en-visual-studio)
5. [Estructura de carpetas](#5-estructura-de-carpetas)
6. [Arquitectura: cómo viaja una petición](#6-arquitectura-cómo-viaja-una-petición)
7. [Explicación de cada capa (archivo por archivo)](#7-explicación-de-cada-capa-archivo-por-archivo)
8. [La relación entre Gasto y Categoría](#8-la-relación-entre-gasto-y-categoría)
9. [SOLID aplicado en el proyecto](#9-solid-aplicado-en-el-proyecto)
10. [Patrones de diseño](#10-patrones-de-diseño)
11. [Inyección de dependencias](#11-inyección-de-dependencias)
12. [Ejemplo completo: ¿qué pasa cuando creo un gasto?](#12-ejemplo-completo-qué-pasa-cuando-creo-un-gasto)
13. [Validaciones y reglas de negocio](#13-validaciones-y-reglas-de-negocio)
14. [Entity Framework Core y migraciones](#14-entity-framework-core-y-migraciones)
15. [Extra: API REST](#15-extra-api-rest)
16. [Guion para la defensa oral](#16-guion-para-la-defensa-oral)
17. [Preguntas que te puede hacer el profesor](#17-preguntas-que-te-puede-hacer-el-profesor)
18. [Tips para la defensa](#18-tips-para-la-defensa)
19. [Problemas comunes y soluciones](#19-problemas-comunes-y-soluciones)

---

## 1. ¿Qué hace la aplicación?

| Pantalla | Qué se puede hacer |
|---|---|
| **Inicio** | Resumen: total gastado, total del mes, cantidad de gastos, gastos por categoría (con porcentaje) y los últimos 5 gastos. |
| **Gastos** | CRUD completo (crear, listar, ver detalle, editar, eliminar). Filtro por categoría y total de lo que se muestra. |
| **Categorías** | CRUD completo. Muestra cuántos gastos tiene cada una y cuánto se gastó. Botón "Ver gastos" para ir a los gastos de esa categoría. |

Los dos conceptos del tema son:

- **Gasto** → `{ Descripción, Monto }` + Fecha (lo pide el enunciado).
- **Categoría** → el **"+1"**: el segundo concepto que se **relaciona** con Gasto (una categoría tiene muchos gastos).

Al iniciar por primera vez, la base se crea sola con 4 categorías y 4 gastos de ejemplo.

---

## 2. Cómo cumple cada requisito del TP

| Requisito del enunciado | Dónde está en el proyecto |
|---|---|
| Aplicación ASP.NET Web MVC | Proyecto creado con la plantilla *ASP.NET Core Web App (Model-View-Controller)*. Carpetas `Controllers`, `Views`, `Models`. |
| CRUD | `GastosController` y `CategoriasController` tienen Create, Read (Index/Details), Update (Edit) y Delete. |
| Relacionar dos conceptos | `Gasto` tiene `CategoriaId` (clave foránea) → relación **1 a N** con `Categoria`. Configurada en `Data/AppDbContext.cs`. |
| Entity Framework Core con BD local | `AppDbContext` + SQL Server **LocalDB**. Cadena de conexión en `appsettings.json`. Migraciones en `Migrations/`. |
| (Opcional) Web API | `Controllers/Api/GastosApiController.cs` expone `/api/gastos` en JSON. |
| SOLID | Explicado en la [sección 9](#9-solid-aplicado-en-el-proyecto). |
| Patrón Services | Carpeta `Services/` (`GastoService`, `CategoriaService`). |
| Patrón Repositorio | Carpeta `Repositories/` (`GastoRepository`, `CategoriaRepository`). |
| DTO | Carpeta `DTOs/` (`GastoDto`, `CategoriaDto`, `ResumenDto`). |
| Mapper | Carpeta `Mappers/` (`MappingProfile`), con la librería **AutoMapper**. |

---

## 3. Tecnologías usadas

- **C#** y **.NET 10**
- **ASP.NET Core MVC** (controladores + vistas Razor `.cshtml`)
- **Entity Framework Core 10** (ORM) con el proveedor **SQL Server**
- **AutoMapper 16** (convierte entre entidades y DTOs)
- **SQL Server Express LocalDB** (viene con Visual Studio)
- **Bootstrap 5** (estilos, ya viene en la plantilla)
- **jQuery Validation** (validación en el navegador, ya viene en la plantilla)

---

## 4. Cómo abrirlo y ejecutarlo en Visual Studio

### Requisitos previos
- **Visual Studio 2022/2026** con la carga de trabajo **"Desarrollo de ASP.NET y web"** (incluye .NET y LocalDB).
- **.NET 10 SDK**.

### Pasos
1. Abrir Visual Studio → **Abrir un proyecto o una solución** → elegir `FinanzasPersonales.slnx`.
2. Esperar a que restaure los paquetes NuGet (abajo a la izquierda dice "Listo").
3. Presionar **F5** (o el botón verde ▶ `http`).
4. Se abre el navegador en `http://localhost:5090`.

> ✅ **No hace falta crear la base de datos a mano.** En `Program.cs` está `context.Database.Migrate();`,
> que aplica las migraciones al iniciar y crea la base `FinanzasPersonalesDB` en LocalDB con los datos de ejemplo.

### Si querés crear la base "a mano" (para mostrarlo en la defensa)
En Visual Studio: **Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes** y escribir:

```powershell
Update-Database
```

### Ver la base de datos desde Visual Studio
**Ver → Explorador de objetos de SQL Server** → `(localdb)\MSSQLLocalDB` → `Bases de datos` → `FinanzasPersonalesDB` → `Tablas`.
Click derecho sobre una tabla → **Ver datos**. Sirve para mostrarle al profesor que los datos se guardan de verdad.

---

## 5. Estructura de carpetas

```
FinanzasPersonales/
│
├── Models/                  ← ENTIDADES (las tablas de la base)
│   ├── Gasto.cs
│   ├── Categoria.cs
│   └── ErrorViewModel.cs    (viene con la plantilla)
│
├── Data/
│   └── AppDbContext.cs      ← Configuración de Entity Framework (tablas, relación, datos iniciales)
│
├── DTOs/                    ← Objetos que viajan entre Controller y Vista (con validaciones)
│   ├── GastoDto.cs
│   ├── CategoriaDto.cs
│   └── ResumenDto.cs
│
├── Mappers/                 ← Convierten Entidad ⇄ DTO
│   └── MappingProfile.cs    (configuración de AutoMapper)
│
├── Repositories/            ← ACCESO A DATOS (único lugar que usa el DbContext)
│   ├── IGastoRepository.cs      (interfaz)
│   ├── GastoRepository.cs       (implementación)
│   ├── ICategoriaRepository.cs
│   └── CategoriaRepository.cs
│
├── Services/                ← LÓGICA DE NEGOCIO (reglas)
│   ├── IGastoService.cs
│   ├── GastoService.cs
│   ├── ICategoriaService.cs
│   ├── CategoriaService.cs
│   └── Resultado.cs         (para devolver "salió bien / salió mal + mensaje")
│
├── Controllers/             ← Reciben las peticiones del navegador
│   ├── HomeController.cs
│   ├── GastosController.cs
│   ├── CategoriasController.cs
│   └── Api/GastosApiController.cs   (extra: API REST)
│
├── Views/                   ← Pantallas (HTML + Razor)
│   ├── Home/Index.cshtml
│   ├── Gastos/ (Index, Create, Edit, Details, Delete, _Formulario)
│   ├── Categorias/ (Index, Create, Edit, Details, Delete, _Formulario)
│   └── Shared/_Layout.cshtml   (menú y estructura común)
│
├── Helpers/Formato.cs       ← Muestra montos como $ 1.500,50 y fechas dd/MM/yyyy
├── Migrations/              ← Generadas por EF Core (historial de la base)
├── appsettings.json         ← Cadena de conexión
└── Program.cs               ← Punto de entrada: registra servicios y arranca la app
```

---

## 6. Arquitectura: cómo viaja una petición

La app está dividida en **capas**. Cada capa sólo habla con la de abajo:

```
   Navegador (usuario)
         │  1. Pide /Gastos
         ▼
 ┌──────────────────┐
 │    CONTROLLER    │  Recibe la petición, valida el formulario y elige la vista.
 └────────┬─────────┘
          │ 2. Llama al servicio (trabaja con DTOs)
          ▼
 ┌──────────────────┐
 │     SERVICE      │  Aplica las REGLAS DE NEGOCIO. Usa el Mapper para convertir.
 └────────┬─────────┘
          │ 3. Pide/guarda entidades
          ▼
 ┌──────────────────┐
 │    REPOSITORY    │  Hace las consultas con Entity Framework.
 └────────┬─────────┘
          │ 4. LINQ → SQL
          ▼
 ┌──────────────────┐
 │   AppDbContext   │  Entity Framework Core traduce todo a SQL.
 └────────┬─────────┘
          ▼
   SQL Server LocalDB
```

Y la respuesta vuelve al revés: Base → Repository (entidades) → Service (las convierte a **DTO** con el **Mapper**) → Controller → **Vista** (HTML).

**Idea clave para explicar:** *el Controller nunca toca la base de datos y la Vista nunca ve una entidad, sólo DTOs.*

---

## 7. Explicación de cada capa (archivo por archivo)

### 7.1 Models (Entidades) – `Models/Gasto.cs`, `Models/Categoria.cs`

Son clases simples que representan las **tablas**. Entity Framework las convierte en tablas automáticamente.

```csharp
public class Gasto
{
    public int Id { get; set; }                 // PK
    public string Descripcion { get; set; }
    public decimal Monto { get; set; }          // decimal = tipo correcto para dinero
    public DateTime Fecha { get; set; }
    public int CategoriaId { get; set; }        // FK
    public Categoria? Categoria { get; set; }   // navegación
}
```

- `Id` → EF lo reconoce como **clave primaria** por convención (se llama `Id`).
- `CategoriaId` → **clave foránea**.
- `Categoria` y `List<Gasto> Gastos` → **propiedades de navegación**: permiten ir de un objeto al otro (`gasto.Categoria.Nombre`).

> 💡 ¿Por qué `decimal` y no `double`? Porque `double` tiene errores de redondeo (0.1 + 0.2 = 0.30000000000000004). Para plata siempre `decimal`.

### 7.2 Data – `Data/AppDbContext.cs`

Hereda de `DbContext`. Es el **puente entre C# y la base**.

- `DbSet<Gasto> Gastos` y `DbSet<Categoria> Categorias` → cada uno es una tabla.
- `OnModelCreating` → configuración con **Fluent API**:
  - Largo máximo de los textos (`HasMaxLength`).
  - Precisión del monto: `HasPrecision(18, 2)`.
  - Nombre de categoría **único** (`HasIndex(...).IsUnique()`).
  - **La relación**: `HasOne(g => g.Categoria).WithMany(c => c.Gastos).HasForeignKey(g => g.CategoriaId)`.
  - `OnDelete(DeleteBehavior.Restrict)` → la base **no deja** borrar una categoría con gastos.
  - `HasData(...)` → **datos iniciales** (seed).

### 7.3 DTOs – `DTOs/GastoDto.cs`, `DTOs/CategoriaDto.cs`, `DTOs/ResumenDto.cs`

Un **DTO (Data Transfer Object)** es una clase "de transporte". La usamos para pasar datos entre el Controller y la Vista **sin exponer la entidad**.

Ventajas que podés nombrar:
1. **Seguridad**: el usuario sólo puede mandar los campos que están en el DTO.
2. **Validaciones**: las Data Annotations (`[Required]`, `[Range]`, `[StringLength]`) van acá, no ensucian la entidad.
3. **Datos extra para mostrar**: `GastoDto` tiene `CategoriaNombre` y `CategoriaDto` tiene `CantidadGastos` y `TotalGastado`, que no son columnas de la tabla.
4. Si cambia la base, la vista no se rompe (y viceversa).

### 7.4 Mapper – `Mappers/MappingProfile.cs` (con AutoMapper)

Usamos **AutoMapper**, una librería que convierte un objeto en otro. Las propiedades que **se llaman igual** las copia sola; en el perfil sólo configuramos los casos especiales:

```csharp
CreateMap<Gasto, GastoDto>()
    .ForMember(dto => dto.CategoriaNombre, opt => opt.MapFrom(gasto => gasto.Categoria!.Nombre));
```

- `CreateMap<Origen, Destino>()` → "se puede convertir de Origen a Destino".
- `ForMember(...MapFrom...)` → de dónde sacar un dato que no se llama igual o hay que calcular.
- `Ignore()` → no copiar esa propiedad (por ejemplo el `Id`, que lo maneja la base).

En los Services se usa así:

| Código | Convierte | Se usa en |
|---|---|---|
| `_mapper.Map<GastoDto>(gasto)` | Entidad → DTO | Detalle, editar (GET) |
| `_mapper.Map<List<GastoDto>>(gastos)` | Lista de entidades → lista de DTOs | Listar |
| `_mapper.Map<Gasto>(dto)` | DTO → Entidad nueva | Crear |
| `_mapper.Map(dto, gasto)` | Copia el DTO sobre una entidad existente | Editar (POST) |

Se registra en `Program.cs` y los Services lo reciben por inyección de dependencias como `IMapper`:

```csharp
builder.Services.AddAutoMapper(config => config.AddProfile<MappingProfile>());
```

> Al ejecutar, la consola muestra un aviso de **licencia de AutoMapper**. No es un error: el propio aviso aclara que en desarrollo y pruebas se puede usar sin licencia.

### 7.5 Repositories – `Repositories/`

Cada repositorio tiene **una interfaz** (`IGastoRepository`) y **una implementación** (`GastoRepository`).

- Es la **única capa que usa el `AppDbContext`**.
- Métodos: `ObtenerTodosAsync`, `ObtenerPorIdAsync`, `AgregarAsync`, `ActualizarAsync`, `EliminarAsync` (+ algunos de ayuda como `ExisteNombreAsync`).
- Usa **LINQ**: `Include` (hace el JOIN), `Where` (filtro), `OrderByDescending` (orden), `AnyAsync` (¿existe?).
- `SaveChangesAsync()` es lo que realmente ejecuta el INSERT / UPDATE / DELETE.

Ejemplo de filtro opcional por categoría:

```csharp
var consulta = _context.Gastos.Include(g => g.Categoria).AsQueryable();

if (categoriaId.HasValue)
    consulta = consulta.Where(g => g.CategoriaId == categoriaId.Value);

return await consulta.OrderByDescending(g => g.Fecha).ToListAsync();
```

### 7.6 Services – `Services/`

Acá están las **reglas de negocio**. El Service:
1. Recibe un **DTO** del Controller.
2. Valida las reglas (ej: "no se permite fecha futura").
3. Usa el **Mapper** para convertir.
4. Llama al **Repository** para guardar/leer.
5. Devuelve un **DTO** o un **`Resultado`**.

`Resultado` es una clase chiquita con `Exito` (true/false) y `Mensaje`. Así el Controller sabe si mostrar un error o redirigir.

`GastoService.ObtenerResumenAsync()` arma el dashboard usando LINQ: `Sum`, `Where`, `GroupBy`, `Take`.

### 7.7 Controllers – `Controllers/`

Reciben las peticiones HTTP. Cada acción del CRUD tiene **dos métodos** cuando hay formulario:

| Acción | GET (muestra la pantalla) | POST (procesa el formulario) |
|---|---|---|
| Create | Formulario vacío | Valida y crea |
| Edit | Formulario con los datos | Valida y guarda cambios |
| Delete | Pantalla de confirmación | Elimina (`DeleteConfirmed`) |

Cosas para mencionar:
- `ModelState.IsValid` → revisa las validaciones del DTO.
- `[ValidateAntiForgeryToken]` → protección contra ataques **CSRF**.
- `TempData["Exito"]` → mensaje verde que se muestra **una sola vez** después de redirigir.
- `RedirectToAction(nameof(Index))` → patrón **PRG** (Post-Redirect-Get): después de un POST redirigimos, así si el usuario aprieta F5 no se duplica el gasto.
- `ViewBag.Categorias = new SelectList(...)` → arma el combo desplegable de categorías.
- `return NotFound()` → si el id no existe, devuelve 404.

### 7.8 Views – `Views/`

Archivos `.cshtml` (HTML + C# con Razor).
- `@model GastoDto` → indica qué DTO recibe la vista.
- **Tag Helpers**: `asp-for`, `asp-action`, `asp-route-id`, `asp-items`, `asp-validation-for`.
- `_Formulario.cshtml` → **vista parcial** reutilizada por Create y Edit (no repetimos código).
- `_Layout.cshtml` → menú, mensajes de éxito/error y estructura que comparten todas las páginas.
- `_ValidationScriptsPartial` → activa la validación en el navegador (jQuery Validation).

### 7.9 Program.cs

Es el **punto de entrada**. Hace 3 cosas:
1. **Registra servicios** (inyección de dependencias): MVC, el DbContext, repositorios y services.
2. **Aplica las migraciones** (`Database.Migrate()`).
3. Configura el **pipeline** (middlewares) y la **ruta por defecto** `{controller=Home}/{action=Index}/{id?}`.

También configura la cultura `en-US` para que los decimales usen **punto** (ver [sección 19](#19-problemas-comunes-y-soluciones)).

---

## 8. La relación entre Gasto y Categoría

```
 ┌─────────────────────┐            ┌──────────────────────────┐
 │      Categorias     │            │          Gastos          │
 ├─────────────────────┤            ├──────────────────────────┤
 │ Id (PK)             │◄───┐       │ Id (PK)                  │
 │ Nombre (único)      │    │       │ Descripcion              │
 │ Descripcion         │    └───────│ CategoriaId (FK)         │
 └─────────────────────┘   1     N  │ Monto  decimal(18,2)     │
                                    │ Fecha                    │
                                    └──────────────────────────┘
```

- **1 categoría → muchos gastos**. **1 gasto → 1 sola categoría**.
- En C#: `Gasto.Categoria` (una) y `Categoria.Gastos` (lista).
- En la base: la columna `CategoriaId` en `Gastos` es FK a `Categorias.Id`.
- **Borrado restringido**: si una categoría tiene gastos, no se puede borrar. Está controlado en **dos lugares**:
  1. En el **Service** (`CategoriaService.EliminarAsync`) → muestra un mensaje amigable.
  2. En la **base** (`DeleteBehavior.Restrict`) → seguridad extra por si alguien saltea el service.

Dónde se **ve** la relación en la app:
- Combo de categorías al crear/editar un gasto.
- Columna "Categoría" en el listado de gastos (gracias al `Include`).
- Filtro de gastos por categoría.
- Cantidad y total de gastos por categoría.
- Gráfico de porcentajes en el Inicio.

---

## 9. SOLID aplicado en el proyecto

| Principio | Qué significa (en criollo) | Dónde se ve |
|---|---|---|
| **S** – Responsabilidad Única | Cada clase hace **una sola cosa**. | El Controller maneja HTTP, el Service las reglas, el Repository la base, el Mapper las conversiones. |
| **O** – Abierto/Cerrado | Se puede **extender** sin **modificar** lo que ya anda. | Si mañana queremos guardar en otra base, creamos otro `GastoRepository` que implemente `IGastoRepository` y cambiamos una línea en `Program.cs`. El Service no se toca. |
| **L** – Sustitución de Liskov | Una implementación se puede usar en lugar de su interfaz sin romper nada. | `GastoService` funciona con **cualquier** clase que implemente `IGastoRepository` (por ejemplo un repositorio falso para tests). |
| **I** – Segregación de Interfaces | Interfaces chicas y específicas, no una gigante. | `IGastoRepository` e `ICategoriaRepository` están separadas; cada una tiene sólo los métodos que necesita. |
| **D** – Inversión de Dependencias | Depender de **abstracciones** (interfaces), no de clases concretas. | Los constructores reciben `IGastoService`, `IGastoRepository`… nunca hacen `new GastoRepository()`. Lo resuelve la inyección de dependencias. |

---

## 10. Patrones de diseño

| Patrón | Para qué sirve | En el proyecto |
|---|---|---|
| **Repository** | Aísla el acceso a datos. El resto del sistema no sabe si hay SQL Server, un archivo o una API. | `Repositories/` |
| **Service** | Centraliza la lógica de negocio y la reutiliza (la usan el MVC y la API). | `Services/` |
| **DTO** | Transporta datos entre capas sin exponer las entidades. | `DTOs/` |
| **Mapper** | Convierte entre Entidad y DTO en un solo lugar. | `Mappers/` |
| **MVC** | Separa Modelo (datos), Vista (pantalla) y Controlador (lógica de la petición). | Toda la app |
| **Inyección de dependencias** | Las clases reciben lo que necesitan en el constructor. | `Program.cs` + constructores |

---

## 11. Inyección de dependencias

En `Program.cs`:

```csharp
builder.Services.AddScoped<IGastoRepository, GastoRepository>();
builder.Services.AddScoped<IGastoService, GastoService>();
```

Se lee así: *"cuando alguien pida un `IGastoService`, creá un `GastoService`"*.

Después, en el controller:

```csharp
public GastosController(IGastoService gastoService, ICategoriaService categoriaService)
```

ASP.NET ve que el controller necesita un `IGastoService`, crea un `GastoService`, y como ese necesita un `IGastoRepository`, crea un `GastoRepository`, y como ese necesita el `AppDbContext`, también lo crea. **Todo automático.**

**¿Por qué `AddScoped`?** Crea **una instancia por cada petición HTTP**. Es lo recomendado para el DbContext y lo que lo usa.
- `AddTransient` → una nueva cada vez que se pide.
- `AddSingleton` → una sola para toda la aplicación.

---

## 12. Ejemplo completo: ¿qué pasa cuando creo un gasto?

1. El usuario va a **Gastos → + Registrar gasto**. Se ejecuta `GastosController.Create()` (GET): carga las categorías en `ViewBag` y devuelve la vista con un `GastoDto` vacío.
2. Completa el formulario. **jQuery Validation** revisa en el navegador (descripción obligatoria, monto > 0, categoría elegida).
3. Al apretar **Guardar**, se envía un **POST** a `GastosController.Create(GastoDto dto)`. ASP.NET arma el DTO solo con los datos del form (**model binding**).
4. El controller revisa `ModelState.IsValid` (las Data Annotations del DTO, ahora del lado del servidor).
5. Llama a `_gastoService.CrearAsync(dto)`.
6. El **Service** valida las reglas de negocio: que la categoría exista, que el monto sea > 0 y que **la fecha no sea futura**.
7. Convierte el DTO a entidad con AutoMapper: `_mapper.Map<Gasto>(dto)`.
8. Llama a `_gastoRepository.AgregarAsync(gasto)`.
9. El **Repository** hace `_context.Gastos.Add(gasto)` y `SaveChangesAsync()` → EF Core ejecuta el `INSERT INTO Gastos ...`.
10. El Service devuelve `Resultado.Ok("Gasto registrado correctamente.")`.
11. El Controller guarda el mensaje en `TempData` y **redirige** al Index.
12. El Index pide la lista al service → repositorio → base, la convierte a DTOs y la vista la muestra con el mensaje verde.

> Si algo falla en el paso 6, el Service devuelve `Resultado.Error("...")`, el Controller lo agrega con `ModelState.AddModelError` y vuelve a mostrar el formulario con el error en rojo.

---

## 13. Validaciones y reglas de negocio

Hay **tres niveles** de validación (se puede mencionar como fortaleza):

| Nivel | Dónde | Ejemplos |
|---|---|---|
| 1. Navegador (cliente) | jQuery Validation, generado a partir de las Data Annotations | Campos obligatorios, monto > 0 |
| 2. Servidor – formato | Data Annotations en los DTOs + `ModelState.IsValid` | `[Required]`, `[Range]`, `[StringLength]` |
| 3. Servidor – negocio | Services | Ver tabla de abajo |

**Reglas de negocio implementadas:**

| Regla | Dónde |
|---|---|
| No puede haber dos categorías con el mismo nombre | `CategoriaService.CrearAsync` / `EditarAsync` (+ índice único en la base) |
| No se puede eliminar una categoría con gastos | `CategoriaService.EliminarAsync` (+ `DeleteBehavior.Restrict`) |
| El monto debe ser mayor a 0 | `GastoDto` (`[Range]`) y `GastoService.ValidarAsync` |
| No se puede registrar un gasto con fecha futura | `GastoService.ValidarAsync` |
| La categoría elegida tiene que existir | `GastoService.ValidarAsync` |

> 💡 ¿Por qué validar en el servidor si ya se valida en el navegador? **Porque la validación del navegador se puede saltear** (desactivando JavaScript o mandando la petición con Postman). La del servidor es la que realmente protege.

---

## 14. Entity Framework Core y migraciones

**Entity Framework Core** es un **ORM** (Object-Relational Mapper): nos deja trabajar con **objetos de C#** en vez de escribir SQL a mano. Por ejemplo:

```csharp
_context.Gastos.Where(g => g.CategoriaId == 1).ToListAsync();
// EF lo traduce a: SELECT ... FROM Gastos WHERE CategoriaId = 1
```

Se usó el enfoque **Code First**: primero escribimos las clases y EF genera la base.

**Migraciones**: son como un "historial de cambios" de la base. La migración `MigracionInicial` (carpeta `Migrations/`) tiene el código para crear las tablas, la FK, el índice único y los datos iniciales.

Comandos (en la **Consola del Administrador de paquetes** de Visual Studio):

| Comando | Qué hace |
|---|---|
| `Add-Migration NombreDelCambio` | Crea una migración nueva comparando las clases con la última migración. |
| `Update-Database` | Aplica las migraciones pendientes a la base. |
| `Remove-Migration` | Borra la última migración (si todavía no se aplicó). |

Ejemplo: si quisiéramos agregar un campo `MedioDePago` a `Gasto`, lo agregamos en la clase y en el DTO/Mapper, y después:

```powershell
Add-Migration AgregarMedioDePago
Update-Database
```

**Cadena de conexión** (`appsettings.json`):

```
Server=(localdb)\MSSQLLocalDB;Database=FinanzasPersonalesDB;Trusted_Connection=True;...
```

- `(localdb)\MSSQLLocalDB` → el servidor SQL local que trae Visual Studio.
- `FinanzasPersonalesDB` → nombre de la base.
- `Trusted_Connection=True` → entra con el usuario de Windows (sin contraseña).

**`async` / `await`**: todos los métodos que van a la base son asíncronos (`ToListAsync`, `SaveChangesAsync`). Mientras la base responde, el servidor puede atender otras peticiones en vez de quedarse esperando.

---

## 15. Extra: API REST

El enunciado dice que *"también se puede conectar a una aplicación ASP.NET Core Web API"*. Se agregó `Controllers/Api/GastosApiController.cs`, que **reutiliza el mismo `IGastoService`** que el MVC (demuestra la ventaja de separar en capas).

| Método | URL | Respuesta |
|---|---|---|
| GET | `/api/gastos` | Lista de gastos en JSON (200) |
| GET | `/api/gastos?categoriaId=1` | Gastos de una categoría |
| GET | `/api/gastos/1` | Un gasto (200) o 404 si no existe |
| POST | `/api/gastos` | Crea un gasto (200) o 400 si hay errores |
| DELETE | `/api/gastos/1` | Elimina (204) o 404 |

Para probarlo: con la app corriendo, abrir en el navegador `http://localhost:5090/api/gastos`.

Ejemplo de body para el POST (con Postman o similar):

```json
{ "descripcion": "Farmacia", "monto": 3500.50, "fecha": "2026-12-01", "categoriaId": 1 }
```

---

## 16. Guion para la defensa oral

Una propuesta de orden (≈10 minutos):

1. **Presentación (30 s):** "Hicimos una app de finanzas personales en ASP.NET Core MVC, con dos entidades relacionadas: Gastos y Categorías."
2. **Demo en vivo (3 min):**
   - Mostrar el **Inicio** (resumen).
   - **Crear** un gasto. Mostrar una **validación** (dejar vacío) y la **regla de fecha futura**.
   - **Editar** el gasto cambiándole la categoría.
   - **Filtrar** por categoría.
   - Intentar **borrar una categoría con gastos** → mostrar que no deja.
   - Crear y borrar una categoría vacía.
   - Abrir la **base** en el Explorador de objetos de SQL Server y mostrar los datos.
3. **Arquitectura (2 min):** mostrar el diagrama de la [sección 6](#6-arquitectura-cómo-viaja-una-petición) y la estructura de carpetas.
4. **Recorrer el código de "crear gasto" (3 min):** seguir el flujo de la [sección 12](#12-ejemplo-completo-qué-pasa-cuando-creo-un-gasto) abriendo cada archivo: `GastosController` → `GastoService` → `MappingProfile` → `GastoRepository` → `AppDbContext`.
5. **SOLID y patrones (1 min):** la tabla de la [sección 9](#9-solid-aplicado-en-el-proyecto).
6. **Extra (30 s):** mostrar `/api/gastos` en el navegador.

---

## 17. Preguntas que te puede hacer el profesor

**¿Por qué usan DTOs en vez de mandar la entidad a la vista?**
Para no exponer la estructura de la base, para poner las validaciones del formulario en un lugar separado y para agregar datos que sólo sirven para mostrar (como `CategoriaNombre`). También evita el *over-posting*: el usuario no puede mandar campos que no estén en el DTO.

**¿Cuál es la diferencia entre el Service y el Repository?**
El Repository sólo **accede a los datos** (traer, guardar, borrar). El Service tiene las **reglas del negocio** (por ejemplo, "no se puede borrar una categoría con gastos") y usa el repositorio.

**¿Para qué sirven las interfaces?**
Para que las clases dependan de un "contrato" y no de una implementación concreta (principio D de SOLID). Así podemos cambiar la implementación sin tocar el resto, y facilita hacer tests con repositorios falsos.

**¿Qué es la inyección de dependencias?**
Es que una clase **recibe** en el constructor los objetos que necesita en vez de crearlos con `new`. ASP.NET se encarga de crearlos según lo que registramos en `Program.cs`.

**¿Qué hace `Include`?**
Carga la entidad relacionada (hace un JOIN). Sin `Include(g => g.Categoria)`, `gasto.Categoria` sería `null` y no podríamos mostrar el nombre.

**¿Qué es una migración?**
Un archivo generado por EF Core con los cambios a aplicar en la base (crear tabla, agregar columna, etc.). Se crean con `Add-Migration` y se aplican con `Update-Database`.

**¿Qué pasa si borro una categoría que tiene gastos?**
No se puede: el Service lo controla y muestra un mensaje, y además la FK está configurada con `DeleteBehavior.Restrict`, así que la base tampoco lo permitiría.

**¿Por qué hay un GET y un POST para Create/Edit/Delete?**
El GET muestra la pantalla (formulario o confirmación) y el POST procesa los datos enviados. El borrado se hace por POST (no por un link GET) por seguridad, junto con el token antifalsificación.

**¿Qué es `[ValidateAntiForgeryToken]`?**
Protege contra CSRF: verifica que el formulario fue enviado desde nuestra propia página, usando un token oculto que generan los Tag Helpers del `<form>`.

**¿Qué es `TempData` y en qué se diferencia de `ViewBag`?**
`ViewBag` pasa datos del controller a la vista **en la misma petición**. `TempData` sobrevive a **una redirección**, por eso lo usamos para el mensaje "Gasto registrado correctamente".

**¿Por qué `RedirectToAction` después de guardar?**
Patrón Post-Redirect-Get: si el usuario recarga la página no se vuelve a enviar el formulario (no se duplica el gasto).

**¿Por qué `async`/`await`?**
Para no bloquear el hilo del servidor mientras espera a la base; así la app puede atender más usuarios a la vez.

**¿Qué es AutoMapper y por qué lo usaste?**
Es una librería que convierte entre entidades y DTOs. Copia sola las propiedades que se llaman igual, así no tengo que escribir cada asignación a mano. Las conversiones se configuran en `MappingProfile`.

**¿Por qué ignorás el `Id` en el mapeo de DTO a entidad?**
Porque el Id lo genera la base. Al editar, la entidad ya tiene el suyo y no hay que pisarlo.

**¿Qué es `AddScoped`?**
Una instancia por petición HTTP. Es lo recomendado para el DbContext.

**¿Qué es Code First?**
Primero escribimos las clases en C# y Entity Framework genera la base a partir de ellas.

---

## 18. Tips para la defensa

- 🔁 **Practicá la demo antes** y tené datos cargados. Si algo se rompe, borrá la base y volvé a correr la app (ver sección 19): se recrea sola con los datos de ejemplo.
- 🗺️ Tené abierto el **diagrama de capas** y explicá siempre "de arriba hacia abajo": Controller → Service → Repository → DbContext.
- 🔎 Usá **F12** (Ir a definición) en Visual Studio para saltar de un archivo a otro mientras explicás. Por ejemplo, F12 sobre `CrearAsync` en el controller te lleva a la interfaz; **Ctrl+F12** te lleva a la implementación.
- 🐞 Mostrar un **punto de interrupción** (F9) en `GastoService.CrearAsync` y crear un gasto: se ve cómo llega el DTO con los datos. Queda muy bien.
- 🗣️ Usá las palabras clave: *capas, responsabilidad única, inyección de dependencias, interfaz, DTO, mapper, relación uno a muchos, clave foránea, migración, LINQ, async*.
- ❓ Si no sabés algo, decí qué parte del código lo resuelve y buscalo con **Ctrl+,** (Ir a todo) en Visual Studio.
- 📄 Los comentarios en el código explican cada parte: leelos antes de la defensa.
- 🎯 Si te piden un cambio en vivo (ej: "agregá un campo"), el orden es: **Entidad → DTO → Mapper → Vista → `Add-Migration` → `Update-Database`**.

---

## 19. Problemas comunes y soluciones

**"No se puede conectar a (localdb)\MSSQLLocalDB"**
Abrir una terminal y correr:
```powershell
sqllocaldb start MSSQLLocalDB
```
Si no existe, instalar desde el **Visual Studio Installer** el componente *SQL Server Express LocalDB*.

**Quiero empezar con la base limpia (con los datos de ejemplo)**
En la Consola del Administrador de paquetes:
```powershell
Drop-Database
```
y después volver a ejecutar la app (F5); se recrea sola.

**El monto con coma no se guarda bien**
La app usa **punto** como separador decimal al cargar (ej: `1500.50`). Se configuró así en `Program.cs` (cultura `en-US`) porque el navegador, jQuery Validation y el servidor tienen que usar el mismo formato. Para **mostrar** los montos se usa el formato argentino (`$ 1.500,50`) con `Helpers/Formato.cs`. En el campo de tipo número, el navegador acomoda solo el separador.

**Error de versión de .NET al abrir**
El proyecto es **.NET 10**. Verificá con `dotnet --list-sdks` que esté instalado y que Visual Studio esté actualizado.

**No aparece la "Consola del Administrador de paquetes"**
Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes. Arriba de la consola, en "Proyecto predeterminado", tiene que estar `FinanzasPersonales`.
