namespace HostelDesk.Tests;

[TestClass]
public class LedgerTests : TestBase
{
    [TestMethod]
    public void Payment_Settles_Oldest_Share_First()   // owes 1,400 and 1,200, pays 2,000
    {
        var s = NewStudent();
        var newer = Owe(s, 1200, daysAgo: 5);
        var older = Owe(s, 1400, daysAgo: 40);

        LogIn(Role.Accountant).Ledger.RecordPayment(Payer(s), 2000, "Cash", Today);

        Assert.AreEqual(LedgerStatus.Settled, OnlyShare(older).Status);
        Assert.AreEqual(600m, OnlyShare(newer).Paid);
        Assert.AreEqual(LedgerStatus.PartiallyPaid, OnlyShare(newer).Status);
    }

    [TestMethod]
    public void Overpayment_Becomes_Credit()   // owes 1,200, pays 1,500
    {
        var s = NewStudent();
        var bill = Owe(s, 1200, 5);
        LogIn(Role.Accountant).Ledger.RecordPayment(Payer(s), 1500, "Cash", Today);

        Assert.AreEqual(LedgerStatus.Settled, OnlyShare(bill).Status);
        Assert.AreEqual(300m, Ask(u => u.Ledger.CreditOf(Payer(s))));
    }

    [TestMethod]
    public void Credit_Is_Used_On_The_Next_Bill_Automatically()
    {
        var s = NewStudent();
        LogIn(Role.Accountant).Ledger.RecordPayment(Payer(s), 500, "Cash", Today);
        var bill = Owe(s, 800, 0);

        Assert.AreEqual(500m, OnlyShare(bill).Paid);
        Assert.AreEqual(0m, Ask(u => u.Ledger.CreditOf(Payer(s))));
    }

    [TestMethod]
    public void Zero_Or_Negative_Payment_Is_Refused()
    {
        var ledger = LogIn(Role.Accountant).Ledger;
        var s = NewStudent();
        Refused(() => ledger.RecordPayment(Payer(s), 0, "Cash", Today));
        Refused(() => ledger.RecordPayment(Payer(s), -5, "Cash", Today));
    }

    [TestMethod]
    public void Room_Bill_Reads_Days_From_Allocation_History()
    {
        var month = LastMonth;
        var room = NewRoom(3);
        int ali = NewStudent(), bilal = NewStudent(), hamza = NewStudent();
        Stay(ali, room, month.FirstDay.AddMonths(-2));
        Stay(bilal, room, month.FirstDay);
        Stay(hamza, room, month.LastDay.AddDays(-9));   // 10 days
        var total = (month.Days * 2 + 10) * 80m;        // Rs 80 per resident-day

        var accountant = LogIn(Role.Accountant);
        var id = accountant.Ledger.CreateRoomBill(room, month, total, proRata: true);

        var shares = Ask(u => u.Ledger.SharesOf(id));
        Assert.AreEqual(month.Days * 80m, shares.Single(x => x.PayerId == ali).Amount);
        Assert.AreEqual(800m, shares.Single(x => x.PayerId == hamza).Amount);
        Assert.AreEqual(total, shares.Sum(x => x.Amount));
        Refused(() => accountant.Ledger.CreateRoomBill(room, month, total, proRata: true));   // not twice
    }

    [TestMethod]
    public void Student_Bill_Splits_Between_Payers_And_Each_Pays_Own_Share()
    {
        var s = NewStudent(sponsor: "Fund");
        var ledger = LogIn(Role.Accountant).Ledger;
        var id = ledger.CreateStudentBill(s, "Rent", LastMonth, "Rent", 9000, studentPct: 20, guardianPct: 30, sponsorPct: 50);
        ledger.RecordPayment(Payer(s, PayerType.Sponsor), 4500, "Cheque", Today);

        var shares = Ask(u => u.Ledger.SharesOf(id));
        Assert.AreEqual(LedgerStatus.Settled, shares.Single(x => x.PayerType == PayerType.Sponsor).Status);
        Assert.AreEqual(0m, shares.Single(x => x.PayerType == PayerType.Student).Paid);
        Assert.AreEqual(4500m, Ask(u => u.Ledger.DuesOf(s)));
        Refused(() => ledger.CreateStudentBill(s, "Rent", LastMonth, "Rent", 9000, 100, 0, 0));   // same month again
        Refused(() => ledger.CreateStudentBill(s, "Electricity", LastMonth, "x", 9000, 50, 30, 10));   // 90%
    }

    [TestMethod]
    public void Reversal_Reopens_Bills_And_Removes_Credit()
    {
        var s = NewStudent();
        var bill = Owe(s, 1000, 5);
        var accountant = LogIn(Role.Accountant);
        var payment = accountant.Ledger.RecordPayment(Payer(s), 1300, "Cash", Today);

        var request = accountant.Ledger.RequestReversal(payment, "Typed the wrong amount");
        Assert.AreEqual(1000m, OnlyShare(bill).Paid, "Nothing may change before the approval.");
        LogIn(Role.Admin).Approvals.Approve(request);

        Assert.AreEqual(0m, OnlyShare(bill).Paid);
        Assert.AreEqual(LedgerStatus.Unpaid, OnlyShare(bill).Status);
        Assert.AreEqual(0m, Ask(u => u.Ledger.CreditOf(Payer(s))));
        Assert.AreEqual(1300m, Ask(u => u.Ledger.GetPayment(payment)!.Amount), "The original payment stays as it was.");
        Refused(() => accountant.Ledger.RequestReversal(payment, "again"));
    }

    [TestMethod]
    public void Reversal_After_Credit_Was_Used_Also_Reopens_The_Later_Bill()
    {
        var s = NewStudent();
        var accountant = LogIn(Role.Accountant);
        var payment = accountant.Ledger.RecordPayment(Payer(s), 900, "Cash", Today);
        var later = Owe(s, 700, 0);
        Assert.AreEqual(700m, OnlyShare(later).Paid);

        LogIn(Role.Admin).Approvals.Approve(accountant.Ledger.RequestReversal(payment, "Bounced"));
        Assert.AreEqual(0m, OnlyShare(later).Paid);
        Assert.AreEqual(0m, Ask(u => u.Ledger.CreditOf(Payer(s))));
    }

    [TestMethod]
    public void Refund_Cannot_Exceed_Credit_And_Blocks_Later_Reversal()
    {
        var s = NewStudent();
        var accountant = LogIn(Role.Accountant);
        var payment = accountant.Ledger.RecordPayment(Payer(s), 400, "Cash", Today);
        Refused(() => accountant.Ledger.RequestRefund(Payer(s), 500, "Cash", "Left the hostel"));
        LogIn(Role.Admin).Approvals.Approve(accountant.Ledger.RequestRefund(Payer(s), 150, "Cash", "Left the hostel"));

        Assert.AreEqual(250m, Ask(u => u.Ledger.CreditOf(Payer(s))));
        Refused(() => accountant.Ledger.RequestReversal(payment, "x"));
    }

    [TestMethod]
    public void Discount_Lowers_The_Balance_After_Approval()
    {
        var s = NewStudent();
        var bill = Owe(s, 1000, 5);
        var accountant = LogIn(Role.Accountant);
        Refused(() => accountant.Ledger.RequestDiscount(OnlyShare(bill).ShareId, 1001, "Too much"));
        var request = accountant.Ledger.RequestDiscount(OnlyShare(bill).ShareId, 250, "Hardship");
        Assert.AreEqual(1000m, OnlyShare(bill).Balance);
        LogIn(Role.Warden).Approvals.Approve(request);
        Assert.AreEqual(750m, OnlyShare(bill).Balance);
        Assert.AreEqual(1000m, OnlyShare(bill).Amount, "Shares still add up to the invoice total.");
    }

    [TestMethod]
    public void Rent_Follows_Days_When_A_Student_Joins_Mid_Month()
    {
        var month = LastMonth;
        var s = NewStudent();
        Stay(s, NewRoom(2, rent: month.Days * 100), month.LastDay.AddDays(-4));   // 5 days at Rs 100
        var ledger = LogIn(Role.Accountant).Ledger;
        ledger.GenerateRent(month);
        ledger.GenerateRent(month);   // the second run must not bill again
        Assert.AreEqual(500m, Ask(u => u.Ledger.DuesOf(s)));
    }

    [TestMethod]
    public void Statement_Closing_Balance_Matches_The_Ledger()
    {
        var s = NewStudent();
        Owe(s, 1000, 40);
        Owe(s, 600, 3);
        var accountant = LogIn(Role.Accountant);
        accountant.Ledger.RecordPayment(Payer(s), 1200, "Cash", Today);
        var report = accountant.Reports.StudentStatement(s, Today.AddDays(-10), Today);
        Assert.AreEqual("Rs 400", report.Totals[0].Value);
        Assert.AreEqual(1000m, report.Rows.Rows[0]["Balance"], "The older bill is the opening balance.");
    }
}
