

Console.Write("Enter member name: ");
string member = Console.ReadLine()!.Trim();

Console.Write("Enter book title: ");
string title = Console.ReadLine()!.Trim();




Console.Write("Enter book code: ");
string bookCode = Console.ReadLine()!.Trim();

string[] parts = bookCode.Split('-');

if (!bookCode.StartsWith("LIB-") || parts.Length != 3)
{
    Console.WriteLine("Invalid book code!");
    return;
}




Console.Write("Enter loan date (dd.MM.yyyy): ");
string loanDateText = Console.ReadLine()!.Trim();

bool validLoanDate = DateTime.TryParseExact(
    loanDateText,
    "dd.MM.yyyy",
    System.Globalization.CultureInfo.InvariantCulture,
    System.Globalization.DateTimeStyles.None,
    out DateTime loanDate
);

if (!validLoanDate)
{
    Console.WriteLine("Invalid loan date!");
    return;
}



Loan loan = new Loan(title, member, loanDate);



Console.Write("Enter return date (dd.MM.yyyy): ");
string returnDateText = Console.ReadLine()!.Trim();

bool validReturnDate = DateTime.TryParseExact(
    returnDateText,
    "dd.MM.yyyy",
    System.Globalization.CultureInfo.InvariantCulture,
    System.Globalization.DateTimeStyles.None,
    out DateTime returnDate
);

if (!validReturnDate)
{
    Console.WriteLine("Invalid return date!");
    return;
}

if (returnDate < loanDate)
{
    Console.WriteLine("Return date cannot be before loan date!");
    return;
}



int lateDays = (returnDate - loan.DueDate).Days;

lateDays = Math.Max(0, lateDays);


int lateFee = lateDays * 5;



System.Text.StringBuilder receipt = new();

receipt.AppendLine("\n===== LIBRARY RECEIPT =====");
receipt.AppendLine($"Member: {loan.Member}");
receipt.AppendLine($"Book Title: {loan.Title}");
receipt.AppendLine($"Book Code: {bookCode}");
receipt.AppendLine($"Loan Date: {loan.LoanDate:dd.MM.yyyy}");
receipt.AppendLine($"Due Date: {loan.DueDate:dd.MM.yyyy}");
receipt.AppendLine($"Return Date: {returnDate:dd.MM.yyyy}");
receipt.AppendLine($"Late Days: {lateDays}");
receipt.AppendLine($"Late Fee: {lateFee} TL");
receipt.AppendLine("===========================");

Console.WriteLine(receipt.ToString());


List<Loan> loans =
[
    loan,
    new Loan("1984", "Alice", new DateTime(2026, 11, 26)),
    new Loan("The Hobbit", "John", new DateTime(2026, 12, 5))
];

loans.Sort();

Console.WriteLine("--- SORTED LOANS ---");

foreach (Loan item in loans)
{
    Console.WriteLine($"{item.Title} - {item.DueDate:dd.MM.yyyy}");
}



class Loan : IComparable<Loan>
{
    public string Title { get; set; }

    public string Member { get; set; }

    public DateTime LoanDate { get; set; }

    public DateTime DueDate => LoanDate.AddDays(14);


   

    public Loan(string title, string member, DateTime loanDate)
    {
        Title = title;
        Member = member;
        LoanDate = loanDate;
    }


    public int CompareTo(Loan? other)
    {
        if (other is null)
        {
            return 1;
        }

        return DueDate.CompareTo(other.DueDate);
    }
}
