namespace API.Infrastructure.ErrorHandling
{
    public enum RecordErrorType
    {
        NotFound, // 0
        Exists,
        Validation,
        ServerError
    }
}