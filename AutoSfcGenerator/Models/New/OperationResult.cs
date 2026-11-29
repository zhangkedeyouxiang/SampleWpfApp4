using System;

namespace AutoSfcGenerator.Models;

public class OperationResult
{
    public bool IsSuccess { get; init; }
    public string? ErrorMessage { get; init; }
    
    // 成功快捷方法
    public static OperationResult Success() => new() { IsSuccess = true };
    // 失败快捷方法
    public static OperationResult Failure(string error) => new() { IsSuccess = false, ErrorMessage = error };
}

public class OperationResult<T> : OperationResult
{
    public T? Data { get; init; }

    public static OperationResult<T> Success(T data) => new() 
    { 
        IsSuccess = true, 
        Data = data 
    };

    public new static OperationResult<T> Failure(string error) => new() 
    { 
        IsSuccess = false, 
        ErrorMessage = error 
    };
}