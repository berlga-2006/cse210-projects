using System.Security;
using System.Security.Cryptography.X509Certificates;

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

}
