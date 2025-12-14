# 🛠️ Maintenance Request Portal

The **Maintenance Request Portal** is a secure, role-based backend web application designed to manage maintenance requests efficiently in apartment communities or organizations.

It enables **Residents** to raise issues, **Admins** to manage and assign requests, and **Maintenance Staff** to resolve them — ensuring transparency, accountability, and structured workflows.

---

## 📌 Project Overview

This application streamlines the **end-to-end lifecycle of maintenance requests**, including:
- Request creation
- Approval and assignment
- Work tracking
- Completion and feedback

The backend is built using **ASP.NET Core Web API**, secured with **JWT authentication**, and powered by **MS SQL Server**.

---

## 👥 User Roles & Functionalities

### 👤 Resident
- Register and login
- Submit new maintenance requests
- View own requests and current status
- Update or cancel requests while in `Pending` state
- Provide feedback once a request is completed

---

### 🛠️ Maintenance Staff
- Register as staff (account remains **Pending Approval**)
- Wait for admin approval before logging in
- View maintenance requests assigned to them
- Update request status (`InProgress`, `Completed`)
- Add work notes and comments to requests

---

### 🧑‍💼 Admin (Manager)
- Login with admin privileges
- View all maintenance requests
- Assign requests to maintenance staff
- Change status of any request
- Manage users (Residents & Staff) — full CRUD
- Approve or reject staff registrations
- Create and manage maintenance categories
- View overdue and completed request reports

---

## 🗂️ Database Design

### Tables

#### 👤 Users
- `Id` (PK)
- `Name`
- `Email`
- `PasswordHash`
- `Role` (Resident, Staff, Admin)
- `Status` (Active, PendingApproval, Deactivated)
- `CreatedAt`

#### 🗂️ Categories
- `Id` (PK)
- `Name`
- `CreatedAt`

#### 🛠️ MaintenanceRequests
- `Id` (PK)
- `ResidentId` (FK → Users)
- `CategoryId` (FK → Categories)
- `Title`
- `Description`
- `Status` (Pending, Assigned, InProgress, Completed, Cancelled)
- `AssignedTo` (FK → Users, nullable)
- `CreatedAt`
- `UpdatedAt`

#### 📝 WorkNotes
- `Id` (PK)
- `RequestId` (FK → MaintenanceRequests)
- `StaffId` (FK → Users)
- `Note`
- `CreatedAt`

#### 🌟 Feedback
- `Id` (PK)
- `RequestId` (FK → MaintenanceRequests)
- `ResidentId` (FK → Users)
- `Rating` (1–5)
- `Comment`
- `CreatedAt`

---

## 🔗 Relationship Summary

- One **Resident** → many MaintenanceRequests
- One **Staff** → many WorkNotes
- One **Category** → many MaintenanceRequests
- One **MaintenanceRequest** → many WorkNotes
- One **MaintenanceRequest** → one Feedback

---

## 🔐 Security & Validations

This application follows backend security best practices:

- **JWT Authentication** for all secured APIs
- **Role-based authorization** (Resident / Staff / Admin)
- **Password hashing** before storing credentials in the database
- **Email format validation** during registration
- Restricted API access based on user role
- Staff approval logic handled at application level (not directly via DB)

---

## 📡 API Endpoints

### 🔐 Authentication & Users

| Method | Endpoint | Description | Role |
|------|---------|-------------|------|
| POST | `/api/auth/register` | Register new user | Public |
| POST | `/api/auth/login` | Login & receive JWT | Public |
| GET | `/api/auth/me` | Get logged-in user | All |
| GET | `/api/users` | Get all users | Admin |
| GET | `/api/users/{id}` | Get user by ID | Admin |
| PUT | `/api/users/{id}` | Update user | Admin |
| DELETE | `/api/users/{id}` | Delete user | Admin |
| GET | `/api/users/pending-staff` | View pending staff | Admin |
| PUT | `/api/users/{id}/approve` | Approve staff | Admin |
| PUT | `/api/users/{id}/reject` | Reject staff | Admin |

---

### 🛠️ Maintenance Requests

| Method | Endpoint | Description | Role |
|------|---------|-------------|------|
| POST | `/api/requests` | Create request | Resident |
| GET | `/api/requests/my` | View own requests | Resident |
| PUT | `/api/requests/{id}` | Update pending request | Resident |
| DELETE | `/api/requests/{id}` | Cancel request | Resident |
| GET | `/api/requests` | View all requests | Admin |
| PUT | `/api/requests/{id}/assign` | Assign staff | Admin |
| PUT | `/api/requests/{id}/status` | Update status | Admin, Staff |
| GET | `/api/requests/assigned` | View assigned requests | Staff |

---

### 🗂️ Categories

| Method | Endpoint | Description | Role |
|------|---------|-------------|------|
| GET | `/api/categories` | Get categories | Admin |
| POST | `/api/categories` | Create category | Admin |
| PUT | `/api/categories/{id}` | Update category | Admin |
| DELETE | `/api/categories/{id}` | Delete category | Admin |

---

### 📝 Work Notes

| Method | Endpoint | Description | Role |
|------|---------|-------------|------|
| POST | `/api/worknotes` | Add work note | Staff |
| GET | `/api/worknotes/request/{requestId}` | View work notes | Staff |

---

### 🌟 Feedback

| Method | Endpoint | Description | Role |
|------|---------|-------------|------|
| POST | `/api/feedback` | Submit feedback | Resident |
| GET | `/api/feedback/my` | View own feedback | Resident |

---

### 📊 Reports

| Method | Endpoint | Description | Role |
|------|---------|-------------|------|
| GET | `/api/reports/overdue` | View overdue requests | Admin |
| GET | `/api/reports/completed` | View completed requests | Admin |

---

## ▶️ How to Run the Project (Local Setup)

### Prerequisites
- Visual Studio
- .NET SDK
- MS SQL Server (SSMS)
- Postman

---

### Setup Instructions

1. Update the **SQL Server name** in `appsettings.json`
2. Open the project in **Visual Studio**
3. Open **Package Manager Console**
4. Run:
   ```powershell
   add-migration InitialCreate
   update-database
   ```
### Post-Migration Setup

- **Database tables will be created automatically**
- **(Optional)** Run provided dummy SQL scripts in **SSMS** to populate sample data
- **Start the application**
- **Test APIs using Postman**

---

## 🛠️ Tech Stack

**Backend**
- ASP.NET Core Web API

**Database**
- MS SQL Server (SSMS)

**ORM**
- Entity Framework Core

**Authentication**
- JWT (JSON Web Tokens)

**Tools**
- Visual Studio
- Postman
- SQL Server Management Studio

---

## ✅ Project Status

✔ **Backend Completed**  
⏳ **Frontend Development Pending**  
🔐 Secure authentication & authorization implemented  
🧩 Role-based workflows implemented  
