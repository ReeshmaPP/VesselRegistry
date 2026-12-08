// used when Referenced entity does not exist
namespace VesselRegistry.Exceptions;

public class EntityNotFoundException : KeyNotFoundException
{
    public EntityNotFoundException(string message)
        : base(message)
    {
    }

    public EntityNotFoundException(
        string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
