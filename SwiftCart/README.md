# SwiftCart - Multi-Vendor E-Commerce Platform

A modern, scalable, and feature-rich e-commerce platform built with **ASP.NET Core 9** and **Clean Architecture** principles. SwiftCart enables vendors to manage their products, process orders, and engage with customers through a comprehensive web and API interface.

---

## Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [Architecture](#architecture)
  - [Core Layer](#core-layer)
  - [Application Layer](#application-layer)
  - [Infrastructure Layer](#infrastructure-layer)
  - [Web Layer MVC](#web-layer-mvc)
  - [API Layer REST](#api-layer-rest)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Installation and Setup](#installation-and-setup)
- [Database](#database)
- [API Documentation](#api-documentation)
- [Contributing](#contributing)

---

## Overview

SwiftCart is an enterprise-grade e-commerce platform designed for multi-vendor scenarios. It provides both a **Web Interface (MVC)** for user interactions and a **REST API** for third-party integrations. The architecture follows **Clean Architecture** patterns with clear separation of concerns across five distinct layers.

**Current Version:** 1.0.0  
**.NET Target:** .NET 9  
**Architecture Pattern:** Clean Architecture (5-Layer)

---

## Key Features

### Shopping and Cart Management
- Full-featured shopping cart with real-time updates
- Add, remove, and update product quantities
- Cart persistence across sessions
- Automatic cart count synchronization in UI
- Checkout workflow with validation

### Wishlist System
- Add products to personal wishlist
- Track out-of-stock items for notifications
- Quick access to saved products
- Wishlist sharing capabilities
- Out-of-stock product notifications

### Order Management
- Complete order lifecycle management
- Order status tracking (Pending, Processing, Shipped, Delivered)
- Order history and details
- Return and refund management
- Order notifications and confirmations

### User Profiles and Authentication
- User account management
- Role-based access control (Customer, Vendor, Admin)
- Secure authentication and authorization
- Profile information management
- Address book for shipping

### Product Catalog
- Advanced product search and filtering
- Category-based navigation
- Product variants (color, size, specifications)
- Product images and video support
- Stock management
- Product ratings and reviews

### Reviews and Ratings
- Customer product reviews with ratings (1-5 stars)
- Nested review replies
- Review moderation
- Average rating calculations
- User-generated content management

### Vendor Dashboard
- Product inventory management
- Sales analytics and statistics
- Order management interface
- Revenue tracking
- Vendor profile customization
- Store settings

### Contact and Communication
- Contact form for customer inquiries
- Email notifications
- Message management
- Customer support integration

---

## Architecture

SwiftCart follows **Clean Architecture** principles with **5 distinct layers**:

### Core Layer (SwiftCart.Core)

The innermost layer containing domain logic and entities.

**Responsibilities:**
- Domain entities (Product, Order, User, Review, Category, etc.)
- Aggregate roots and value objects
- Domain interfaces (IUnitOfWork, repository contracts)
- Business logic and domain rules
- No dependencies on external frameworks

**Key Namespaces:**
```
SwiftCart.Core
??? Entities
?   ??? Products
?   ?   ??? Product.cs
?   ?   ??? ProductItem.cs
?   ?   ??? Specifications.cs
?   ?   ??? Comments
?   ?       ??? Review.cs
?   ?       ??? ReviewReply.cs
?   ??? Identity
?   ?   ??? ApplicationUser.cs
?   ?   ??? VendorProfile.cs
?   ??? Carts
?   ?   ??? Cart.cs
?   ?   ??? CartItem.cs
?   ??? Orders
?   ?   ??? Order.cs
?   ?   ??? OrderItem.cs
?   ??? WishLists
?   ?   ??? Wishlist.cs
?   ??? Categories
?       ??? Category.cs
??? Interfaces
?   ??? IUnitOfWork.cs
??? Common
    ??? BaseEntity.cs
    ??? Pagination.cs
```

---

### Application Layer (SwiftCart.Application)

Orchestration layer handling business workflows and use cases.

**Responsibilities:**
- Use case implementation via CQRS and MediatR
- Data Transfer Objects (DTOs)
- Service interfaces and contracts
- Application logic and validation
- Mapper profiles for DTO conversions
- Business workflow coordination

**Key Namespaces:**
```
SwiftCart.Application
??? DTOs
?   ??? Product
?   ?   ??? GetProduct.cs
?   ?   ??? GetProductItemDto.cs
?   ?   ??? GetReviewDto.cs
?   ?   ??? CreateProduct.cs
?   ?   ??? UpdateProduct.cs
?   ??? Identity
?   ?   ??? RegisterDto.cs
?   ?   ??? LoginUserDto.cs
?   ?   ??? GetUser.cs
?   ?   ??? Vendor
?   ?       ??? BecomeVendorDto.cs
?   ??? Carts
?   ?   ??? GetCartDto.cs
?   ?   ??? GetCartItemDto.cs
?   ?   ??? CreateCartItemDto.cs
?   ??? Orders
?   ?   ??? GetOrderDto.cs
?   ?   ??? CreateOrderDto.cs
?   ??? WishLists
?       ??? GetWishlistDto.cs
?       ??? AddToWishlistDto.cs
??? Features
?   ??? Product
?   ?   ??? Product (Queries)
?   ?   ??? AddProduct (Commands)
?   ?   ??? Details (Queries)
?   ??? Cart
?   ?   ??? AddToCart (Commands)
?   ?   ??? GetCart (Queries)
?   ?   ??? RemoveFromCart (Commands)
?   ??? Order
?   ?   ??? CreateOrder (Commands)
?   ?   ??? GetOrder (Queries)
?   ??? Wishlist
?       ??? AddToWishlist (Commands)
?       ??? GetWishlist (Queries)
??? Services
?   ??? Interfaces
?       ??? CartServices
?       ?   ??? ICartService.cs
?       ?   ??? IWishlistService.cs
?       ??? ReviewServices
?           ??? IReviewService.cs
??? Mapping
    ??? MappingProfile.cs
```

**Design Pattern:** CQRS with MediatR for command and query separation.

---

### Infrastructure Layer (SwiftCart.Infrastructure)

Data access and external service implementations.

**Responsibilities:**
- Database context configuration (Entity Framework Core)
- Repository implementations and unit of work pattern
- Database migrations and schema management
- Third-party service integrations (Email, Payment, etc.)
- Caching mechanisms
- External API calls

**Key Components:**
```
SwiftCart.Infrastructure
??? Persistence
?   ??? DBContext
?   ?   ??? AppDBContext.cs
?   ??? Repositories
?   ?   ??? ProductRepository.cs
?   ?   ??? CartRepository.cs
?   ?   ??? OrderRepository.cs
?   ?   ??? ReviewRepository.cs
?   ?   ??? GenericRepository.cs
?   ??? UnitOfWork
?       ??? UnitOfWork.cs
??? Services
?   ??? EmailService.cs
?   ??? PaymentService.cs
?   ??? NotificationService.cs
??? Migrations
    ??? Database migration files
```

**Technology:** SQL Server with Entity Framework Core 9.0

---

### Web Layer MVC (SwiftCart)

ASP.NET Core MVC application for user-facing interactions.

**Responsibilities:**
- Razor Pages and Views for UI rendering
- MVC Controllers handling HTTP requests
- Form models and view models
- Client-side JavaScript interactions and API calls
- HTML, CSS styling and layout
- User authentication and authorization

**Key Components:**
```
SwiftCart
??? Controllers
?   ??? CartController.cs
?   ??? WishlistController.cs
?   ??? OrderController.cs
?   ??? ProductController.cs
?   ??? ReviewController.cs
?   ??? ProfileController.cs
?   ??? VendorController.cs
?   ??? VendorProductController.cs
?   ??? HomeController.cs
?   ??? CheckoutController.cs
?   ??? ContactController.cs
??? Models
?   ??? Product
?   ?   ??? GetProducts.cs
?   ?   ??? AddProduct.cs
?   ?   ??? EditProduct.cs
?   ??? Carts
?   ?   ??? GetCartModel.cs
?   ??? Orders
?   ?   ??? GetOrderModel.cs
?   ??? Reviews
?       ??? GetReviewModel.cs
??? Views
?   ??? Product
?   ?   ??? Index.cshtml (with Add to Cart functionality)
?   ?   ??? Details.cshtml (product details with reviews)
?   ??? Cart
?   ?   ??? Index.cshtml
?   ??? Order
?   ?   ??? Index.cshtml
?   ??? Shared
?       ??? _Layout.cshtml (main layout)
?       ??? Components
?           ??? Header
?               ??? Default.cshtml (with cart count)
??? Mapping
?   ??? MappingProfile.cs (Core to Application mappings)
?   ??? WebLayerDTOsMappingProfile.cs (Application to Web mappings)
??? wwwroot
    ??? css (stylesheets)
    ??? js (client-side scripts)
    ??? lib (third-party libraries)
```

**Features:**
- Real-time cart count synchronization
- Authentication and authorization
- AutoMapper integration for DTO conversions
- Responsive design with Bootstrap 5
- Toast notifications for user feedback
- Advanced product search and filtering

---

### API Layer REST (SwiftCart.API)

RESTful API for third-party integrations and mobile applications.

**Responsibilities:**
- REST API endpoint definitions
- JSON request and response handling
- API documentation via Swagger and OpenAPI
- API versioning support
- Authentication and authorization for API access
- CORS configuration

**Key Endpoints:**
```
SwiftCart.API
??? Controllers
?   ??? HomeController.cs
?   ?   ??? GET /api/home (Categories and Products)
?   ?   ??? GET /api/home/products (All products)
?   ?   ??? GET /api/home/products/{id} (Product details)
?   ??? CartController.cs
?   ?   ??? POST /api/cart/add
?   ?   ??? GET /api/cart/count
?   ?   ??? POST /api/cart/remove
?   ??? WishlistController.cs
?   ?   ??? POST /api/wishlist/add
?   ?   ??? GET /api/wishlist
?   ?   ??? POST /api/wishlist/remove
?   ??? OrderController.cs
?   ?   ??? POST /api/order/create
?   ?   ??? GET /api/order/{id}
?   ??? ProductController.cs
?   ?   ??? GET /api/product/search
?   ?   ??? GET /api/product/{id}
?   ??? ReviewController.cs
?   ?   ??? POST /api/review/add
?   ?   ??? GET /api/review/product/{id}
?   ??? ProfileController.cs
?   ?   ??? GET /api/profile
?   ?   ??? PUT /api/profile/update
?   ??? VendorController.cs
?   ?   ??? GET /api/vendor/dashboard
?   ?   ??? POST /api/vendor/become
?   ??? VendorProductController.cs
?   ?   ??? GET /api/vendor/products
?   ?   ??? POST /api/vendor/product/add
?   ??? CheckoutController.cs
?   ?   ??? POST /api/checkout/validate
?   ?   ??? POST /api/checkout/process
?   ??? ContactController.cs
?       ??? POST /api/contact/send-message
??? Models
    ??? ApiResponse.cs (standardized response wrapper)
```

**Response Format Standardized:**
```json
{
  "isSuccess": true,
  "message": "Operation successful",
  "data": {}
}
```

---

## Technology Stack

### Backend

| Technology | Version | Purpose |
|-----------|---------|---------|
| .NET | 9.0 | Runtime framework |
| ASP.NET Core | 9.0 | Web application framework |
| Entity Framework Core | 9.0 | Object-relational mapping |
| MediatR | Latest | CQRS pattern implementation |
| AutoMapper | Latest | Object mapping library |
| SQL Server | 2019 or later | Relational database |
| Identity | 9.0 | Authentication and authorization |

### Frontend Web Layer

| Technology | Version | Purpose |
|-----------|---------|---------|
| HTML5 | - | Markup language |
| CSS3 | - | Styling |
| Bootstrap | 5.3 | UI framework |
| JavaScript | ES6+ | Client-side scripting |
| Razor | - | Server-side templating |

### API and Tools

| Technology | Version | Purpose |
|-----------|---------|---------|
| Swagger/OpenAPI | 3.0 | API documentation |
| Postman | Latest | API testing platform |
| Docker | Latest | Containerization |
| Git | Latest | Version control |

---

## Project Structure

```
E-Commerce MVC
??? SwiftCart.Core                    (Domain Layer)
?   ??? Entities
?   ??? Interfaces
?   ??? Common
??? SwiftCart.Application              (Application Layer)
?   ??? DTOs
?   ??? Features
?   ??? Services
?   ??? Mapping
??? SwiftCart.Infrastructure           (Infrastructure Layer)
?   ??? Persistence
?   ??? Services
?   ??? Migrations
??? SwiftCart                          (Web Layer MVC)
?   ??? Controllers
?   ??? Models
?   ??? Views
?   ??? Mapping
?   ??? wwwroot
??? SwiftCart.API                      (API Layer REST)
?   ??? Controllers
?   ??? Models
??? README.md
```

---

## Installation and Setup

### Prerequisites
- .NET 9.0 SDK
- SQL Server 2019 or later
- Visual Studio 2022 or VS Code
- Git

### Step 1 Clone Repository
```bash
git clone <repository-url>
cd E-Commerce\ MVC/E-Commerce\ MVC
```

### Step 2 Configure Connection String
Update `appsettings.json` in the Web layer (SwiftCart project):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=SwiftCartDB;Trusted_Connection=true;"
  }
}
```

### Step 3 Install Dependencies
```bash
dotnet restore
```

### Step 4 Create and Seed Database
```bash
cd SwiftCart
dotnet ef database update
```

### Step 5 Run Application

Web Layer (MVC):
```bash
cd SwiftCart
dotnet run
```

Access at: https://localhost:5001

API Layer:
```bash
cd SwiftCart.API
dotnet run
```

Access at: https://localhost:5002  
Swagger UI: https://localhost:5002/swagger

---

## Database

### Technology
- **DBMS:** Microsoft SQL Server
- **ORM:** Entity Framework Core 9.0
- **Approach:** Code-first migrations

### Main Entities
- **Products** - Product catalog with variants
- **ProductItems** - Product color and size variations
- **Orders** - Customer orders
- **OrderItems** - Order line items
- **Cart** - Shopping carts
- **CartItems** - Cart contents
- **Wishlist** - User wishlists
- **Reviews** - Product reviews and ratings
- **Categories** - Product categories
- **Users** - Customer and vendor accounts

### Database Initialization
```bash
# Create migrations
dotnet ef migrations add InitialCreate

# Apply migrations
dotnet ef database update
```

---

## API Documentation

### Interactive API Documentation
- **Swagger UI:** Available at `/swagger` endpoint on API project
- **OpenAPI Specification:** Auto-generated from code annotations

### Common API Examples

Get All Products:
```http
GET /api/home/products
Content-Type: application/json
```

Add to Cart:
```http
POST /api/cart/add
Content-Type: application/json

{
  "id": "product-id",
  "name": "Product Name"
}
```

Add to Wishlist:
```http
POST /api/wishlist/add
Content-Type: application/json

{
  "productId": "product-id"
}
```

Get Cart Count:
```http
GET /api/cart/count
```

Create Order:
```http
POST /api/order/create
Content-Type: application/json

{
  "items": [
    {
      "productId": "product-id",
      "quantity": 2
    }
  ],
  "shippingAddress": "address-string",
  "paymentMethod": "credit_card"
}
```

---

## Authentication and Authorization

### Identity Features
- User registration and login
- Email verification
- Password reset functionality
- Role-based access control (Customer, Vendor, Admin)
- JWT token-based API authentication

### User Roles
- **Customer:** Browse products, place orders, write reviews
- **Vendor:** Manage products, view sales analytics, manage orders
- **Admin:** Site administration, content moderation, analytics

---

## Layer to Layer Mappings

### Mapping Flow

**Core to Application Layer:**
- Domain Entities map to Application DTOs via `MappingProfile.cs`

**Application to Web Layer:**
- Application DTOs map to Web Models via `WebLayerDTOsMappingProfile.cs`

**Automatic Conversions:**
- Product Entity ? GetProduct DTO ? GetProducts Model
- Review Entity ? GetReviewDto DTO ? GetReviewModel Model
- Cart Entity ? GetCartDto DTO ? GetCartModel Model

---

## UI and UX Features

### Web Layer Highlights
- Real-time cart count synchronization via fetch API
- Toast notifications for user actions
- Advanced product search and filtering
- Responsive mobile-first design
- Star rating displays
- Nested review reply system
- Quick product actions (Add to Cart, Wishlist)
- Cart persistence across sessions

### API Features
- Consistent JSON response format
- Comprehensive error handling with status codes
- Standardized HTTP status codes
- Rate limiting support
- CORS enabled for cross-origin requests
- Request validation and sanitization

---

## Contributing

### Development Guidelines
1. Create feature branches from `main`
2. Follow naming convention: `feature/feature-name`
3. Commit with descriptive messages
4. Create pull requests with detailed descriptions
5. Ensure all tests pass before merging

### Code Standards
- Follow C naming conventions (PascalCase for public members)
- Write clean and maintainable code
- Add XML documentation for public APIs
- Write unit tests for business logic
- Use dependency injection for loose coupling
- Follow SOLID principles
- Implement proper error handling

---

## License

This project is licensed under the MIT License. See the LICENSE file for details.

---

## Support

For issues, questions, or contributions:
- Create an issue on GitHub
- Check existing documentation
- Review API documentation via Swagger UI
- Contact the development team

---

## Feature Status Checklist

- Product Catalog (Browse, Search, Filter)
- Shopping Cart (Add, Remove, Update)
- Wishlist Management
- Order Processing and Tracking
- Product Reviews and Ratings
- User Authentication and Authorization
- Vendor Dashboard and Analytics
- Contact Form and Support
- REST API (Complete CRUD operations)
- Real-time Cart Synchronization
- Responsive Web Design

---

**Last Updated:** December 2024  
**Maintained By:** Development Team  
**Current Version:** 1.0.0
