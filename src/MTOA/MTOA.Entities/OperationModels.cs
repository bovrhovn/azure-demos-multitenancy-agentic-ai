namespace MTOA.Entities;

public abstract class DataOperation<T>
{
    public required T? Data { get; set; }
    public required string Message { get; set; }
}

public sealed class OperationStatus<T> : DataOperation<T>
{
    public required bool IsSuccess { get; set; }

    public static OperationStatus<T> Succeeded(T data, string message = "")
    {
        return new OperationStatus<T>
        {
            IsSuccess = true,
            Data = data,
            Message = message
        };
    }

    public static OperationStatus<T> Failed(T data, string message = "")
    {
        return new OperationStatus<T>
        {
            IsSuccess = false,
            Data = data,
            Message = message
        };
    }
}

public sealed class ReturnObject<T> : DataOperation<T>
{
    public required bool HasBeenFound { get; set; }

    public static ReturnObject<T> Found(T data, string message = "")
    {
        return new ReturnObject<T>
        {
            HasBeenFound = true,
            Data = data,
            Message = message
        };
    }
    
    public static ReturnObject<T> NotFound(string message = "")
    {
        return new ReturnObject<T>
        {
            HasBeenFound = false,
            Data = default,
            Message = message
        };
    }
}