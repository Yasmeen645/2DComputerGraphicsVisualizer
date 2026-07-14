namespace ComputerGraphicsApp;

// ═══════════════════════════════════════════════════════════════
//  CANVAS PANEL
//  Stores pixel data in a Bitmap and exposes SetPixel().
// ═══════════════════════════════════════════════════════════════
public class CanvasPanel : Panel
{
    private Bitmap _bmp;
    private readonly Color _bg = Color.FromArgb(15, 15, 30);
    private readonly Color _grid = Color.FromArgb(35, 35, 60);

    public int OriginX => Width  / 2;
    public int OriginY => Height / 2;

    public CanvasPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw  = true;
        _bmp = new Bitmap(1, 1);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        RecreateBuffer();
    }

    public void Clear()
    {
        RecreateBuffer();
        Invalidate();
    }

    public void SetPixel(int lx, int ly, Color c)
    {
        int px = OriginX + lx;
        int py = OriginY - ly;          
        if (px >= 0 && px < _bmp.Width && py >= 0 && py < _bmp.Height)
            _bmp.SetPixel(px, py, c);
    }

    public void SetPixelD(double lx, double ly, Color c)
        => SetPixel((int)Math.Round(lx), (int)Math.Round(ly), c);

    private void RecreateBuffer()
    {
        if (Width < 1 || Height < 1) return;
        _bmp = new Bitmap(Width, Height);
        using var g = Graphics.FromImage(_bmp);
        g.Clear(_bg);
        DrawGrid(g);
    }

    private void DrawGrid(Graphics g)
    {
        using var axisPen = new Pen(Color.FromArgb(150, 150, 150), 2); 
        using var gridPen = new Pen(Color.FromArgb(45, 45, 70), 1);
        int w = Width;
        int h = Height;
        int ox = OriginX;
        int oy = OriginY;

        for (int x = ox % 40; x < w; x += 40)
            g.DrawLine(gridPen, x, 0, x, h);
    
        for (int y = oy % 40; y < h; y += 40)
            g.DrawLine(gridPen, 0, y, w, y);

        g.DrawLine(axisPen, ox, 0, ox, h);
    

        g.DrawLine(axisPen, 0, oy, w, oy);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.DrawImageUnscaled(_bmp, 0, 0);
    }
}
