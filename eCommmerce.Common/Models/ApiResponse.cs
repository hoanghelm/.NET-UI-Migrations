namespace eCommmerce.Common.Models;

public class ApiResponse
{
    public bool Success { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse Ok() => new() { Success = true };
    public static ApiResponse Fail(params string[] errors) => new() { Success = false, Errors = errors.ToList() };
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }
    public PaginationMeta? Meta { get; set; }

    public static ApiResponse<T> Ok(T data, PaginationMeta? meta = null)
        => new() { Success = true, Data = data, Meta = meta };

    public new static ApiResponse<T> Fail(params string[] errors)
        => new() { Success = false, Errors = errors.ToList() };
}
