# 🦷 CleanTeeth - Dental Clinic Management System

A Dental Clinic Management System built with **ASP.NET Core 8** following **Clean Architecture** principles.

This project demonstrates how to build a scalable, maintainable, and testable enterprise application using Domain-Driven Design concepts, CQRS, dependency injection, and layered architecture.

---

## 🚀 Technologies

- ASP.NET Core 8
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- ASP.NET Core Identity
- Clean Architecture
- CQRS
- MediatR
- FluentValidation
- Hangfire
- MSTest

---

## 📂 Project Structure

```
API
│
├── CleanTeeth.API

Core
│
├── CleanTeeth.Application
├── CleanTeeth.Domain

Infrastructure
│
├── CleanTeeth.Infrastructure
├── CleanTeeth.Persistence
└── CleanTeeth.Security

Tests
│
└── CleanTeeth.Tests
```

---

## ✨ Features

- Authentication & Authorization using JWT
- ASP.NET Core Identity
- Patient Management
- Appointment Scheduling
- Dental Office Management
- Background Jobs using Hangfire
- Global Exception Handling
- Request Validation
- Repository Pattern
- Unit of Work Pattern
- Dependency Injection
- Layered Architecture
- Unit Testing

---

## 🏗 Architecture

The project follows **Clean Architecture** principles:

- **Domain** contains business entities and business rules.
- **Application** contains CQRS handlers, validations, contracts, and business logic.
- **Infrastructure** contains external services and implementations.
- **Persistence** contains Entity Framework Core, repositories, and database access.
- **Security** contains authentication and authorization components.
- **API** exposes RESTful endpoints.
- **Tests** contains unit tests for application and domain logic.

---

## 🔑 Key Concepts

- Clean Architecture
- SOLID Principles
- CQRS
- Repository Pattern
- Unit of Work
- Dependency Injection
- Domain-Driven Design (DDD)
- JWT Authentication
- RESTful API Design
- Background Processing
- Validation Pipeline
- Global Exception Handling

---

## 🧪 Testing

The solution includes unit tests for the Application and Domain layers using **MSTest**.

---
## 📷 Screenshots

### Swagger

<img width="1919" height="892" alt="image" src="https://github.com/user-attachments/assets/b0b5b019-ed91-49c2-af94-6a86a27e8fe5" />


## 📌 Purpose

This project was developed as a learning project to practice enterprise-level ASP.NET Core application architecture and backend development best practices.

---

## 👨‍💻 Author

**Hossein Zomorrodi**

Backend Developer (.NET)
