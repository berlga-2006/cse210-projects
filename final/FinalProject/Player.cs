

using System.Drawing;
using FinalProject;

public class Player
{
    private float _xPos;
    private float _yPos;
    private float _xVel;
    private float _yVel;
    private float _speed;
    private Color _color;
    private int _size;
    public enum xDirection
    {
        Left,
        Right
    }

    public enum yDirection
    {
        Up,
        Down
    }

    public Player(float xPos, float yPos, float speed, Color color, int size) 
    {
        _xPos = xPos;
        _yPos = yPos;
        _speed = speed;
        _color = color;
        _size = size;
    }

    public void ResetVel()
    {
        _xVel = 0;
        _yVel = 0;
    }

    public void ChangeXVel(xDirection direction)
    {
        if (direction == xDirection.Left)
        {
            _xVel -= _speed;
        }
        else if (direction == xDirection.Right)
        {
            _xVel += _speed;
        }
    }

    public void ChangeYVel(yDirection direction)
    {
        if (direction == yDirection.Up)
        {
            _yVel -= _speed;
        }
        else if (direction == yDirection.Down)
        {
            _yVel += _speed;
        }
    }

    public void Move(Size clientSize, int hudHeight)
    {
        // Move the player, but make sure they're within the games bounds
        if (_xPos + _xVel < 0)
        {
            _xPos = 0;
        }
        else if (_xPos + _xVel > clientSize.Width - _size)
        {
            _xPos = clientSize.Width - _size;
        }
        else
        {
            _xPos += _xVel;
        }
        
        if (_yPos + _yVel < hudHeight)
        {
            _yPos = hudHeight;
        }
        else if (_yPos + _yVel > clientSize.Height - _size)
        {
            _yPos = clientSize.Height - _size;
        }
        else
        {
            _yPos += _yVel;
        }
    }

    public void Draw(object? sender, PaintEventArgs e)
    {
        using (SolidBrush myBrush = new SolidBrush(_color))
        {
            e.Graphics.FillRectangle(myBrush, _xPos, _yPos, _size, _size);
        }
    }

    public (float, float) GetPosition()
    {
        return (_xPos, _yPos);
    }

    public int GetSize()
    {
        return _size;
    }

}