# FinVault — Banking & Finance Platform

A production-grade banking platform built with .NET 8 microservices and React. Features account management, transactions, loans, card issuance, notifications, and admin reporting — all orchestrated through an API gateway with JWT authentication and event-driven communication via RabbitMQ.

---

## Architecture

```
                          ┌──────────────┐
                          │   Customer   │ :3000
                          │    Portal    │
                          └──────┬───────┘
                                 │
                          ┌──────┴───────┐
                          │    Admin     │ :3001
                          │    Portal   │
                          └──────┬───────┘
                                 │
                    ┌────────────┴────────────┐
                    │    Ocelot API Gateway   │ :5000
                    │   (JWT + Rate Limiting) │
                    └────────────┬────────────┘
                                 │
        ┌────────┬───────┬───────┼───────┬────────┬──────────┐
        │        │       │       │       │        │          │
   Identity  Account  Txn    Loan    Card   Notification  Report
    :5001    :5002   :5003  :5004  :5005    :5006        :5007
        │        │       │       │       │        │
        └────────┴───────┴───────┴───────┴────────┘
                         │           │
                    ┌────┴──┐   ┌───┴────┐
                    │ Redis │   │RabbitMQ│
                    └───────┘   └────────┘
                         │
                    ┌────┴──────┐
                    │ SQL Server│
                    └───────────┘
```

---

## Prerequisites

| Tool            | Version  |
|-----------------|----------|
| .NET SDK        | 8.0+     |
| Docker Desktop  | Latest   |
| Node.js         | 20+      |

---

## Quick Start

```bash
git clone https://github.com/prabh1805/fin-vault.git
cd fin-vault/FinVault

# Start everything with Docker
cd backend && docker-compose up --build -d
cd ../frontend && docker-compose up --build -d
```

---

## Service URLs

| Service              | URL                              |
|----------------------|----------------------------------|
| API Gateway          | http://localhost:5000             |
| Identity Swagger     | http://localhost:5001/swagger     |
| Account Swagger      | http://localhost:5002/swagger     |
| Transaction Swagger  | http://localhost:5003/swagger     |
| Loan Swagger         | http://localhost:5004/swagger     |
| Card Swagger         | http://localhost:5005/swagger     |
| Notification Swagger | http://localhost:5006/swagger     |
| Report Swagger       | http://localhost:5007/swagger     |
| RabbitMQ Management  | http://localhost:15672            |
| Customer Portal      | http://localhost:3000             |
| Admin Portal         | http://localhost:3001             |

---

## Default Test Credentials

| Role         | Email                    | Password     |
|--------------|--------------------------|--------------|
| Admin        | admin@finvault.com       | Admin@123    |
| BankManager  | manager@finvault.com     | Manager@123  |
| Teller       | teller@finvault.com      | Teller@123   |
| Customer     | customer@finvault.com    | Customer@123 |

---

## Tech Stack

| Layer      | Technology                                                    |
|------------|---------------------------------------------------------------|
| Gateway    | Ocelot, JWT, Rate Limiting                                    |
| Backend    | .NET 8, EF Core, MediatR, FluentValidation, RabbitMQ, Redis  |
| Frontend   | React 18, Vite, TypeScript, Tailwind, TanStack Query, Zustand|
| Database   | SQL Server 2022                                               |
| Messaging  | RabbitMQ 3                                                    |
| Caching    | Redis 7                                                       |
| Containers | Docker, Docker Compose                                        |

---

See [ARCHITECTURE.md](ARCHITECTURE.md) for detailed architecture documentation.
