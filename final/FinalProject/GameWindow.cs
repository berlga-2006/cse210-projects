using System.Drawing.Text;

namespace FinalProject;

public partial class GameWindow : Form
{

    System.Windows.Forms.Timer _gameLoopTimer = new System.Windows.Forms.Timer();

    List<Enemy> _enemies = new List<Enemy>();

    public GameWindow()
    {
        InitializeComponent();
        IntializePlayer();
        // Initialize Game Loop Timer
        _gameLoopTimer.Interval = 16;
        _gameLoopTimer.Tick += GameLoop;

        // Start Menu
        Menu menu = new Menu(this);
        menu.ShowMenu();

    }

    public void GameLoop(object? sender, EventArgs e)
    {
        
    }

    private static void IntializePlayer()
    {
        // Initialize Player
        const float PlayerSpeed = 10;
        Color PlayerColor = Color.Green;
        const int PlayerSize = 50;
        Player _player = new Player(PlayerSpeed, PlayerColor, PlayerSize);
    }

    public FontFamily[] GetFonts()
    {
        PrivateFontCollection pfc = new PrivateFontCollection();

        string commissionerFontPath = Path.Combine(AppContext.BaseDirectory, "Fonts", "Commissioner-Regular.ttf");
        string carterOneFontPath = Path.Combine(AppContext.BaseDirectory, "Fonts", "CarterOne-Regular.ttf");
        
        pfc.AddFontFile(commissionerFontPath);
        pfc.AddFontFile(carterOneFontPath);

        return pfc.Families;
    }

}
