using FinalProject;

public class SeekerEnemy : Enemy
{
    float _speed;

    public SeekerEnemy (float xPos, float yPos, float speed, Color color, int size, GameWindow gameWindow) : base(xPos, yPos, color, size, gameWindow)
    {
        _speed = speed;
    }

    public override void Move(Size clientSize, int hudHeight, Player player)
    {
        (float, float) playerPosition = player.GetPosition();
        float playerCenterX = playerPosition.Item1 + player.GetSize() / 2;
        float playerCenterY = playerPosition.Item2 + player.GetSize() / 2;
        float enemyCenterX = _xPos + _size / 2;
        float enemyCenterY = _yPos + _size / 2;

        float distX = playerCenterX - enemyCenterX;
        float distY = playerCenterY - enemyCenterY;

        float distHypotenuse = (float)Math.Sqrt(Math.Pow(distX, 2) + Math.Pow(distY, 2));
        float ratio = _speed / distHypotenuse;

        _xVel = distX * ratio;
        _yVel = distY * ratio;

        _xPos += _xVel;
        _yPos += _yVel;
        LeaveTrail();
    }
}