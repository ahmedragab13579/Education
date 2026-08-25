# 🎓 Education Platform API

[![NET 8.0](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![EF Core](https://img.shields.io/badge/EF%20Core-8.0-512BD4?style=for-the-badge&logo=nuget&logoColor=white)](https://learn.microsoft.com/en-us/ef/core/)
[![MediatR](https://img.shields.io/badge/MediatR-12.4-black?style=for-the-badge&logo=nuget&logoColor=white)](https://mediatr.sysdek.com/)
[![JWT](https://img.shields.io/badge/JWT-Tokens-000000?style=for-the-badge&logo=json-web-tokens&logoColor=white)](https://jwt.io/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC292B?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/en-us/sql-server/)
[![Testcontainers](https://img.shields.io/badge/Testcontainers-MS%20SQL-2496ED?style=for-the-badge&logo=docker&logoColor=white)](https://testcontainers.org/)
[![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)](https://swagger.io/)

An enterprise-grade, RESTful backend API for an online learning and course marketplace platform (Udemy/Coursera style). Built with **.NET 8**, **Clean Architecture**, **CQRS with MediatR**, **Rich Domain-Driven Design (DDD)**, and robust automated integration testing with **Testcontainers**.

---

## 📌 Table of Contents

- [✨ Key Features & Vertical Slices](#-key-features--vertical-slices)
- [🏛️ Architecture & Design Patterns](#️-architecture--design-patterns)
- [🛠️ Tech Stack & Ecosystem](#️-tech-stack--ecosystem)
- [📁 Project Directory Structure](#-project-directory-structure)
- [📡 API Reference & Endpoints](#-api-reference--endpoints)
- [⚙️ Configuration & Environment Variables](#️-configuration--environment-variables)
- [🚀 Quick Start & Local Setup](#-quick-start--local-setup)
- [🧪 Integration Testing Strategy](#-integration-testing-strategy)
- [🛡️ Security & Resilience](#️-security--resilience)

---

## ✨ Key Features & Vertical Slices

The system is organized into **5 core vertical feature slices**, enforcing strict boundaries and separation of concerns:

### 🔐 1. Identity & Authentication (`/api/auth`)
* **Custom ASP.NET Core Identity Integration**: Custom user profile entity extending `IdentityUser`.
* **Stateless Token Management**: Access Tokens (30-min window) paired with Refresh Tokens (7-day window) stored securely.
* **Email & Password Workflows**: Forgot password and OTP/token reset via **Brevo Email API**.
* **Profile Image Uploads**: Seamless avatar image processing and cloud storage via **CloudinaryDotNet**.
* **Rate Limiting Protection**: Fixed-window rate limiter (5 requests/min) guarding sensitive auth routes against brute-force attacks.

### 📚 2. Catalog & Course Management (`/api/courses`)
* **Course Catalog Management**: Admins can create, update, deactivate courses, and attach high-resolution banner images stored in Cloudinary.
* **Curriculum & Lesson Hierarchy**: Structured lesson ordering with video metadata and duration tracking.
* **Catalog Discovery**: Advanced course search, price-range filtering (`minPrice`/`maxPrice`), pagination, and top-rated course showcases.
* **Content Protection**: Video stream URLs are strictly masked in public catalog endpoints and only unlocked for verified enrolled students.

### 🛒 3. Shopping Cart (`/api/cart`)
* **Persistent Student Carts**: Add, remove, and clear items from a personalized active cart.
* **Dynamic Price Recalculation**: Subtotal recalculations on every modification.
* **Business Invariants**: Prevents adding courses that the student has already purchased or already exist in their current cart.

### 💳 4. Orders & Mock Checkout (`/api/checkout` & `/api/orders`)
* **Atomic Checkout Pipeline**: Converts an active cart into an immutable `Order` with `OrderItem` price snapshots within a database transaction.
* **Digital Wallet Simulation**: Mock transaction engine supporting instant payment processing.
* **Cart Lifecycle Management**: Automatic cart clearing immediately upon successful transaction completion.
* **Order History**: Query individual order receipts and full purchase history.

### 🎓 5. Enrollments & Content Gatekeeper (`/api/enrollments`)
* **Event-Driven Auto-Enrollment**: Listens to domain events (`OrderCompletedEvent`) via MediatR to instantly grant course enrollments upon checkout.
* **Access Control Gatekeeper**: Verifies student ownership before unlocking premium video content (`/play` endpoint).
* **Student Dashboard**: Retrieve enrolled courses and track learning access.

---

## 🏛️ Architecture & Design Patterns

The repository strictly follows **Clean Architecture** principles to achieve domain independence, testability, and maintainability:

```
                  +-----------------------------------+
                  |   API Presentation (Controllers)  |
                  +-----------------+-----------------+
                                    |
                                    v
                  +-----------------+-----------------+
                  |   Application Layer (MediatR)     |
                  +-----------------+-----------------+
                                    |
                                    v
                  +-----------------+-----------------+
                  |   Domain Layer (Rich Entities)    |
                  +-----------------+-----------------+
                                    ^
                                    |
                  +-----------------+-----------------+
                  | Infrastructure (EF Core, Services)|
                  +-----------------------------------+
```

### Key Design Principles Applied:
1. **CQRS Pattern (Command Query Responsibility Segregation)**:
   * **Commands** (Write operations) mutate state and fire domain events.
   * **Queries** (Read operations) return optimized DTO projections.
2. **Rich Domain Model (DDD)**:
   * Encapsulated domain logic inside Aggregates.
   * Private setters prevent state mutations outside valid entity methods.
   * Internal `DomainEvents` list dispatched during unit/integration workflows.
3. **Pipeline Behaviors (MediatR & FluentValidation)**:
   * Request validation runs automatically before reaching handler execution via a custom `ValidationPipelineBehavior<TRequest, TResponse>`.
4. **Result Pattern & Centralized Error Handling**:
   * Functional `Result<T>` and `Error` abstractions eliminate runtime exception throwing for domain validation failures.
   * Centralized `ExceptionHandlingMiddleware` catches unhandled infrastructure exceptions and formats clean RFC 7807 problem responses.

---

## 🛠️ Tech Stack & Ecosystem

| Layer / Concern | Technology | Package / Library |
| :--- | :--- | :--- |
| **Framework** | .NET 8.0 / C# 12 | `Microsoft.NET.Sdk.Web` |
| **API Architecture** | ASP.NET Core Web API | RESTful Routing, OpenAPI / Swagger |
| **Database & ORM** | Microsoft SQL Server 2022 | `Microsoft.EntityFrameworkCore.SqlServer` |
| **CQRS & Events** | MediatR 12 | `MediatR` |
| **Input Validation** | FluentValidation 11 | `FluentValidation.DependencyInjectionExtensions` |
| **Authentication** | ASP.NET Core Identity + JWT | `Microsoft.AspNetCore.Authentication.JwtBearer` |
| **Image Storage** | Cloudinary Cloud SDK | `CloudinaryDotNet` |
| **Transactional Email** | Brevo API | `sib_api_v3_sdk` |
| **Rate Limiting** | ASP.NET Core RateLimiter | Fixed-Window Rate Limiter Policy |
| **Integration Testing** | xUnit & Testcontainers | `Testcontainers.MsSql`, `Respawn`, `FluentAssertions` |

---

## 📁 Project Directory Structure

```
Education/
├── Education.slnx                      # Solution Configuration File
├── EducationAPI/                       # Main ASP.NET Core Web API Project
│   ├── Application/                    # Use Cases, Commands, Queries, DTOs & Validation
│   │   ├── Auth/                       # Registration, Login, Tokens, Password Reset
│   │   ├── Catalog/                    # Course & Lesson Management
│   │   ├── Cart/                       # Shopping Cart Commands & Queries
│   │   ├── Orders/                     # Checkout & Order History
│   │   ├── Enrollments/                # Access Control & Student Courses
│   │   └── Common/                     # MediatR Behaviors & Base Pipelines
│   ├── Controllers/                    # API Endpoints (Presentation Layer)
│   │   ├── AuthController.cs
│   │   ├── CoursesController.cs
│   │   ├── CartController.cs
│   │   ├── CheckoutController.cs
│   │   ├── OrdersController.cs
│   │   └── EnrollmentsController.cs
│   ├── Domain/                         # Aggregates, Entities, Events & Error Types
│   ├── Infrastructure/                 # EF Core DbContext, Migrations, JWT Provider, Cloud Services
│   │   ├── Authentication/             # JwtProvider & Settings
│   │   ├── Middlewares/                # Global Exception Handling Middleware
│   │   ├── Persistence/                # AppDbContext & DbInitializer
│   │   └── Services/                   # Cloudinary & Brevo Email Implementation
│   ├── MDs/                            # Project Specifications & Feature Docs
│   ├── Program.cs                      # Service Registrations & Middleware Pipeline
│   └── appsettings.json                # Main Configuration Settings
└── EducationAPI.IntegrationTests/      # Automated Integration Test Suite
    ├── BaseIntegrationTest.cs          # Base Class managing Testcontainers & DB Reset
    ├── CustomWebApplicationFactory.cs  # In-Memory API Host with Mocked Services
    ├── IdentityIntegrationTests.cs     # Auth & Identity Route Validation
    ├── CatalogIntegrationTests.cs      # Course Catalog & Admin Authorization Tests
    ├── CartIntegrationTests.cs         # Cart State & Business Invariants Tests
    ├── OrdersIntegrationTests.cs       # Atomic Checkout & Snapshot Pricing Tests
    └── EnrollmentsIntegrationTests.cs  # Event-Driven Enrollment & Video Access Tests
```

---

## 📡 API Reference & Endpoints

### 🔐 Authentication & Profile (`/api/auth`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Public | Register a new student account |
| `POST` | `/api/auth/login` | Public | Authenticate user & receive JWT + Refresh token |
| `POST` | `/api/auth/refresh-token` | Public | Obtain new JWT using valid refresh token |
| `POST` | `/api/auth/forgot-password` | Public *(Rate-limited)* | Trigger password reset OTP email |
| `POST` | `/api/auth/reset-password` | Public *(Rate-limited)* | Reset password using OTP code |
| `POST` | `/api/auth/change-password` | Authorized | Change current account password |
| `GET` | `/api/auth/me` | Authorized | Fetch logged-in user profile details |
| `POST` | `/api/auth/me/image` | Authorized | Upload profile avatar (Cloudinary) |

### 📚 Course Catalog (`/api/courses`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/courses` | Public | List courses with pagination & price filters |
| `GET` | `/api/courses/top-rated` | Public | Retrieve top-rated courses |
| `GET` | `/api/courses/{id}` | Public | Get detailed course information |
| `POST` | `/api/courses` | Admin | Create a new course with cover image |
| `PUT` | `/api/courses/{id}` | Admin | Update existing course details |
| `DELETE` | `/api/courses/{id}` | Admin | Soft-deactivate a course |
| `POST` | `/api/courses/{id}/lessons` | Admin | Add a lesson to a course |
| `POST` | `/api/courses/upload-image` | Admin | Standalone Cloudinary course image upload |

### 🛒 Shopping Cart (`/api/cart`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/cart` | Student | View active shopping cart & total price |
| `POST` | `/api/cart/items` | Student | Add a course to active cart |
| `DELETE` | `/api/cart/items/{courseId}` | Student | Remove a course item from cart |
| `DELETE` | `/api/cart` | Student | Clear all items from cart |

### 💳 Checkout & Orders (`/api/checkout` & `/api/orders`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/checkout` | Student | Execute atomic checkout, clear cart, grant access |
| `GET` | `/api/orders` | Student | List student's purchase order history |
| `GET` | `/api/orders/{id}` | Student | View detailed order receipt with item snapshots |

### 🎓 Enrollments & Content Gatekeeper (`/api/enrollments`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/enrollments/my-courses` | Student | List all enrolled courses owned by student |
| `GET` | `/api/enrollments/courses/{courseId}/lessons/{lessonId}/play` | Student | Authorize access and stream lesson video URL |

---

## ⚙️ Configuration & Environment Variables

Configure your local `EducationAPI/appsettings.json` or development environment variables with your infrastructure credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EducationDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "YOUR_SUPER_SECRET_JWT_KEY_MUST_BE_AT_LEAST_64_BYTES_LONG!",
    "Issuer": "education-app",
    "Audience": "education-app",
    "AccessTokenExpiryMinutes": 30,
    "RefreshTokenExpiryDays": 7
  },
  "BrevoSettings": {
    "ApiKey": "YOUR_BREVO_API_KEY",
    "FromEmail": "support@educationplatform.com",
    "FromName": "Education Platform System"
  },
  "CloudinarySettings": {
    "CloudName": "YOUR_CLOUDINARY_CLOUD_NAME",
    "ApiKey": "YOUR_CLOUDINARY_API_KEY",
    "ApiSecret": "YOUR_CLOUDINARY_API_SECRET"
  }
}
```

---

## 🚀 Quick Start & Local Setup

### Prerequisites
* **[.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)** installed.
* **[SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)** (LocalDB / Express / Docker instance).
* **[Docker Desktop](https://www.docker.com/)** (Required if running integration tests with Testcontainers).

### 1. Clone & Restore
```bash
git clone https://github.com/ahmedragab13579/Education.git
cd Education
dotnet restore
```

### 2. Apply Database Migrations
Ensure your SQL Server instance is running and connection string is updated in `appsettings.json`, then execute:
```bash
dotnet ef database update --project EducationAPI
```

### 3. Run the Web API
```bash
dotnet run --project EducationAPI
```

The API will start listening on:
* **HTTPS**: `https://localhost:7123`
* **HTTP**: `http://localhost:5123`
* **Swagger Interactive UI**: Open `https://localhost:7123/swagger` in your browser.

---

## 🧪 Integration Testing Strategy

The test suite in `EducationAPI.IntegrationTests` provides comprehensive end-to-end integration coverage without requiring pre-configured external databases.

```
       +------------------------------------------------------+
       |            xUnit Integration Test Suite              |
       +--------------------------+---------------------------+
                                  |
            +---------------------+---------------------+
            |                                           |
            v                                           v
+-----------------------+                   +-----------------------+
|  Testcontainers MS    |                   | WebApplicationFactory |
|  SQL Engine (Docker)  |                   | (In-Memory HTTP Host) |
+-----------+-----------+                   +-----------+-----------+
            |                                           |
            +---------------------+---------------------+
                                  |
                                  v
                   +------------------------------+
                   |  Respawn Database Reset &    |
                   |  FluentAssertions Validation |
                   +------------------------------+
```

### Highlights:
* **Testcontainers for .NET**: Automatically spins up an ephemeral SQL Server container in Docker before the test suite begins.
* **Respawn Integration**: Cleans database tables between tests within milliseconds to maintain complete test isolation.
* **Moq Swapping**: Third-party external services (e.g. `IEmailService`) are mocked in `CustomWebApplicationFactory` to prevent unintended email dispatches during test runs.

### Execute Integration Tests:
```bash
dotnet test
```

---

## 🛡️ Security & Resilience

1. **Role-Based Access Control (RBAC)**: Fine-grained permissions separating `Student` and `Admin` authorizations.
2. **Fixed-Window Rate Limiting**: Built-in middleware protecting authentication endpoints against brute-force attacks (`auth-policy`).
3. **Price Snapshot Preservation**: Immutable order records protect historical purchase data against future catalog price fluctuations.
4. **Cross-Site Scripting & Injection Defenses**: Input validation via `FluentValidation` and parameterized EF Core query execution.

---

## 📄 License & Contact

This project is open-source and available under the **[MIT License](LICENSE)**.

Developed by **Ahmed Ragab** - feel free to reach out or contribute! 🚀
