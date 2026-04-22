# 🛍️ Catálogo de Productos - PERMODA

Sistema de gestión de catálogo de productos para empresa de moda, desarrollado con **Clean Architecture** y **principios SOLID** usando .NET 10 + Entity Framework Core + SQL Server.

## 📋 Descripción

API RESTful que permite realizar operaciones CRUD sobre un catálogo de productos de moda, con sistema de autenticación mediante JWT. Incluye validaciones de negocio, búsquedas por SKU y nombre, y gestión de stock.

> 📖 **Ver documentación completa de arquitectura:** [ARCHITECTURE.md](ARCHITECTURE.md)

## 🚀 Tecnologías Utilizadas

- **.NET 10** - Framework principal
- **ASP.NET Core Web API** - API RESTful
- **Entity Framework Core 10.0.7** - ORM para acceso a datos
- **SQL Server (LocalDB)** - Base de datos
- **Swagger/OpenAPI** - Documentación de API
- **BCrypt.Net** - Hash de contraseñas
- **JWT (JSON Web Tokens)** - Autenticación
- **Clean Architecture** - Patrón arquitectónico
- **SOLID Principles** - Principios de diseño

## 📁 Estructura del Proyecto (Clean Architecture)

```
CatalogoProductos/
├── Api/                           # Capa de Presentación
│   ├── Controllers/
│   │   ├── ProductsController.cs  # Endpoints de productos
│   │   └── AuthController.cs      # Endpoints de autenticación
│   ├── Program.cs                 # Configuración de la aplicación
│   └── appsettings.json           # Configuración (ConnectionStrings, JWT)
│
├── Application/                   # Capa de Aplicación (Use Cases)
│   ├── DTOs/                      # Data Transfer Objects
│   │   ├── Products/
│   │   └── Auth/
│   └── Services/                  # Lógica de negocio
│       ├── ProductService.cs
│       └── AuthService.cs
│
├── Domain/                        # Capa de Dominio (Core/Entities)
│   ├── Entities/
│   │   ├── Product.cs
│   │   └── User.cs
│   ├── Interfaces/
│   │   ├── IProductRepository.cs
│   │   └── IUserRepository.cs
│   └── Exceptions/
│       └── InvalidCredentialsException.cs
│
├── Infrastructure/                # Capa de Infraestructura (Data Access)
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   └── Configurations/
│   ├── Repositories/
│   │   ├── ProductRepository.cs
│   │   └── UserRepository.cs
│   ├── Migrations/
│   └── Extensions/
│       └── DatabaseSeeder.cs      # Datos de prueba (seed)
│
└── frontend/                      # Frontend React + Vite + TypeScript
    └── src/
        ├── context/
        │   └── AuthContext.tsx     # Estado global de autenticación
        ├── pages/
        │   ├── LoginPage.tsx       # Pantalla de login
        │   └── HomePage.tsx        # DataGrid + búsqueda + formulario
        ├── services/
        │   ├── api.ts              # Cliente HTTP con JWT
        │   ├── auth.ts             # Servicio de autenticación
        │   └── products.ts         # Servicio de productos
        └── types/
            ├── auth.ts
            └── product.ts
```

### 🔄 Flujo de Dependencias

```
┌─────────────────────────────────┐
│         Api Layer               │
│  (Controllers, Middleware)      │
└────────────┬────────────────────┘
             │
    ┌────────┴────────┐
    ▼                 ▼
┌───────────┐   ┌────────────┐
│Infrastructure│ │Application │
│  (EF Core)  │   │ (Services) │
└──────┬──────┘   └─────┬──────┘
       │                │
       └────────┬───────┘
                ▼
        ┌───────────────┐
        │    Domain     │
        │  (Entities)   │
        └───────────────┘
```

## 📦 Requisitos Previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (incluido con Visual Studio)
- [Visual Studio 2026](https://visualstudio.microsoft.com/) o [Visual Studio Code](https://code.visualstudio.com/)
- [Node.js LTS](https://nodejs.org/) (para el frontend React)

## ⚙️ Configuración e Instalación

### Backend (.NET)

#### 1. Clonar el repositorio

```bash
git clone https://github.com/jusermer/CatalogoProductos.git
cd CatalogoProductos
```

#### 2. Restaurar dependencias

```bash
dotnet restore
```

#### 3. Configurar archivos de entorno (Primera vez)

**⚠️ Importante:** Copia el archivo de ejemplo y configúralo con tus valores locales:

```powershell
# Windows PowerShell
Copy-Item Api\appsettings.Development.json.example Api\appsettings.Development.json
```

Luego edita `Api/appsettings.Development.json` y cambia:
- `JwtSettings.Key` por una clave segura de al menos 32 caracteres
- `ConnectionStrings.DefaultConnection` si usas otra instancia de SQL Server

#### 4. Configurar la base de datos

El archivo `appsettings.json` contiene la configuración por defecto:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CatalogoProductosDb;Trusted_Connection=true;TrustServerCertificate=true"
}
```

#### 5. Aplicar migraciones (Automático)

La aplicación aplica las migraciones automáticamente al iniciar. Si deseas hacerlo manualmente:

```bash
dotnet ef database update --startup-project Api --project Infrastructure
```

#### 6. Ejecutar el backend

```bash
cd Api
dotnet run
```

La API estará disponible en:
- **HTTPS:** `https://localhost:7024`
- **HTTP:** `http://localhost:5022`
- **Swagger UI:** `https://localhost:7024/swagger`

---

### Frontend (React + Vite)

#### 1. Entrar a la carpeta del frontend

```powershell
cd frontend
```

#### 2. Configurar variables de entorno

```powershell
Copy-Item .env.example .env
```

Edita `.env` si el backend corre en un puerto distinto:

```env
VITE_API_BASE_URL=https://localhost:7024
```

#### 3. Instalar dependencias

```powershell
npm install
```

#### 4. Ejecutar el frontend

```powershell
npm run dev
```

El frontend estará disponible en: **`http://localhost:5173`**

> ⚠️ El backend debe estar corriendo antes de usar el frontend.

## 📊 Datos de Prueba

Al iniciar la aplicación por primera vez, se cargan automáticamente:

### Usuario de Prueba
- **Email:** `admin@test.com`
- **Password:** `Test123`

### Productos de Moda (5 productos)
1. **Vestido Casual Floral** - SKU: VES-CAS-001 - $89.99 - Stock: 25
2. **Jeans Skinny Azul Oscuro** - SKU: JEA-SKI-002 - $65.50 - Stock: 40
3. **Blusa de Seda Elegante** - SKU: BLU-SED-003 - $75.00 - Stock: 30
4. **Chaqueta de Cuero Negro** - SKU: CHA-CUE-004 - $199.99 - Stock: 15
5. **Zapatos Tacón Alto Beige** - SKU: ZAP-TAC-005 - $120.00 - Stock: 20

## 🔌 Endpoints de la API

### 🔐 Autenticación

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@test.com",
  "password": "Test123"
}
```

**Respuesta exitosa (200):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "admin@test.com",
  "id": 1
}
```

#### Validar Token
```http
POST /api/auth/validate-token
Content-Type: application/json

{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### 🛍️ Productos

#### Listar todos los productos
```http
GET /api/products
```

#### Obtener producto por ID
```http
GET /api/products/{id}
```

#### Buscar producto por SKU
```http
GET /api/products/sku/{sku}
```

#### Buscar productos por nombre
```http
GET /api/products/search?name={nombre}
```

#### Crear nuevo producto
```http
POST /api/products
Content-Type: application/json

{
  "name": "Falda Plisada Rosa",
  "sku": "FAL-PLI-006",
  "price": 55.00,
  "stock": 35,
  "category": "Faldas"
}
```

**Validaciones:**
- ✅ Nombre: requerido, máximo 200 caracteres
- ✅ SKU: requerido, único, 3-50 caracteres
- ✅ Precio: requerido, >= 0
- ✅ Stock: requerido, >= 0
- ✅ Categoría: requerida, máximo 100 caracteres

#### Actualizar producto
```http
PUT /api/products/{id}
Content-Type: application/json

{
  "name": "Falda Plisada Rosa (Actualizado)",
  "sku": "FAL-PLI-006",
  "price": 59.99,
  "stock": 30,
  "category": "Faldas"
}
```

#### Eliminar producto
```http
DELETE /api/products/{id}
```

## 📝 Códigos de Estado HTTP

| Código | Descripción |
|--------|-------------|
| **200 OK** | Solicitud exitosa (GET, PUT, DELETE) |
| **201 Created** | Recurso creado exitosamente (POST) |
| **400 Bad Request** | Datos inválidos o SKU duplicado |
| **401 Unauthorized** | Credenciales incorrectas |
| **404 Not Found** | Recurso no encontrado |
| **500 Internal Server Error** | Error del servidor |

## 🖥️ Frontend React

El frontend está ubicado en la carpeta `frontend/` y fue construido con **React 19 + Vite + TypeScript**.

### Funcionalidades
- **Login** con autenticación JWT
- **DataGrid** con listado de productos (`GET /api/products`)
- **Búsqueda** por nombre o SKU
- **Formulario** de creación de producto con validación y refresco automático de la grilla
- **Cierre de sesión** con limpieza del token
- Rutas protegidas: si no hay sesión activa, redirige al login

### Pantallas
| Pantalla | Descripción |
|---|---|
| Login | Ingreso con email y contraseña |
| Home | Tabla de productos + búsqueda + formulario crear |

## 🧪 Pruebas con Swagger

1. Ejecuta el backend (`F5` en Visual Studio o `dotnet run`)
2. Abre: `https://localhost:7024/swagger`
3. Prueba los endpoints directamente desde Swagger UI

## 🗄️ Modelo de Datos

### Producto
```csharp
{
  "id": int,           // Autoincremental
  "name": string,      // Requerido, máx 200 caracteres
  "sku": string,       // Requerido, único, 3-50 caracteres
  "price": decimal,    // Requerido, >= 0
  "stock": int,        // Requerido, >= 0
  "category": string   // Requerido, máx 100 caracteres
}
```

### Índices de Base de Datos
- `PK_Products` - Primary Key en `Id`
- `IX_Products_Sku` - Índice único en `Sku`
- `IX_Products_Name` - Índice en `Name` (búsquedas)
- `IX_Products_Category` - Índice en `Category` (filtros)

## 🏗️ Principios Aplicados

### ✅ SOLID
- **S** - Single Responsibility: Cada clase tiene una única responsabilidad
- **O** - Open/Closed: Extensible sin modificar código existente
- **L** - Liskov Substitution: Interfaces implementadas correctamente
- **I** - Interface Segregation: Interfaces específicas y cohesivas
- **D** - Dependency Inversion: Dependencias mediante interfaces/abstracciones

### ✅ Clean Architecture
- Separación en capas (Domain, Application, Infrastructure, Api)
- Independencia de frameworks en el dominio
- Inyección de dependencias
- DTOs para transferencia de datos

### ✅ Entity Framework Core - Code First
- Migraciones para control de versiones de BD
- Configuraciones de entidades mediante Fluent API
- Convenciones sobre configuración

### ✅ Buenas Prácticas
- Validaciones en DTOs con Data Annotations
- Validaciones de negocio en entidades de dominio
- Logging estructurado
- Manejo centralizado de excepciones
- Documentación XML en código
- Swagger para documentación de API

## 🔐 Seguridad

- Contraseñas hasheadas con **BCrypt** (factor 11)
- Autenticación con **JWT** (tokens de 60 minutos)
- Protección de endpoints de productos con `[Authorize]`
- Swagger configurado para enviar token **Bearer**
- Validación de entrada en DTOs
- HTTPS habilitado
- SQL injection prevenido (EF Core con parámetros)

## 📚 Recursos Adicionales

- [Documentación de .NET](https://docs.microsoft.com/en-us/dotnet/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Web API](https://docs.microsoft.com/en-us/aspnet/core/web-api/)
- [JWT Authentication](https://jwt.io/)

## 👨‍💻 Autor

**jusermer**
- GitHub: [@jusermer](https://github.com/jusermer)

## 📄 Licencia

Este proyecto fue desarrollado como parte de una prueba técnica para PERMODA.

---

⭐ Si te ha sido útil este proyecto, considera darle una estrella en GitHub!
