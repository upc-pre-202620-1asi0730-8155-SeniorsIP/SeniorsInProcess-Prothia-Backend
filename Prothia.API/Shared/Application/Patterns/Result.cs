namespace Prothia.API.Shared.Application.Patterns;

/// <summary>
///     Discriminated-union style result type representing either a <see cref="Success" /> value or a typed <see cref="Failure" /> error.
/// </summary>
/// <typeparam name="TValue">The value type produced on success.</typeparam>
/// <typeparam name="TError">The error type produced on failure.</typeparam>
public abstract record Result<TValue, TError>
{
    public sealed record Success(TValue Value) : Result<TValue, TError>;
    public sealed record Failure(TError Error) : Result<TValue, TError>;
    
    public bool IsSuccess => this is Success;
    public bool IsFailure => this is Failure;
    
    /// <summary>Transforms the inner value when successful, propagating the error unchanged on failure.</summary>
    public Result<TNext, TError> Map<TNext>(Func<TValue, TNext> onSuccess) => this switch
    {
        Success success => new Result<TNext, TError>.Success(onSuccess(success.Value)),
        Failure failure => new Result<TNext, TError>.Failure(failure.Error),
        _ => throw new InvalidOperationException("Invalid result state.")
    };

    /// <summary>Reduces both branches into a single value by invoking the matching callback.</summary>
    public TResult Fold<TResult>(Func<TValue, TResult> onSuccess, Func<TError, TResult> onFailure) => this switch
    {
        Success s => onSuccess(s.Value),
        Failure f => onFailure(f.Error),
        _ => throw new InvalidOperationException("Invalid result state.")
    };
    
    /// <summary>Executes a side-effect action for either the success or failure branch.</summary>
    public void Match(Action<TValue> onSuccess, Action<TError> onFailure)
    {
        switch (this)
        {
            case Success s:
                onSuccess(s.Value);
                break;
            case Failure f:
                onFailure(f.Error);
                break;
            default:
                throw new InvalidOperationException("Invalid result state.");
        }
    }
}