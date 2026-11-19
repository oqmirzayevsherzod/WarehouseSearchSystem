using System;

namespace WarehouseSearchSystem.DAL;

// Used when reading or changing data fails.7
public class DaoException : Exception
{
    // Creates the exception with a message.
    public DaoException(string message) : base(message) { }

    // Creates the exception with a message and the original error (inner exception).
    public DaoException(string message, Exception innerException) : base(message, innerException) { }
}