namespace FinanceControl.Domain.ValueObjects
{
    public sealed record Money
    {
        private const int DecimalPlaces = 2;
        private const decimal CentsPerReal = 100m;
        public decimal Amount { get; }

        public bool IsPositive => Amount > 0;

        public bool IsNegative => Amount < 0;

        private Money(decimal amount) =>
            Amount = Math.Round(amount, DecimalPlaces, MidpointRounding.AwayFromZero);

        public static Money Brl(decimal amount) => new(amount);

        private static Money FromCents(long cents) => new(cents / CentsPerReal);

        public Money Add(Money other) => new(Amount + other.Amount);
        public Money Subtract(Money other) => new(Amount - other.Amount);

        public IReadOnlyList<Money> Allocate(int numberOfParts)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(numberOfParts, 1);

            var totalCents = (long)(Amount * CentsPerReal);
            var baseCents = totalCents / numberOfParts;
            var remainingCents = totalCents % numberOfParts;

            var parts = new List<Money>(numberOfParts);
            for (var i = 0; i < numberOfParts - 1; i++)
                parts.Add(FromCents(baseCents));

            parts.Add(FromCents(baseCents + remainingCents));
            return parts;
        }
    }
}
