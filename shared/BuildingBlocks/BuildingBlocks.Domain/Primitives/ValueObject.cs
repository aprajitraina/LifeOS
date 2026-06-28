namespace BuildingBlocks.Domain.Primitives;

/// <summary>
/// Base for immutable value objects compared by their structural components, not identity.
/// </summary>
public abstract class ValueObject : IEquatable<ValueObject>
{
    /// <summary>
    /// Components that participate in equality comparisons. Order must be stable.
    /// </summary>
    protected abstract IEnumerable<object?> GetEqualityComponents();

    /// <inheritdoc />
    public bool Equals(ValueObject? other)
    {
        if (other is null || other.GetType() != GetType())
        {
            return false;
        }

        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ValueObject valueObject && Equals(valueObject);

    /// <inheritdoc />
    public override int GetHashCode() =>
        GetEqualityComponents().Aggregate(0, (hash, component) => HashCode.Combine(hash, component?.GetHashCode() ?? 0));

    /// <inheritdoc />
    public static bool operator ==(ValueObject? left, ValueObject? right) => Equals(left, right);

    /// <inheritdoc />
    public static bool operator !=(ValueObject? left, ValueObject? right) => !Equals(left, right);
}
