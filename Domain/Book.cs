namespace LibDomain
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public int Pages { get; set; }
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}