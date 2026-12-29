namespace HostelDesk.Data;

public enum Role { Admin, Warden, Supervisor, Accountant, GateGuard }

public enum PayerType { Student, Guardian, Sponsor }

public enum MealType { Breakfast, Lunch, Dinner }

public enum ActionType
{
    AllocateRoom, TransferRoom, VacateRoom,
    OvernightPass,
    ImposeFine, WaiveFine,
    BillDiscount,
    PaymentReversal, CreditRefund,
    MealRateChange
}

public static class SplitMethods
{
    public const string Single = "Single", Equal = "Equal", ProRata = "ProRata", ByPayer = "ByPayer";
}

public static class LedgerStatus
{
    public const string Unpaid = "Unpaid", PartiallyPaid = "Partially Paid", Settled = "Settled";
}

/// <summary>Who owes or pays money: a student, that student's guardian, or that student's sponsor.</summary>
public readonly record struct Payer(PayerType Type, int StudentId);

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public Role Role { get; set; }
    public bool IsActive { get; set; } = true;
    public int FailedLogins { get; set; }
    public DateTime? LockedUntil { get; set; }
}

public class Student
{
    public int StudentId { get; set; }
    public string RegNo { get; set; } = "";
    public string Name { get; set; } = "";
    public string Department { get; set; } = "";
    public string Phone { get; set; } = "";
    public string GuardianName { get; set; } = "";
    public string GuardianPhone { get; set; } = "";
    public string? SponsorName { get; set; }
    public decimal StudentPct { get; set; } = 100;
    public decimal GuardianPct { get; set; }
    public decimal SponsorPct { get; set; }

    /// <summary>Text shown in drop-down lists.</summary>
    public string Display => $"{RegNo}  {Name}";
}

public class Room
{
    public int RoomId { get; set; }
    public string RoomNo { get; set; } = "";
    public string Block { get; set; } = "";
    public int Capacity { get; set; }
    public decimal MonthlyRent { get; set; }
    public int Occupied { get; set; }

    public string Display => $"{RoomNo}  ({Capacity - Occupied} free)";
}

public class Allocation
{
    public int AllocationId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public int RoomId { get; set; }
    public string RoomNo { get; set; } = "";
    public decimal MonthlyRent { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class GatePass
{
    public int PassId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public string PassType { get; set; } = "";
    public DateTime ExpectedReturn { get; set; }
    public DateTime? ExitTime { get; set; }
    public DateTime? ReturnTime { get; set; }
}

public class Fine
{
    public int FineId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public int InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "";
}

/// <summary>One student's meals of one type on one day.</summary>
public record MealMark(int StudentId, MealType Meal, bool Attended, int Guests);

public class Share
{
    public int ShareId { get; set; }
    public int InvoiceId { get; set; }
    public string InvoiceType { get; set; } = "";
    public string Description { get; set; } = "";
    public PayerType PayerType { get; set; }
    public int PayerId { get; set; }
    public decimal Amount { get; set; }
    public decimal Discount { get; set; }
    public decimal Paid { get; set; }
    public string Status { get; set; } = LedgerStatus.Unpaid;

    public decimal Balance => Amount - Discount - Paid;
    public Payer Payer => new(PayerType, PayerId);
}

public class Payment
{
    public int PaymentId { get; set; }
    public string Kind { get; set; } = "Payment";
    public PayerType PayerType { get; set; }
    public int PayerId { get; set; }
    public decimal Amount { get; set; }
    /// <summary>Part of the payment not used on any share yet. This is the payer's advance credit.</summary>
    public decimal Unapplied { get; set; }
    public string Method { get; set; } = "";
    public DateTime PaidOn { get; set; }
    public string ReceiptNo { get; set; } = "";
    public int? ReversesPaymentId { get; set; }
    public string? Remarks { get; set; }

    public Payer Payer => new(PayerType, PayerId);
}

public class PendingAction
{
    public int ActionId { get; set; }
    public ActionType ActionType { get; set; }
    public string RefKey { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Payload { get; set; } = "";
    public int MakerId { get; set; }
    public string MakerName { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = "Pending";
}
