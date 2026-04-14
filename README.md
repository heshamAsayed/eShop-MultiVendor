# 🛍️ eShop - Multi-Vendor E-Commerce Platform

![.NET Version](https://img.shields.io/badge/.NET-9.0-512bd4) ![Architecture](https://img.shields.io/badge/architecture-clean-blue) ![Language](https://img.shields.io/badge/C%23-12-green)

A **multi-vendor e-commerce platform** built with **ASP.NET Core 9**, **Clean Architecture** (5-Layer), and **CQRS** pattern. Complete MVC + REST API solution with product management, cart, orders, reviews, and vendor dashboard.

---

## 📋 Quick Navigation

- [🎯 Features](#-features)
- [🏗️ Architecture](#-architecture)
- [🛠️ Tech Stack](#-tech-stack)
- [📁 Project Structure](#-project-structure)
- [⚙️ Setup](#-setup)
- [📸 Screenshots](#-screenshots)
- [🤝 Contributing](#-contributing)

---

## 🎯 Features

### ✅ Core Features (Implemented)
- **Product Management:** Catalog, search, categories, specifications
- **Shopping Cart:** Add/remove/update items, persistence
- **Wishlist:** Save products for later
- **Orders:** Create, track, view history
- **Reviews & Ratings:** 5-star reviews with replies
- **User Accounts:** Register, login, profile management
- **Vendor Dashboard:** Product management, order tracking
- **Payment:** Invoice generation and processing
- **Contact Form:** Customer communication
- **Search & Filtering:** Advanced product search

### 🔄 Architecture Features
- **CQRS Pattern:** Separate commands and queries
- **MediatR:** Clean request/response pipeline
- **AutoMapper:** Automatic DTO conversions
- **Dependency Injection:** Loose coupling throughout
- **Repository Pattern:** Data access abstraction
- **Unit of Work:** Transaction management

**Project Version:** 1.5.0  
**.NET Target:** .NET 9.0  
**Database:** SQL Server + EF Core 9



---

## 🏗️ Architecture

**Clean Architecture (5 Layers):**

```
┌─────────────────────────────────────────┐
│    Web Layer (MVC) + API (REST)         │
│   Controllers, Views, Models            │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│   Application Layer (CQRS + MediatR)    │
│   Features, Commands, Queries, DTOs     │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│      Core/Domain Layer (Pure)           │
│   Entities, Interfaces, Value Objects   │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│   Infrastructure Layer                  │
│  Repositories, DbContext, Services      │
└─────────────────────────────────────────┘
```

### Layer Breakdown

| Layer | Purpose | Key Files |
|-------|---------|-----------|
| **Core** | Domain logic, entities, interfaces | `Entities/`, `Interfaces/` |
| **Application** | Use cases, CQRS handlers, DTOs | `Features/`, `DTOs/`, `Services/` |
| **Infrastructure** | Data access, external services | `Persistence/`, `Repositories/` |
| **Web (MVC)** | User interface, controllers | `Controllers/`, `Views/`, `Models/` |
| **API** | REST endpoints | `eShop.API/Controllers/` |

---

## 🛠️ Tech Stack

| Purpose | Technology | Notes |
|---------|-----------|-------|
| Runtime | .NET 9.0 | Latest LTS |
| Framework | ASP.NET Core 9.0 | Web + API |
| ORM | Entity Framework Core 9 | Data access |
| Database | SQL Server | Data persistence |
| Design Pattern | CQRS + MediatR | Command/Query separation |
| Mapping | AutoMapper | DTO conversions |
| UI Framework | Bootstrap 5 | Responsive design |
| Frontend | Razor, jQuery | View rendering |
| Authentication | ASP.NET Identity | User management |
| API Docs | Swagger/OpenAPI | Interactive documentation |

---

## 📁 Project Structure

```
E-Commerce MVC/
├── eShop.Core/                 (Domain Layer)
│   ├── Entities/
│   │   ├── Products/
│   │   ├── Orders/
│   │   ├── Carts/
│   │   ├── WishLists/
│   │   ├── Reviews/
│   │   ├── Categories/
│   │   └── Identity/
│   ├── Interfaces/
│   └── Common/
│
├── eShop.Application/          (Application Layer)
│   ├── Features/
│   │   ├── Product/
│   │   ├── Cart/
│   │   ├── Order/
│   │   ├── Wishlist/
│   │   ├── Review/
│   │   └── Account/
│   ├── DTOs/
│   ├── Services/Interfaces/
│   └── Mapping/
│
├── eShop.Infrastructure/       (Infrastructure Layer)
│   ├── Persistence/
│   │   ├── DBContext/
│   │   ├── Repositories/
│   │   └── UnitOfWork/
│   ├── Services/
│   └── Migrations/
│
├── eShop/                      (Web Layer - MVC)
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── wwwroot/
│   │   ├── css/
│   │   └── js/
│   └── Program.cs
│
└── eShop.API/                  (API Layer - REST)
    ├── Controllers/
    └── Program.cs
```

---

## ⚙️ Setup

### Prerequisites
- .NET 9.0 SDK
- SQL Server 2019+
- Visual Studio 2022 / VS Code

### Installation

1. **Clone Repository**
```bash
git clone https://github.com/yourusername/eShop.git
cd eShop
```

2. **Configure Database** (eShop/appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=eShopDB;Trusted_Connection=true;"
  }
}
```

3. **Install Dependencies**
```bash
dotnet restore
```

4. **Create Database**
```bash
cd eShop
dotnet ef database update
```

5. **Run Application**
```bash
dotnet run
```


### Default Accounts (After Seeding)
- **Customer:** buyer1@swiftcart.com to buyer1@swiftcart.com
- **Vendor:** vendor1@swiftcart.com  to vendor10@swiftcart.com
- **Password:** Test@1234

---

## 🐳 Docker Setup

### Using Docker Compose (Recommended)
```bash
docker-compose up -d
```

This will start:
- **SQL Server** on port 1433
- **eShop App** on port 5001

### Or Build Manually
```bash
docker build -t eshop:latest .
docker run -d -p 5001:5093 --name eshop eshop:latest
```

**Access:**
- **MVC:** http://localhost:5001
- **Database:** localhost:1433 (sa / YourPassword123!)

---

## 📸 Screenshots

Add your screenshots here:

| Screenshot | Description |
|-----------|-------------|
| ![Homepage](./eShop/wwwroot/Images/home.png) | Product listing with search & filters |
| ![Product Details](./eShop/wwwroot/Images/product.png) | Product page with reviews |
| ![Shopping Cart](./eShop/wwwroot/Images/cart.png) | Cart management and checkout |
| ![Vendor Dashboard](./eShop/wwwroot/Images/vendor1.png) | Analytics and order management |
| ![Vendor Dashboard](./eShop/wwwroot/Images/vendor2.png) | Charts |
--- 

<!-- ## 🎥 LinkedIn Post with Demo Access   -->

## 🌐 Live Demo

- **[🔗 Live Application](https://vendorhub-shop.runasp.net)**

## 🎥 LinkedIn Post (Demo)

**📢 Full Demo Video Available on LinkedIn**

- **[💼 LinkedIn Post](https://linkedin.com/your-post)**


---
### 🧪 What you can check:
- Homepage & product browsing  
- Adding items to cart  
- Checkout process  
- Vendor dashboard  

---




## 🤝 Contributing

1. Fork the repository
2. Create feature branch: `git checkout -b feature/YourFeature`
3. Commit: `git commit -m 'Add YourFeature'`
4. Push: `git push origin feature/YourFeature`
5. Open Pull Request

---

## 📝 License

MIT License - see [LICENSE](LICENSE) file

---

Made with ❤️ by the eShop Team
	