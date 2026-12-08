using System;

public class Loan : IComparable<Loan>
{
    public string Title { get; }
    public string Member { get; }
    public DateTime LoanDate { get; }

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