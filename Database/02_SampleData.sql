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
