namespace CQRS.Sample.Application.Shared;

public class Either<TSuccess, TError>
{
    private readonly TSuccess _success;
    private readonly List<TSuccess> _successList;
    private readonly TError _error;
    
    public bool IsSuccess { get; }
    public bool IsError => !IsSuccess;

    private Either(TSuccess success)
    {
        _success = success;
        IsSuccess = true;
    }
    
    private Either(List<TSuccess> successList)
    {
        _successList = successList;
        IsSuccess = true;
    }

    private Either(TError error)
    {
        _error = error;
        IsSuccess = false;
    }
    
    public static implicit operator Either<TSuccess, TError>(TSuccess success) => new (success);
    public static implicit operator Either<List<TSuccess>, TError>(List<TSuccess> successList) => new Either<List<TSuccess>, TError>(successList);
    public static implicit operator Either<TSuccess, TError>(TError error) => new (error);

    public TResult Match<TResult>(
        Func<TSuccess, TResult> successFunc,
        Func<TError, TResult> errorFunc)
    {
        return IsSuccess ? successFunc(_success!) : errorFunc(_error!);
    }
}
