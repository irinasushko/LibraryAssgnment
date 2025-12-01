namespace LibDomain
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
