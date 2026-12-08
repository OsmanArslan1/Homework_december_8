class Loan :IComparable<Loan>
{
    public string Title { get; set; }
    public string Member { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime DueDate { get; set; }
    public Loan(string title, string member, System.DateTime loanDate)
    {
        Title = title;
        Member = member;
        LoanDate = loanDate;
        DueDate = loanDate.AddDays(14);
    }
    public int CompareTo(Loan other)
    {
        return DueDate.CompareTo(other.DueDate);
    }
}
class Program
{
    static void Main()
    {
        System.Console.Write("Member name: ");
        string member = System.Console.ReadLine().Trim();
        System.Console.Write("Book title: ");
        string title = System.Console.ReadLine().Trim();
        System.Console.Write("Book code: ");
        string code = Console.ReadLine();
        if (!code.StartsWith("LIB-") || code.Split('-').Length != 3)
        {
            System.Console.WriteLine("Invalid book code!");
            return;
        }
        System.Console.Write("Loan date (dd.MM.yyyy): ");
        System.DateTime loanDate;
        if (!System.DateTime.TryParseExact(
            System.Console.ReadLine(),
            "dd.MM.yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out loanDate))
        {
            System.Console.WriteLine("Invalid date!");
            return;
        }
        Loan loan = new Loan(title, member, loanDate);
        System.Console.Write("Return date (dd.MM.yyyy): ");
        System.DateTime returnDate;
        if (!System.DateTime.TryParseExact(
            System.Console.ReadLine(),
            "dd.MM.yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out returnDate))
        {
            System.Console.WriteLine("Invalid return date!");
            return;
        }
        int lateDays = (returnDate - loan.DueDate).Days;
        if (lateDays < 0)
            lateDays = 0;
        int fee = lateDays * 5;
        System.Text.StringBuilder receipt = new System.Text.StringBuilder();
        receipt.AppendLine("----- LIBRARY LOAN RECEIPT -----");
        receipt.AppendLine("Member: " + loan.Member);
        receipt.AppendLine("Book: " + loan.Title);
        receipt.AppendLine("Book Code: " + code);
        receipt.AppendLine("Loan Date: " + loan.LoanDate.ToString("dd.MM.yyyy"));
        receipt.AppendLine("Due Date: " + loan.DueDate.ToString("dd.MM.yyyy"));
        receipt.AppendLine("Return Date: " + returnDate.ToString("dd.MM.yyyy"));
        receipt.AppendLine("Late Days: " + lateDays);
        receipt.AppendLine("Late Fee: " + fee + " TL");
        receipt.AppendLine("-------------------------------");
        Console.WriteLine(receipt.ToString());
    }
}