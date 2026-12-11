using System.Diagnostics;
using System.Drawing.Text;

namespace FinalProject;

public partial class GameWindow : Form
{

    const int HUDHeight = 0;

    private bool _inGame = false;
    private int _score = 0;
    private int _highScore = 0;

    private string _saveFile = "highscore.txt";

    System.Windows.Forms.Timer _gameLoopTimer = new System.Windows.Forms.Timer();
    System.Windows.Forms.Timer _enemySpawnTimer = new System.Windows.Forms.Timer();

    List<Enemy> _enemies = new List<Enemy>();
    List<Enemy> _pendingEnemies = new List<Enemy>();
    List<Trail> _trailList = new List<Trail>();

    Menu _menu;

    Panel _endScreen = new Panel();
    Label _gameOverLabel = new Label();
    Button _returnToMenuButton = new Button();
    Label _scoreLabel = new Label();
    Label _scoreHighestLabel = new Label();
    
    // Initialize Player
    const float PlayerSpeed = 10;
    Color PlayerColor = Color.Green;
    const int PlayerSize = 50;
    Player _player;
    HashSet<Keys> _pressedKeys = new HashSet<Keys>();

    public GameWindow()
    {
        InitializeComponent();

        // Enable double buffering to fix flickering
        DoubleBuffered = true;

        // This makes sure that this class is recieving user keyboard input
        KeyPreview = true;

        LoadScore();

        // Initialize the end screen
        _endScreen.Width = ClientSize.Width - 200;
        _endScreen.Height = ClientSize.Height - 200;
        _endScreen.Location = new Point((ClientSize.Width - _endScreen.Width) / 2, (ClientSize.Height - _endScreen.Height) / 2);
        _endScreen.BackColor = Color.FromArgb(30, 50, 70);
        _endScreen.BorderStyle = BorderStyle.Fixed3D;
        _endScreen.Visible = false;
        Controls.Add(_endScreen);

        _gameOverLabel.Text = "GAME OVER!";
        _gameOverLabel.ForeColor = Color.Red;
        _gameOverLabel.Font = new Font(GetFonts()[0], 48);
        _gameOverLabel.TextAlign = ContentAlignment.MiddleCenter;
        _gameOverLabel.Width = _endScreen.Width;
        _gameOverLabel.Height = 100;
        _endScreen.Controls.Add(_gameOverLabel);
        _gameOverLabel.Location = new Point(0, 50);

        _scoreLabel.Text = "Score: ";
        _scoreLabel.ForeColor = Color.White;
        _scoreLabel.Font = new Font(GetFonts()[1], 24);
        _scoreLabel.TextAlign = ContentAlignment.MiddleCenter;
        _scoreLabel.Width = _endScreen.Width / 2;
        _scoreLabel.Height = 100;
        _endScreen.Controls.Add(_scoreLabel);
        _scoreLabel.Location = new Point(0, 200);

        _scoreHighestLabel.Text = "High Score: ";
        _scoreHighestLabel.ForeColor = Color.White;
        _scoreHighestLabel.Font = new Font(GetFonts()[1], 24);
        _scoreHighestLabel.TextAlign = ContentAlignment.MiddleCenter;
        _scoreHighestLabel.Width = _endScreen.Width / 2;
        _scoreHighestLabel.Height = 100;
        _endScreen.Controls.Add(_scoreHighestLabel);
        _scoreHighestLabel.Location = new Point(_scoreLabel.Width, 200);

        _returnToMenuButton.Text = "Return to Menu";
        _returnToMenuButton.ForeColor = Color.White;
        _returnToMenuButton.BackColor = Color.FromArgb(150, 0, 0);
        _returnToMenuButton.Font = new Font(GetFonts()[1], 24);
        _returnToMenuButton.TextAlign = ContentAlignment.MiddleCenter;
        _returnToMenuButton.Width = _endScreen.Width - 100;
        _returnToMenuButton.Height = 100;
        _returnToMenuButton.Location = new Point((_endScreen.Width - _returnToMenuButton.Width) / 2, 350);
        _endScreen.Controls.Add(_returnToMenuButton);
        _returnToMenuButton.Click += ReturnToMenu;

        // Initialize Game Loop Timer
        _gameLoopTimer.Interval = 16;
        _gameLoopTimer.Tick += GameLoop;

        _enemySpawnTimer.Interval = 2000;
        _enemySpawnTimer.Tick += SpawnEnemy;

        // Set Keyboard Listeners
        KeyDown += GameWindow_KeyDown;
        KeyUp += GameWindow_KeyUp;

        // Start Menu
        _menu = new Menu(this);
        _menu.ShowMenu();

        _player = new Player((ClientSize.Width - PlayerSize) / 2, (ClientSize.Height - PlayerSize) / 2, PlayerSpeed, PlayerColor, PlayerSize);

        Paint += Render;
    }

    public void GameLoop(object? sender, EventArgs e)
    {
        _score += 10;
        // Clear the pending enemies
        foreach (Enemy enemy in _pendingEnemies)
        {
            _enemies.Add(enemy);
        }
        _pendingEnemies.Clear();

        // Detect user input to get direction of movement
        int xDirection = 0;
        int yDirection = 0;

        if (_pressedKeys.Contains(Keys.W))
        {
            yDirection -= 1;
        }
        if (_pressedKeys.Contains(Keys.S))
        {
            yDirection += 1;
        }
        if (_pressedKeys.Contains(Keys.A))
        {
            xDirection -= 1;
        }
        if (_pressedKeys.Contains(Keys.D))
        {
            xDirection += 1;
        }

        // Change player velocity based off of direction
        _player.ResetVel();
        if (yDirection == -1)
        {
            _player.ChangeYVel(Player.yDirection.Up);
        } 
        else if (yDirection == 1)
        {
            _player.ChangeYVel(Player.yDirection.Down);
        }
        if (xDirection == -1)
        {
            _player.ChangeXVel(Player.xDirection.Left);
        } 
        else if (xDirection == 1)
        {
            _player.ChangeXVel(Player.xDirection.Right);
        }

        // Move Player
        _player.Move(ClientSize, HUDHeight);

        // Move Enemies
        List<Enemy> bulletsToRemove = new List<Enemy>();
        foreach (Enemy enemy in _enemies)
        {
            enemy.Move(ClientSize, HUDHeight, _player);
            if (enemy is Bullet)
            {
                if (enemy.offScreen(ClientSize, HUDHeight))
                {
                    bulletsToRemove.Add(enemy);
                }
            }
        }
        foreach (Bullet bullet in bulletsToRemove)
        {
            _enemies.Remove(bullet);
        }

        // Trigger Redraw
        Invalidate();

        foreach (Enemy enemy in _enemies)
        {
            if (enemy.DetectCollision(_player.GetPosition().Item1, _player.GetPosition().Item2, _player.GetSize()))
            {
                EndGame();
            }
        }
    }

    public void StartGame(object? sender, EventArgs e)
    {
        _menu.HideMenu();

        ActiveControl = null;
        Focus();

        _score = 0;
        _player = new Player((ClientSize.Width - PlayerSize) / 2, (ClientSize.Height - PlayerSize) / 2, PlayerSpeed, PlayerColor, PlayerSize);
        _gameLoopTimer.Start();
        _enemySpawnTimer.Start();
        _inGame = true;
    }

    private void EndGame()
    {
        _gameLoopTimer.Stop();
        _enemySpawnTimer.Stop();
        UpdateScore();
        _endScreen.Visible = true;
    }

    private void ReturnToMenu(object? sender, EventArgs e)
    {
        foreach (Enemy enemy in _enemies)
        {
            if (enemy is GunnerEnemy)
            {
                GunnerEnemy gunnerEnemy = (GunnerEnemy)enemy;
                gunnerEnemy.StopTimer();
            }
        }
        _enemies.Clear();
        _pendingEnemies.Clear();
        _trailList.Clear();
        _inGame = false;
        Invalidate();
        _endScreen.Visible = false;
        _menu.ShowMenu();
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

    private void Render(object? sender, PaintEventArgs e)
    {
        if (_inGame)
        {
            List<Trail> pendingTrailRemoval = new List<Trail>();
            foreach (Trail trail in _trailList)
            {
                if (trail.GetOpacity() <= 0)
                {
                    pendingTrailRemoval.Add(trail);
                }
                else
                {
                    trail.Draw(sender, e);
                }
            }
            foreach (Trail trial in pendingTrailRemoval)
            {
                _trailList.Remove(trial);
            }

            foreach (Enemy enemy in _enemies)
            {
                enemy.Draw(sender, e);
            } 
            _player.Draw(sender, e);   
        }
    }

    private void UpdateScore()
    {
        if (_score > _highScore)
        {
            _highScore = _score;
            SaveScore();
        }
        _scoreLabel.Text = $"Score: {_score}";
        _scoreHighestLabel.Text = $"High Score: {_highScore}";
    }

    private void GameWindow_KeyDown(object? sender, KeyEventArgs e)
    {
        _pressedKeys.Add(e.KeyCode);
    }

    private void GameWindow_KeyUp(object? sender, KeyEventArgs e)
    {
        _pressedKeys.Remove(e.KeyCode);
    }

    private void SpawnEnemy(object? sender, EventArgs e)
    {
        Random random = new Random();
        float newXPos;
        float newYPos;
        float newSpeed;
        double newDirection;
        Color newColor;
        int newSize;
        // Select Enemy
        // Enemy types
        // Default - Basic
        // 0 - Fast
        // 1 - Big
        // 2 - Diagonal
        // 3 - Seeker
        // 4 - Gunner
        // 5 - Splitter
        int selectedEnemy = random.Next(0, 7);

        switch (selectedEnemy)
        {
            case 0:
                newColor = Color.Yellow;
                newSize = PlayerSize;
                newDirection = 0;
                newSpeed = PlayerSpeed;
                break;

            case 1:
                newColor = Color.Orange;
                newSize = PlayerSize * 2;
                newDirection = 0;
                newSpeed = PlayerSpeed / 4;
                break;

            case 2:
                newColor = Color.LightBlue;
                newSize = PlayerSize;
                int randDirection = random.Next(0, 2);
                if (randDirection == 0)
                {
                    newDirection = -45;
                } else
                {
                    newDirection = 45;
                }
                newSpeed = PlayerSpeed / 2;
                break;

            case 3:
                newColor = Color.Purple;
                newSize = PlayerSize;
                newDirection = 0;
                newSpeed = PlayerSpeed / 4;
                break;

            case 4:
                newColor = Color.Gold;
                newSize = PlayerSize;
                newDirection = 0;
                newSpeed = PlayerSpeed / 4;
                break;

            case 5:
                newColor = Color.Lime;
                newSize = PlayerSize;
                newDirection = 0;
                newSpeed = PlayerSpeed / 4;
                break;

            default: //Default is Basic Enemy
                newColor = Color.Red;
                newSize = PlayerSize;
                newDirection = 0;
                newSpeed = PlayerSpeed / 2;
                break;
        }

        // Randomize Spawn Location
        int coinFlip1 = random.Next(0, 2);
        int coinFlip2 = random.Next(0, 2);
        if (coinFlip1 == 1)
        {
            // Spawns on Left or Right
            // Random Y Value
            newYPos = (float)random.NextDouble() * (ClientSize.Height - newSize - HUDHeight) + HUDHeight;
            if (coinFlip2 == 1)
            {
                // Spawns on Left
                newXPos = -newSize;
                newDirection += 90;
            }
            else
            {
                // Spawns on Right
                newXPos = ClientSize.Width;
                newDirection += 270;
            }
        }
        else
        {
            // Spawns on Top or Bottom
            newXPos = (float)random.NextDouble() * (ClientSize.Width - newSize);
            if (coinFlip2 == 1)
            {
                // Spawns on Top
                newYPos = HUDHeight - newSize;
            }
            else
            {
                // Spawns on Bottom
                newYPos = ClientSize.Height;
                newDirection += 180;
            }
        }

        Enemy newEnemy;
        // Create Enemy Instance
        switch (selectedEnemy)
        {
            case 3:
                newEnemy = new SeekerEnemy(newXPos, newYPos, newSpeed, newColor, newSize, this);
                break;

            case 4:
                newEnemy = new GunnerEnemy(newXPos, newYPos, newSpeed, newDirection, newColor, newSize, PlayerSpeed, 2000, _player, _pendingEnemies, this);
                break;

            case 5:
                newEnemy = new SplittingEnemy(newXPos, newYPos, newSpeed, newDirection, newColor, newSize, _pendingEnemies, this);
                break;

            default: //Default is Basic Enemy
                newEnemy = new Enemy(newXPos, newYPos, newSpeed, newDirection, newColor, newSize, this);
                break;
        }

        // Add Enemy to List
        _enemies.Add(newEnemy);
    }

    public bool GetGameStatus()
    {
        return _inGame;
    }

    public List<Trail> GetTrailList()
    {
        return _trailList;
    }

    private void LoadScore()
    {
        if (File.Exists(_saveFile))
        {
            _highScore = int.Parse(System.IO.File.ReadAllText(_saveFile));
        }
    }

    private void SaveScore()
    {
        File.WriteAllText(_saveFile, $"{_highScore}");
    }

}
