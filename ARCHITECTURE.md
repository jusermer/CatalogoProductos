# 🏗️ Arquitectura del Proyecto — Catálogo de Productos PERMODA

## Visión General

Este proyecto sigue los principios de **Clean Architecture** propuestos por Robert C. Martin, combinado con los principios **SOLID**. El objetivo es lograr un sistema desacoplado, mantenible y testeable.

---

## 📐 Capas de la Arquitectura

```
┌──────────────────────────────────────────────────┐
│                   Api Layer                      │
│         Controllers · Program · Swagger          │
└─────────────────────┬────────────────────────────┘
                      │  depende de
          ┌───────────┴────────────┐
          ▼                        ▼
┌──────────────────┐   ┌────────────────────────┐
│  Infrastructure  │   │      Application       │
│  EF Core · SQL   │   │  Services · DTOs       │
└────────┬─────────┘   └───────────┬────────────┘
         │                         │
         └───────────┬─────────────┘
                     │  depende de
                     ▼
          ┌─────────────────────┐
          │       Domain        │
          │  Entities · Rules   │
          │  Interfaces         │
          └─────────────────────┘
```

### Regla fundamental
> Las capas externas dependen de las internas. **El dominio no depende de nadie.**

---

## 📦 Descripción de cada capa

### 1. Domain (Núcleo)
- **Propósito:** Contiene las entidades del negocio y las reglas de dominio.
- **No depende** de ninguna otra capa ni librería externa.
- **Contenido:**
  - `Entities/Product.cs` — Entidad principal con validaciones de negocio.
  - `Entities/User.cs` — Entidad de usuario.
  - `Interfaces/IProductRepository.cs` — Contrato del repositorio de productos.
  - `Interfaces/IUserRepository.cs` — Contrato del repositorio de usuarios.
  - `Exceptions/InvalidCredentialsException.cs` — Excepción de dominio.

**Ejemplo de regla de negocio en entidad:**
```csharp
public void SetPrice(decimal price)
{
    if (price < 0)
        throw new ArgumentException("El precio no puede ser negativo");
    Price = price;
}
```

---

### 2. Application (Casos de uso)
- **Propósito:** Orquesta la lógica de aplicación. Coordina entre repositorios y controladores.
- **Depende de:** Domain (interfaces y entidades).
- **No conoce:** EF Core, SQL Server, HTTP.
- **Contenido:**
  - `Services/ProductService.cs` — CRUD de productos, validación de SKU único.
  - `Services/AuthService.cs` — Login, generación y validación de JWT.
  - `DTOs/Products/` — `CreateProductDto`, `UpdateProductDto`, `ProductResponseDto`.
  - `DTOs/Auth/` — `LoginRequestDto`, `LoginResponseDto`, `ValidateTokenRequestDto`.

**Flujo típico:**
```
Controller → Service → Repository → DB
Controller ← DTO    ← Service    ← Entity
```

---

### 3. Infrastructure (Acceso a datos)
- **Propósito:** Implementa los contratos definidos en Domain.
- **Depende de:** Domain + Application.
- **Contenido:**
  - `Data/AppDbContext.cs` — Contexto EF Core.
  - `Data/Configurations/` — Configuraciones Fluent API de entidades.
  - `Repositories/ProductRepository.cs` — Implementa `IProductRepository`.
  - `Repositories/UserRepository.cs` — Implementa `IUserRepository`.
  - `Migrations/` — Migraciones EF Core (Code First).
  - `Extensions/DatabaseSeeder.cs` — Datos de prueba al iniciar.

---

### 4. Api (Presentación)
- **Propósito:** Expone los endpoints HTTP. Recibe requests y retorna responses.
- **Depende de:** Application + Infrastructure (solo para registro de DI).
- **Contenido:**
  - `Controllers/ProductsController.cs` — Endpoints CRUD de productos.
  - `Controllers/AuthController.cs` — Endpoints de autenticación.
  - `Program.cs` — Configuración de servicios, middleware y pipeline HTTP.

---

### 5. Frontend (React + Vite + TypeScript)
- **Propósito:** Interfaz de usuario que consume la API REST.
- **Independiente** del backend (comunicación via HTTP/JSON).
- **Contenido:**
  - `context/AuthContext.tsx` — Estado global de autenticación JWT.
  - `services/api.ts` — Cliente HTTP que inyecta el token Bearer.
  - `services/auth.ts` — Servicio de login.
  - `services/products.ts` — Servicio de productos (GET, POST, búsqueda).
  - `pages/LoginPage.tsx` — Pantalla de login.
  - `pages/HomePage.tsx` — DataGrid + búsqueda + formulario de creación.

---

## 🔄 Flujo de una petición HTTP

### Ejemplo: `POST /api/products`

```
React (frontend)
  │ fetch POST /api/products  + Bearer Token
  ▼
ProductsController.CreateProduct()
  │ valida ModelState (Data Annotations)
  ▼
ProductService.CreateProductAsync()
  │ verifica SKU único → IProductRepository.SkuExistsAsync()
  │ crea entidad Product() → valida reglas de negocio
  ▼
ProductRepository.AddAsync()
  │ INSERT INTO Products
  ▼
AppDbContext (EF Core → SQL Server LocalDB)
  │
  ▼
ProductResponseDto ← Product
  │
  ▼
201 Created + ProductResponseDto (JSON)
```

---

## 🔐 Flujo de Autenticación JWT

```
1. React → POST /api/auth/login { email, password }
2. AuthController → AuthService.LoginAsync()
3. AuthService → IUserRepository.GetByEmailAsync()
4. BCrypt.Verify(password, user.PasswordHash)
5. GenerateJwtToken(user) → HS256 firmado con JwtSettings:Key
6. Response: { token, email, id }
7. React guarda token en localStorage
8. React incluye: Authorization: Bearer {token} en cada request
9. ASP.NET Core JwtBearer middleware valida el token automáticamente
10. [Authorize] en ProductsController protege todos los endpoints
```

---

## 🗄️ Modelo de Base de Datos

```
┌──────────────────────────────────┐
│            Products              │
├──────────────────────────────────┤
│ Id          INT (PK, Identity)   │
│ Name        NVARCHAR(200)  NOT NULL │
│ Sku         NVARCHAR(50)   NOT NULL UNIQUE │
│ Price       DECIMAL(18,2)  NOT NULL │
│ Stock       INT            NOT NULL │
│ Category    NVARCHAR(100)  NOT NULL │
└──────────────────────────────────┘

┌──────────────────────────────────┐
│              Users               │
├──────────────────────────────────┤
│ Id           INT (PK, Identity)  │
│ Email        NVARCHAR(255) NOT NULL UNIQUE │
│ PasswordHash NVARCHAR(MAX) NOT NULL │
└──────────────────────────────────┘
```

**Índices:**
- `IX_Products_Sku` — Único, para validación rápida de SKU.
- `IX_Products_Name` — Para búsquedas por nombre.
- `IX_Users_Email` — Para login por email.

---

## 💉 Inyección de Dependencias

Registradas en `Program.cs`:

```csharp
// Repositorios
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Servicios
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IAuthService, AuthService>();
```

**Scope `Scoped`:** Una instancia por request HTTP. Correcto para repositorios con DbContext.

---

## 🧱 Principios SOLID aplicados

| Principio | Aplicación |
|---|---|
| **S** Single Responsibility | `ProductService` solo gestiona productos. `AuthService` solo gestiona autenticación. |
| **O** Open/Closed | Se puede agregar un nuevo repositorio sin modificar servicios existentes. |
| **L** Liskov Substitution | `ProductRepository` puede sustituirse por cualquier implementación de `IProductRepository`. |
| **I** Interface Segregation | `IProductRepository` e `IUserRepository` son interfaces específicas y separadas. |
| **D** Dependency Inversion | Los servicios dependen de `IProductRepository` (abstracción), no de `ProductRepository` (implementación concreta). |

---

## 📋 Endpoints disponibles

| Método | Ruta | Auth | Descripción |
|--------|------|------|-------------|
| `POST` | `/api/auth/login` | ❌ | Login, retorna JWT |
| `POST` | `/api/auth/validate-token` | ❌ | Valida un JWT |
| `GET` | `/api/products` | ✅ | Lista todos los productos |
| `GET` | `/api/products/{id}` | ✅ | Obtiene producto por ID |
| `GET` | `/api/products/sku/{sku}` | ✅ | Obtiene producto por SKU |
| `GET` | `/api/products/search?name=` | ✅ | Busca productos por nombre |
| `POST` | `/api/products` | ✅ | Crea un producto |
| `PUT` | `/api/products/{id}` | ✅ | Actualiza un producto |
| `DELETE` | `/api/products/{id}` | ✅ | Elimina un producto |

---

## 🔧 Decisiones técnicas

| Decisión | Razón |
|---|---|
| Clean Architecture | Separación de responsabilidades, fácil de testear y mantener |
| Code First con EF Core | Control total del modelo desde el código |
| DTOs separados de entidades | Evita exponer detalles internos del dominio |
| BCrypt para contraseñas | Algoritmo de hash seguro con factor de costo configurable |
| JWT stateless | No requiere sesión en servidor, escala horizontalmente |
| `[Authorize]` en controlador | Todos los endpoints de productos requieren autenticación |
| `AsNoTracking()` en queries de lectura | Mejora el rendimiento en consultas de solo lectura |

---

*Desarrollado como prueba técnica para PERMODA — Full-Stack .NET + React*
