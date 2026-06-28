namespace BuildingBlocks.Domain.Primitives;

/// <summary>
/// Lightweight result envelope for domain and application operations without throwing for expected failures.
/// </summary>
/// <typeparam name="T">Payload type on success.</typeparam>
public readonly struct Result<T> : IEquatable<Result<T>>
{
    private readonly T? _value;
    private readonly string? _error;

    private Result(bool isSuccess, T? value, string? error)
    {
        IsSuccess = isSuccess;
        _value = value;
        _error = error;
    }

    /// <summary>
    /// Indicates whether the operation completed successfully.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Indicates whether the operation failed.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Returns the value when <see cref="IsSuccess"/> is true; otherwise throws <see cref="InvalidOperationException"/>.
    /// </summary>
    public T Value =>
        IsSuccess
            ? _value!
            : throw new InvalidOperationException("Cannot access value on a failed result.");

    /// <summary>
    /// Returns the error message when <see cref="IsFailure"/> is true; otherwise throws <see cref="InvalidOperationException"/>.
    /// </summary>
    public string Error =>
        IsFailure
            ? _error!
            : throw new InvalidOperationException("Cannot access error on a successful result.");

    /// <summary>
    /// Creates a successful result with a payload.
    /// </summary>
    public static Result<T> Success(T value) => new(true, value, null);

    /// <summary>
    /// Creates a failed result with an explanatory error message.
    /// </summary>
    public static Result<T> Failure(string error) => new(false, default, error);

    /// <inheritdoc />
    public bool Equals(Result<T> other) => IsSuccess == other.IsSuccess && Equals(_value, other._value) && _error == other._error;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Result<T> other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(IsSuccess, _value, _error);

    /// <inheritdoc />
    public static bool operator ==(Result<T> left, Result<T> right) => left.Equals(right);

    /// <inheritdoc />
    public static bool operator !=(Result<T> left, Result<T> right) => !left.Equals(right);
}
