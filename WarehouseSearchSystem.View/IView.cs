namespace WarehouseSearchSystem.View;

// Contract for any screen the user sees.
// Program.cs uses this interface, not the concrete ConsoleView.
public interface IView
{
    // Shows the program name, version, date, developer info and menu.
    void ShowWelcome();

    // Shows the list of commands.
    void ShowMenu();

    // Shows a short prompt and returns the text the user typed.
    string ReadInput();

    // Shows a result or message on the screen.
    void Show(string text);
}