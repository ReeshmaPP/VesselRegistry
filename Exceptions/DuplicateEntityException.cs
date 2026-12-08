//used when Duplicate ID, IMO or serial number
namespace VesselRegistry.Exceptions;

public class DuplicateEntityException : ArgumentException
{
    public DuplicateEntityException(string message)
        : base(message)
    {
    }

    public DuplicateEntityException(
        string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
