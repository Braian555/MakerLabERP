# MakerLab ERP

## Overview
MakerLab ERP is a comprehensive Enterprise Resource Planning system tailored specifically for 3D printing laboratory management. Built from the ground up, it aims to automate technical workflows, manage inventory, and provide precise cost calculations for production jobs.

## Architecture and Patterns
This system is engineered with a strict focus on maintainability, scalability, and low cognitive load for developers. It deliberately avoids traditional layered architectures in favor of highly cohesive features.

- **Vertical Slice Architecture:** Code is organized by business features rather than technical concerns, ensuring that each use case is completely isolated.
- **Domain-Driven Design (DDD):** Core business rules (such as cost and time calculations) are strictly encapsulated within Rich Domain Models, preventing anemic entities.
- **CQRS (Command Query Responsibility Segregation):** Implemented via MediatR to separate read and write operations effectively.
- **Fail-Fast Validation:** Pipeline behaviors using FluentValidation to ensure requests are validated before reaching the domain logic.

## Technology Stack
- **Framework:** .NET 8 (Web API)
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core 8 (with Fluent API configurations)
- **Containerization:** Docker & Docker Compose

## Getting Started

### Prerequisites
Ensure you have the following tools installed on your local machine:
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Engine and Docker Compose](https://www.docker.com/)

### Local Development Setup

1. **Provision the Infrastructure**
The project uses Docker to host the local database. From the root directory of the repository, run:
```bash
docker compose up -d
```

2. **Apply Database Migrations**
Navigate to the API project directory and update the database schema using Entity Framework Core tools:
```bash
cd src/backend/MakerLabERP.Api
dotnet ef database update
```


3. **Run the Application**
Start the backend server:
```bash
dotnet run

```


Once the application is running, the Swagger UI will be available at `http://localhost:<port>/swagger` for API exploration and testing.