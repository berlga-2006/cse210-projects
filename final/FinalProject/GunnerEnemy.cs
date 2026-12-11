using System.Windows;
using FinalProject;

public class GunnerEnemy : Enemy
{
    System.Windows.Forms.Timer shootTimer = new System.Windows.Forms.Timer();
    private float _projectileSpeed;
    Player _player;
    List<Enemy> _enemies;

    public GunnerEnemy(float xPos, float yPos, float speed, double direction, Color color, int size, float projectileSpeed, int shootInterval, Player player, List<Enemy> enemies, GameWindow gameWindow) : base(xPos, yPos, speed, direction, color, size, gameWindow)
    {
        _projectileSpeed = projectileSpeed;
        shootTimer.Interval = shootInterval;
        shootTimer.Tick += Shoot;
        shootTimer.Start();

        _player = player;
        _enemies = enemies;
        _gameWindow = gameWindow;
    }

    private void Shoot(object? sender, EventArgs e)
    {
        if (_gameWindow != null && _gameWindow.GetGameStatus())
        {
            (float, float) playerPosition = _player.GetPosition();
            float playerCenterX = playerPosition.Item1 + (_player.GetSize() / 2);
            float playerCenterY = playerPosition.Item2 + (_player.GetSize() / 2);
            float enemyCenterX = _xPos + (_size / 2);
            float enemyCenterY = _yPos + (_size / 2);

            float distX = playerCenterX - enemyCenterX;
            float distY = playerCenterY - enemyCenterY;

            double directionInRadians = Math.Atan2(distX, distY);
            double direction = directionInRadians * 180 / Math.PI;

            Bullet bullet = new Bullet(enemyCenterX, enemyCenterY, _projectileSpeed, direction, Color.Gold, _player.GetSize() / 2, _gameWindow);
            _enemies.Add(bullet);
        }
    }

    public void StopTimer()
    {
        shootTimer.Stop();
    }
}