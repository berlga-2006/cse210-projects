using System.Security.Cryptography;
using FinalProject;

public class Menu
{
    private Button _startButton = new Button();
    private Button _exitButton = new Button();
    private Form _form;

    public Menu(Form form)
    {
        _form = form;

        // Initialize Start Button

        // Initialize Exit Button

        _form.Controls.Add(_startButton);
        _form.Controls.Add(_exitButton);
    }

    public void ShowMenu()
    {
        
    }

    public void HideMenu()
    {
        
    }

    public void StartGame()
    {
        
    }

    public void ExitGame()
    {
        _form.Close();
    }

}