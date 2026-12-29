# Restaurant Microservices

A hands-on microservices learning project built using **C#, ASP.NET Core Web API, .NET 10, YARP, RabbitMQ, and SQL Server**.

This project demonstrates communication between independent services using synchronous REST APIs and asynchronous messaging.

**Project Status:** Practical learning and interview-preparation project. Some architecture patterns listed below are studied concepts, not implemented features.

## Technology Stack

- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server Express LocalDB
- YARP (Yet Another Reverse Proxy)
- RabbitMQ
- Docker Desktop
- Visual Studio

## Solution Architecture

The solution contains four applications.

### 1. API Gateway
- Routes client requests to backend services.
- Implemented using YARP.
- URL: `https://localhost:7035`

### 2. Customer Service
- Manages customer information.
- Owns its independent database.
- URL: `https://localhost:7030`

### 3. Order Service
- Manages customer orders.
- Communicates with Customer Service and Payment Service.
- Publishes order-created events to RabbitMQ.
- URL: `https://localhost:7225`

### 4. Payment Service
- Manages payment records.
- Consumes order-created events from RabbitMQ.
- URL: `https://localhost:7098`

## Architecture Diagram

```mermaid
flowchart TD
    Client[Client Application]
    Gateway[API Gateway - YARP]

    Customer[Customer Service]
    Order[Order Service]
    Payment[Payment Service]

    CustomerDB[(Customer Database)]
    OrderDB[(Order Database)]
    PaymentDB[(Payment Database)]

    RabbitMQ[RabbitMQ]

    Client --> Gateway
    Gateway --> Customer
    Gateway --> Order
    Gateway --> Payment

    Order -->|REST API| Customer
    Order -->|REST API| Payment

    Order -->|Order Created Event| RabbitMQ
    RabbitMQ -->|Consume Event| Payment

    Customer --> CustomerDB
    Order --> OrderDB
    Payment --> PaymentDB
```

## Implemented Features

- Independent databases for Customer, Order, and Payment services.
- REST API communication between services.
- API Gateway routing using YARP.
- Order-to-Customer service communication.
- Order-to-Payment service communication.
- Asynchronous messaging using RabbitMQ.
- RabbitMQ consumer with manual message acknowledgement.
- Message retry and Dead Letter Queue (DLQ) handling.
- Duplicate event protection using event IDs and database uniqueness.
- Local configuration secured using .NET User Secrets.

## Sample API Endpoints

All endpoints below can be accessed through the API Gateway.

**Customer APIs**
- `GET /api/customers`
- `GET /api/customers/1`

**Order APIs**
- `GET /api/orders`
- `GET /api/orders/1/details`
- `POST /api/orders/1/payments`
- `POST /api/orders/1/publish-event`

**Payment APIs**
- `GET /api/payments/1`

### Sample Payment Request

Endpoint: `POST /api/orders/1/payments`

```json
{
  "paymentMethod": "UPI"
}
```

The Order Service retrieves the order amount from its own database and communicates with the Payment Service.

**Note:** This implementation records a pending payment. It does not integrate with a real payment provider.

## Architecture Concepts Studied

The following concepts are part of the learning and design exercises. They are not all implemented in this repository.

- Saga Pattern and orchestration.
- Transactional Outbox Pattern.
- Distributed transaction management.
- Circuit Breaker, Retry, and Timeout patterns.
- Idempotency and message reliability.
- Docker Compose and containerization.
- Distributed system failure handling.

## Local Setup

### Prerequisites

- .NET 10 SDK
- Visual Studio
- SQL Server Express LocalDB
- Docker Desktop
- RabbitMQ

### Getting Started

1. Clone the repository:

```bash
git clone https://github.com/prem204305/RestaurantMicroservices.git
```

2. Open `RestaurantMicroservices.slnx` in Visual Studio.

3. Configure SQL Server connection strings and RabbitMQ settings using .NET User Secrets or environment variables.

4. Start RabbitMQ locally.

5. Configure Visual Studio to start the required projects:
   - ApiGateway
   - CustomerService
   - OrderService
   - PaymentService

6. Run the applications and test the APIs through the gateway.

**Important:** Configure your own local credentials. Never commit passwords, API keys, or other secrets to GitHub.

## Repository Structure

```text
RestaurantMicroservices/
│
├── ApiGateway/
├── CustomerService/
├── OrderService/
├── PaymentService/
│
├── RestaurantMicroservices.slnx
├── README.md
└── .gitignore
```

## Learning Objectives

This project is intended to build practical understanding of:

- Microservices architecture and service boundaries.
- Synchronous and asynchronous communication.
- Database-per-service approach.
- API Gateway pattern.
- Event-driven architecture.
- Message delivery, retries, and failure handling.
- Distributed system design.

## Author

**Prem Narayan Jha**

Senior .NET Developer | Technical Lead

GitHub: https://github.com/prem204305