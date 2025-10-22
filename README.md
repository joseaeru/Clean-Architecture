# Clean Architecture Solution

This project is a .NET 8 implementation of Clean Architecture, demonstrating a well-structured and maintainable application architecture following SOLID principles and Domain-Driven Design practices.

## Project Structure

The solution is divided into four main projects, each with its specific responsibility:

### ?? API Layer
- Entry point of the application
- Contains Controllers and API configurations
- Handles HTTP requests and responses
- Configures Dependency Injection
- Includes Swagger documentation

### ?? Application Layer
- Contains business logic
- Implements use cases (Commands and Queries)
- Defines interfaces
- Contains DTOs (Data Transfer Objects)
- Handles data transformations

### ?? Infrastructure Layer
- Implements data access using Entity Framework Core
- Contains database context and configurations
- Implements repositories
- Manages external service integrations
- Handles data persistence

### ?? Domain Layer
- Contains enterprise business rules
- Defines entities
- Includes domain logic
- Pure C# with no dependencies

## Technologies

- **.NET 8**
- **ASP.NET Core**
- **Entity Framework Core**
- **SQL Server**
- **Swagger/OpenAPI**

## Prerequisites

- .NET 8 SDK
- SQL Server
- Visual Studio 2022 or preferred IDE

## Getting Started

1. Clone the repository
2. Update the connection string in `appsettings.json`
3. Run the following commands in the solution directory:

```bash
dotnet restore
dotnet build
dotnet run --project API
```

## API Endpoints

The API includes the following endpoints:

### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create a new product

## Architecture Overview

This solution follows Clean Architecture principles:

- **Separation of Concerns**
- **Dependency Inversion**
- **SOLID Principles**
- **Domain-Driven Design**

### Dependencies Flow
```
API ? Application ? Domain
     ?       ?
     Infrastructure
```

## Configuration

The application uses dependency injection for service configuration. Main configurations can be found in:

- `Program.cs` - Main application configuration
- `InfrastructureServiceRegistration.cs` - Infrastructure services
- `ApplicationServiceRegistration.cs` - Application services

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is licensed under the MIT License.