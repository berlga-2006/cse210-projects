using System.Runtime.CompilerServices;
using FinalProject;

public class Bullet : Enemy
{
    public Bullet(float xPos, float yPos, float speed, double direction, Color color, int size, GameWindow gameWindow) : base(xPos, yPos, speed, direction, color, size, gameWindow)
    {
        
    }

    public override void Move(Size clientSize, int hudHeight, Player player)
    {
        _xPos += _xVel;
        _yPos += _yVel;
        LeaveTrail();
    }


}