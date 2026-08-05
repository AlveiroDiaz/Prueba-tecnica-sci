namespace ProductsApi.Application.Common;

public enum ErrorType
{
    None,
    NotFound,
    Validation,
    ExternalServiceError,
    Unexpected
}
