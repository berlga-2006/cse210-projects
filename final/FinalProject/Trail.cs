public class Trail
{
    private float _xPos;
    private float _yPos;
    private int _size;
    Color _color;
    private int _disappearRate;

    public Trail(float xPos, float yPos, int size, Color color, int disappearRate)
    {
       _xPos = xPos;
       _yPos = yPos;
       _size = size;
       _color = color;
       _disappearRate = disappearRate; 
    }
}