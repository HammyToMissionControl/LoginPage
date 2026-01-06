namespace LoginPage_thing.Models
{
    public class UserIncome
    {
        public decimal IncomingSalary { get; set; }

    }

    public class UserOutcome
    {
        public decimal? Mortgage { get; set; }
        public decimal? Rent { get; set; }
        public decimal? CreditCardPayments { get; set; }
        public decimal? Loans { get; set; }
        public decimal Gas { get; set; }
        public decimal Electricity { get; set; }
        public decimal Water { get; set; }
        public decimal CouncilTax { get; set; }
    }

    public class  IncomeandOutgoing  
    {
        public UserIncome Income { get; set; } = new();
        public UserOutcome Outcome { get; set; } = new();
    }
}
