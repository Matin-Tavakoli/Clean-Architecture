namespace Clean_Architecture.Domain.Shared.ValueObjects;

public enum Currency { IRR, Toman }

public sealed class Money : IEquatable<Money>, IComparable<Money>
{
    public decimal Amount { get; }          
    public Currency Currency { get; }       

    public static Money Zero(Currency c) => new(0m, c);
    public static Money Rial(decimal value) => new(value, Currency.IRR);
    public static Money Toman(decimal value) => new(value, Currency.Toman);

    public Money(decimal amount, Currency currency)
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative.", nameof(amount));
        Amount = amount;
        Currency = currency;
    }

    // تبدیل واحد (1 تومان = 10 ریال)
    public Money ConvertTo(Currency target)
    {
        if (Currency == target) return this;
        return target switch
        {
            Currency.IRR => new Money(Amount * 10m, Currency.IRR),
            Currency.Toman => new Money(Amount / 10m, Currency.Toman),
            _ => throw new NotSupportedException()
        };
    }

    public static Money operator +(Money a, Money b)
    {
        EnsureSameCurrency(a, b);
        return new Money(a.Amount + b.Amount, a.Currency);
    }

    public static Money operator -(Money a, Money b)
    {
        EnsureSameCurrency(a, b);
        var result = a.Amount - b.Amount;
        if (result < 0) throw new InvalidOperationException("Resulting Money cannot be negative.");
        return new Money(result, a.Currency);
    }

    public static Money operator *(Money a, int n)
    {
        if (n < 0) throw new ArgumentException("Multiplier cannot be negative.");
        return new Money(a.Amount * n, a.Currency);
    }
    public static Money operator *(int n, Money a) => a * n;

    public static Money operator *(Money a, decimal n)
    {
        if (n < 0) throw new ArgumentException("Multiplier cannot be negative.");
        return new Money(a.Amount * n, a.Currency);
    }

    public static Money operator /(Money a, int n)
    {
        if (n <= 0) throw new ArgumentException("Divider must be positive.");
        return new Money(a.Amount / n, a.Currency);
    }

    public static bool operator >(Money a, Money b) { EnsureSameCurrency(a, b); return a.Amount > b.Amount; }
    public static bool operator <(Money a, Money b) { EnsureSameCurrency(a, b); return a.Amount < b.Amount; }
    public static bool operator >=(Money a, Money b) { EnsureSameCurrency(a, b); return a.Amount >= b.Amount; }
    public static bool operator <=(Money a, Money b) { EnsureSameCurrency(a, b); return a.Amount <= b.Amount; }

    
    public bool Equals(Money? other) => other is not null && Amount == other.Amount && Currency == other.Currency;
    public override bool Equals(object? obj) => Equals(obj as Money);
    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
    public static bool operator ==(Money? a, Money? b) => Equals(a, b);
    public static bool operator !=(Money? a, Money? b) => !Equals(a, b);

    public int CompareTo(Money? other)
    {
        if (other is null) return 1;
        EnsureSameCurrency(this, other);
        return Amount.CompareTo(other.Amount);
    }

    public override string ToString() => $"{Amount:#,0} {Currency}";

    private static void EnsureSameCurrency(Money? a, Money? b)
    {
        if (a is null || b is null) throw new ArgumentNullException("Money operand is null.");
        if (a.Currency != b.Currency) throw new InvalidOperationException("Currency mismatch.");
    }
}
