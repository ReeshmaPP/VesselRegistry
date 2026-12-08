//used when Invalid CSV field or business rule
namespace VesselRegistry.Exceptions;

public class CsvValidationException : ArgumentException
{
    public CsvValidationException(string message)
        : base(message)
    {
    }

    public CsvValidationException(
        string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
