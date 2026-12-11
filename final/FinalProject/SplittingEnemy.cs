

using FinalProject;

public class SplittingEnemy : Enemy
{
    List<Enemy> _enemies;
    bool _split;

    public SplittingEnemy(float xPos, float yPos, float speed, double direction, Color color, int size, List<Enemy> enemies, GameWindow gameWindow) : base(xPos, yPos, speed, direction, color, size, gameWindow)
    {
        _enemies = enemies;
        _split = false;
    }

    public override void Move(Size clientSize, int hudHeight, Player player)
    {
        // Move the enemy, if they would move off-screen, bounce.
        if (_xPos + _xVel < 0 && _xVel < 0)
        {
            _xPos = 0;
            _xVel *= -1;
            Split();
        }
        else if (_xPos + _xVel > clientSize.Width - _size && _xVel > 0)
        {
            _xPos = clientSize.Width - _size;
            _xVel *= -1;
            Split();
        }
        else
        {
            _xPos += _xVel;
        }
        
        if (_yPos + _yVel < hudHeight && _yVel < 0)
        {
            _yPos = hudHeight;
            _yVel *= -1;
            Split();
        }
        else if (_yPos + _yVel > clientSize.Height - _size && _yVel > 0)
        {
            _yPos = clientSize.Height - _size;
            _yVel *= -1;
            Split();
        }
        else
        {
            _yPos += _yVel;
        }
        LeaveTrail();
    }

    private void Split()
    {
        if (!_split && _gameWindow != null)
        {
            Random random = new Random();
            float speed = (float)Math.Sqrt(Math.Pow(_xVel, 2) + Math.Pow(_yVel, 2));
            double directionInRadians = Math.Atan2(_xVel, _yVel);
            double direction = directionInRadians * 180 / Math.PI + ((random.Next(1, 3) * 2 - 3) * 45);
            SplittingEnemy newEnemy = new SplittingEnemy(_xPos, _yPos, speed, direction, _color, _size, _enemies, _gameWindow);
            _enemies.Add(newEnemy);
            _split = true;
        }
    }
}