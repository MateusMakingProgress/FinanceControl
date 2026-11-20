namespace FinanceControl.Domain.ValueObjects
{
    public sealed record Money
    {
        public decimal Amount { get; }

        private Money(decimal amount) => Amount = amount;

        public static Money Brl(decimal amount) => new(amount);

        public Money Add(Money other) => new(Amount + other.Amount);
    }
}
