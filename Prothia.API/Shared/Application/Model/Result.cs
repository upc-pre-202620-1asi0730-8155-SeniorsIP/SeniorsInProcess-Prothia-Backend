using DomainErrorModel = Prothia.API.Shared.Domain.Model.Errors.Error;

namespace Prothia.API.Shared.Application.Model;

/// <summary>
///     Generic Result class for Command Handlers in the Application Layer.
///     Wraps either a successful value or a domain/enum error without throwing exceptions for expected failures.
/// </summary>
/// <typeparam name="T">The type of the result value.</typeparam>
public class Result<T>
{
    protected Result(bool isSuccess, T? value, string message, Enum? errorEnum, DomainErrorModel? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Message = message;
        Error = errorEnum;
        // Ensure DomainError is always populated, falling back to None on success or a Failure built from the enum/message.
        DomainError = error ?? (isSuccess ? DomainErrorModel.None : DomainErrorModel.Failure(errorEnum?.ToString() ?? "Error", message));
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public string Message { get; }
    public Enum? Error { get; }
    public DomainErrorModel DomainError { get; }

    /// <summary>Creates a successful result carrying <paramref name="value" />.</summary>
    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, string.Empty, null, DomainErrorModel.None);
    }

    /// <summary>Creates a failed result from a bounded-context error enum and message.</summary>
    public static Result<T> Failure(Enum error, string message)
    {
        return new Result<T>(false, default, message, error, DomainErrorModel.Failure(error.ToString(), message));
    }

    /// <summary>Creates a failed result from a structured <see cref="DomainErrorModel" />.</summary>
    public static Result<T> Failure(DomainErrorModel error)
    {
        return new Result<T>(false, default, error.Message, null, error);
    }

    /// <summary>Creates a failed result pairing a structured <see cref="DomainErrorModel" /> with a legacy error enum.</summary>
    public static Result<T> Failure(DomainErrorModel error, Enum errorEnum)
    {
        return new Result<T>(false, default, error.Message, errorEnum, error);
    }

    /// <summary>Projects the result into a single return value depending on success or failure.</summary>
    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<DomainErrorModel, TResult> onFailure) =>
        IsSuccess ? onSuccess(Value!) : onFailure(DomainError);
}

/// <summary>
///     Non-generic Result class for Command Handlers that do not return a payload.
/// </summary>
public class Result : Result<object>
{
    private Result(bool isSuccess, string message, Enum? errorEnum, DomainErrorModel? error)
        : base(isSuccess, null, message, errorEnum, error)
    {
    }

    public static Result Success()
    {
        return new Result(true, string.Empty, null, DomainErrorModel.None);
    }

    public new static Result Failure(Enum error, string message)
    {
        return new Result(false, message, error, DomainErrorModel.Failure(error.ToString(), message));
    }

    public new static Result Failure(DomainErrorModel error)
    {
        return new Result(false, error.Message, null, error);
    }

    public new static Result Failure(DomainErrorModel error, Enum errorEnum)
    {
        return new Result(false, error.Message, errorEnum, error);
    }
}
