using System;
using WarehouseSearchSystem.DAL.DAO;
using WarehouseSearchSystem.DAL.Sources;
using WarehouseSearchSystem.Service;
using WarehouseSearchSystem.Service.Services;
using WarehouseSearchSystem.View;

// The default data file is CSV. A .json file can be given as the first argument.
string dataFile = args.Length > 0 ? args[0] : "Resources/products.csv";

// Choose the data reader by the file extension.
IProductDaoFactory daoFactory = dataFile.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
    ? new ProductJsonDaoFactory(dataFile)
    : new ProductDaoFactory(new ProductCsvSource(dataFile));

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