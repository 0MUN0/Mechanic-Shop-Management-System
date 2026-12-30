namespace Domain.Common.Result
{
    public enum ErrorType
    {
        None = 0,
        Failure,
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden
    }
}
