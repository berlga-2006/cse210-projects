

using FinalProject;

public class Enemy
{
    protected float _xPos;
    protected float _yPos;
    protected float _xVel;
    protected float _yVel;
    protected Color _color;
    protected int _size;
    protected GameWindow? _gameWindow;

    public Enemy(float xPos, float yPos, float speed, double direction, Color color, int size, GameWindow gameWindow) 
    {
        _xPos = xPos;
        _yPos = yPos;
        _color = color;
        _size = size;
        double directionInRadians = direction * Math.PI / 180;
        _xVel = (float)Math.Sin(directionInRadians) * speed;
        _yVel = (float)Math.Cos(directionInRadians) * speed;
        _gameWindow = gameWindow;
    }

    public Enemy(float xPos, float yPos, Color color, int size, GameWindow gameWindow) 
    {
        _xPos = xPos;
        _yPos = yPos;
        _color = color;
        _size = size;
        _gameWindow = gameWindow;
    }

    public virtual void Move(Size clientSize, int hudHeight, Player player)
    {
        // Move the enemy, if they would move off-screen, bounce.
        if (_xPos + _xVel < 0 && _xVel < 0)
        {
            _xPos = 0;
            _xVel *= -1;
        }
        else if (_xPos + _xVel > clientSize.Width - _size && _xVel > 0)
        {
            _xPos = clientSize.Width - _size;
            _xVel *= -1;
        }
        else
        {
            _xPos += _xVel;
        }
        
        if (_yPos + _yVel < hudHeight && _yVel < 0)
        {
            _yPos = hudHeight;
            _yVel *= -1;
        }
        else if (_yPos + _yVel > clientSize.Height - _size && _yVel > 0)
        {
            _yPos = clientSize.Height - _size;
            _yVel *= -1;
        }
        else
        {
            _yPos += _yVel;
        }
        LeaveTrail();
    }

    public bool DetectCollision(float playerXPos, float playerYPos, int playerSize)
    {
        // returns true if the player's hitbox is in an enemy's hitbox, false if not.
        return playerXPos + playerSize >= _xPos &&
            playerYPos + playerSize >= _yPos &&
            playerXPos <= _xPos + _size &&
            playerYPos <= _yPos + _size;
    }

    protected void LeaveTrail()
    {
        Trail newTrail = new Trail(_xPos, _yPos, _size, _color, 20);
        if (_gameWindow != null)
        {
            _gameWindow.GetTrailList().Add(newTrail);
        }     
    }

    public void Draw(object? sender, PaintEventArgs e)
    {
        using (SolidBrush myBrush = new SolidBrush(_color))
        {
            e.Graphics.FillRectangle(myBrush, _xPos, _yPos, _size, _size);
        }
    }

    public bool offScreen(Size clientSize, int hudHeight)
    {
        return _xPos - _size < 0 ||
            _xPos > clientSize.Width ||
            _yPos - _size < hudHeight ||
            _yPos > clientSize.Height;
    }
}