namespace HRPolicyAgent.Shared.Models;

/// <summary>
/// Represents the outcome of an operation that can either succeed with a value
/// or fail with an error message — without using exceptions for control flow.
/// </summary>
/// <typeparam name="T">The type of the success value.</typeparam>
public sealed class Result<T>
{
    /// <summary>The success value. Only valid when <see cref="IsSuccess"/> is <c>true</c>.</summary>
    public T? Value { get; }

    /// <summary>The error message. Only valid when <see cref="IsSuccess"/> is <c>false</c>.</summary>
    public string Error { get; }

    /// <summary>Whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Whether the operation failed.</summary>
    public bool IsFailure => !IsSuccess;

    private Result(T? value, string error, bool isSuccess)
    {
        Value = value;
        Error = error;
        IsSuccess = isSuccess;
    }

    /// <summary>Creates a successful result carrying <paramref name="value"/>.</summary>
    public static Result<T> Success(T value) => new(value, string.Empty, true);

    /// <summary>Creates a failed result with the given <paramref name="error"/> message.</summary>
    public static Result<T> Failure(string error) => new(default, error, false);

    /// <inheritdoc/>
    public override string ToString() =>
        IsSuccess ? $"Success({Value})" : $"Failure({Error})";
}
