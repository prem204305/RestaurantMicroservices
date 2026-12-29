# Restaurant Microservices

A hands-on microservices learning project built using C#, ASP.NET Core Web API (.NET 10), YARP, RabbitMQ, and SQL Server.

## Architecture

The solution contains four independent services:

- **CustomerService** – Customer information and APIs.
- **OrderService** – Order management and order-related operations.
- **PaymentService** – Payment records and processing workflow.
- **ApiGateway** – Routes incoming API requests to backend services using YARP.

## Technology Stack

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server Express LocalDB
- YARP (Yet Another Reverse Proxy)
- RabbitMQ
- Docker
- Visual Studio 2026

## Implemented Features

- Independent databases for Customer, Order, and Payment services.
- REST API communication between services.
- API Gateway routing using YARP.
- Asynchronous messaging using RabbitMQ.
- RabbitMQ consumer with manual acknowledgement.
- Message retry and Dead Letter Queue (DLQ) handling.
- Duplicate event protection using event IDs and database uniqueness.
- Secure local configuration using .NET User Secrets.

## Architecture Concepts Studied

- Saga pattern and orchestration.
- Transactional Outbox pattern.
- Circuit Breaker, Retry, and Timeout.
- Distributed transaction management.
- Idempotency and message reliability.

*Note: These are learning and design concepts; not all are implemented in this repository.*

## Local Setup

### Prerequisites

- .NET 10 SDK
- SQL Server Express LocalDB
- Docker Desktop
- RabbitMQ 4 with Management Plugin
- Visual Studio 2026

### Run the project

1. Clone this repository.
2. Open the solution in Visual Studio.
3. Configure RabbitMQ credentials using .NET User Secrets.
4. Ensure RabbitMQ is running.
5. Run the required database migrations or database setup.
6. Start the four projects.

## Purpose

This project demonstrates practical learning and implementation of microservices architecture, service-to-service communication, asynchronous messaging, and distributed-system reliability patterns.