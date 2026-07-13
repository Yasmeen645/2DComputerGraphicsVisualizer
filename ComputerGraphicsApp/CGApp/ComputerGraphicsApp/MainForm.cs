namespace ComputerGraphicsApp;

// ═══════════════════════════════════════════════════════════════
//  MAIN FORM  – tabbed interface
// ═══════════════════════════════════════════════════════════════
public class MainForm : Form
{
    private static readonly Color ColDDA    = Color.FromArgb(100, 220, 255);
    private static readonly Color ColBres   = Color.FromArgb(255, 180,  80);
    private static readonly Color ColCirc   = Color.FromArgb(120, 255, 160);
    private static readonly Color ColEllip  = Color.FromArgb(255, 120, 200);
    private static readonly Color ColOrig   = Color.FromArgb(255, 220,  80);
    private static readonly Color ColTrans  = Color.FromArgb( 80, 220, 255);
    // متغير لحفظ آخر وضع للنقط المترسمة
    private List<(double x, double y)> _currentPoints = new List<(double x, double y)>();

    private readonly CanvasPanel _canvas = new();
    private readonly DataGridView _grid  = new();
    private readonly TabControl _tabs    = new();

    private readonly NumericUpDown _lx1 = MakeNum(-200, 200,   0);
    private readonly NumericUpDown _ly1 = MakeNum(-200, 200,   0);
    private readonly NumericUpDown _lx2 = MakeNum(-200, 200, 100);
    private readonly NumericUpDown _ly2 = MakeNum(-200, 200,  80);

    private readonly NumericUpDown _ccx = MakeNum(-200, 200,   0);
    private readonly NumericUpDown _ccy = MakeNum(-200, 200,   0);
    private readonly NumericUpDown _cr  = MakeNum(    1, 200,  70);

    private readonly NumericUpDown _ecx = MakeNum(-200, 200,   0);
    private readonly NumericUpDown _ecy = MakeNum(-200, 200,   0);
    private readonly NumericUpDown _erx = MakeNum(    1, 200, 100);
    private readonly NumericUpDown _ery = MakeNum(    1, 200,  60);

    private readonly TextBox   _tPoints = new() { Text = "0,0; 80,0; 80,60; 0,60", Width = 280 };
    private readonly ComboBox  _tType   = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly NumericUpDown _tp1 = MakeNum(-360, 360, 30, 1, 2);
    private readonly NumericUpDown _tp2 = MakeNum(-360, 360, 20, 1, 2);
    private readonly ComboBox  _tReflAxis = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 90 };
    private readonly Label _lp1 = new() { Text = "Param 1:", AutoSize = true };
    private readonly Label _lp2 = new() { Text = "Param 2:", AutoSize = true };

    public MainForm()
    {
        Text            = "Computer Graphics – Educational Tool";
        Size            = new Size(1300, 780);
        MinimumSize     = new Size(1000, 650);
        BackColor       = Color.FromArgb(18, 18, 35);
        ForeColor       = Color.White;
        Font            = new Font("Segoe UI", 9f);
        StartPosition   = FormStartPosition.CenterScreen;

        BuildUI();
        SeedTransformCombo();
    }

    private void BuildUI()
    {
        var split = new SplitContainer
        {
            Dock              = DockStyle.Fill,
            SplitterDistance  = 390,
            FixedPanel        = FixedPanel.Panel1,
            BackColor         = Color.FromArgb(28, 28, 50)
        };
        Controls.Add(split);

        _tabs.Dock      = DockStyle.Fill;
        _tabs.BackColor = Color.FromArgb(28, 28, 50);
        StyleTabs(_tabs);
        split.Panel1.Controls.Add(_tabs);

        _tabs.TabPages.Add(BuildLineTab());
        _tabs.TabPages.Add(BuildCircleTab());
        _tabs.TabPages.Add(BuildEllipseTab());
        _tabs.TabPages.Add(BuildTransformTab());

        var rightSplit = new SplitContainer
        {
            Dock             = DockStyle.Fill,
            Orientation      = Orientation.Horizontal,
            SplitterDistance = 440,
            BackColor        = Color.FromArgb(10, 10, 20)
        };
        split.Panel2.Controls.Add(rightSplit);

        _canvas.Dock      = DockStyle.Fill;
        _canvas.BackColor = Color.FromArgb(10, 10, 20);
        rightSplit.Panel1.Controls.Add(_canvas);

        var gridHeader = new Label
        {
            Text      = "STEP-BY-STEP RESULTS",
            Dock      = DockStyle.Top,
            Height    = 26,
            ForeColor = Color.FromArgb(140, 180, 255),
            Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding   = new Padding(6, 0, 0, 0),
            BackColor = Color.FromArgb(22, 22, 44)
        };
        rightSplit.Panel2.Controls.Add(gridHeader);

        BuildGrid();
        _grid.Dock = DockStyle.Fill;
        rightSplit.Panel2.Controls.Add(_grid);
    }

    private void BuildGrid()
    {
        _grid.BackgroundColor  = Color.FromArgb(14, 14, 26);
        _grid.GridColor        = Color.FromArgb(45, 45, 80);
        _grid.ForeColor        = Color.FromArgb(210, 210, 240);
        _grid.Font             = new Font("Consolas", 8.5f);
        _grid.RowHeadersVisible        = false;
        _grid.AllowUserToAddRows       = false;
        _grid.AllowUserToDeleteRows    = false;
        _grid.ReadOnly                 = true;
        _grid.SelectionMode            = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode      = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        _grid.ColumnHeadersHeight      = 26;
        _grid.ColumnHeadersDefaultCellStyle.BackColor  = Color.FromArgb(35, 35, 65);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor  = Color.FromArgb(150, 200, 255);
        _grid.ColumnHeadersDefaultCellStyle.Font       = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        _grid.DefaultCellStyle.BackColor               = Color.FromArgb(18, 18, 34);
        _grid.DefaultCellStyle.SelectionBackColor      = Color.FromArgb(55, 55, 100);
        _grid.AlternatingRowsDefaultCellStyle.BackColor= Color.FromArgb(22, 22, 42);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Step",  HeaderText = "Step"  });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "X",     HeaderText = "X"     });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Y",     HeaderText = "Y"     });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Extra", HeaderText = "Details / Decision Param" });
        _grid.Columns["Step"]!.FillWeight  = 12;
        _grid.Columns["X"]!.FillWeight     = 20;
        _grid.Columns["Y"]!.FillWeight     = 20;
        _grid.Columns["Extra"]!.FillWeight = 48;
    }

    private TabPage BuildLineTab()
    {
        var page = MakePage("  Lines  ");
        var panel = MakeScrollPanel();
        page.Controls.Add(panel);

        int y = 10;
        AddSectionLabel(panel, "LINE COORDINATES", ref y);
        AddRow(panel, "X1:", _lx1, "Y1:", _ly1, ref y);
        AddRow(panel, "X2:", _lx2, "Y2:", _ly2, ref y);

        y += 6;
        AddSectionLabel(panel, "ALGORITHMS", ref y);

        var btnDDA = MakeButton("▶  Draw Line (DDA)", ColDDA);
        btnDDA.SetBounds(10, y, 170, 36); y += 44;
        btnDDA.Click += (_, _) => RunDDA();
        panel.Controls.Add(btnDDA);

        var btnBres = MakeButton("▶  Draw Line (Bresenham)", ColBres);
        btnBres.SetBounds(10, y, 170, 36); y += 44;
        btnBres.Click += (_, _) => RunBresenhamLine();
        panel.Controls.Add(btnBres);

        var btnBoth = MakeButton("▶  Draw Both (compare)", Color.FromArgb(200, 180, 255));
        btnBoth.SetBounds(10, y, 170, 36); y += 44;
        btnBoth.Click += (_, _) => { RunDDA(); RunBresenhamLine(); };
        panel.Controls.Add(btnBoth);

        AddClearButton(panel, ref y);
        AddLegend(panel, new[] { ("DDA", ColDDA), ("Bresenham", ColBres) }, ref y);

        return page;
    }

    private TabPage BuildCircleTab()
    {
        var page = MakePage("  Circle  ");
        var panel = MakeScrollPanel();
        page.Controls.Add(panel);

        int y = 10;
        AddSectionLabel(panel, "CIRCLE PARAMETERS", ref y);
        AddRow(panel, "Cx:", _ccx, "Cy:", _ccy, ref y);

        var lbR = new Label { Text = "Radius:", AutoSize = true, ForeColor = Color.FromArgb(160, 180, 220) };
        lbR.SetBounds(10, y + 2, 60, 20);
        _cr.SetBounds(75, y, 80, 24); y += 32;
        panel.Controls.AddRange(new Control[] { lbR, _cr });

        y += 6;
        AddSectionLabel(panel, "ALGORITHM", ref y);

        var btn = MakeButton("▶  Draw Circle (Bresenham)", ColCirc);
        btn.SetBounds(10, y, 190, 36); y += 44;
        btn.Click += (_, _) => RunBresenhamCircle();
        panel.Controls.Add(btn);

        AddClearButton(panel, ref y);
        return page;
    }

    private TabPage BuildEllipseTab()
    {
        var page = MakePage("  Ellipse  ");
        var panel = MakeScrollPanel();
        page.Controls.Add(panel);

        int y = 10;
        AddSectionLabel(panel, "ELLIPSE PARAMETERS", ref y);
        AddRow(panel, "Cx:", _ecx, "Cy:", _ecy, ref y);
        AddRow(panel, "Rx:", _erx, "Ry:", _ery, ref y);

        y += 6;
        AddSectionLabel(panel, "ALGORITHM", ref y);

        var btn = MakeButton("▶  Draw Ellipse (Midpoint)", ColEllip);
        btn.SetBounds(10, y, 200, 36); y += 44;
        btn.Click += (_, _) => RunMidpointEllipse();
        panel.Controls.Add(btn);

        AddClearButton(panel, ref y);
        return page;
    }

    private TabPage BuildTransformTab()
    {
        var page = MakePage("  Transform  ");
        var panel = MakeScrollPanel();
        page.Controls.Add(panel);

        int y = 10;
        AddSectionLabel(panel, "INPUT POINTS  (x,y; x,y; …)", ref y);

        _tPoints.SetBounds(10, y, 340, 24);
        _tPoints.BackColor = Color.FromArgb(30, 30, 55);
        _tPoints.ForeColor = Color.White;
        _tPoints.BorderStyle = BorderStyle.FixedSingle;
        panel.Controls.Add(_tPoints); y += 34;

        AddSectionLabel(panel, "TRANSFORMATION TYPE", ref y);
        _tType.SetBounds(10, y, 200, 24);
        StyleCombo(_tType);
        panel.Controls.Add(_tType); y += 34;

        var lbAxis = new Label { Text = "Axis:", AutoSize = true, ForeColor = Color.FromArgb(160, 180, 220) };
        _tReflAxis.Items.Clear();
        _tReflAxis.Items.AddRange(new object[] { "X", "Y", "Y=X", "Y=-X", "Origin" });
        _tReflAxis.SelectedIndex = 0;
        StyleCombo(_tReflAxis);
        
        var reflRow = new Panel { BackColor = Color.Transparent, Visible = false };
        reflRow.SetBounds(10, y, 300, 30);
        lbAxis.Location = new Point(0, 5);
        _tReflAxis.Location = new Point(60, 0);
        reflRow.Controls.Add(lbAxis);
        reflRow.Controls.Add(_tReflAxis);
        panel.Controls.Add(reflRow); y += 34;
        
        var paramsRow = new Panel { BackColor = Color.Transparent, Visible = true };
        paramsRow.SetBounds(10, y, 300, 70);
    
        _lp1.Location = new Point(0, 5);
        _tp1.Location = new Point(80, 0);
        _lp2.Location = new Point(0, 35);
        _tp2.Location = new Point(80, 30);
    
        paramsRow.Controls.AddRange(new Control[] { _lp1, _tp1, _lp2, _tp2 });
        panel.Controls.Add(paramsRow);
    
        y += 80; // دلوقتي نزود الـ y عشان الزرار يترسم تحتهم كلهم

        _lp1.SetBounds(10, y + 3, 70, 20);
        _lp1.ForeColor = Color.FromArgb(160, 180, 220);
        _tp1.SetBounds(85, y, 80, 24); y += 32;
        _lp2.SetBounds(10, y + 3, 70, 20);
        _lp2.ForeColor = Color.FromArgb(160, 180, 220);
        _tp2.SetBounds(85, y, 80, 24); y += 36;
        panel.Controls.AddRange(new Control[] { _lp1, _tp1, _lp2, _tp2 });

        _tType.SelectedIndexChanged += (_, _) =>
        {
            string selected = _tType.SelectedItem?.ToString() ?? "";
            bool isReflection = selected == "Reflection";
        
            reflRow.Visible = isReflection;     // يظهر بس في الـ Reflection
            paramsRow.Visible = !isReflection; // يظهر في كل حاجة ماعدا الـ Reflection
        
            UpdateTransformParams();
            
        };

        var btnApply = MakeButton("▶  Apply Transformation", ColTrans);
        btnApply.SetBounds(10, y, 220, 36); y += 44;
        btnApply.Click += (_, _) => RunTransformation(reflRow.Visible ? _tReflAxis.SelectedItem?.ToString() ?? "X" : null);
        panel.Controls.Add(btnApply);

        AddClearButton(panel, ref y);
        AddLegend(panel, new[] { ("Original", ColOrig), ("Transformed", ColTrans) }, ref y);

        return page;
    }

    private void SeedTransformCombo()
    {
        _tType.Items.AddRange(new object[] { "Translation", "Rotation", "Scaling", "Reflection", "Shearing" });
        _tType.SelectedIndex = 0;
        UpdateTransformParams();
    }

    private void UpdateTransformParams()
    {
        switch (_tType.SelectedItem?.ToString())
        {
            case "Translation":
                _lp1.Text = "tx:";  _lp2.Text = "ty:";
                _tp1.Value = 30;    _tp2.Value = 20;
                _lp1.Visible = _tp1.Visible = _lp2.Visible = _tp2.Visible = true;
                break;
            case "Rotation":
                _lp1.Text = "Angle°:"; _lp2.Visible = _tp2.Visible = false;
                _tp1.Value = 45;
                _lp1.Visible = _tp1.Visible = true;
                break;
            case "Scaling":
                _lp1.Text = "sx:";  _lp2.Text = "sy:";
                _tp1.Value = 2;     _tp2.Value = 2;
                _lp1.Visible = _tp1.Visible = _lp2.Visible = _tp2.Visible = true;
                break;
            case "Reflection":
                _lp1.Visible = _tp1.Visible = _lp2.Visible = _tp2.Visible = false;
                break;
            case "Shearing":
                _lp1.Text = "shx:"; _lp2.Text = "shy:";
                _tp1.Value = 1;     _tp2.Value = 0;
                _lp1.Visible = _tp1.Visible = _lp2.Visible = _tp2.Visible = true;
                break;
        }
    }

    private void RunDDA()
    {
        var steps = Algorithms.DDA((int)_lx1.Value, (int)_ly1.Value, (int)_lx2.Value, (int)_ly2.Value, out var pixels);
        foreach (var (x, y) in pixels) _canvas.SetPixel(x, y, ColDDA);
        _canvas.Invalidate();
        PopulateGrid(steps, "DDA Line Drawing");
    }

    private void RunBresenhamLine()
    {
        var steps = Algorithms.BresenhamLine((int)_lx1.Value, (int)_ly1.Value, (int)_lx2.Value, (int)_ly2.Value, out var pixels);
        foreach (var (x, y) in pixels) _canvas.SetPixel(x, y, ColBres);
        _canvas.Invalidate();
        PopulateGrid(steps, "Bresenham Line Drawing");
    }

    private void RunBresenhamCircle()
    {
        
        var steps = Algorithms.BresenhamCircle((int)_ccx.Value, (int)_ccy.Value, (int)_cr.Value, out var pixels);
        foreach (var (x, y) in pixels) _canvas.SetPixel(x, y, ColCirc);
        _canvas.Invalidate();
        PopulateGrid(steps, "Bresenham Circle Drawing");
    }

    private void RunMidpointEllipse()
    {
        
        var steps = Algorithms.MidpointEllipse((int)_ecx.Value, (int)_ecy.Value, (int)_erx.Value, (int)_ery.Value, out var pixels);
        foreach (var (x, y) in pixels) _canvas.SetPixel(x, y, ColEllip);
        _canvas.Invalidate();
        PopulateGrid(steps, "Midpoint Ellipse Drawing");
    }

private void RunTransformation(string? reflAxis)
{
    // 1. قراءة النقط المدخلة حالياً في الـ TextBox
    var inputPts = ParsePoints(_tPoints.Text);
    if (inputPts.Count == 0) { MessageBox.Show("Please enter points first!"); return; }

    // 2. رسم الشكل "الأصلي" باللون الأصفر (دايماً هنرسم اللي مكتوب في الـ TextBox دلوقتي)
    DrawPolyline(inputPts, ColOrig);
    foreach (var p in inputPts) 
        DrawThickPixel(_canvas, (int)Math.Round(p.x), (int)Math.Round(p.y), ColOrig, 3);

    // 3. تحديد النقط اللي هنطبق عليها التحويل (الذاكرة _currentPoints)
    if (_currentPoints.Count == 0 || !ArePointsEqual(inputPts, _currentPoints))
    {
        _currentPoints = new List<(double x, double y)>(inputPts);
    }

    List<StepInfo> steps;
    List<(double x, double y)> result;
    string label = _tType.SelectedItem?.ToString() ?? "Transform";

    // 4. تنفيذ التحويل على آخر وضع وصلنا له (_currentPoints)
    switch (label)
    {
        case "Translation": steps = Algorithms.Translation(_currentPoints, (double)_tp1.Value, (double)_tp2.Value, out result); break;
        case "Rotation":    steps = Algorithms.Rotation(_currentPoints, (double)_tp1.Value, out result); break;
        case "Scaling":     steps = Algorithms.Scaling(_currentPoints, (double)_tp1.Value, (double)_tp2.Value, out result); break;
        case "Reflection":  steps = Algorithms.Reflection(_currentPoints, reflAxis ?? "X", out result); break;
        case "Shearing":    steps = Algorithms.Shearing(_currentPoints, (double)_tp1.Value, (double)_tp2.Value, out result); break;
        default: return;
    }

    // 5. تحديث الذاكرة بالنتيجة الجديدة
    _currentPoints = result;

    // 6. تحديث الـ TextBox (مسح القديم تماماً ووضع الجديد فقط)
    _tPoints.Clear(); // تأكيد مسح المربع
    _tPoints.Text = string.Join("; ", _currentPoints.Select(p => $"{p.x:F1},{p.y:F1}"));

    // 7. رسم الشكل "المحول" باللون الأزرق
    DrawPolyline(_currentPoints, ColTrans);
    foreach (var p in _currentPoints) 
        DrawThickPixel(_canvas, (int)Math.Round(p.x), (int)Math.Round(p.y), ColTrans, 3);

    _canvas.Invalidate();
    PopulateGrid(steps, label + " (Composite Step)");
}

// ضيفي الميثود دي عشان تضيع رسالة الـ Cannot resolve symbol
private bool ArePointsEqual(List<(double x, double y)> list1, List<(double x, double y)> list2)
{
    // لو عدد النقط مختلف يبقى أكيد مش زي بعض
    if (list1.Count != list2.Count) return false;

    for (int i = 0; i < list1.Count; i++)
    {
        // بنقارن الفرق بين الإحداثيات لو أكبر من 0.1 يبقى النقط اتغيرت
        if (Math.Abs(list1[i].x - list2[i].x) > 0.1 || Math.Abs(list1[i].y - list2[i].y) > 0.1)
            return false;
    }
    return true;
}
    private void PopulateGrid(List<StepInfo> steps, string title)
    {
        _grid.Rows.Clear();
        foreach (var s in steps) _grid.Rows.Add(s.Step, s.X, s.Y, s.Extra);
        if (_grid.Rows.Count > 0) _grid.FirstDisplayedScrollingRowIndex = 0;
        Text = $"CG Educational Tool  |  {title}  ({steps.Count} steps)";
    }

    private void DrawThickPixel(CanvasPanel canvas, int lx, int ly, Color c, int size)
    {
        for (int dx = -size/2; dx <= size/2; dx++)
            for (int dy = -size/2; dy <= size/2; dy++)
                canvas.SetPixel(lx + dx, ly + dy, c);
    }

    private void DrawPolyline(List<(double x, double y)> pts, Color c)
    {
        for (int i = 0; i < pts.Count - 1; i++)
        {
            Algorithms.BresenhamLine((int)pts[i].x, (int)pts[i].y, (int)pts[i+1].x, (int)pts[i+1].y, out var seg);
            foreach (var p in seg) _canvas.SetPixel(p.x, p.y, c);
        }
        if (pts.Count > 2)
        {
            Algorithms.BresenhamLine((int)pts[^1].x, (int)pts[^1].y, (int)pts[0].x, (int)pts[0].y, out var seg);
            foreach (var p in seg) _canvas.SetPixel(p.x, p.y, c);
        }
    }

    private static List<(double x, double y)> ParsePoints(string s)
    {
        var result = new List<(double, double)>();
        foreach (var token in s.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = token.Trim().Split(',');
            if (parts.Length == 2 && double.TryParse(parts[0].Trim(), out double x) && double.TryParse(parts[1].Trim(), out double y))
                result.Add((x, y));
        }
        return result;
    }

    private static NumericUpDown MakeNum(int min, int max, int val, int inc = 1, int dec = 0)
    {
        return new NumericUpDown { Minimum = min, Maximum = max, Value = val, Increment = inc, DecimalPlaces = dec, Width = 70, BackColor = Color.FromArgb(30, 30, 55), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
    }

    private static Button MakeButton(string text, Color accent)
    {
        var btn = new Button { Text = text, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(30, 30, 58), ForeColor = accent, Font = new Font("Segoe UI", 9f, FontStyle.Bold), Cursor = Cursors.Hand, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(6, 0, 0, 0) };
        btn.FlatAppearance.BorderColor = accent;
        btn.FlatAppearance.BorderSize = 1;
        btn.MouseEnter += (_, _) => { btn.BackColor = Color.FromArgb(50, 50, 90); };
        btn.MouseLeave += (_, _) => { btn.BackColor = Color.FromArgb(30, 30, 58); };
        return btn;
    }

    private static Panel MakeScrollPanel() => new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(22, 22, 42), Padding = new Padding(4) };
    private static TabPage MakePage(string title) => new TabPage { Text = title, BackColor = Color.FromArgb(22, 22, 42), ForeColor = Color.White };

    private static void StyleTabs(TabControl tc)
    {
        tc.DrawMode = TabDrawMode.OwnerDrawFixed;
        tc.ItemSize = new Size(95, 30);
        tc.DrawItem += (s, e) => {
            var tab = ((TabControl)s!).TabPages[e.Index];
            bool sel = e.Index == ((TabControl)s).SelectedIndex;
            e.Graphics.FillRectangle(new SolidBrush(sel ? Color.FromArgb(40, 40, 75) : Color.FromArgb(25, 25, 48)), e.Bounds);
            e.Graphics.DrawString(tab.Text, new Font("Segoe UI", 9f, FontStyle.Bold), new SolidBrush(sel ? Color.FromArgb(130, 190, 255) : Color.FromArgb(130, 130, 170)), e.Bounds, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
        };
    }

    private static void StyleCombo(ComboBox cb) { cb.BackColor = Color.FromArgb(30, 30, 55); cb.ForeColor = Color.White; cb.FlatStyle = FlatStyle.Flat; }

    private static void AddSectionLabel(Panel p, string text, ref int y)
    {
        var lbl = new Label { Text = text, AutoSize = false, Width = 350, Height = 20, ForeColor = Color.FromArgb(100, 160, 255), Font = new Font("Segoe UI", 8f, FontStyle.Bold) };
        lbl.SetBounds(6, y, 350, 20);
        y += 22;
        p.Controls.Add(lbl);
    }

    private static void AddRow(Panel p, string l1, Control c1, string l2, Control c2, ref int y)
    {
        var lb1 = new Label { Text = l1, AutoSize = true, ForeColor = Color.FromArgb(160, 180, 220) };
        lb1.SetBounds(10, y + 3, 28, 20);
        c1.SetBounds(38, y, c1.Width, 24);
        var lb2 = new Label { Text = l2, AutoSize = true, ForeColor = Color.FromArgb(160, 180, 220) };
        lb2.SetBounds(120, y + 3, 28, 20);
        c2.SetBounds(148, y, c2.Width, 24);
        p.Controls.AddRange(new Control[] { lb1, c1, lb2, c2 });
        y += 32;
    }

    private void AddClearButton(Panel p, ref int y)
    {
        var btn = MakeButton("✕  Clear Canvas", Color.FromArgb(200, 90, 90));
        btn.SetBounds(10, y, 150, 30); y += 40;
        btn.Click += (_, _) => { 
            _canvas.Clear(); 
            _grid.Rows.Clear(); 
            _currentPoints.Clear(); 
        };
        p.Controls.Add(btn);
    }

    private static void AddLegend(Panel p, (string label, Color col)[] items, ref int y)
    {
        y += 4;
        var hdr = new Label { Text = "Legend:", AutoSize = true, ForeColor = Color.FromArgb(130, 130, 180), Font = new Font("Segoe UI", 8f, FontStyle.Italic) };
        hdr.SetBounds(10, y, 80, 18); y += 22;
        p.Controls.Add(hdr);
        foreach (var (label, col) in items)
        {
            var dot = new Panel { BackColor = col, Size = new Size(10, 10) };
            dot.SetBounds(14, y + 3, 10, 10);
            var lbl = new Label { Text = label, AutoSize = true, ForeColor = col, Font = new Font("Segoe UI", 8.5f) };
            lbl.SetBounds(30, y, 120, 18); y += 20;
            p.Controls.AddRange(new Control[] { dot, lbl });
        }
    }
}
