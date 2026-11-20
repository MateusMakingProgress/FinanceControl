namespace FinanceControl.Domain.ValueObjects
{
    public sealed record Money
    {
        private const int DecimalPlaces = 2;
        public decimal Amount { get; }

        private Money(decimal amount) =>
            Amount = Math.Round(amount, DecimalPlaces, MidpointRounding.AwayFromZero);

        public static Money Brl(decimal amount) => new(amount);

        public Money Add(Money other) => new(Amount + other.Amount);
    }
}
