

public class Enemy
{
    protected float _xPos;
    protected float _yPos;
    protected float _xVel;
    protected float _yVel;
    protected Color _color;
    protected int _size;

    public Enemy(float xPos, float yPos, float speed, double direction, Color color, int size) 
    {
        _xPos = xPos;
        _yPos = yPos;
        _color = color;
        _size = size;
    }

    public Enemy(float xPos, float yPos, Color color, int size) 
    {
        _xPos = xPos;
        _yPos = yPos;
        _color = color;
        _size = size;
    }

    public virtual void Move()
    {
        _xPos += _xVel;
        _yPos += _yVel;
    }

    public bool DetectCollision(float playerXPos, float playerYPos, int playerSize)
    {
        // returns true if the player's hitbox is in an enemy's hitbox, false if not.
        return playerXPos + playerSize >= _xPos &&
            playerYPos + playerSize >= _yPos &&
            playerXPos <= _xPos + _size &&
            playerYPos <= _yPos + _size;
    }

    public void LeaveTrail()
    {
        
    }
}