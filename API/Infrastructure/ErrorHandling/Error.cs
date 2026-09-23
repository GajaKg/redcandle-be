namespace API.Infrastructure.ErrorHandling
{
    public record Error(
        RecordErrorType Code,
        string Description
    );
}