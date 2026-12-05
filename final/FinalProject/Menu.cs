using System.Security.Cryptography;
using FinalProject;

public class Menu
{
    private Button _startButton = new Button();
    private Button _exitButton = new Button();
    private Label _title = new Label();

    private List<Button> _menuButtonList = new List<Button>();

    Color StartButtonColor = Color.FromArgb(0, 150, 0);
    Color ExitButtonColor = Color.FromArgb(150, 0, 0);

    const int ButtonWidth = 600;
    const int ButtonHeight = 150;

    private GameWindow _form;

    public Menu(GameWindow form)
    {
        _form = form;

        _menuButtonList.Add(_startButton);
        _menuButtonList.Add(_exitButton);

        FontFamily[] fonts = form.GetFonts();
        Font ButtonFont = new Font(fonts[1], 24);
        Font TitleFont = new Font(fonts[0], 48);

        foreach (Button button in _menuButtonList)
        {
            button.Width = ButtonWidth;
            button.Height = ButtonHeight;
            button.Font = ButtonFont;
            button.ForeColor = Color.White;
            form.Controls.Add(button);
        }

        // Initialize Start Button
        _startButton.BackColor = StartButtonColor;
        _startButton.Text = "Start Game";
        _startButton.Location = new Point((form.ClientSize.Width - _startButton.Width) / 2, 250);
        _startButton.Click += StartGame;
        

        // Initialize Exit Button
        _exitButton.BackColor = ExitButtonColor;
        _exitButton.Text = "Exit Game";
        _exitButton.Location = new Point((form.ClientSize.Width - _exitButton.Width) / 2, 450);
        _exitButton.Click += ExitGame;

        // Initialize Game Label
        _title.Width = ButtonWidth;
        _title.Height = ButtonHeight;
        _title.Text = "O V E R L O A D";
        _title.Font = TitleFont;
        _title.ForeColor = Color.White;
        _title.Location = new Point((form.ClientSize.Width - _exitButton.Width) / 2, 50);
        _title.TextAlign = ContentAlignment.MiddleCenter;
        form.Controls.Add(_title);
    }

    public void ShowMenu()
    {
        foreach (Button button in _menuButtonList)
        {
            button.Visible = true;
        }
    }

    public void HideMenu()
    {
        foreach (Button button in _menuButtonList)
        {
            button.Visible = false;
        }
    }

    public void StartGame(object? sender, EventArgs e)
    {
        
    }

    public void ExitGame(object? sender, EventArgs e)
    {
        _form.Close();
    }

}