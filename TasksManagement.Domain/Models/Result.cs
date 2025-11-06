namespace TasksManagement.Domain.Models;
public class Result<TData> : Result
{
    public TData? Data { get; init; }
    public static Result<TData> Success(TData data)
    {
        return new Result<TData> 
        { 
            Data = data, 
            ErrorCode = ErrorCode.Success 
        };
    }

    public static Result<TData> Failure(string description, ErrorCode code)
    {
        return new Result<TData>
        {
            Data = default,
            ErrorDescription = description,
            ErrorCode = code
        };
    }
}

public class Result
{
    public ErrorCode ErrorCode { get; init; } = ErrorCode.Success;

    public string ErrorDescription { get; set; } = "";

     public static Result Failure(string description, ErrorCode code)
    {
        return new Result
        {
            ErrorDescription = description,
            ErrorCode = code
        };
    }
}