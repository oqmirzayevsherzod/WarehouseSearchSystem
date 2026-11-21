using WarehouseSearchSystem.DAL.DAO;
using WarehouseSearchSystem.DAL.Sources;
using WarehouseSearchSystem.Service;
using WarehouseSearchSystem.Service.Services;
using WarehouseSearchSystem.View;

// Name of the data file. Keep the path that works now.
string dataFile = "Resources/products.csv";

// Build the layers from the bottom up.
var source = new ProductCsvSource(dataFile);
var daoFactory = new ProductDaoFactory(source);
var productService = new ProductService(daoFactory);
var controller = new WarehouseSearchSystem.Controller.Controller(productService);
IView view = new ConsoleView();

view.ShowWelcome();

// Keep reading commands until the user types exit.
while (true)
{
    string input = view.ReadInput();

    try
    {
        var request = controller.GetRequest(input);
        string result = controller.Execute(request);

        if (result == "exit")
        {
            view.Show("Goodbye.");
            break;
        }

        view.Show(result);
    }
    catch (ServiceException ex)
    {
        // Known error from the service layer. Show it and continue.
        view.Show("Error: " + ex.Message);
    }
    catch (Exception ex)
    {
        // Unexpected error. Show it, but do not close the program.
        view.Show("Unexpected error: " + ex.Message);
    }
}