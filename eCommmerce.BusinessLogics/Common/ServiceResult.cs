namespace eCommmerce.BusinessLogics.Common;

public class ServiceResult
{
    public bool IsSuccess { get; protected set; }
    public List<string> Errors { get; protected set; } = new();

    public static ServiceResult Success() => new() { IsSuccess = true };

    public static ServiceResult Failure(string error) =>
        new() { IsSuccess = false, Errors = new List<string> { error } };

    public static ServiceResult Failure(IEnumerable<string> errors) =>
        new() { IsSuccess = false, Errors = errors.ToList() };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private set; }

    public static ServiceResult<T> Success(T data) =>
        new() { IsSuccess = true, Data = data };

    public new static ServiceResult<T> Failure(string error) =>
        new() { IsSuccess = false, Errors = new List<string> { error } };

    public new static ServiceResult<T> Failure(IEnumerable<string> errors) =>
        new() { IsSuccess = false, Errors = errors.ToList() };
}
