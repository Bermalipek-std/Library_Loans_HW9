using System;
using System.Globalization;
using System.Text;

const string DateFormat = "dd.MM.yyyy";
const decimal FeePerDay = 5m;
CultureInfo culture = CultureInfo.InvariantCulture;

Console.Write("Member name: ");
string member = (Console.ReadLine() ?? "").Trim();

Console.Write("Book title: ");
string title = (Console.ReadLine() ?? "").Trim();

Console.Write("Book code (LIB-2026-0042): ");
string bookCode = (Console.ReadLine() ?? "").Trim();
string[] parts = bookCode.Split('-');

if (!bookCode.StartsWith("LIB-", StringComparison.Ordinal) ||
    parts.Length != 3 || parts[1].Length == 0 || parts[2].Length == 0)
{
    Console.WriteLine("Invalid book code.");
    return;
}

Console.Write("Loan date (dd.MM.yyyy): ");
if (!DateTime.TryParseExact(Console.ReadLine()?.Trim(), DateFormat,
    culture, DateTimeStyles.None, out DateTime loanDate))
{
    Console.WriteLine("Invalid loan date.");
    return;
}

Console.Write("Return date (dd.MM.yyyy): ");
if (!DateTime.TryParseExact(Console.ReadLine()?.Trim(), DateFormat,
    culture, DateTimeStyles.None, out DateTime returnDate))
{
    Console.WriteLine("Invalid return date.");
    return;
}

if (returnDate < loanDate)
{
    Console.WriteLine("Return date cannot be before the loan date.");
    return;
}

Loan loan = new Loan(title, member, loanDate);

int lateDays = Math.Max(0, (returnDate - loan.DueDate).Days);
decimal lateFee = lateDays * FeePerDay;

StringBuilder receipt = new StringBuilder();
receipt.AppendLine("=== LIBRARY RETURN RECEIPT ===");
receipt.AppendLine($"Member: {loan.Member}");
receipt.AppendLine($"Book: {loan.Title}");
receipt.AppendLine($"Book code: {bookCode}");
receipt.AppendLine($"Loan date: {loan.LoanDate.ToString(DateFormat, culture)}");
receipt.AppendLine($"Due date: {loan.DueDate.ToString(DateFormat, culture)}");
receipt.AppendLine($"Return date: {returnDate.ToString(DateFormat, culture)}");
receipt.AppendLine($"Late days: {lateDays}");
receipt.AppendLine($"Late fee: {lateFee} TL");

Console.WriteLine();
Console.Write(receipt.ToString());

//Bonus

Loan secondLoan = new Loan("1984", "Deniz", loanDate.AddDays(-2));
Loan[] loans = { loan, secondLoan };

Array.Sort(loans);

Console.WriteLine();
Console.WriteLine("Loans sorted by due date:");

foreach (Loan item in loans)
{
    Console.WriteLine($"{item.Title} - {item.DueDate.ToString(DateFormat, culture)}");
}