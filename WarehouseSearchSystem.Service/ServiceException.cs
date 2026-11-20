using System;

namespace WarehouseSearchSystem.Service;

// Used when a service operation fails.
// Controller and View catch this error, not the DAL errors.
public class ServiceException : Exception
{
    // Creates the exception with a message.
    public ServiceException(string message) : base(message) { }

    // Creates the exception with a message and the original error.
    public ServiceException(string message, Exception innerException) : base(message, innerException) { }
}