public interface IResult<T>
{
    T Data { get; set; }
    bool IsError { get; }
    bool IsSuccess { get; set; }
    string Message { get; set; }

    static abstract Result<T> DeleteSuccess(string message = "Deleting Successful.");
    static abstract Result<T> NotFound(string message, T? data = default);
    static abstract Result<T> Success(T data, string message = "Success");
    static abstract Result<T> SystemError(string message, T? data = default);
    static abstract Result<T> ValidationError(string message, T? data = default);
    EnumRespType GetEnumRespType();
    bool IsNotFound();
    bool IsSystemError();
    bool IsValidationError();
}