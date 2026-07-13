namespace ComputerGraphicsApp;

// ═══════════════════════════════════════════════════════════════
//  CANVAS PANEL
//  Stores pixel data in a Bitmap and exposes SetPixel().
//  No built-in drawing primitives are used here.
// ═══════════════════════════════════════════════════════════════
public class CanvasPanel : Panel
{
    private Bitmap _bmp;
    private readonly Color _bg = Color.FromArgb(15, 15, 30);
    private readonly Color _grid = Color.FromArgb(35, 35, 60);

    // Logical coordinate centre (origin of our coordinate system)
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

    // Call once before drawing a new shape
    public void Clear()
    {
        RecreateBuffer();
        Invalidate();
    }

    // Plot one pixel in LOGICAL coordinates (origin = centre of canvas)
    public void SetPixel(int lx, int ly, Color c)
    {
        int px = OriginX + lx;
        int py = OriginY - ly;          // Y-axis points upward in logical space
        if (px >= 0 && px < _bmp.Width && py >= 0 && py < _bmp.Height)
            _bmp.SetPixel(px, py, c);
    }

    // Plot transformed (double) point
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
        // ألوان المحاور والشبكة
        using var axisPen = new Pen(Color.FromArgb(150, 150, 150), 2); // محور رئيسي واضح (رمادي فاتح)
        using var gridPen = new Pen(Color.FromArgb(45, 45, 70), 1);    // خطوط الشبكة الفرعية

        int w = Width;
        int h = Height;
        int ox = OriginX;
        int oy = OriginY;

        // 1. رسم خطوط الشبكة الفرعية (الاختياري)
        for (int x = ox % 40; x < w; x += 40) // كل 40 بكسل مثلاً
            g.DrawLine(gridPen, x, 0, x, h);
    
        for (int y = oy % 40; y < h; y += 40)
            g.DrawLine(gridPen, 0, y, w, y);

        // 2. رسم المحاور الرئيسية (الأربع أرباع)
        // المحور الرأسي (Y-Axis) في النص بالظبط
        g.DrawLine(axisPen, ox, 0, ox, h);
    
        // المحور الأفقي (X-Axis) في النص بالظبط
        g.DrawLine(axisPen, 0, oy, w, oy);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.DrawImageUnscaled(_bmp, 0, 0);
    }
}
