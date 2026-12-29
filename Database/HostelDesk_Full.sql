-- HostelDesk: creates the database, all tables and the sample data.
-- Only needed if you want to create the database by hand in SSMS.
-- The program does the same by itself on its first start.
IF DB_ID('HostelDesk') IS NOT NULL
BEGIN
    RAISERROR('The HostelDesk database already exists. Drop it first if you want to start again.', 16, 1);
    SET NOEXEC ON;
END;
GO
CREATE DATABASE HostelDesk;
GO
USE HostelDesk;
GO
-- HostelDesk database schema: 16 tables, constraints, indexes and triggers.
-- The application runs this script by itself the first time it starts.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- Users ---------- */
CREATE TABLE Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    FullName      NVARCHAR(100) NOT NULL,
    PasswordHash  NVARCHAR(100) NOT NULL,
    Role          NVARCHAR(20)  NOT NULL,
    IsActive      BIT           NOT NULL DEFAULT (1),
    FailedLogins  INT           NOT NULL DEFAULT (0),
    LockedUntil   DATETIME2(0)  NULL,
    CreatedBy     INT           NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin','Warden','Supervisor','Accountant','GateGuard'))
);
GO

/* ---------- Rooms and students ---------- */
CREATE TABLE Students (
    StudentId     INT IDENTITY(1,1) PRIMARY KEY,
    RegNo         NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Students_RegNo UNIQUE,
    Name          NVARCHAR(100) NOT NULL,
    Department    NVARCHAR(100) NOT NULL,
    Phone         NVARCHAR(20)  NOT NULL,
    GuardianName  NVARCHAR(100) NOT NULL,
    GuardianPhone NVARCHAR(20)  NOT NULL,
    SponsorName   NVARCHAR(100) NULL,
    -- Default "by payer" split used for this student's own bills
    StudentPct    DECIMAL(5,2)  NOT NULL DEFAULT (100),
    GuardianPct   DECIMAL(5,2)  NOT NULL DEFAULT (0),
    SponsorPct    DECIMAL(5,2)  NOT NULL DEFAULT (0),
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Students_Pct CHECK (StudentPct >= 0 AND GuardianPct >= 0 AND SponsorPct >= 0
                                      AND StudentPct + GuardianPct + SponsorPct = 100)
);
GO

CREATE TABLE Rooms (
    RoomId        INT IDENTITY(1,1) PRIMARY KEY,
    RoomNo        NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Rooms_RoomNo UNIQUE,
    Block         NVARCHAR(20)  NOT NULL,
    Capacity      INT           NOT NULL,
    MonthlyRent   DECIMAL(12,2) NOT NULL,          -- per bed
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Rooms_Capacity CHECK (Capacity > 0),
    CONSTRAINT CK_Rooms_Rent     CHECK (MonthlyRent > 0)
);
GO

CREATE TABLE Allocations (
    AllocationId  INT IDENTITY(1,1) PRIMARY KEY,
    StudentId     INT           NOT NULL REFERENCES Students(StudentId),
    RoomId        INT           NOT NULL REFERENCES Rooms(RoomId),
    FromDate      DATE          NOT NULL,
    ToDate        DATE          NULL,               -- NULL = still living there
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Allocations_Dates CHECK (ToDate IS NULL OR ToDate >= FromDate)
);
GO
-- BR-06: a student has at most one active allocation
CREATE UNIQUE INDEX UX_Allocations_OneActive ON Allocations(StudentId) WHERE ToDate IS NULL;
CREATE INDEX IX_Allocations_Room ON Allocations(RoomId, FromDate, ToDate);
GO

/* ---------- Mess ---------- */
CREATE TABLE MealRates (
    MealRateId    INT IDENTITY(1,1) PRIMARY KEY,
    MealType      NVARCHAR(10)  NOT NULL,
    Rate          DECIMAL(12,2) NOT NULL,
    EffectiveFrom DATE          NOT NULL,
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_MealRates UNIQUE (MealType, EffectiveFrom),
    CONSTRAINT CK_MealRates_Type CHECK (MealType IN ('Breakfast','Lunch','Dinner')),
    CONSTRAINT CK_MealRates_Rate CHECK (Rate > 0)
);
GO

CREATE TABLE MealAttendance (
    StudentId     INT           NOT NULL REFERENCES Students(StudentId),
    MealDate      DATE          NOT NULL,
    MealType      NVARCHAR(10)  NOT NULL,
    Attended      BIT           NOT NULL,
    GuestCount    INT           NOT NULL DEFAULT (0),
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_MealAttendance PRIMARY KEY (StudentId, MealDate, MealType),
    CONSTRAINT CK_MealAttendance_Type   CHECK (MealType IN ('Breakfast','Lunch','Dinner')),
    CONSTRAINT CK_MealAttendance_Guests CHECK (GuestCount BETWEEN 0 AND 20)
);
GO

CREATE TABLE MessOff (
    MessOffId     INT IDENTITY(1,1) PRIMARY KEY,
    StudentId     INT           NOT NULL REFERENCES Students(StudentId),
    FromDate      DATE          NOT NULL,
    ToDate        DATE          NOT NULL,
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_MessOff_Dates CHECK (ToDate >= FromDate)
);
GO
CREATE INDEX IX_MessOff_Student ON MessOff(StudentId, FromDate, ToDate);
GO

/* ---------- Gate ---------- */
CREATE TABLE GatePasses (
    PassId         INT IDENTITY(1,1) PRIMARY KEY,
    StudentId      INT           NOT NULL REFERENCES Students(StudentId),
    PassType       NVARCHAR(10)  NOT NULL,
    Destination    NVARCHAR(200) NOT NULL,
    ExpectedReturn DATETIME2(0)  NOT NULL,
    ExitTime       DATETIME2(0)  NULL,
    ReturnTime     DATETIME2(0)  NULL,
    IsLate         BIT           NOT NULL DEFAULT (0),
    CreatedBy      INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt      DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_GatePasses_Type  CHECK (PassType IN ('Day','Overnight')),
    CONSTRAINT CK_GatePasses_Times CHECK (ReturnTime IS NULL OR (ExitTime IS NOT NULL AND ReturnTime >= ExitTime))
);
GO
CREATE INDEX IX_GatePasses_Student ON GatePasses(StudentId, CreatedAt);
GO

/* ---------- Ledger ---------- */
CREATE TABLE Invoices (
    InvoiceId     INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceType   NVARCHAR(15)  NOT NULL,
    Period        CHAR(7)       NOT NULL,           -- yyyy-MM
    StudentId     INT           NULL REFERENCES Students(StudentId),
    RoomId        INT           NULL REFERENCES Rooms(RoomId),
    Description   NVARCHAR(200) NOT NULL,
    Total         DECIMAL(12,2) NOT NULL,
    SplitMethod   NVARCHAR(10)  NOT NULL,
    Status        NVARCHAR(15)  NOT NULL DEFAULT ('Unpaid'),
    IssuedOn      DATE          NOT NULL,
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Invoices_Type   CHECK (InvoiceType IN ('Rent','Mess','Electricity','Fine')),
    CONSTRAINT CK_Invoices_Total  CHECK (Total > 0),
    CONSTRAINT CK_Invoices_Split  CHECK (SplitMethod IN ('Single','Equal','ProRata','ByPayer')),
    CONSTRAINT CK_Invoices_Status CHECK (Status IN ('Unpaid','Partially Paid','Settled'))
);
GO
-- FR-MB-06: never bill the same thing twice for one month
CREATE UNIQUE INDEX UX_Invoices_Mess ON Invoices(StudentId, Period) WHERE InvoiceType = 'Mess';
CREATE UNIQUE INDEX UX_Invoices_Rent ON Invoices(StudentId, Period) WHERE InvoiceType = 'Rent';
CREATE UNIQUE INDEX UX_Invoices_RoomPower ON Invoices(RoomId, Period) WHERE InvoiceType = 'Electricity' AND RoomId IS NOT NULL;
GO

-- PayerId is always the student the money relates to; PayerType says whether the
-- student, the student's guardian or the student's sponsor owes it.
CREATE TABLE InvoiceShares (
    ShareId       INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceId     INT           NOT NULL REFERENCES Invoices(InvoiceId),
    PayerType     NVARCHAR(10)  NOT NULL,
    PayerId       INT           NOT NULL REFERENCES Students(StudentId),
    Days          INT           NULL,               -- resident-days, pro-rata only
    Amount        DECIMAL(12,2) NOT NULL,
    Discount      DECIMAL(12,2) NOT NULL DEFAULT (0),
    Paid          DECIMAL(12,2) NOT NULL DEFAULT (0),
    Status        NVARCHAR(15)  NOT NULL DEFAULT ('Unpaid'),
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Shares_Payer  CHECK (PayerType IN ('Student','Guardian','Sponsor')),
    CONSTRAINT CK_Shares_Amount CHECK (Amount > 0 AND Discount >= 0 AND Paid >= 0),
    CONSTRAINT CK_Shares_Paid   CHECK (Paid + Discount <= Amount),
    CONSTRAINT CK_Shares_Status CHECK (Status IN ('Unpaid','Partially Paid','Settled'))
);
GO
CREATE INDEX IX_Shares_Payer   ON InvoiceShares(PayerId, PayerType, Status);
CREATE INDEX IX_Shares_Invoice ON InvoiceShares(InvoiceId);
GO

CREATE TABLE Payments (
    PaymentId     INT IDENTITY(1,1) PRIMARY KEY,
    Kind          NVARCHAR(10)  NOT NULL DEFAULT ('Payment'),
    PayerType     NVARCHAR(10)  NOT NULL,
    PayerId       INT           NOT NULL REFERENCES Students(StudentId),
    Amount        DECIMAL(12,2) NOT NULL,
    Unapplied     DECIMAL(12,2) NOT NULL DEFAULT (0), -- part not yet used on a share (advance credit)
    Method        NVARCHAR(20)  NOT NULL,
    PaidOn        DATE          NOT NULL,
    ReceiptNo     NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Payments_Receipt UNIQUE,
    ReversesPaymentId INT       NULL REFERENCES Payments(PaymentId),
    Remarks       NVARCHAR(300) NULL,
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Payments_Kind      CHECK (Kind IN ('Payment','Reversal','Refund')),
    CONSTRAINT CK_Payments_Payer     CHECK (PayerType IN ('Student','Guardian','Sponsor')),
    CONSTRAINT CK_Payments_Amount    CHECK (Amount > 0),
    CONSTRAINT CK_Payments_Unapplied CHECK (Unapplied >= 0 AND Unapplied <= Amount),
    CONSTRAINT CK_Payments_Reversal  CHECK ((Kind = 'Reversal' AND ReversesPaymentId IS NOT NULL)
                                         OR (Kind <> 'Reversal' AND ReversesPaymentId IS NULL))
);
GO
CREATE UNIQUE INDEX UX_Payments_OneReversal ON Payments(ReversesPaymentId) WHERE ReversesPaymentId IS NOT NULL;
CREATE INDEX IX_Payments_Payer ON Payments(PayerId, PayerType);
CREATE INDEX IX_Payments_PaidOn ON Payments(PaidOn);
GO

CREATE TABLE PaymentAllocations (
    PaymentAllocationId INT IDENTITY(1,1) PRIMARY KEY,
    PaymentId     INT           NOT NULL REFERENCES Payments(PaymentId),
    ShareId       INT           NOT NULL REFERENCES InvoiceShares(ShareId),
    Amount        DECIMAL(12,2) NOT NULL,
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_PayAlloc_Amount CHECK (Amount > 0)
);
GO
CREATE INDEX IX_PayAlloc_Payment ON PaymentAllocations(PaymentId);
CREATE INDEX IX_PayAlloc_Share   ON PaymentAllocations(ShareId);
GO

CREATE TABLE StudentCredit (
    PayerType     NVARCHAR(10)  NOT NULL,
    PayerId       INT           NOT NULL REFERENCES Students(StudentId),
    Balance       DECIMAL(12,2) NOT NULL,
    UpdatedAt     DATETIME2(0)  NOT NULL,
    CONSTRAINT PK_StudentCredit PRIMARY KEY (PayerType, PayerId),
    CONSTRAINT CK_StudentCredit CHECK (Balance >= 0)
);
GO

CREATE TABLE Fines (
    FineId        INT IDENTITY(1,1) PRIMARY KEY,
    StudentId     INT           NOT NULL REFERENCES Students(StudentId),
    PassId        INT           NULL REFERENCES GatePasses(PassId),
    InvoiceId     INT           NOT NULL REFERENCES Invoices(InvoiceId),
    Amount        DECIMAL(12,2) NOT NULL,
    Reason        NVARCHAR(200) NOT NULL,
    Status        NVARCHAR(10)  NOT NULL DEFAULT ('Imposed'),
    CreatedBy     INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Fines_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Fines_Status CHECK (Status IN ('Imposed','Waived'))
);
GO
CREATE UNIQUE INDEX UX_Fines_Pass ON Fines(PassId) WHERE PassId IS NOT NULL;
GO

/* ---------- Approvals (Twist A) ---------- */
CREATE TABLE PendingActions (
    ActionId      INT IDENTITY(1,1) PRIMARY KEY,
    ActionType    NVARCHAR(30)  NOT NULL,
    RefKey        NVARCHAR(50)  NOT NULL,           -- stops two open requests for the same thing
    Summary       NVARCHAR(500) NOT NULL,
    Payload       NVARCHAR(MAX) NOT NULL,           -- request details as JSON
    MakerId       INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    Status        NVARCHAR(10)  NOT NULL DEFAULT ('Pending'),
    CONSTRAINT CK_Pending_Status CHECK (Status IN ('Pending','Approved','Rejected','Cancelled'))
);
GO
CREATE UNIQUE INDEX UX_Pending_RefKey ON PendingActions(RefKey) WHERE Status = 'Pending';
CREATE INDEX IX_Pending_Maker ON PendingActions(MakerId, Status);
GO

CREATE TABLE ApprovalHistory (
    HistoryId     INT IDENTITY(1,1) PRIMARY KEY,
    ActionId      INT           NOT NULL CONSTRAINT UQ_History_Action UNIQUE REFERENCES PendingActions(ActionId),
    MakerId       INT           NOT NULL REFERENCES Users(UserId),
    CheckerId     INT           NOT NULL REFERENCES Users(UserId),
    Decision      NVARCHAR(10)  NOT NULL,
    Remarks       NVARCHAR(500) NULL,
    DecidedAt     DATETIME2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_History_FourEyes CHECK (CheckerId <> MakerId),                  -- BR-01
    CONSTRAINT CK_History_Decision CHECK (Decision IN ('Approved','Rejected')),
    CONSTRAINT CK_History_Remarks  CHECK (Decision = 'Approved'
                                          OR (Remarks IS NOT NULL AND LEN(LTRIM(Remarks)) > 0)) -- BR-08
);
GO

/* ---------- Protection against editing history (FR-RS-07, BR-09) ---------- */
CREATE TRIGGER TR_Allocations_NoDelete ON Allocations INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    THROW 51000, 'Allocation records can never be deleted.', 1;
END;
GO
CREATE TRIGGER TR_Payments_NoDelete ON Payments INSTEAD OF DELETE AS
BEGIN
    SET NOCOUNT ON;
    THROW 51000, 'Payments can never be deleted. Request a reversal instead.', 1;
END;
GO
CREATE TRIGGER TR_PaymentAllocations_NoChange ON PaymentAllocations INSTEAD OF UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    THROW 51000, 'Payment allocations can never be changed.', 1;
END;
GO
CREATE TRIGGER TR_Payments_NoEdit ON Payments AFTER UPDATE AS
BEGIN
    IF UPDATE(Amount) OR UPDATE(PayerId) OR UPDATE(PayerType) OR UPDATE(PaidOn)
       OR UPDATE(Method) OR UPDATE(ReceiptNo) OR UPDATE(Kind)
    BEGIN
        SET NOCOUNT ON;
        THROW 51000, 'Payments can never be edited. Request a reversal instead.', 1;
    END;
END;
GO
CREATE TRIGGER TR_GatePasses_LogIsFinal ON GatePasses AFTER UPDATE AS
BEGIN
    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.PassId = i.PassId
               WHERE (d.ExitTime IS NOT NULL AND (i.ExitTime IS NULL OR i.ExitTime <> d.ExitTime))
                  OR (d.ReturnTime IS NOT NULL AND (i.ReturnTime IS NULL OR i.ReturnTime <> d.ReturnTime)))
    BEGIN
        SET NOCOUNT ON;
        THROW 51000, 'Gate log entries cannot be edited after they are saved.', 1;
    END;
END;
GO

-- HostelDesk sample data for demonstration. Every person here is invented.
-- All staff accounts use the password: Hostel@123
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

SET IDENTITY_INSERT Users ON;
INSERT INTO Users (UserId, Username, FullName, PasswordHash, Role) VALUES
(1, N'admin',      N'System Admin',     N'$2a$11$IaQfwUOPch1Hy8VGwqglWOAc4UWdGX/EUgXXgmzO0TaDKbOYHo5cO', N'Admin'),
(2, N'warden',     N'Dr. Kamran Yousaf',N'$2a$11$IaQfwUOPch1Hy8VGwqglWOAc4UWdGX/EUgXXgmzO0TaDKbOYHo5cO', N'Warden'),
(3, N'warden2',    N'Sana Javed',       N'$2a$11$IaQfwUOPch1Hy8VGwqglWOAc4UWdGX/EUgXXgmzO0TaDKbOYHo5cO', N'Warden'),
(4, N'supervisor', N'Imran Shah',       N'$2a$11$IaQfwUOPch1Hy8VGwqglWOAc4UWdGX/EUgXXgmzO0TaDKbOYHo5cO', N'Supervisor'),
(5, N'accountant', N'Farah Naz',        N'$2a$11$IaQfwUOPch1Hy8VGwqglWOAc4UWdGX/EUgXXgmzO0TaDKbOYHo5cO', N'Accountant'),
(6, N'guard',      N'Gul Khan',         N'$2a$11$IaQfwUOPch1Hy8VGwqglWOAc4UWdGX/EUgXXgmzO0TaDKbOYHo5cO', N'GateGuard');
SET IDENTITY_INSERT Users OFF;
GO

SET IDENTITY_INSERT Rooms ON;
INSERT INTO Rooms (RoomId, RoomNo, Block, Capacity, MonthlyRent, CreatedBy) VALUES
(1, N'A-01', N'A', 2, 9000, 4), (2, N'A-02', N'A', 2, 9000, 4), (3, N'A-03', N'A', 3, 8000, 4),
(4, N'A-04', N'A', 3, 8000, 4), (5, N'B-11', N'B', 3, 8000, 4), (6, N'B-12', N'B', 3, 8000, 4),
(7, N'B-13', N'B', 4, 7000, 4), (8, N'B-14', N'B', 4, 7000, 4);
SET IDENTITY_INSERT Rooms OFF;
GO

SET IDENTITY_INSERT Students ON;
INSERT INTO Students (StudentId, RegNo, Name, Department, Phone, GuardianName, GuardianPhone, SponsorName, StudentPct, GuardianPct, SponsorPct, CreatedBy) VALUES
(1,  N'23-CS-201', N'Ali Raza',       N'Computer Science',       N'0300-0000001', N'Raza Hussain',   N'0301-0000001', NULL, 100, 0, 0, 4),
(2,  N'23-CS-202', N'Bilal Ahmed',    N'Computer Science',       N'0300-0000002', N'Ahmed Nawaz',    N'0301-0000002', NULL, 100, 0, 0, 4),
(3,  N'23-EE-110', N'Hamza Tariq',    N'Electrical Engineering', N'0300-0000003', N'Tariq Mahmood',  N'0301-0000003', NULL, 100, 0, 0, 4),
(4,  N'22-ME-045', N'Usman Ghani',    N'Mechanical Engineering', N'0300-0000004', N'Ghani Khan',     N'0301-0000004', NULL, 100, 0, 0, 4),
(5,  N'24-SE-017', N'Danish Iqbal',   N'Software Engineering',   N'0300-0000005', N'Iqbal Hassan',   N'0301-0000005', N'Demo Scholarship Fund', 20, 30, 50, 4),
(6,  N'23-CE-088', N'Faisal Mehmood', N'Civil Engineering',      N'0300-0000006', N'Mehmood Akhtar', N'0301-0000006', NULL, 100, 0, 0, 4),
(7,  N'24-CS-031', N'Saad Rehman',    N'Computer Science',       N'0300-0000007', N'Rehman Ali',     N'0301-0000007', NULL, 100, 0, 0, 4),
(8,  N'22-EE-019', N'Zain Abbas',     N'Electrical Engineering', N'0300-0000008', N'Abbas Haider',   N'0301-0000008', NULL, 100, 0, 0, 4),
(9,  N'24-ME-072', N'Owais Khan',     N'Mechanical Engineering', N'0300-0000009', N'Khan Zaman',     N'0301-0000009', NULL, 40, 60, 0, 4),
(10, N'23-SE-054', N'Taha Siddiqui',  N'Software Engineering',   N'0300-0000010', N'Naeem Siddiqui', N'0301-0000010', NULL, 100, 0, 0, 4),
(11, N'25-CS-005', N'Moiz Anwar',     N'Computer Science',       N'0300-0000011', N'Anwar Saeed',    N'0301-0000011', NULL, 100, 0, 0, 4),
(12, N'25-CE-012', N'Rayyan Malik',   N'Civil Engineering',      N'0300-0000012', N'Malik Arshad',   N'0301-0000012', NULL, 100, 0, 0, 4);
SET IDENTITY_INSERT Students OFF;
GO

-- Room B-12 is the worked example of the proposal: Hamza joined on 16 November
INSERT INTO Allocations (StudentId, RoomId, FromDate, ToDate, CreatedBy) VALUES
(1, 6, '2026-09-01', NULL, 4), (2, 6, '2026-09-01', NULL, 4), (3, 6, '2026-11-16', NULL, 4),
(4, 1, '2026-09-01', NULL, 4), (5, 1, '2026-09-01', NULL, 4),
(6, 3, '2026-09-01', '2026-10-31', 4), (6, 5, '2026-11-01', NULL, 4),
(7, 5, '2026-09-01', NULL, 4), (8, 3, '2026-09-01', NULL, 4),
(9, 7, '2026-09-01', NULL, 4), (10, 7, '2026-10-01', NULL, 4);
GO

INSERT INTO MealRates (MealType, Rate, EffectiveFrom, CreatedBy) VALUES
(N'Breakfast', 100, '2026-09-01', 5), (N'Lunch', 180, '2026-09-01', 5), (N'Dinner', 200, '2026-09-01', 5),
(N'Dinner', 220, '2026-11-16', 5);
GO

INSERT INTO MessOff (StudentId, FromDate, ToDate, CreatedBy) VALUES (4, '2026-11-10', '2026-11-14', 4);
GO

-- November attendance (30 days) for every resident, ready for "Generate mess invoices"
INSERT INTO MealAttendance (StudentId, MealDate, MealType, Attended, GuestCount, CreatedBy)
SELECT a.StudentId, DATEADD(DAY, n.d, CAST('2026-11-01' AS DATE)), m.MealType,
       CASE WHEN (a.StudentId + n.d + m.k) % 6 = 0 THEN 0 ELSE 1 END,
       CASE WHEN a.StudentId = 7 AND n.d = 14 AND m.k = 3 THEN 2 ELSE 0 END, 4
FROM Allocations a
CROSS JOIN (SELECT t.x * 10 + u.x AS d
            FROM (SELECT 0 AS x UNION ALL SELECT 1 UNION ALL SELECT 2) t
            CROSS JOIN (SELECT 0 AS x UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
                        UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9) u) n
CROSS JOIN (SELECT N'Breakfast' AS MealType, 1 AS k UNION ALL SELECT N'Lunch', 2 UNION ALL SELECT N'Dinner', 3) m
WHERE a.FromDate <= DATEADD(DAY, n.d, CAST('2026-11-01' AS DATE))
  AND (a.ToDate IS NULL OR a.ToDate >= DATEADD(DAY, n.d, CAST('2026-11-01' AS DATE)))
  AND NOT EXISTS (SELECT 1 FROM MessOff o WHERE o.StudentId = a.StudentId
                  AND DATEADD(DAY, n.d, CAST('2026-11-01' AS DATE)) BETWEEN o.FromDate AND o.ToDate);
GO

SET IDENTITY_INSERT Invoices ON;
INSERT INTO Invoices (InvoiceId, InvoiceType, Period, StudentId, RoomId, Description, Total, SplitMethod, Status, IssuedOn, CreatedBy) VALUES
(1, N'Rent',        '2026-10', 4,    1,    N'Room rent A-01, October 2026',    9000, N'Single',  N'Unpaid',         '2026-10-01', 5),
(2, N'Rent',        '2026-11', 5,    1,    N'Room rent A-01, November 2026',   9000, N'ByPayer', N'Partially Paid', '2026-11-01', 5),
(3, N'Rent',        '2026-11', 6,    5,    N'Room rent B-11, November 2026',   8000, N'Single',  N'Settled',        '2026-11-01', 5),
(4, N'Electricity', '2026-11', NULL, 6,    N'Electricity B-12, November 2026', 6000, N'ProRata', N'Partially Paid', '2026-12-01', 5),
(5, N'Fine',        '2026-12', 8,    NULL, N'Fine: late return',                300, N'Single',  N'Unpaid',         '2026-12-05', 4);
SET IDENTITY_INSERT Invoices OFF;
SET IDENTITY_INSERT InvoiceShares ON;
INSERT INTO InvoiceShares (ShareId, InvoiceId, PayerType, PayerId, Days, Amount, Paid, Status, CreatedBy) VALUES
(1, 1, N'Student',  4, NULL, 9000,    0, N'Unpaid',         5),
(2, 2, N'Sponsor',  5, NULL, 4500, 4500, N'Settled',        5),
(3, 2, N'Guardian', 5, NULL, 2700,    0, N'Unpaid',         5),
(4, 2, N'Student',  5, NULL, 1800,    0, N'Unpaid',         5),
(5, 3, N'Student',  6, NULL, 8000, 8000, N'Settled',        5),
(6, 4, N'Student',  1, 30,   2400, 2400, N'Settled',        5),
(7, 4, N'Student',  2, 30,   2400, 1000, N'Partially Paid', 5),
(8, 4, N'Student',  3, 15,   1200,    0, N'Unpaid',         5),
(9, 5, N'Student',  8, NULL,  300,    0, N'Unpaid',         4);
SET IDENTITY_INSERT InvoiceShares OFF;
SET IDENTITY_INSERT Payments ON;
INSERT INTO Payments (PaymentId, Kind, PayerType, PayerId, Amount, Unapplied, Method, PaidOn, ReceiptNo, CreatedBy) VALUES
(1, N'Payment', N'Sponsor', 5, 4500,   0, N'Bank Transfer', '2026-11-05', N'RCP-000001', 5),
(2, N'Payment', N'Student', 6, 8500, 500, N'Cash',          '2026-11-06', N'RCP-000002', 5),
(3, N'Payment', N'Student', 1, 2400,   0, N'Cash',          '2026-12-03', N'RCP-000003', 5),
(4, N'Payment', N'Student', 2, 1000,   0, N'Cash',          '2026-12-04', N'RCP-000004', 5);
SET IDENTITY_INSERT Payments OFF;
INSERT INTO PaymentAllocations (PaymentId, ShareId, Amount, CreatedBy) VALUES (1, 2, 4500, 5), (2, 5, 8000, 5), (3, 6, 2400, 5), (4, 7, 1000, 5);
INSERT INTO StudentCredit (PayerType, PayerId, Balance, UpdatedAt) VALUES (N'Student', 6, 500, SYSDATETIME());
GO

-- Pass 1 is finished (late), 2 and 3 are outside now (3 is overdue), 4 is ready to go out
SET IDENTITY_INSERT GatePasses ON;
INSERT INTO GatePasses (PassId, StudentId, PassType, Destination, ExpectedReturn, ExitTime, ReturnTime, IsLate, CreatedBy, CreatedAt) VALUES
(1, 8, N'Day',       N'City market', '2026-12-04 20:00:00', '2026-12-04 16:00:00', '2026-12-04 22:30:00', 1, 4, '2026-12-04 15:00:00'),
(2, 7, N'Overnight', N'Home, Rawalpindi', DATEADD(HOUR, 20, SYSDATETIME()), DATEADD(HOUR, -5, SYSDATETIME()), NULL, 0, 4, DATEADD(HOUR, -6, SYSDATETIME())),
(3, 10, N'Day',      N'Library',     DATEADD(HOUR, -2, SYSDATETIME()), DATEADD(HOUR, -6, SYSDATETIME()), NULL, 0, 4, DATEADD(HOUR, -7, SYSDATETIME())),
(4, 9, N'Overnight', N'Home, Wah',   DATEADD(HOUR, 26, SYSDATETIME()), NULL, NULL, 0, 4, DATEADD(HOUR, -1, SYSDATETIME()));
SET IDENTITY_INSERT GatePasses OFF;
INSERT INTO Fines (StudentId, PassId, InvoiceId, Amount, Reason, Status, CreatedBy) VALUES (8, 1, 5, 300, N'Late return, 3 hour(s)', N'Imposed', 4);
GO

-- Request 3 was made by "warden" while still a supervisor. Log in as "warden" to see that
-- the Approve button is disabled for it, then as "warden2" to approve it.
SET IDENTITY_INSERT PendingActions ON;
INSERT INTO PendingActions (ActionId, ActionType, RefKey, Summary, Payload, MakerId, CreatedAt, Status) VALUES
(1, N'ImposeFine', N'pass-fine:1', N'Fine of Rs 300 for Zain Abbas: Late return, 3 hour(s)',
    N'{"StudentId":8,"PassId":1,"Amount":300,"Reason":"Late return, 3 hour(s)"}', 4, '2026-12-05 09:00:00', N'Approved'),
(2, N'AllocateRoom', N'room-of:11', N'Allocate Moiz Anwar (25-CS-005) to room A-02',
    CONCAT(N'{"StudentId":11,"RoomId":2,"Date":"', CONVERT(VARCHAR(10), SYSDATETIME(), 23), N'"}'), 4, DATEADD(HOUR, -3, SYSDATETIME()), N'Pending'),
(3, N'AllocateRoom', N'room-of:12', N'Allocate Rayyan Malik (25-CE-012) to room A-04',
    CONCAT(N'{"StudentId":12,"RoomId":4,"Date":"', CONVERT(VARCHAR(10), SYSDATETIME(), 23), N'"}'), 2, DATEADD(HOUR, -2, SYSDATETIME()), N'Pending'),
(4, N'MealRateChange', N'rate:Lunch', N'Change Lunch rate to Rs 200',
    CONCAT(N'{"MealType":"Lunch","Rate":200,"EffectiveFrom":"', CONVERT(VARCHAR(10), DATEADD(DAY, 7, SYSDATETIME()), 23), N'"}'), 5, DATEADD(HOUR, -1, SYSDATETIME()), N'Pending'),
(5, N'WaiveFine', N'fine:1', N'Waive fine of Rs 300 for Zain Abbas',
    N'{"FineId":1,"Reason":"Student says the bus was late"}', 4, '2026-12-06 10:00:00', N'Rejected');
SET IDENTITY_INSERT PendingActions OFF;
INSERT INTO ApprovalHistory (ActionId, MakerId, CheckerId, Decision, Remarks, DecidedAt) VALUES
(1, 4, 2, N'Approved', NULL, '2026-12-05 11:00:00'),
(5, 4, 2, N'Rejected', N'No proof attached. Please attach the bus ticket and resubmit.', '2026-12-06 12:00:00');
GO

SET NOEXEC OFF;
GO
