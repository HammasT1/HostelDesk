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
