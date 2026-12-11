public class Trail
{
    private float _xPos;
    private float _yPos;
    private int _size;
    Color _color;
    private int _disappearRate;
    private int _opacity;

    public Trail(float xPos, float yPos, int size, Color color, int disappearRate)
    {
       _xPos = xPos;
       _yPos = yPos;
       _size = size;
       _color = color;
       _disappearRate = disappearRate; 
       _opacity = 100;
    }

    public void Draw(object? sender, PaintEventArgs e)
    {
        _opacity -= _disappearRate;
        Color alphaColor = Color.FromArgb(_opacity, _color);
        using (SolidBrush myBrush = new SolidBrush(alphaColor))
        {
            e.Graphics.FillRectangle(myBrush, _xPos, _yPos, _size, _size);
        }
    }

    public int GetOpacity()
    {
        return _opacity;
    }
}