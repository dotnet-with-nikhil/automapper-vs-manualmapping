# DTO Mapping in .NET 10 — Manual Mapping vs AutoMapper

A beginner-friendly ASP.NET Core Web API project demonstrating different DTO mapping strategies in .NET 10 using Manual Mapping and AutoMapper.

This project covers:

- Manual DTO Mapping
- AutoMapper Integration
- Nested Object Mapping
- Swagger Configuration
- Clean Folder Structure
- Real-world Employee & Department Example

---

# 🚀 Features

- Manual Mapping
- AutoMapper Mapping
- Nested Property Mapping
- Clean Architecture
- Swagger Integration
- ASP.NET Core Web API (.NET 10)
- Beginner-Friendly Structure

---

# 📁 Project Structure

```text
DTOMapperDemo
│
├── Controllers
│   └── EmployeeController.cs
│
├── DTOs
│   └── EmployeeDto.cs
│
├── Models
│   ├── Employee.cs
│   └── Department.cs
│
├── Profiles
│   └── MappingProfile.cs
│
├── Services
│   └── EmployeeService.cs
│
├── Program.cs
│
└── README.md
```

---

# 📌 What is DTO?

DTO (Data Transfer Object) is used to transfer only required data between layers or systems.

Instead of exposing complete database entities, DTOs help:

- Hide sensitive fields
- Reduce response size
- Improve API security
- Create cleaner API contracts

---

# 📌 What is Manual Mapping?

Manual mapping means assigning properties explicitly from Entity to DTO.

## Advantages

- Better performance
- Easy debugging
- Full control over mapping

## Disadvantages

- Repetitive code
- Difficult to maintain in large projects

---

# 📌 What is AutoMapper?

AutoMapper is a popular .NET library that automatically maps objects from one type to another.

## Advantages

- Reduces boilerplate code
- Cleaner implementation
- Easy maintenance
- Excellent for enterprise applications

## Disadvantages

- Slightly slower than manual mapping
- Debugging can be harder in complex mappings

---

# 📌 Real-Time Example

This project uses:

- Employee Entity
- Department Entity
- EmployeeDto

The API exposes only:

- Employee Name
- Email
- Department Name

Sensitive/internal fields like Salary are hidden using DTOs.

---

# 📌 API Endpoints

| Method | Endpoint | Description |
|--------|-----------|-------------|
| GET | `/api/employee/manual` | Manual DTO Mapping |
| GET | `/api/employee/automapper` | AutoMapper DTO Mapping |

---

# 📌 Swagger URL

```text
https://localhost:{PORT}/swagger
```

---

# 📌 Technologies Used

- .NET 10
- ASP.NET Core Web API
- AutoMapper
- Swagger / OpenAPI
- C#

---

# 📌 Key Concepts Covered

- DTO Mapping
- Nested Mapping
- AutoMapper Profiles
- Dependency Injection
- Swagger Setup
- ASP.NET Core API Development

---

# 📌 Manual Mapping vs AutoMapper

| Feature | Manual Mapping | AutoMapper |
|----------|----------------|-------------|
| Performance | Fastest | Slightly slower |
| Boilerplate Code | More | Less |
| Debugging | Easy | Medium |
| Maintainability | Medium | Excellent |
| Enterprise Scalability | Medium | High |

---

# 📌 Best Practice

Use:

- Manual Mapping for performance-critical APIs
- AutoMapper for enterprise-level maintainability and scalability

Many real-world applications use a hybrid approach based on business requirements.

---

# ▶️ How to Run the Project

## Clone Repository

```bash
git clone <repo-url>
```

## Navigate to Project

```bash
cd DTOMapperDemo
```

## Restore Packages

```bash
dotnet restore
```

## Run Application

```bash
dotnet run
```

---

# 🌟 Learning Outcome

After completing this project, you will understand:

- Why DTOs are important
- How Manual Mapping works
- How AutoMapper works internally
- When to use Manual Mapping vs AutoMapper
- How to configure Swagger in .NET 10

---

# ⭐ If You Found This Helpful

Give this repository a star on GitHub and share it with other .NET developers.

---

# 📌 GitHub Topics

```text
dotnet
dotnet10
aspnetcore
webapi
automapper
dto-mapping
swagger
csharp
```
