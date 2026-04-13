# FinVault — Architecture Document

## Overview

FinVault is a production-grade Banking & Finance Platform built as a full-stack monorepo. The backend consists of .NET 8 microservices following Clean Architecture with CQRS, communicating via RabbitMQ and HTTP. The frontend has two React portals — one for customers and one for bank staff (Admin, BankManager, Teller).

---

## Microservices

| Service                  | Port | Responsibility                                      |
|--------------------------|------|-----------------------------------------------------|
| FinVault.Gateway         | 5000 | Ocelot API Gateway — single entry point, JWT validation, rate limiting |
| FinVault.Identity        | 5001 | User registration, login, JWT + refresh tokens, roles |
| FinVault.Account         | 5002 | Bank account management, KYC documents              |
| FinVault.Transaction     | 5003 | Deposits, withdrawals, transfers, ledger entries     |
| FinVault.Loan            | 5004 | Loan applications, approval workflow, EMI engine     |
| FinVault.Card            | 5005 | Debit/credit card issuance, block/unblock, limits    |
| FinVault.Notification    | 5006 | In-app + email notifications via RabbitMQ events     |
| FinVault.Report          | 5007 | Admin reports — aggregates via HTTP calls to services |

## Frontend Portals

| Portal           | Port | Users                          |
|------------------|------|--------------------------------|
| Customer Portal  | 3000 | Customers                      |
| Admin Portal     | 3001 | Admin, BankManager, Teller     |

---

## Tech Stack

### Backend
- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core (code-first, SQL Server)
- MediatR (CQRS — Commands & Queries)
- FluentValidation
- Ocelot (API Gateway)
- RabbitMQ (async messaging)
- Redis (caching)
- BCrypt.Net (password hashing)
- JWT Bearer Authentication
- Swagger / OpenAPI
- Docker + Docker Compose

### Frontend
- React 18 + Vite + TypeScript
- Tailwind CSS
- TanStack Query (React Query v5)
- React Router v6
- Zustand (auth state)
- Axios (HTTP client with interceptors)
- react-hook-form + zod (form validation)
- Recharts (charts/graphs)

---

## API Gateway Routing Table

All frontend requests go through the Gateway at port 5000.

| Route Pattern              | Downstream Service     | Port |
|----------------------------|------------------------|------|
| `/api/identity/**`         | FinVault.Identity      | 5001 |
| `/api/accounts/**`         | FinVault.Account       | 5002 |
| `/api/transactions/**`     | FinVault.Transaction   | 5003 |
| `/api/loans/**`            | FinVault.Loan          | 5004 |
| `/api/cards/**`            | FinVault.Card          | 5005 |
| `/api/notifications/**`    | FinVault.Notification  | 5006 |
| `/api/reports/**`          | FinVault.Report        | 5007 |

---

## Database Per Service

Each service owns its own SQL Server database on the shared SQL Server instance.

| Service          | Database Name          | Key Tables                        |
|------------------|------------------------|-----------------------------------|
| Identity         | FinVault_Identity      | Users, RefreshTokens              |
| Account          | FinVault_Account       | Accounts, KycDocuments            |
| Transaction      | FinVault_Transaction   | Transactions, LedgerEntries       |
| Loan             | FinVault_Loan          | LoanApplications, LoanSchedules, EmiPayments |
| Card             | FinVault_Card          | Cards, CardTransactions           |
| Notification     | FinVault_Notification  | Notifications, EmailLogs          |
| Report           | (no database)          | Aggregates via HTTP calls         |

---

## Inter-Service Communication

### Synchronous (HTTP)
- **Report → Account, Transaction, Loan**: HTTP GET calls to aggregate data for reports
- **Loan → Transaction**: HTTP POST to credit disbursed loan amount to account

### Asynchronous (RabbitMQ)
| Publisher        | Event                  | Subscribers          |
|------------------|------------------------|----------------------|
| Account          | AccountCreated         | Notification         |
| Transaction      | TransactionCompleted   | Notification         |
| Loan             | LoanStatusChanged      | Notification         |
| Card             | CardIssued             | Notification         |

---

## Environment Variables

| Variable                    | Description                              | Default                                      |
|-----------------------------|------------------------------------------|----------------------------------------------|
| `ConnectionStrings__SqlServer` | SQL Server connection string           | `Server=sqlserver;...`                       |
| `JwtSettings__Secret`       | JWT signing key                          | (must be set)                                |
| `JwtSettings__Issuer`       | JWT issuer                               | `FinVault`                                   |
| `JwtSettings__Audience`     | JWT audience                             | `FinVault`                                   |
| `JwtSettings__ExpiryMinutes`| Access token lifetime                    | `30`                                         |
| `RabbitMQ__Host`            | RabbitMQ hostname                        | `rabbitmq`                                   |
| `RabbitMQ__Username`        | RabbitMQ user                            | `guest`                                      |
| `RabbitMQ__Password`        | RabbitMQ password                        | `guest`                                      |
| `Redis__ConnectionString`   | Redis connection string                  | `redis:6379`                                 |
| `ASPNETCORE_ENVIRONMENT`    | Environment name                         | `Development`                                |

---

## Running Locally (without Docker)

### Prerequisites
- .NET 8 SDK
- Node.js 20+
- SQL Server (local or Docker)
- RabbitMQ (local or Docker)
- Redis (local or Docker)

### Steps

1. Clone the repo:
   ```bash
   git clone https://github.com/prabh1805/fin-vault.git
   cd fin-vault/FinVault
   ```

2. Start infrastructure (if not running):
   ```bash
   docker run -d --name sqlserver -e 'ACCEPT_EULA=Y' -e 'SA_PASSWORD=FinVault@2024' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
   docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
   docker run -d --name redis -p 6379:6379 redis:7-alpine
   ```

3. Run backend services (each in a separate terminal):
   ```bash
   cd backend/services/FinVault.Identity/FinVault.Identity.API && dotnet run
   cd backend/services/FinVault.Account/FinVault.Account.API && dotnet run
   cd backend/services/FinVault.Transaction/FinVault.Transaction.API && dotnet run
   cd backend/services/FinVault.Loan/FinVault.Loan.API && dotnet run
   cd backend/services/FinVault.Card/FinVault.Card.API && dotnet run
   cd backend/services/FinVault.Notification/FinVault.Notification.API && dotnet run
   cd backend/services/FinVault.Report/FinVault.Report.API && dotnet run
   cd backend/services/FinVault.Gateway && dotnet run
   ```

4. Run frontend portals:
   ```bash
   cd frontend/customer-portal && npm install && npm run dev
   cd frontend/admin-portal && npm install && npm run dev
   ```

---

## Running with Docker

```bash
cd FinVault

# Start backend + infrastructure
cd backend
docker-compose up --build -d

# Start frontend
cd ../frontend
docker-compose up --build -d
```

### Service URLs after Docker startup

| Service              | URL                              |
|----------------------|----------------------------------|
| API Gateway          | http://localhost:5000             |
| Identity Service     | http://localhost:5001/swagger     |
| Account Service      | http://localhost:5002/swagger     |
| Transaction Service  | http://localhost:5003/swagger     |
| Loan Service         | http://localhost:5004/swagger     |
| Card Service         | http://localhost:5005/swagger     |
| Notification Service | http://localhost:5006/swagger     |
| Report Service       | http://localhost:5007/swagger     |
| RabbitMQ Management  | http://localhost:15672            |
| Customer Portal      | http://localhost:3000             |
| Admin Portal         | http://localhost:3001             |
