public class SeekerEnemy : Enemy
{
    float _speed;

    public SeekerEnemy (float xPos, float yPos, float speed, Color color, int size) : base(xPos, yPos, color, size)
    {
        _speed = speed;
    }

    public override void Move()
    {
        
    }
}