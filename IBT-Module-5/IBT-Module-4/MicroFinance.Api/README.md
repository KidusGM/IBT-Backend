# MicroFinance Loan & Savings API

A backend RESTful API built with **ASP.NET Core Web API (.NET 10)** for managing microfinance customers, savings accounts, loan applications, loan approvals, repayments, collateral, and notifications.

## 1. Project Overview

The MicroFinance Loan & Savings API provides core backend services for a microfinance institution. It supports customer management, savings operations, loan eligibility assessment, loan application processing, repayment management, and administrative workflows.

The project also demonstrates authentication, authorization, API documentation, file uploads, real-time notifications, background processing, logging, and concurrency protection.

## 2. Main Features

### Authentication and Authorization
- JWT-based authentication.
- Secure password hashing.
- Role-based authorization.
- Admin, Loan Officer, and Customer roles.

### Customer Management
- Create customer profiles.
- Retrieve customer information.
- Paginated customer listings.

### Savings Management
- Regular savings accounts.
- Goal-based savings accounts.
- Deposits and withdrawals.
- Savings transaction history.
- Goal savings withdrawal restrictions.

### Loan Management
- Personal and business loan applications.
- Automated eligibility assessment.
- Loan application approval and rejection.
- Loan creation and disbursement.
- Loan status management.
- Rule-based loan advisory with human review.

### Repayment Management
- Record loan repayments.
- Verify or reject repayment submissions.
- Allocate payments to penalties, interest, and principal.
- Protect repayment operations against concurrent requests.

### Collateral Management
- Register collateral for loan applications.
- Upload supporting documents.
- Download collateral documents.
- Verify or reject collateral.

### Notifications and Communication
- Email notifications using SMTP.
- Real-time notifications using SignalR.
- Notifications for loan application decisions.

### Additional Backend Features
- Pagination.
- Global exception handling.
- HTTP request logging.
- Swagger/OpenAPI documentation.
- Background overdue-loan checking.
- File upload validation.

## 3. Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| ASP.NET Core Web API | Backend framework |
| .NET 10 | Runtime and framework |
| JWT | Authentication |
| SignalR | Real-time communication |
| MailKit | Email communication |
| Swagger / OpenAPI | API documentation |
| In-memory storage | Development and demonstration data |
| BackgroundService | Background processing |
| Visual Studio | Development environment |

## 4. Project Architecture

The application uses a layered organization to separate controllers, business logic, data models, and supporting services.

```text
MicroFinance.Api/
│
├── Authentication/
├── Authorization/
├── Controllers/
├── DTOs/
│   ├── Auth/
│   ├── Customers/
│   ├── Savings/
│   ├── Loans/
│   ├── Repayments/
│   ├── Notifications/
│   └── Pagination/
│
├── Models/
│   ├── Records/
│   └── Types/
│
├── Data/
├── Services/
├── Validators/
├── Mappings/
├── Logging/
│   ├── Middleware/
│   └── Configuration/
│
├── Documentation/
│   └── Swagger/
│
├── FileStorage/
│   ├── Services/
│   └── Validators/
│
├── RealTime/
│   ├── Hubs/
│   └── Services/
│
├── BackgroundJobs/
│   ├── Jobs/
│   └── HostedServices/
│
├── Concurrency/
├── Notifications/
├── AI/
├── Middleware/
├── Configurations/
├── Extensions/
│
├── Program.cs
└── appsettings.json
```

## 5. Getting Started

### Prerequisites

Install:

- Visual Studio 2022 with ASP.NET and web development workload.
- .NET 10 SDK.
- Git (if cloning the repository).

### Clone the repository

```bash
git clone YOUR_REPOSITORY_URL
```

Open the solution or project in Visual Studio.

### Restore dependencies

Open Package Manager Console or a terminal in the project directory:

```bash
dotnet restore
```

### Configure application settings

Configure the JWT settings in `appsettings.json`:

```json
{
  "Jwt": {
    "Key": "YOUR_DEVELOPMENT_SECRET_KEY",
    "Issuer": "MicroFinance.Api",
    "Audience": "MicroFinance.Client"
  }
}
```

Configure email credentials using User Secrets rather than committing passwords to source control.

Example:

```powershell
dotnet user-secrets set "EmailSettings:SenderEmail" "your-email@gmail.com"
dotnet user-secrets set "EmailSettings:Username" "your-email@gmail.com"
dotnet user-secrets set "EmailSettings:AppPassword" "YOUR_APP_PASSWORD"
```

Never commit real credentials, JWT signing keys, or email app passwords.

### Run the application

```bash
dotnet watch run
```

Open Swagger in your browser:

```text
http://localhost:5294/swagger
```

The actual URL and port may differ depending on your launch configuration.

## 6. Demo Accounts

The development data seeder provides these accounts:

| Role | Email | Password |
|---|---|---|
| Admin | admin@microfinance.com | Admin123! |
| Loan Officer | officer@microfinance.com | Officer123! |
| Customer | customer@microfinance.com | Customer123! |
| Customer | abebe@microfinance.com | Abebe123! |

These are development demonstration credentials only. Do not use them in production.

## 7. API Authentication

Most API endpoints require a JWT access token.

1. Open the login endpoint in Swagger.
2. Submit the account email and password.
3. Copy the returned access token.
4. Select **Authorize** in Swagger.
5. Enter the token using the Bearer authentication scheme.
6. Execute the protected endpoints.

Example authorization header:

```http
Authorization: Bearer YOUR_JWT_TOKEN
```

Access is controlled according to the authenticated user's role and endpoint permissions.

## 8. Loan Eligibility and Advisory

The system evaluates loan applications using predefined business rules, including:

- Customer account status.
- Loan type.
- Requested loan amount.
- Repayment duration.
- Existing savings balance.
- Existing loan obligations.
- Pending loan applications.

The loan advisory endpoint provides an automated recommendation and explanation.

**AI implementation note:** The current advisory is rule-based decision support. It is not a trained machine-learning model or an external AI integration. Human review remains required.

## 9. Real-Time Notifications

The application uses SignalR to provide real-time notifications.

Hub endpoint:

```text
/hubs/notifications
```

Authenticated clients can connect and listen for the `ReceiveNotification` event.

## 10. File Uploads

Collateral documents can be uploaded and downloaded through the collateral endpoints.

Supported document formats:

- PDF
- JPG
- JPEG
- PNG

The application validates file extensions, file size, and file signatures before accepting uploads.

## 11. Background Processing

A hosted background service periodically checks outstanding loans and marks loans as overdue when their due dates have passed.

## 12. Important Development Limitations

The current implementation is designed for demonstration and development.

- Data is stored in memory and resets when the application restarts.
- Uploaded documents are stored on the local application filesystem.
- Repayment concurrency protection operates within one application process.
- Email delivery requires valid SMTP credentials.
- Production deployment requires persistent database storage, secure production secrets, and appropriate infrastructure.

## 13. Testing

The API can be tested using:

- Swagger UI.
- Postman.
- cURL.
- A SignalR client for real-time notification testing.

Refer to `TESTING_GUIDE.md` for the complete test sequence and examples.

## 14. Future Improvements

- SQL Server database integration using Entity Framework Core.
- Persistent transaction and audit history.
- Production-grade distributed concurrency control.
- Trained machine-learning loan risk assessment.
- Automated unit and integration testing.
- Cloud-based document storage.
- Production deployment and monitoring.

## 15. Project Objective

This project demonstrates the design and implementation of a modular microfinance backend system using modern ASP.NET Core technologies. It brings together financial business logic, secure API development, communication services, background processing, and automated decision support in one application.

---

**Project:** MicroFinance Loan & Savings API  
**Framework:** ASP.NET Core Web API / .NET 10  
**API Documentation:** Swagger / OpenAPI  
**Development Environment:** Visual Studio 2022
