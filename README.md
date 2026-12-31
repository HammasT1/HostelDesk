# 🏨 HostelDesk

> **A polished hostel operations platform for rooms, students, billing, mess and gate control.**

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 8" />
  <img src="https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C# 12" />
  <img src="https://img.shields.io/badge/Windows%20Forms-009688?style=for-the-badge&logo=windows&logoColor=white" alt="Windows Forms" />
  <img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
</p>

<p align="center">
  <img src="https://img.shields.io/badge/tests-40%20passing-009688?style=flat-square" alt="40 tests passing" />
  <img src="https://img.shields.io/badge/architecture-layered-1B2836?style=flat-square" alt="Layered architecture" />
  <img src="https://img.shields.io/badge/status-semester%20project-009688?style=flat-square" alt="Semester project" />
</p>

**HostelDesk** is a role-based desktop application built with C# 12, .NET 8, Windows Forms and SQL Server Express LocalDB. It is designed as a practical Visual Programming semester project for UET Taxila, with a strong focus on workflow control, financial accuracy and a clean operator experience.

## 🎨 Design language

The interface uses a calm, professional hostel-management palette:

| Color | Hex | Used for |
|---|---|---|
| Navy | `#1B2836` | Sidebar, branding and primary shell |
| Teal | `#009688` | Active navigation, actions and positive indicators |
| Light surface | `#F4F6F8` | Screen backgrounds and content areas |
| Red | `#D32F2F` | Warnings, overdue items and destructive actions |
| White | `#FFFFFF` | Cards, forms and readable content surfaces |

The dashboard uses visual cards, occupancy progress, status colors, selected navigation states and concise summaries so important hostel information is visible immediately.

## Project overview

HostelDesk is a role-based desktop application for managing hostel operations in one place. It keeps student and room records, handles room allocation requests, calculates bills, records payments, manages gate passes, and preserves approval and security history.

## ✨ Main features

- Public account signup with validation and Supervisor accounts by default.
- Role-based access for Admin, Warden, Hostel Supervisor, Accountant, and Gate Guard.
- Room allocation, transfers, vacancies, and room-history tracking.
- Rent, electricity, mess, fine, discount, payment, refund, and advance-credit handling.
- Approval workflows with four-eyes protection: the request maker cannot approve their own request.
- Gate-pass exit and return tracking with automatic late-return fine requests.
- Admin password reset and security audit log.
- Database backup and restore with confirmation and validation.
- Dashboard occupancy, dues, approvals, and outside-student indicators.
- PDF reports and 40 MSTest integration tests.

## 🔄 How the workflow fits together

```mermaid
flowchart LR
	A[Supervisor creates request] --> B{Warden/Admin approval}
	B -->|Approved| C[Transaction is applied]
	B -->|Rejected| D[Remarks return to maker]
	C --> E[Dashboard and history updated]
	C --> F[Audit trail preserved]
```

The maker/checker rule prevents the person who creates a request from approving it. Business services enforce permissions even when a screen is bypassed.

### Technology stack

- C# 12 and .NET 8
- Windows Forms
- SQL Server Express LocalDB
- Microsoft.Data.SqlClient
- BCrypt password hashing
- MSTest integration tests
- QuestPDF report generation

## 🚀 Run it

1. You need **Visual Studio 2022 or newer** (not VS Code) with the **.NET desktop development** workload.
2. In Visual Studio Installer > Modify > Individual components, tick **SQL Server Express LocalDB** and the **.NET 8.0 Runtime**.
3. Extract the ZIP to a short path such as `C:\Projects\HostelDesk`. Do not run it from inside the ZIP.
4. Open `HostelDesk.sln`. The first build downloads the NuGet packages, so stay online for it.
5. Check that `HostelDesk.WinForms` is the startup project (right-click > Set as Startup Project) and press **F5**.

The first start creates the `HostelDesk` database with sample data.

| Username | Role | Password (all accounts) |
|---|---|---|
| admin | Admin | Hostel@123 |
| warden | Warden | Hostel@123 |
| warden2 | Warden | Hostel@123 |
| supervisor | Hostel Supervisor | Hostel@123 |
| accountant | Accountant | Hostel@123 |
| guard | Gate Guard | Hostel@123 |

### If something goes wrong

- **"HostelDesk could not open its database"**: LocalDB is missing (step 2). To use SQL Server Express instead, change `ConnectionString` in `HostelDesk.WinForms/appsettings.json` to `Server=.\\SQLEXPRESS;Database=HostelDesk;Integrated Security=true;TrustServerCertificate=true`.
- **Packages cannot be found**: Tools > NuGet Package Manager > Package Sources must contain `https://api.nuget.org/v3/index.json`. Then right-click the solution > Restore NuGet Packages.
- **Start again with fresh sample data**: close the program, open View > SQL Server Object Explorer > (localdb)\MSSQLLocalDB > Databases, delete `HostelDesk` (tick "Close existing connections"), and press F5.

### Refreshing the project in Visual Studio

If a newly added file is not visible, open **View → Solution Explorer**, click **Show All Files**, then right-click the file and choose **Include In Project**. Finally use **Build → Rebuild Solution**.

## 🎬 Demonstration (about 10 minutes)

1. **Self-approval is blocked.** Log in as `warden`, open Approval centre and select the request for Rayyan Malik. This warden made it, so Approve is disabled. Log in as `warden2` and approve it.
2. **Nothing changes before approval.** As `supervisor`, transfer a student to another room. The student stays in the old room. Approve it as `warden`, then look at the room history.
3. **Pro-rata split.** As `accountant`, open Bills > Split room bill, choose B-12, November 2026 and Rs 6,000, and press Preview split: 2,400, 2,400 and 1,200, as in the proposal. This bill is already saved, so for a new one choose another room.
4. **Partial payment.** Payments > Record payment, student Bilal Ahmed, Rs 1,000. He still owes Rs 400 of 1,400. Pay another Rs 700: the bill is settled and Rs 300 becomes advance credit.
5. **Mess bills.** Mess billing > November 2026 > Generate mess bills. Run it again: nobody is billed twice. Bilal's credit is already used on his new bill.
6. **Late return.** As `guard`, log the return of Taha Siddiqui, who is overdue. A fine request goes to the Warden.
7. **Reports.** As `accountant`, show a student statement and export it to PDF.

## 🎤 Suggested presentation flow

1. Start with the dashboard and explain the role-based navigation.
2. Log in as `supervisor` and submit a room-transfer request.
3. Log in as `warden` and approve the request, showing that the maker/checker rule is enforced.
4. Log in as `accountant` and demonstrate a pro-rata bill, partial payment, and advance credit.
5. Log in as `guard`, record a late return, and show the resulting fine request.
6. Log in as `admin` and show password reset, the security audit log, and backup confirmation.
7. End by showing the 40 passing integration tests and the layered project structure.

## 🧱 Project structure

| Project | Responsibility |
|---|---|
| `HostelDesk.WinForms` | Windows Forms screens, forms, navigation, and user interaction |
| `HostelDesk.Business` | Services, validation, authorization, approvals, billing, and audit behavior |
| `HostelDesk.Data` | SQL connection handling, database initialization, and repositories |
| `HostelDesk.Tests` | 40 MSTest integration tests against a separate test database |

## 🧭 Feature map

| Area | Available capabilities |
|---|---|
| Dashboard | Occupancy, free beds, dues, approvals, outside students and request status |
| Students | Search, profile, contact details, allocation, transfer, vacate and room history |
| Rooms | Room records, capacity, residents and allocation history |
| Finance | Rent, electricity, mess, fines, discounts, payments, refunds and advance credit |
| Governance | Approval centre, approval history, maker/checker protection and audit log |
| Gate control | Gate passes, exit/return tracking, overdue detection and fine requests |
| Administration | User accounts, password reset, backup and restore |
| Reporting | Student statements, occupancy, collection, gate and defaulter reports with PDF export |

For a polished submission, add screenshots of the dashboard, approval centre, billing screen, audit log and backup screen to the repository or presentation slides.

## 👥 Guide for each role

- **Hostel Supervisor**: Students and Rooms for records and room requests. Meal attendance every day. Mess-off before a student goes home. Gate-passes and Fines. Rejected requests and the Warden's remarks are on the Dashboard.
- **Warden**: Approval centre for room, overnight pass, fine and discount requests. A rejection needs remarks.
- **Accountant**: Bills for rent and electricity, Mess billing for mess bills and rates, Payments for receipts, reversals and refunds.
- **Admin**: User accounts, Backup and restore, and the approval of reversals, refunds and meal rates.
- **Gate Guard**: Gate. The upper list may leave, the lower list is outside.

## 🧩 How the code is organised

| Project | Layer | Start reading here |
|---|---|---|
| HostelDesk.WinForms | Forms, no business rules | `Program.cs`, `Forms/MainForm.cs` |
| HostelDesk.Business | Services and rules | `Services/ApprovalService.cs` (Twist A), `LedgerEngine.cs` and `SplitCalculator.cs` (Twist C) |
| HostelDesk.Data | Repositories, the only SQL | `DbSession.cs`, `Repositories/` |
| HostelDesk.Tests | 40 MSTest tests | Test > Run All Tests |

The tests create their own database, `HostelDesk_Test`, and delete it at the end.

**How an approval works.** A form calls a service. The service calls `ApprovalService.Submit`, which saves the request as JSON in `PendingActions`. `ApprovalService.Approve` checks the role and that checker and maker are different, checks the request again, applies it, and writes the status and history, all in one transaction. Each kind of request is one small class in `ActionHandlers.cs`.

**How a payment works.** `LedgerEngine.RecordPayment` stores the full amount as unapplied. `Settle` then uses it on the oldest open shares. What is left is the advance credit. The next bill calls `Settle` again, so credit is used automatically.

## Where the SRS left a choice

- A **payer** is always linked to a student: the student, the guardian, or the sponsor of that student. A sponsor of two students therefore has one account per student.
- **Rent** is per bed. For part of a month, or after a transfer, it is charged by days stayed.
- **Fines** get their bill automatically on approval, so the accountant cannot create one by hand. That would go around the Warden.
- A **late-return fine** is Rs 100 per started hour, at most Rs 1,000. Change it in `appsettings.json`.
- When a late return is logged, the **guard is the maker** of the fine request.
- `InvoiceShares.Discount`, `Payments.Kind` and `Payments.Unapplied` are extra columns, so shares still add up to the bill total and payments are never edited.
