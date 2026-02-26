# 🚀 Helia Profile Platform

A modern full-stack profile platform built with ASP.NET Core Blazor Server using Clean Architecture principles.

This project demonstrates a production-like architecture with authentication, role management, media handling, and unit testing.
---

## 🔑 Demo Accounts

After first run, the app seeds demo accounts:

**Admin**
- Email: admin@helia.demo
- Password: Admin123!

**User**
- Email: user1@helia.demo
- Password: User123!
---

## ✨ Features

### 🔐 Authentication & Authorization
	•	ASP.NET Core Identity
	•	Role-based access (Admin / User)
	•	Secure login & logout
	•	DomainUser ↔ IdentityUser mapping

---

### 👤 User Features
	•	Personal profile pages
	•	Edit profile content
	•	Photo galleries with lightbox preview
	•	Story, quotes, interests editing

---

### 🛠 Admin Panel
	•	Create / Edit / Delete users
	•	Set passwords & roles
	•	Manage profile content
	•	Role-based navigation

---

## 🏗 Architecture
	•	Clean Architecture (Domain / Application / Infrastructure / UI)
	•	MediatR (CQRS)
	•	FluentValidation
	•	AutoMapper
	•	Entity Framework Core (SQLite)
	•	Dependency Injection

---

## 🧪 Testing
	•	xUnit unit tests
	•	FluentValidation testing
	•	Mocking with Moq

---

## 🧱 Solution Structure

Helia.Domain
Helia.Application
Helia.Infrastructure
Helia.BlazorApp
Helia.Application.Tests
---

## 📸 Screenshots

### Landing
![Landing](docs/screenshots/01-landing.png)

### Login
![Login](docs/screenshots/02-login.png)

### Admin Panel — Users
![Admin Users](docs/screenshots/03-admin-users.png)

### Admin Panel — Create User
![Create User](docs/screenshots/04-admin-createusers.png)

### User Profile — Memories
![Profile Memories](docs/screenshots/05-profile-memories.png)

### User Profile — About
![Profile About](docs/screenshots/06-profile-about.png)
---

## ▶️ Run the Project


### Requirements
 - .NET 9 SDK


### Run locally
```bash
dotnet restore
dotnet run --project src/Helia.BlazorApp 
```
---

Open:
http://localhost:5210

---

🔑 Default Roles

The app seeds roles automatically:
	•	Admin
	•	User

You can assign roles via the admin panel.

---

📦 Tech Stack
	•	ASP.NET Core Blazor Server
	•	Clean Architecture
	•	Entity Framework Core
	•	SQLite
	•	Identity
	•	MediatR
	•	FluentValidation
	•	AutoMapper
	•	xUnit

---

📌 Why this project?

This project was built as a portfolio-ready enterprise example to demonstrate:
	•	Real-world architecture
	•	Identity integration
	•	Role-based UI
	•	Maintainable structure
	•	Testability

---

## 👤 Author

**Akram Mohammadpour**  
.NET Developer  

- Clean Architecture Enthusiast  
- Blazor & ASP.NET Core