using WarehouseSearchSystem.DAL;
using WarehouseSearchSystem.DAL.DAO;
using WarehouseSearchSystem.DAL.Sources;
using WarehouseSearchSystem.Service;
using WarehouseSearchSystem.Service.Services;
using WarehouseSearchSystem.View;

// Name of the data file. We will change it when we know the real file name.
string dataFile = "Resources/products.csv";

// Build the layers from the bottom up.
var source = new ProductCsvSource(dataFile);
var daoFactory = new ProductDaoFactory(source);
var productService = new ProductService(daoFactory);
var controller = new WarehouseSearchSystem.Controller.Controller(productService);
var view = new ConsoleView();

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
        // Show the error message and keep the program running.
        view.Show("Error: " + ex.Message);
    }
}