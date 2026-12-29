using System.Text.Json;

namespace HostelDesk.Business;

/* What each request stores as JSON in PendingActions.Payload */
public record RoomRequest(int StudentId, int RoomId, DateTime Date);
public record VacateRequest(int StudentId, DateTime Date);
public record OvernightRequest(int StudentId, string Destination, DateTime ExpectedReturn);
public record FineRequest(int StudentId, int? PassId, decimal Amount, string Reason);
public record WaiveRequest(int FineId, string Reason);
public record DiscountRequest(int ShareId, decimal Amount, string Reason);
public record ReversalRequest(int PaymentId, string Reason);
public record RefundRequest(PayerType PayerType, int StudentId, decimal Amount, string Method, string Reason);
public record RateRequest(MealType MealType, decimal Rate, DateTime EffectiveFrom);

/// <summary>
/// One kind of sensitive action (Twist A). Validate runs when the maker submits and again when the
/// checker approves, because the situation can change in between. Apply runs only on approval.
/// </summary>
internal interface IActionHandler
{
    ActionType Type { get; }
    Role[] Makers { get; }
    Role Checker { get; }
    void Validate(UnitOfWork uow, string payload);
    IEnumerable<string> Describe(UnitOfWork uow, string payload);
    void Apply(UnitOfWork uow, string payload, int makerId);
}

internal abstract class ActionHandler<T>(ActionType type, Role maker, Role checker) : IActionHandler
{
    public ActionType Type => type;
    public virtual Role[] Makers => [maker];
    public Role Checker => checker;

    protected abstract void Validate(UnitOfWork uow, T request);
    protected abstract IEnumerable<string> Describe(UnitOfWork uow, T request);
    protected abstract void Apply(UnitOfWork uow, T request, int makerId);

    void IActionHandler.Validate(UnitOfWork uow, string payload) => Validate(uow, Read(payload));
    IEnumerable<string> IActionHandler.Describe(UnitOfWork uow, string payload) => Describe(uow, Read(payload));
    void IActionHandler.Apply(UnitOfWork uow, string payload, int makerId) => Apply(uow, Read(payload), makerId);

    private static T Read(string payload) => JsonSerializer.Deserialize<T>(payload, ActionJson.Options)!;
}

internal static class ActionJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public static string Write(object request) => JsonSerializer.Serialize(request, Options);
}

/* ---------- rooms ---------- */

internal static class RoomRules
{
    public static void CheckBedFree(UnitOfWork uow, Room room, DateTime from)
    {
        Rule.Check(uow.Allocations.CountTaken(room.RoomId, from) < room.Capacity,   // BR-05
            $"Room {room.RoomNo} has no free bed from {from:dd MMM yyyy}.");
    }

    public static void CheckDate(UnitOfWork uow, DateTime date)
    {
        var today = uow.Now().Date;
        Rule.Check(date.Date <= today, "The date cannot be in the future.");
        Rule.Check(date.Date >= today.AddDays(-60), "The date cannot be more than 60 days ago.");
    }

    public static string BalanceLine(UnitOfWork uow, int studentId)
    {
        var due = uow.Ledger.DuesOf(studentId);
        return due > 0 ? $"UNPAID BALANCE: Rs {due:N0}" : "Unpaid balance: none";
    }
}

internal class AllocateHandler() : ActionHandler<RoomRequest>(ActionType.AllocateRoom, Role.Supervisor, Role.Warden)
{
    protected override void Validate(UnitOfWork uow, RoomRequest r)
    {
        var student = Rule.Found(uow.Students.Get(r.StudentId), "The student");
        var room = Rule.Found(uow.Rooms.Get(r.RoomId), "The room");
        RoomRules.CheckDate(uow, r.Date);
        Rule.Check(uow.Allocations.Active(r.StudentId) is null, $"{student.Name} already has a room.");   // BR-06
        Rule.Check(!(uow.Allocations.LastEnd(r.StudentId) >= r.Date), $"{student.Name} was still in another room on that date.");
        RoomRules.CheckBedFree(uow, room, r.Date);
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, RoomRequest r)
    {
        var room = uow.Rooms.Get(r.RoomId)!;
        yield return $"Student: {uow.Students.Get(r.StudentId)!.Display}";
        yield return $"Room: {room.RoomNo}, {room.Occupied} of {room.Capacity} beds taken now";
        yield return $"From: {r.Date:dd MMM yyyy}";
    }

    protected override void Apply(UnitOfWork uow, RoomRequest r, int makerId) =>
        uow.Allocations.Open(r.StudentId, r.RoomId, r.Date, makerId);
}

internal class TransferHandler() : ActionHandler<RoomRequest>(ActionType.TransferRoom, Role.Supervisor, Role.Warden)
{
    protected override void Validate(UnitOfWork uow, RoomRequest r)
    {
        var current = uow.Allocations.Active(r.StudentId);
        Rule.Check(current is not null, "This student has no room to be transferred from.");
        Rule.Check(current!.RoomId != r.RoomId, "The student already lives in that room.");
        RoomRules.CheckDate(uow, r.Date);
        Rule.Check(r.Date >= current.FromDate, "The transfer date is before the student moved in.");
        RoomRules.CheckBedFree(uow, Rule.Found(uow.Rooms.Get(r.RoomId), "The room"), r.Date.AddDays(1));
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, RoomRequest r)
    {
        var room = uow.Rooms.Get(r.RoomId)!;
        yield return $"Student: {uow.Students.Get(r.StudentId)!.Display}";
        yield return $"From room: {uow.Allocations.Active(r.StudentId)?.RoomNo ?? "none"}, last day {r.Date:dd MMM yyyy}";
        yield return $"To room: {room.RoomNo}, {room.Occupied} of {room.Capacity} beds taken now";
    }

    /// <summary>FR-RS-05: the old stay ends on the transfer date and the new one starts the next day.</summary>
    protected override void Apply(UnitOfWork uow, RoomRequest r, int makerId)
    {
        uow.Allocations.Close(uow.Allocations.Active(r.StudentId)!.AllocationId, r.Date);
        uow.Allocations.Open(r.StudentId, r.RoomId, r.Date.AddDays(1), makerId);
    }
}

internal class VacateHandler() : ActionHandler<VacateRequest>(ActionType.VacateRoom, Role.Supervisor, Role.Warden)
{
    protected override void Validate(UnitOfWork uow, VacateRequest r)
    {
        var current = uow.Allocations.Active(r.StudentId);
        Rule.Check(current is not null, "This student has no room to vacate.");
        RoomRules.CheckDate(uow, r.Date);
        Rule.Check(r.Date >= current!.FromDate, "The date is before the student moved in.");
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, VacateRequest r)
    {
        yield return $"Student: {uow.Students.Get(r.StudentId)!.Display}";
        yield return $"Room: {uow.Allocations.Active(r.StudentId)?.RoomNo ?? "none"}, last day {r.Date:dd MMM yyyy}";
        yield return RoomRules.BalanceLine(uow, r.StudentId);   // FR-RS-06
    }

    protected override void Apply(UnitOfWork uow, VacateRequest r, int makerId) =>
        uow.Allocations.Close(uow.Allocations.Active(r.StudentId)!.AllocationId, r.Date);
}

/* ---------- gate ---------- */

internal class OvernightHandler() : ActionHandler<OvernightRequest>(ActionType.OvernightPass, Role.Supervisor, Role.Warden)
{
    protected override void Validate(UnitOfWork uow, OvernightRequest r)
    {
        var now = uow.Now();
        Rule.Text(r.Destination, "Destination", 200);
        Rule.Check(r.ExpectedReturn.Date > now.Date, "An overnight pass must end on a later day.");
        Rule.Check(r.ExpectedReturn <= now.AddDays(60), "A pass can last at most 60 days.");
        Rule.Check(uow.Allocations.Active(r.StudentId) is not null, "Only a resident student can get a gate-pass.");
        Rule.Check(!uow.Gate.HasOpenPass(r.StudentId, now), "This student is outside or already has a valid pass.");
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, OvernightRequest r)
    {
        var student = uow.Students.Get(r.StudentId)!;
        yield return $"Student: {student.Display}";
        yield return $"Destination: {r.Destination}";
        yield return $"Expected return: {r.ExpectedReturn:dd MMM yyyy HH:mm}";
        yield return $"Guardian: {student.GuardianName}, {student.GuardianPhone}";
    }

    protected override void Apply(UnitOfWork uow, OvernightRequest r, int makerId) =>
        uow.Gate.Insert(r.StudentId, "Overnight", r.Destination, r.ExpectedReturn, makerId);
}

internal class FineHandler() : ActionHandler<FineRequest>(ActionType.ImposeFine, Role.Supervisor, Role.Warden)
{
    // FR-GP-05: a late return logged by the guard prepares this request too
    public override Role[] Makers => [Role.Supervisor, Role.GateGuard];

    protected override void Validate(UnitOfWork uow, FineRequest r)
    {
        Rule.Found(uow.Students.Get(r.StudentId), "The student");
        Rule.Money(r.Amount);
        Rule.Text(r.Reason, "Reason", 180);
        Rule.Check(r.PassId is not { } pass || !uow.Gate.PassHasFine(pass), "This late return has already been fined.");
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, FineRequest r)
    {
        yield return $"Student: {uow.Students.Get(r.StudentId)!.Display}";
        yield return $"Fine: Rs {r.Amount:N0}";
        yield return $"Reason: {r.Reason}";
        if (r.PassId is { } id && uow.Gate.Get(id) is { ReturnTime: { } back } pass)
            yield return $"Expected {pass.ExpectedReturn:dd MMM HH:mm}, returned {back:dd MMM HH:mm}";
    }

    protected override void Apply(UnitOfWork uow, FineRequest r, int makerId)
    {
        var today = uow.Now().Date;
        var invoiceId = LedgerEngine.CreateInvoice(uow, new NewInvoice("Fine", BillingMonth.Of(today), r.StudentId, null,
            $"Fine: {r.Reason}", r.Amount, SplitMethods.Single, today, makerId,
            [new NewShare(new Payer(PayerType.Student, r.StudentId), r.Amount)]));
        uow.Gate.InsertFine(r.StudentId, r.PassId, invoiceId, r.Amount, r.Reason, makerId);
    }
}

internal class WaiveFineHandler() : ActionHandler<WaiveRequest>(ActionType.WaiveFine, Role.Supervisor, Role.Warden)
{
    protected override void Validate(UnitOfWork uow, WaiveRequest r)
    {
        var fine = Rule.Found(uow.Gate.GetFine(r.FineId), "The fine");
        Rule.Text(r.Reason, "Reason", 200);
        Rule.Check(fine.Status == "Imposed", "This fine has already been waived.");
        Rule.Check(uow.Ledger.SharesOf(fine.InvoiceId).Any(s => s.Balance > 0), "This fine has already been paid in full.");
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, WaiveRequest r)
    {
        var fine = uow.Gate.GetFine(r.FineId)!;
        yield return $"Student: {fine.StudentName}";
        yield return $"Fine: Rs {fine.Amount:N0}, {fine.Reason}";
        yield return $"Still unpaid: Rs {uow.Ledger.SharesOf(fine.InvoiceId).Sum(s => s.Balance):N0} (this part will be waived)";
        yield return $"Reason for waiver: {r.Reason}";
    }

    protected override void Apply(UnitOfWork uow, WaiveRequest r, int makerId)
    {
        var fine = uow.Gate.GetFine(r.FineId)!;
        foreach (var share in uow.Ledger.SharesOf(fine.InvoiceId).Where(s => s.Balance > 0))
            LedgerEngine.Discount(uow, share, share.Balance);
        uow.Gate.MarkWaived(r.FineId);
    }
}

/* ---------- ledger ---------- */

internal class DiscountHandler() : ActionHandler<DiscountRequest>(ActionType.BillDiscount, Role.Accountant, Role.Warden)
{
    protected override void Validate(UnitOfWork uow, DiscountRequest r)
    {
        var share = Rule.Found(uow.Ledger.GetShare(r.ShareId), "The share");
        Rule.Money(r.Amount, "The discount");
        Rule.Text(r.Reason, "Reason", 200);
        Rule.Check(share.InvoiceType != "Fine", "A fine is waived from the Fines screen, not discounted.");
        Rule.Check(r.Amount <= share.Balance, $"The discount is larger than the unpaid balance of Rs {share.Balance:N0}.");
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, DiscountRequest r)
    {
        var share = uow.Ledger.GetShare(r.ShareId)!;
        yield return $"Bill: INV-{share.InvoiceId:D6}, {share.Description}";
        yield return $"Payer: {share.PayerType} of {uow.Students.Get(share.PayerId)!.Display}";
        yield return $"Share Rs {share.Amount:N0}, paid Rs {share.Paid:N0}, unpaid Rs {share.Balance:N0}";
        yield return $"Discount asked for: Rs {r.Amount:N0}";
        yield return $"Reason: {r.Reason}";
    }

    protected override void Apply(UnitOfWork uow, DiscountRequest r, int makerId) =>
        LedgerEngine.Discount(uow, uow.Ledger.GetShare(r.ShareId)!, r.Amount);
}

internal class ReversalHandler() : ActionHandler<ReversalRequest>(ActionType.PaymentReversal, Role.Accountant, Role.Admin)
{
    protected override void Validate(UnitOfWork uow, ReversalRequest r)
    {
        Rule.Text(r.Reason, "Reason", 200);
        LedgerEngine.CheckReversible(uow, Rule.Found(uow.Ledger.GetPayment(r.PaymentId), "The payment"));
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, ReversalRequest r)
    {
        var p = uow.Ledger.GetPayment(r.PaymentId)!;
        yield return $"Receipt: {p.ReceiptNo} of {p.PaidOn:dd MMM yyyy}, Rs {p.Amount:N0} by {p.Method}";
        yield return $"Payer: {p.PayerType} of {uow.Students.Get(p.PayerId)!.Display}";
        yield return "The bills this payment covered will be open again.";
        yield return $"Reason: {r.Reason}";
    }

    protected override void Apply(UnitOfWork uow, ReversalRequest r, int makerId) =>
        LedgerEngine.Reverse(uow, uow.Ledger.GetPayment(r.PaymentId)!, r.Reason, makerId);
}

internal class RefundHandler() : ActionHandler<RefundRequest>(ActionType.CreditRefund, Role.Accountant, Role.Admin)
{
    protected override void Validate(UnitOfWork uow, RefundRequest r)
    {
        Rule.Money(r.Amount, "The refund");
        Rule.Text(r.Reason, "Reason", 200);
        Rule.Check(LedgerService.PaymentMethods.Contains(r.Method), "Choose how the money is paid back.");
        Rule.Check(r.Amount <= uow.Ledger.CreditOf(new Payer(r.PayerType, r.StudentId)),
            "The refund is larger than the payer's advance credit.");
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, RefundRequest r)
    {
        yield return $"Payer: {r.PayerType} of {uow.Students.Get(r.StudentId)!.Display}";
        yield return $"Advance credit now: Rs {uow.Ledger.CreditOf(new Payer(r.PayerType, r.StudentId)):N0}";
        yield return $"Refund: Rs {r.Amount:N0} by {r.Method}";
        yield return $"Reason: {r.Reason}";
    }

    protected override void Apply(UnitOfWork uow, RefundRequest r, int makerId) =>
        LedgerEngine.Refund(uow, new Payer(r.PayerType, r.StudentId), r.Amount, r.Method, r.Reason, makerId);
}

/* ---------- mess ---------- */

internal class RateHandler() : ActionHandler<RateRequest>(ActionType.MealRateChange, Role.Accountant, Role.Admin)
{
    protected override void Validate(UnitOfWork uow, RateRequest r)
    {
        Rule.Money(r.Rate, "The rate");
        var billed = uow.Ledger.LastMessPeriod();
        Rule.Check(billed is null || string.CompareOrdinal(BillingMonth.Of(r.EffectiveFrom).Key, billed) > 0,
            "Mess bills for that month already exist, so the rate cannot start then.");
        Rule.Check(!uow.Mess.Rates().Any(x => x.Meal == r.MealType && x.EffectiveFrom == r.EffectiveFrom.Date),
            $"{r.MealType} already has a rate starting on that date.");
    }

    protected override IEnumerable<string> Describe(UnitOfWork uow, RateRequest r)
    {
        var current = uow.Mess.Rates().Where(x => x.Meal == r.MealType && x.EffectiveFrom <= r.EffectiveFrom).MaxBy(x => x.EffectiveFrom);
        yield return $"Meal: {r.MealType}";
        yield return $"Rate before: {(current is null ? "none" : $"Rs {current.Rate:N0}")}";
        yield return $"New rate: Rs {r.Rate:N0} from {r.EffectiveFrom:dd MMM yyyy}";
    }

    protected override void Apply(UnitOfWork uow, RateRequest r, int makerId) =>
        uow.Mess.AddRate(r.MealType, r.Rate, r.EffectiveFrom.Date, makerId);
}
