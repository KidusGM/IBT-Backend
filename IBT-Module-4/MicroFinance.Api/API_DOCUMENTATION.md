# MicroFinance Loan & Savings API
## Complete API Reference Documentation

**API Version:** v1  
**Framework:** ASP.NET Core Web API  
**Runtime:** .NET 10  
**Authentication:** JWT Bearer Authentication  
**API Documentation:** Swagger / OpenAPI  
**Application Type:** RESTful Backend API

---

# 1. Introduction

The MicroFinance Loan & Savings API is a backend application designed to support the core financial operations of a microfinance institution.

The system provides functionality for customer management, savings account management, loan applications, loan eligibility assessment, loan approval, disbursement, repayment processing, collateral management, and notifications.

It also demonstrates modern backend development concepts, including authentication, role-based authorization, pagination, file uploads, real-time communication, background processing, logging, and concurrency protection.

## 1.1 Main Features

- JWT authentication and role-based authorization.
- Customer registration and management.
- Regular and goal-based savings accounts.
- Savings deposits and withdrawals.
- Loan application processing.
- Automated loan eligibility assessment.
- Rule-based loan advisory.
- Loan approval and rejection.
- Loan creation and disbursement.
- Loan repayment submission and verification.
- Repayment allocation.
- Collateral registration and verification.
- Collateral document upload and download.
- Email notifications.
- SignalR real-time notifications.
- Background overdue-loan monitoring.
- Pagination and centralized exception handling.

---

# 2. Base URL and Request Format

## 2.1 Base URL

```text
http://localhost:5294/api/v1
```

The actual port may vary according to the application's launch configuration.

## 2.2 Request Content Type

For JSON requests:

```http
Content-Type: application/json
```

For file uploads:

```http
Content-Type: multipart/form-data
```

## 2.3 Authentication Header

Protected endpoints require:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

---

# 3. Authentication and Authorization

The application uses JSON Web Tokens (JWT) to authenticate users.

## 3.1 User Roles

| Role | Value | Description |
|---|---:|---|
| Admin | 1 | Administrative operations |
| LoanOfficer | 2 | Customer and loan management |
| Customer | 3 | Customer financial operations |

## 3.2 Login

**POST** `/api/v1/Auth/login`

Access: Public

Request:

```json
{
  "email": "admin@microfinance.com",
  "password": "Admin123!"
}
```

Successful response: `200 OK`

Returns the login response containing the JWT access token and associated user information.

Invalid credentials: `401 Unauthorized`

```json
{
  "message": "Invalid email or password."
}
```

## 3.3 Get Public Account Information

**GET** `/api/v1/Account/public`

Access: Public

Example response:

```json
{
  "message": "Welcome to MicroFinance API."
}
```

## 3.4 Get Authenticated User Profile

**GET** `/api/v1/Account/profile`

Access: Any authenticated user.

Example response:

```json
{
  "message": "Your account is authenticated.",
  "user": "System Administrator",
  "role": "Admin"
}
```

## 3.5 Admin Dashboard

**GET** `/api/v1/Account/admin-dashboard`

Access: Admin only.

Example response:

```json
{
  "message": "Welcome to the MicroFinance Admin Dashboard."
}
```

---

# 4. Customer Management

Base route: `/api/v1/Customer`

All endpoints require authentication.

## 4.1 Get All Customers

**GET** `/api/v1/Customer`

Access: Admin, LoanOfficer.

Query parameters:

| Parameter | Type | Default |
|---|---|---:|
| pageNumber | integer | 1 |
| pageSize | integer | 10 |

Example:

```http
GET /api/v1/Customer?pageNumber=1&pageSize=10
```

Response: `200 OK`

Returns paginated customer records.

## 4.2 Get Customer by ID

**GET** `/api/v1/Customer/{id}`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Customer/1
```

Responses:

- `200 OK`
- `404 Not Found`

Example error:

```json
{
  "message": "Customer not found."
}
```

## 4.3 Create Customer

**POST** `/api/v1/Customer`

Access: Admin, LoanOfficer.

Request body: `CreateCustomerRequest`.

Use the schema displayed in Swagger for the required fields.

Response:

- `201 Created` — customer created.
- `400 Bad Request` — invalid user, inactive account, or existing customer profile.

---

# 5. Savings Management

Base route: `/api/v1/Savings`

All endpoints require authentication.

## 5.1 Get All Savings Accounts

**GET** `/api/v1/Savings`

Access: Admin, LoanOfficer.

Query parameters:

- `pageNumber` — default 1.
- `pageSize` — default 10.

Example:

```http
GET /api/v1/Savings?pageNumber=1&pageSize=10
```

Response: `200 OK`.

## 5.2 Get Savings Account by ID

**GET** `/api/v1/Savings/{id}`

Access: Any authenticated user.

Example:

```http
GET /api/v1/Savings/1
```

Responses:

- `200 OK`
- `404 Not Found`

Note: The current controller does not check customer ownership for this endpoint. This should be strengthened before production deployment.

## 5.3 Get Savings Accounts by Customer

**GET** `/api/v1/Savings/customer/{customerId}`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Savings/customer/1?pageNumber=1&pageSize=10
```

Response: `200 OK`.

Returns paginated savings accounts.

## 5.4 Create Savings Account

**POST** `/api/v1/Savings`

Access: Admin, LoanOfficer.

Request body: `CreateSavingsAccountRequest`.

Savings types:

| Value | Type |
|---:|---|
| 1 | Regular |
| 2 | Goal |

Business rules include:

- Regular savings require an initial deposit of at least 500.
- Goal savings require a target amount, monthly contribution, and duration.

Responses:

- `201 Created`
- `400 Bad Request`

## 5.5 Deposit Money

**POST** `/api/v1/Savings/deposit`

Access: Admin, LoanOfficer.

Request body: `SavingsTransactionRequest`.

Successful response: `200 OK`.

```json
{
  "message": "Deposit completed successfully.",
  "accountId": 1,
  "balance": 1500
}
```

## 5.6 Withdraw Money

**POST** `/api/v1/Savings/withdraw`

Access: Admin, LoanOfficer.

Request body: `SavingsTransactionRequest`.

Successful response: `200 OK`.

```json
{
  "message": "Withdrawal completed successfully.",
  "accountId": 1,
  "balance": 1000
}
```

Goal savings withdrawals are subject to saving-period restrictions.

## 5.7 Get Savings Transaction History

**GET** `/api/v1/Savings/{accountId}/transactions`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Savings/1/transactions?pageNumber=1&pageSize=10
```

Response: `200 OK`.

Transaction types:

| Value | Type |
|---:|---|
| 1 | Deposit |
| 2 | Withdrawal |
| 3 | Reversal |

Returns paginated transaction history.

---

# 6. Loan Management

Base route: `/api/v1/Loan`

All endpoints require authentication.

## 6.1 Apply for a Loan

**POST** `/api/v1/Loan/apply`

Access: Customer.

Request body: `CreateLoanApplicationRequest`.

The customer ID is obtained from the authenticated user's customer profile.

The customer does not need to submit their own customer ID.

Response:

- `201 Created`
- `400 Bad Request`

## 6.2 Get Loan Advisory

**GET** `/api/v1/Loan/advisory`

Access: Admin, LoanOfficer.

Query parameters:

| Parameter | Type | Description |
|---|---|---|
| customerId | integer | Customer ID |
| loanType | integer | 1 Personal, 2 Business |
| requestedAmount | decimal | Requested loan amount |
| durationInMonths | integer | Loan duration |

Example:

```http
GET /api/v1/Loan/advisory?customerId=1&loanType=1&requestedAmount=10000&durationInMonths=6
```

Example response:

```json
{
  "customerId": 1,
  "recommendation": "Further Review Required",
  "explanation": "Customer must have an active savings account.",
  "requiresHumanReview": true
}
```

Possible recommendations:

- Favorable
- Needs Further Assessment
- Further Review Required

Important: This is a rule-based advisory feature, not a trained machine-learning model or external AI integration. It provides decision support and does not automatically approve loans.

## 6.3 Get All Loan Applications

**GET** `/api/v1/Loan/applications`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Loan/applications?pageNumber=1&pageSize=10
```

Response: `200 OK`.

Returns paginated loan applications.

## 6.4 Get Loan Application by ID

**GET** `/api/v1/Loan/applications/{id}`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Loan/applications/1
```

Responses:

- `200 OK`
- `404 Not Found`

## 6.5 Get Applications by Customer

**GET** `/api/v1/Loan/customer/{customerId}`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Loan/customer/1?pageNumber=1&pageSize=10
```

Returns paginated applications for the specified customer.

## 6.6 Review Loan Application

**PUT** `/api/v1/Loan/applications/{id}/review`

Access: Admin, LoanOfficer.

Request body: `ReviewLoanApplicationRequest`.

Application status:

| Value | Status |
|---:|---|
| 1 | Pending |
| 2 | Approved |
| 3 | Rejected |

Response:

- `200 OK`
- `400 Bad Request`

## 6.7 Create Loan from Approved Application

**POST** `/api/v1/Loan/applications/{applicationId}/create-loan`

Access: Admin, LoanOfficer.

Example:

```http
POST /api/v1/Loan/applications/1/create-loan
```

Response:

- `201 Created`
- `400 Bad Request`

Creates the loan record from an approved application.

## 6.8 Disburse Loan

**PUT** `/api/v1/Loan/{id}/disburse`

Access: Admin, LoanOfficer.

Example:

```http
PUT /api/v1/Loan/1/disburse
```

Response:

- `200 OK`
- `400 Bad Request`

## 6.9 Get All Loans

**GET** `/api/v1/Loan`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Loan?pageNumber=1&pageSize=10
```

Returns paginated loan records.

## 6.10 Get Loan by ID

**GET** `/api/v1/Loan/{id}`

Access:

- Admin and LoanOfficer: any loan.
- Customer: only their own loan.

Example:

```http
GET /api/v1/Loan/1
```

Responses:

- `200 OK`
- `403 Forbidden`
- `404 Not Found`

## 6.11 Get My Loans

**GET** `/api/v1/Loan/my-loans`

Access: Customer.

Example:

```http
GET /api/v1/Loan/my-loans?pageNumber=1&pageSize=10
```

Returns the authenticated customer's paginated loans.

---

# 7. Repayment Management

Base route: `/api/v1/Repayment`

All endpoints require authentication.

## 7.1 Submit Repayment

**POST** `/api/v1/Repayment`

Access: Customer.

Request body: `CreateRepaymentRequest`.

The customer can only submit a repayment for their own loan.

The request includes:

- Loan ID.
- Amount.
- Payment reference.
- Optional description.

Responses:

- `201 Created`
- `400 Bad Request`
- `404 Not Found`

## 7.2 Get All Repayments

**GET** `/api/v1/Repayment`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Repayment
```

Returns all repayment records.

## 7.3 Get Repayment by ID

**GET** `/api/v1/Repayment/{id}`

Access:

- Admin and LoanOfficer: any repayment.
- Customer: repayments associated with their own loans.

Example:

```http
GET /api/v1/Repayment/1
```

Responses:

- `200 OK`
- `403 Forbidden`
- `404 Not Found`

## 7.4 Get Repayments by Loan

**GET** `/api/v1/Repayment/loan/{loanId}`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Repayment/loan/1
```

Returns repayment records associated with the loan.

## 7.5 Review Repayment

**PUT** `/api/v1/Repayment/{id}/review`

Access: Admin, LoanOfficer.

Request body: `ReviewRepaymentRequest`.

Repayment statuses:

| Value | Status |
|---:|---|
| 1 | Pending |
| 2 | Approved |
| 3 | Rejected |

Responses:

- `200 OK`
- `400 Bad Request`

## 7.6 Repayment Allocation Rules

Approved repayments are allocated in the following order:

1. Outstanding penalties.
2. Outstanding interest.
3. Outstanding principal.

The system updates outstanding balances and loan status after repayment verification.

Rejected repayments do not reduce outstanding balances.

The current concurrency protection works within one running application process.

---

# 8. Collateral Management

Base route: `/api/v1/Collateral`

All endpoints require authentication.

## 8.1 Create Collateral

**POST** `/api/v1/Collateral`

Access: Customer.

Request body: `CreateCollateralRequest`.

The customer can only register collateral for their own loan application.

Collateral types:

| Value | Type |
|---:|---|
| 1 | Property |
| 2 | Vehicle |
| 3 | Equipment |
| 4 | Other |

Responses:

- `201 Created`
- `400 Bad Request`
- `404 Not Found`

## 8.2 Upload Collateral Document

**POST** `/api/v1/Collateral/{id}/upload-document`

Access: Customer.

Content type: `multipart/form-data`.

Request:

- Route parameter: `id` — collateral ID.
- Form field: `File` — document to upload.

Example:

```http
POST /api/v1/Collateral/1/upload-document
Content-Type: multipart/form-data
```

Supported file formats:

- PDF
- JPG
- JPEG
- PNG

Maximum file size: 5 MB at the upload service level. The request limit is 6 MB.

Successful response: `200 OK`.

```json
{
  "message": "Document uploaded successfully.",
  "fileName": "generated-document-name.pdf"
}
```

The actual message depends on the file upload service result.

Responses:

- `200 OK`
- `400 Bad Request`
- `403 Forbidden`
- `404 Not Found`

## 8.3 Download Collateral Document

**GET** `/api/v1/Collateral/{id}/download-document`

Access:

- Admin and LoanOfficer: any collateral document.
- Customer: only collateral belonging to their own loan application.

Example:

```http
GET /api/v1/Collateral/1/download-document
```

Returns the document as a file download.

Responses:

- `200 OK`
- `403 Forbidden`
- `404 Not Found`

## 8.4 Get All Collateral

**GET** `/api/v1/Collateral`

Access: Admin, LoanOfficer.

Returns all collateral records.

## 8.5 Get Collateral by ID

**GET** `/api/v1/Collateral/{id}`

Access:

- Admin and LoanOfficer: any collateral.
- Customer: only collateral belonging to their own application.

Example:

```http
GET /api/v1/Collateral/1
```

Responses:

- `200 OK`
- `403 Forbidden`
- `404 Not Found`

## 8.6 Get Collateral by Loan Application

**GET** `/api/v1/Collateral/application/{applicationId}`

Access: Admin, LoanOfficer.

Example:

```http
GET /api/v1/Collateral/application/1
```

Returns collateral records associated with the specified loan application.

## 8.7 Review Collateral

**PUT** `/api/v1/Collateral/{id}/review`

Access: Admin, LoanOfficer.

Request body: `ReviewCollateralRequest`.

Collateral statuses:

| Value | Status |
|---:|---|
| 1 | Pending |
| 2 | Verified |
| 3 | Rejected |

Responses:

- `200 OK`
- `400 Bad Request`

---

# 9. Email Notifications

Base route: `/api/v1/EmailNotification`

Access: Admin only.

## 9.1 Send Email

**POST** `/api/v1/EmailNotification/send`

Request body: `EmailNotificationRequest`.

Example structure:

```json
{
  "recipientEmail": "recipient@example.com",
  "subject": "MicroFinance Notification",
  "plainTextBody": "Your notification message.",
  "htmlBody": "<h2>MicroFinance Notification</h2><p>Your notification message.</p>"
}
```

Successful response: `200 OK`.

```json
{
  "message": "Email sent successfully.",
  "recipient": "recipient@example.com"
}
```

Email delivery failure: `502 Bad Gateway`.

```json
{
  "message": "Email delivery failed."
}
```

The actual error message is supplied by the email service.

Email delivery requires valid SMTP configuration.

---

# 10. Real-Time Notifications

The application uses SignalR for real-time communication.

## 10.1 Hub Endpoint

```text
/hubs/notifications
```

The hub requires JWT authentication.

## 10.2 Notification Event

Connected clients listen for:

```text
ReceiveNotification
```

Example notification structure:

```json
{
  "title": "Loan Application Update",
  "message": "Your loan application has been approved.",
  "sentAt": "2026-12-12T18:00:00Z"
}
```

The notification service supports sending messages to individual users and all connected clients.

For browser clients using JWT authentication, the SignalR connection can supply the token through the `access_token` query parameter.

---

# 11. Pagination

Paginated endpoints use a common response structure.

Example:

```json
{
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 25,
  "totalPages": 3,
  "data": []
}
```

Properties:

| Property | Description |
|---|---|
| pageNumber | Current page |
| pageSize | Requested page size |
| totalRecords | Total available records |
| totalPages | Total number of pages |
| data | Records for the requested page |

Default page number: 1.

Default page size: 10.

Maximum page size: 100.

---

# 12. Common HTTP Status Codes

| Status Code | Description |
|---:|---|
| 200 | Request successful |
| 201 | Resource created successfully |
| 400 | Invalid request or business rule violation |
| 401 | Authentication required or invalid credentials |
| 403 | Access denied |
| 404 | Requested resource not found |
| 500 | Unexpected server error |
| 502 | Email delivery failure |

---

# 13. Swagger API Testing

Swagger provides an interactive interface for exploring and testing the API.

Open:

```text
http://localhost:5294/swagger
```

Recommended procedure:

1. Start the API.
2. Open Swagger.
3. Execute the login endpoint.
4. Copy the returned JWT token.
5. Select Authorize.
6. Enter the JWT token.
7. Execute the protected endpoints.
8. Review the response status and response body.

Swagger automatically displays request schemas for the DTOs used by each endpoint.

---

# 14. Demo Accounts

The development data seeder provides the following accounts:

| Role | Email | Password |
|---|---|---|
| Admin | admin@microfinance.com | Admin123! |
| Loan Officer | officer@microfinance.com | Officer123! |
| Customer | customer@microfinance.com | Customer123! |
| Customer | abebe@microfinance.com | Abebe123! |

These are development credentials only.

Do not use these credentials in production.

---

# 15. Development Limitations

The current application uses in-memory storage for demonstration purposes.

Important limitations:

- Data resets when the application restarts.
- There is no persistent SQL Server database integration yet.
- Uploaded files are stored on the local application filesystem.
- Repayment concurrency protection is limited to one application process.
- The loan advisory is rule-based and is not a trained AI model.
- Production deployment requires additional security and infrastructure configuration.

---

# 16. Future Improvements

Potential future enhancements include:

- SQL Server integration using Entity Framework Core.
- Persistent audit logs and financial transaction history.
- Machine-learning loan risk assessment.
- Distributed concurrency protection.
- Automated unit and integration tests.
- Cloud-based file storage.
- Production deployment and monitoring.

---

# 17. Conclusion

The MicroFinance Loan & Savings API demonstrates the development of a modular financial backend system using ASP.NET Core Web API and .NET 10.

It combines financial business logic, secure authentication, role-based authorization, document management, communication services, background processing, and automated decision support.

The project provides a foundation for a larger microfinance management platform and demonstrates practical backend software engineering concepts.

**Project:** MicroFinance Loan & Savings API  
**API Version:** v1  
**Framework:** ASP.NET Core Web API / .NET 10  
**Documentation:** Swagger / OpenAPI  
**Development Environment:** Visual Studio 2022
