# GlobalWeather API - Clean Architecture & CQRS

A modern .NET 8 Web API project demonstrating **Clean Architecture** principles and the **CQRS (Command Query Responsibility Segregation)** pattern.

## Architecture Highlights
- **CQRS Pattern:** Implemented using the **MediatR** library to decouple read/write operations.
- **Dependency Injection:** Following SOLID principles for better maintainability.
- **Clean Layers:** Separation of concerns between API and Application layers.
- **Asynchronous Programming:** Fully async/await based operations.

## Why this architecture?
This structure ensures that the business logic is separated from the web framework, making the system easier to test and scale in large-scale corporate environments.

## Setup
1. Clone the repository.
2. Run `dotnet restore` to install MediatR.
3. Run `dotnet run` and navigate to `/api/weather/istanbul`.