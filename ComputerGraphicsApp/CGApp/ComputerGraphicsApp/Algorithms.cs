namespace ComputerGraphicsApp;

public record StepInfo(string Step, string X, string Y, string Extra);

public static class Algorithms
{
    // 1. DDA LINE
    public static List<StepInfo> DDA(int x1, int y1, int x2, int y2,
                                     out List<(int x, int y)> pixels)
    {
        var localPixels = new List<(int, int)>(); // استخدام متغير محلي
        var steps_list = new List<StepInfo>();

        int dx = x2 - x1;
        int dy = y2 - y1;
        int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));

        if (steps == 0)
        {
            localPixels.Add((x1, y1));
            pixels = localPixels; // إسناد القيمة للـ out في النهاية
            steps_list.Add(new StepInfo("0", x1.ToString(), y1.ToString(), "Single point"));
            return steps_list;
        }

        double xInc = (double)dx / steps;
        double yInc = (double)dy / steps;
        double x = x1;
        double y = y1;

        steps_list.Add(new StepInfo("Init", $"dx={dx}", $"dy={dy}", $"steps={steps}, xInc={xInc:F4}, yInc={yInc:F4}"));

        for (int i = 0; i <= steps; i++)
        {
            int px = (int)Math.Round(x);
            int py = (int)Math.Round(y);
            localPixels.Add((px, py));
            steps_list.Add(new StepInfo(i.ToString(), $"{x:F4} → {px}", $"{y:F4} → {py}", $"round(x)={px}, round(y)={py}"));
            x += xInc;
            y += yInc;
        }
        
        pixels = localPixels; // إسناد القيمة النهائية
        return steps_list;
    }

    // 2. BRESENHAM LINE
    public static List<StepInfo> BresenhamLine(int x1, int y1, int x2, int y2,
                                               out List<(int x, int y)> pixels)
    {
        var localPixels = new List<(int, int)>();
        var steps_list = new List<StepInfo>();

        int dx = Math.Abs(x2 - x1);
        int dy = Math.Abs(y2 - y1);
        int sx = x1 < x2 ? 1 : -1;
        int sy = y1 < y2 ? 1 : -1;

        int p = 2 * dy - dx;
        bool steep = dy > dx;

        if (steep)
        {
            (dx, dy) = (dy, dx);
            p = 2 * dy - dx;
        }

        steps_list.Add(new StepInfo("Init", $"dx={Math.Abs(x2-x1)}", $"dy={Math.Abs(y2-y1)}", $"steep={steep}, initial p={p}"));

        int cx = x1, cy = y1;
        localPixels.Add((cx, cy));
        steps_list.Add(new StepInfo("0", cx.ToString(), cy.ToString(), $"p={p} (initial point)"));

        for (int i = 1; i <= dx; i++)
        {
            if (steep)
            {
                cy += sy;
                if (p < 0) p += 2 * dy;
                else { cx += sx; p += 2 * (dy - dx); }
            }
            else
            {
                cx += sx;
                if (p < 0) p += 2 * dy;
                else { cy += sy; p += 2 * (dy - dx); }
            }
            localPixels.Add((cx, cy));
            steps_list.Add(new StepInfo(i.ToString(), cx.ToString(), cy.ToString(), $"p={p}"));
        }

        pixels = localPixels;
        return steps_list;
    }

    // 3. BRESENHAM CIRCLE - (تم حل مشكلة الـ Local Function هنا)
    public static List<StepInfo> BresenhamCircle(int cx, int cy, int r,
                                                  out List<(int x, int y)> pixels)
    {
        var localPixels = new List<(int, int)>(); 
        var steps_list = new List<StepInfo>();

        int x = 0;
        int y = r;
        int p = 3 - 2 * r;

        steps_list.Add(new StepInfo("Init", "x=0", $"y={r}", $"p = 3-2r = {p}"));

        // الـ Local Function بتستخدم localPixels دلوقتي فمفيش Error
        void Plot8(int px, int py)
        {
            localPixels.Add((cx + px, cy + py));
            localPixels.Add((cx - px, cy + py));
            localPixels.Add((cx + px, cy - py));
            localPixels.Add((cx - px, cy - py));
            localPixels.Add((cx + py, cy + px));
            localPixels.Add((cx - py, cy + px));
            localPixels.Add((cx + py, cy - px));
            localPixels.Add((cx - py, cy - px));
        }

        Plot8(x, y);
        steps_list.Add(new StepInfo("0", x.ToString(), y.ToString(), $"p={p}"));

        while (x < y)
        {
            x++;
            if (p < 0) p += 4 * x + 6;
            else { y--; p += 4 * (x - y) + 10; }
            Plot8(x, y);
            steps_list.Add(new StepInfo(x.ToString(), x.ToString(), y.ToString(), $"p={p}"));
        }

        pixels = localPixels;
        return steps_list;
    }

    // 4. MIDPOINT ELLIPSE - (تم حل مشكلة الـ Local Function هنا)
    public static List<StepInfo> MidpointEllipse(int cx, int cy, int rx, int ry,
                                                  out List<(int x, int y)> pixels)
    {
        var localPixels = new List<(int, int)>();
        var steps_list = new List<StepInfo>();

        long rx2 = (long)rx * rx;
        long ry2 = (long)ry * ry;

        void Plot4(int px, int py)
        {
            localPixels.Add((cx + px, cy + py));
            localPixels.Add((cx - px, cy + py));
            localPixels.Add((cx + px, cy - py));
            localPixels.Add((cx - px, cy - py));
        }

        int x = 0, y = ry;
        double p1 = ry2 - rx2 * ry + 0.25 * rx2;

        while (2 * ry2 * x < 2 * rx2 * y)
        {
            Plot4(x, y);
            steps_list.Add(new StepInfo($"R1-{x}", x.ToString(), y.ToString(), $"p1={p1:F2}"));
            x++;
            if (p1 < 0) p1 += 2 * ry2 * x + ry2;
            else { y--; p1 += 2 * ry2 * x - 2 * rx2 * y + ry2; }
        }

        double p2 = ry2 * (x + 0.5) * (x + 0.5) + rx2 * (y - 1) * (y - 1) - (double)rx2 * ry2;

        while (y >= 0)
        {
            Plot4(x, y);
            steps_list.Add(new StepInfo($"R2-{y}", x.ToString(), y.ToString(), $"p2={p2:F2}"));
            y--;
            if (p2 > 0) p2 -= 2 * rx2 * y + rx2;
            else { x++; p2 += 2 * ry2 * x - 2 * rx2 * y + rx2; }
        }

        pixels = localPixels;
        return steps_list;
    }

    // 5. TRANSFORMATIONS (تم تعديل الـ out بنفس الطريقة لضمان الاستقرار)
    public static List<StepInfo> Translation(List<(double x, double y)> pts, double tx, double ty, out List<(double x, double y)> result)
    {
        var localRes = new List<(double, double)>();
        var steps = new List<StepInfo>();
        foreach (var p in pts) { localRes.Add((p.x + tx, p.y + ty)); }
        result = localRes;
        return steps;
    }

    public static List<StepInfo> Rotation(List<(double x, double y)> pts, double angleDeg, out List<(double x, double y)> result)
    {
        var localRes = new List<(double, double)>();
        double rad = angleDeg * Math.PI / 180.0;
        double cosA = Math.Cos(rad), sinA = Math.Sin(rad);
        foreach (var p in pts) { localRes.Add((p.x * cosA - p.y * sinA, p.x * sinA + p.y * cosA)); }
        result = localRes;
        return new List<StepInfo>();
    }

    public static List<StepInfo> Scaling(List<(double x, double y)> pts, double sx, double sy, out List<(double x, double y)> result)
    {
        var localRes = new List<(double, double)>();
        foreach (var p in pts) { localRes.Add((p.x * sx, p.y * sy)); }
        result = localRes;
        return new List<StepInfo>();
    }

    public static List<StepInfo> Reflection(List<(double x, double y)> pts, string axis, out List<(double x, double y)> result)
    {
        var localRes = new List<(double, double)>();
        foreach (var p in pts)
        {
            double nx = p.x, ny = p.y;
            if (axis == "X") ny = -p.y;
            else if (axis == "Y") nx = -p.x;
            else if (axis == "Y=X") { nx = p.y; ny = p.x; }
            else if (axis == "Y=-X") { nx = -p.y; ny = -p.x; }
            else if (axis == "Origin") { nx = -p.x; ny = -p.y; }
            localRes.Add((nx, ny));
        }
        result = localRes;
        return new List<StepInfo>();
    }

    public static List<StepInfo> Shearing(List<(double x, double y)> pts, double shx, double shy, out List<(double x, double y)> result)
    {
        var localRes = new List<(double, double)>();
        foreach (var p in pts) { localRes.Add((p.x + shx * p.y, p.y + shy * p.x)); }
        result = localRes;
        return new List<StepInfo>();
    }
}
