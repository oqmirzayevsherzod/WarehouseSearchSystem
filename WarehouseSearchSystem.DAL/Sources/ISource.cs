using WarehouseSearchSystem.Domain.Entities;

namespace WarehouseSearchSystem.DAL.Sources;

// A data source reads products from a file.
// T is the type of object this source produces (here, Product).
public interface ISource<out T>
{
    // Returns the path to the data file.
    string FilePath();

    // Turns one line of text from the file into a T object.
    T Parse(string line);
}