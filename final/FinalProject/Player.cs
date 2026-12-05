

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

    public Player(float speed, Color color, int size) 
    {
        _speed = speed;
        _color = color;
        _size = size;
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

    public void Move()
    {
        _xPos += _xVel;
        _yPos += _yVel;
    }

}