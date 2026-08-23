namespace CRN.ProductApi.Domain.Exceptions;

/// <summary>
/// Thrown when a requested entity does not exist. Caught by the global exception
/// middleware and translated into a 404 response.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with id '{key}' was not found.")
    {
    }
}
