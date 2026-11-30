using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public static class Visuals
{
    static System.Drawing.Icon appIcon;

    public static System.Drawing.Icon AppIcon
    {
        get
        {
            if (appIcon == null)
            {
                using var bmp = Logo(32);
                appIcon = System.Drawing.Icon.FromHandle(bmp.GetHicon());
            }
            return appIcon;
        }
    }

    public static GraphicsPath Rounded(Rectangle r, int radius)
    {
        int d = radius * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static Bitmap Logo(int size)
    {
        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, size - 1, size - 1);
        using (var path = Rounded(rect, size / 4))
        using (var br = new LinearGradientBrush(rect, Color.FromArgb(120, 165, 255), Color.FromArgb(155, 90, 235), 45f))
            g.FillPath(br, path);
        using var pen = new Pen(Color.White, Math.Max(2f, size / 9f))
        {
            StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round
        };
        g.DrawLines(pen, new[]
        {
            new PointF(size * 0.27f, size * 0.52f),
            new PointF(size * 0.44f, size * 0.68f),
            new PointF(size * 0.74f, size * 0.34f)
        });
        return bmp;
    }

    public static Bitmap Icon(string name, Color color, int size = 18)
    {
        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(size / 18f, size / 18f);
        using var pen = new Pen(color, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        using var thick = new Pen(color, 3.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        using var br = new SolidBrush(color);

        switch (name)
        {
            case "plus":
                g.DrawLine(pen, 9f, 3f, 9f, 15f);
                g.DrawLine(pen, 3f, 9f, 15f, 9f);
                break;
            case "check":
                g.DrawLines(pen, new[] { new PointF(3f, 9.5f), new PointF(7.5f, 14f), new PointF(15f, 4.5f) });
                break;
            case "edit":
                g.DrawLine(thick, 6f, 12f, 12.5f, 5.5f);
                g.FillPolygon(br, new[] { new PointF(3f, 15f), new PointF(4.2f, 11.4f), new PointF(6.6f, 13.8f) });
                g.DrawLine(pen, 8f, 15.5f, 15f, 15.5f);
                break;
            case "trash":
                g.DrawRectangle(pen, 5f, 6f, 8f, 9f);
                g.DrawLine(pen, 3f, 5f, 15f, 5f);
                g.DrawLine(pen, 7f, 3f, 11f, 3f);
                g.DrawLine(pen, 7.5f, 8f, 7.5f, 13f);
                g.DrawLine(pen, 10.5f, 8f, 10.5f, 13f);
                break;
            case "swap":
                g.DrawArc(pen, 3f, 3f, 12f, 12f, 30f, 280f);
                g.DrawLines(pen, new[] { new PointF(15f, 2.5f), new PointF(13f, 4.6f), new PointF(15.6f, 6f) });
                break;
            case "clock":
                g.DrawEllipse(pen, 2.5f, 2.5f, 13f, 13f);
                g.DrawLines(pen, new[] { new PointF(9f, 5.5f), new PointF(9f, 9f), new PointF(11.5f, 10.5f) });
                break;
            case "doc":
                g.DrawRectangle(pen, 4f, 2f, 10f, 14f);
                g.DrawLine(pen, 6.5f, 6f, 11.5f, 6f);
                g.DrawLine(pen, 6.5f, 9f, 11.5f, 9f);
                g.DrawLine(pen, 6.5f, 12f, 10f, 12f);
                break;
            case "user":
            case "users":
                g.DrawEllipse(pen, 6f, 2.5f, 6f, 6f);
                g.DrawArc(pen, 3f, 10f, 12f, 10f, 180f, 180f);
                break;
            case "logout":
                g.DrawLines(pen, new[] { new PointF(8f, 3f), new PointF(3f, 3f), new PointF(3f, 15f), new PointF(8f, 15f) });
                g.DrawLine(pen, 7f, 9f, 15f, 9f);
                g.DrawLines(pen, new[] { new PointF(12f, 6f), new PointF(15f, 9f), new PointF(12f, 12f) });
                break;
            case "search":
                g.DrawEllipse(pen, 3f, 3f, 9f, 9f);
                g.DrawLine(pen, 11f, 11f, 15.5f, 15.5f);
                break;
            case "reset":
                g.DrawArc(pen, 3f, 3f, 12f, 12f, -50f, 290f);
                g.DrawLines(pen, new[] { new PointF(2.5f, 3f), new PointF(3.8f, 6.5f), new PointF(7.2f, 5f) });
                break;
            case "gear":
                g.DrawEllipse(pen, 6f, 6f, 6f, 6f);
                for (int i = 0; i < 8; i++)
                {
                    float a = i * (float)Math.PI / 4f;
                    g.DrawLine(pen,
                        9f + (float)Math.Cos(a) * 5.4f, 9f + (float)Math.Sin(a) * 5.4f,
                        9f + (float)Math.Cos(a) * 7.8f, 9f + (float)Math.Sin(a) * 7.8f);
                }
                break;
            case "lock":
                g.DrawRectangle(pen, 4.5f, 8f, 9f, 7f);
                g.DrawArc(pen, 6f, 2.5f, 6f, 7f, 180f, 180f);
                break;
            case "mail":
                g.DrawRectangle(pen, 3f, 5f, 12f, 9f);
                g.DrawLines(pen, new[] { new PointF(3f, 5.5f), new PointF(9f, 10.5f), new PointF(15f, 5.5f) });
                break;
            case "cross":
                g.DrawLine(pen, 4f, 4f, 14f, 14f);
                g.DrawLine(pen, 14f, 4f, 4f, 14f);
                break;
            case "flag":
                g.DrawLine(pen, 4.5f, 3f, 4.5f, 16f);
                g.FillPolygon(br, new[] { new PointF(5f, 3.5f), new PointF(14.5f, 6f), new PointF(5f, 9.5f) });
                break;
            case "db":
                g.DrawEllipse(pen, 4f, 2.5f, 10f, 4f);
                g.DrawLine(pen, 4f, 4.5f, 4f, 13.5f);
                g.DrawLine(pen, 14f, 4.5f, 14f, 13.5f);
                g.DrawArc(pen, 4f, 11.5f, 10f, 4f, 0f, 180f);
                break;
        }
        return bmp;
    }
}

public class GradientPanel : Panel
{
    public Color From = Theme.Navy;
    public Color To = Color.FromArgb(46, 24, 96);
    public float Angle = 0f;
    public bool AccentLine;

    public GradientPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (Width <= 0 || Height <= 0) return;
        using (var br = new LinearGradientBrush(ClientRectangle, From, To, Angle))
            e.Graphics.FillRectangle(br, ClientRectangle);
        if (AccentLine && Height > 6)
        {
            var line = new Rectangle(0, Height - 3, Width, 3);
            using var lb = new LinearGradientBrush(line, Color.FromArgb(130, 80, 255), Color.FromArgb(40, 200, 255), 0f);
            lb.InterpolationColors = new ColorBlend
            {
                Positions = new[] { 0f, 0.5f, 1f },
                Colors = new[] { Color.FromArgb(130, 80, 255), Color.FromArgb(255, 70, 170), Color.FromArgb(40, 200, 255) }
            };
            e.Graphics.FillRectangle(lb, line);
        }
    }
}

public class FancyButton : Button
{
    public Color BaseColor = Theme.Blue;
    public Image Glyph;
    bool hover, down;
    float t;
    readonly System.Windows.Forms.Timer anim = new System.Windows.Forms.Timer { Interval = 15 };

    public FancyButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        anim.Tick += (s, e) =>
        {
            float target = hover ? 1f : 0f;
            t += (target - t) * 0.35f;
            if (Math.Abs(target - t) < 0.02f) { t = target; anim.Stop(); }
            Invalidate();
        };
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; anim.Start(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; anim.Start(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) anim.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent != null ? Parent.BackColor : BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Color baseC = Enabled ? BaseColor : Theme.Gray;
        var body = new Rectangle(3, 3, Width - 7, Height - 7);
        if (body.Width < 20 || body.Height < 12) return;

        if (t > 0.02f)
        {
            for (int i = 3; i >= 1; i--)
            {
                var glow = new Rectangle(3 - i, 3 - i, body.Width + 2 * i, body.Height + 2 * i);
                using (var path = Visuals.Rounded(glow, glow.Height / 2))
                using (var pen = new Pen(Color.FromArgb((int)(75 * t / i), baseC), 1.6f))
                    g.DrawPath(pen, path);
            }
        }

        Color top = ControlPaint.Light(baseC, 0.12f + 0.22f * t);
        Color bottom = down ? ControlPaint.Dark(baseC, 0.15f) : ControlPaint.Light(baseC, 0.02f * t);
        using (var path = Visuals.Rounded(body, body.Height / 2))
        using (var br = new LinearGradientBrush(body, top, bottom, 90f))
            g.FillPath(br, path);

        Size ts = TextRenderer.MeasureText(g, Text, Font);
        int gw = Glyph != null ? Glyph.Width + 8 : 0;
        int x = (Width - (gw + ts.Width)) / 2 + (down ? 1 : 0);
        int dy = down ? 1 : 0;
        if (Glyph != null) g.DrawImage(Glyph, x, (Height - Glyph.Height) / 2 + dy);
        TextRenderer.DrawText(g, Text, Font, new Point(x + gw, (Height - ts.Height) / 2 + dy), Color.White);
    }
}

public class StatCard : Control
{
    public string Caption = "";
    public Color Accent = Theme.Blue;
    public Bitmap Glyph;
    public bool Active;
    int shown, target;
    bool hover;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 15 };

    public StatCard()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        timer.Tick += (s, e) =>
        {
            if (shown == target) { timer.Stop(); return; }
            int diff = target - shown;
            shown += Math.Sign(diff) * Math.Max(1, Math.Abs(diff) / 6);
            Invalidate();
        };
    }

    public void SetValue(int value)
    {
        target = value;
        timer.Start();
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) timer.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent != null ? Parent.BackColor : BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var path = Visuals.Rounded(r, 14))
        {
            using (var br = new LinearGradientBrush(r, Color.FromArgb(28, 28, 43), Theme.Card, 90f))
                g.FillPath(br, path);
            Color border = Active ? Accent : hover ? Color.FromArgb(160, Accent) : Color.FromArgb(42, 42, 60);
            using (var pen = new Pen(border, Active ? 2f : 1f))
                g.DrawPath(pen, path);
        }

        using (var br = new SolidBrush(Color.FromArgb(40, Accent)))
            g.FillEllipse(br, Width - 58, 12, 40, 40);
        if (Glyph != null)
            g.DrawImage(Glyph, Width - 58 + (40 - Glyph.Width) / 2, 12 + (40 - Glyph.Height) / 2);

        using (var f = new Font("Segoe UI", 22F, FontStyle.Bold))
            TextRenderer.DrawText(g, shown.ToString(), f, new Point(12, 6), Accent);
        TextRenderer.DrawText(g, Caption, Theme.Normal, new Point(14, Height - 34), Theme.Muted);
        using (var br = new SolidBrush(Accent))
            g.FillRectangle(br, 18, Height - 10, 26, 3);
    }
}

public class KpiBar : Control
{
    int percent;
    float shown;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 15 };

    public KpiBar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        timer.Tick += (s, e) =>
        {
            float diff = percent - shown;
            if (Math.Abs(diff) < 0.5f) { shown = percent; timer.Stop(); }
            else shown += diff * 0.2f;
            Invalidate();
        };
    }

    public void SetPercent(int value)
    {
        percent = Math.Max(0, Math.Min(100, value));
        timer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) timer.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent != null ? Parent.BackColor : BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var path = Visuals.Rounded(r, 14))
        {
            using (var br = new SolidBrush(Color.FromArgb(25, 25, 38))) g.FillPath(br, path);
            using (var pen = new Pen(Color.FromArgb(42, 42, 60))) g.DrawPath(pen, path);
        }

        TextRenderer.DrawText(g, "Выполнение задач", Theme.Normal, new Point(12, 8), Theme.Muted);
        using (var f = new Font("Segoe UI", 16F, FontStyle.Bold))
            TextRenderer.DrawText(g, ((int)Math.Round(shown)).ToString() + "%", f, new Rectangle(Width - 100, 2, 88, 32),
                Theme.Text, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        var track = new Rectangle(14, Height - 22, Width - 28, 8);
        using (var path = Visuals.Rounded(track, 4))
        using (var br = new SolidBrush(Color.FromArgb(44, 44, 62)))
            g.FillPath(br, path);
        int bw = (int)(track.Width * shown / 100f);
        if (bw >= 8)
        {
            var bar = new Rectangle(track.X, track.Y, bw, track.Height);
            using (var path = Visuals.Rounded(bar, 4))
            using (var br = new LinearGradientBrush(bar, Color.FromArgb(46, 204, 128), Color.FromArgb(40, 200, 255), 0f))
                g.FillPath(br, path);
        }
    }
}

public class InputBox : Panel
{
    public readonly TextBox Box;
    readonly Bitmap icon;
    readonly Bitmap iconActive;
    bool focused;

    public InputBox(string iconName, bool password)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        if (iconName != null)
        {
            icon = Visuals.Icon(iconName, Theme.Muted, 18);
            iconActive = Visuals.Icon(iconName, Theme.Blue, 18);
        }
        Box = new TextBox
        {
            BorderStyle = BorderStyle.None, BackColor = Theme.Input, ForeColor = Theme.Text,
            Font = new Font("Segoe UI", 11F), UseSystemPasswordChar = password
        };
        Box.GotFocus += (s, e) => { focused = true; Invalidate(); };
        Box.LostFocus += (s, e) => { focused = false; Invalidate(); };
        Controls.Add(Box);
        Height = 44;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (Box == null) return;
        Box.Left = icon != null ? 44 : 14;
        Box.Width = Math.Max(20, Width - Box.Left - 14);
        Box.Top = Math.Max(0, (Height - Box.Height) / 2);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Box.Focus();
        base.OnMouseDown(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (icon != null) icon.Dispose();
            if (iconActive != null) iconActive.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent != null ? Parent.BackColor : BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var path = Visuals.Rounded(r, 10))
        {
            using (var br = new SolidBrush(Theme.Input)) g.FillPath(br, path);
            using (var pen = new Pen(focused ? Theme.Blue : Color.FromArgb(46, 46, 66), focused ? 2f : 1f))
                g.DrawPath(pen, path);
        }
        var ic = focused ? iconActive : icon;
        if (ic != null) g.DrawImage(ic, 14, (Height - ic.Height) / 2);
    }
}

public class ChartItem
{
    public string Label;
    public int Value;
    public Color Color;
    public ChartItem(string label, int value, Color color) { Label = label; Value = value; Color = color; }
}

public class DonutChart : Control
{
    List<ChartItem> items = new List<ChartItem>();
    float progress = 1f;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 15 };

    public DonutChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        timer.Tick += (s, e) =>
        {
            progress += 0.05f;
            if (progress >= 1f) { progress = 1f; timer.Stop(); }
            Invalidate();
        };
    }

    public void SetData(List<ChartItem> data)
    {
        items = data;
        progress = 0f;
        timer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) timer.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent != null ? Parent.BackColor : BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int total = items.Sum(i => i.Value);
        int d = 130;
        float thick = 22f;
        float x = (Width - d) / 2f;
        float y = 8f;
        var arc = new RectangleF(x + thick / 2f, y + thick / 2f, d - thick, d - thick);

        using (var bg = new Pen(Color.FromArgb(34, 34, 50), thick))
            g.DrawEllipse(bg, arc);

        if (total > 0)
        {
            int nonZero = items.Count(i => i.Value > 0);
            float gap = nonZero > 1 ? 3f : 0f;
            float start = -90f;
            foreach (var it in items)
            {
                if (it.Value <= 0) continue;
                float full = 360f * it.Value / total * progress;
                if (full > gap)
                {
                    using var pen = new Pen(it.Color, thick);
                    g.DrawArc(pen, arc, start + gap / 2f, full - gap);
                }
                start += full;
            }
        }

        using (var f = new Font("Segoe UI", 24F, FontStyle.Bold))
            TextRenderer.DrawText(g, total.ToString(), f, new Rectangle(0, (int)y + d / 2 - 28, Width, 40),
                Theme.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, "всего задач", Theme.Normal, new Rectangle(0, (int)y + d / 2 + 10, Width, 22),
            Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        int ly = d + 24;
        foreach (var it in items)
        {
            using (var br = new SolidBrush(it.Color))
                g.FillEllipse(br, 24, ly + 6, 10, 10);
            TextRenderer.DrawText(g, it.Label, Theme.Normal, new Point(44, ly), Theme.Text);
            TextRenderer.DrawText(g, it.Value.ToString(), Theme.Bold, new Rectangle(Width - 90, ly, 66, 22),
                Theme.Text, TextFormatFlags.Right);
            ly += 22;
        }
    }
}

public class BarChart : Control
{
    List<ChartItem> items = new List<ChartItem>();
    float progress = 1f;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 15 };

    public BarChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        timer.Tick += (s, e) =>
        {
            progress += 0.05f;
            if (progress >= 1f) { progress = 1f; timer.Stop(); }
            Invalidate();
        };
    }

    public void SetData(List<ChartItem> data)
    {
        items = data;
        Height = 8 + 30 * Math.Max(1, items.Count);
        progress = 0f;
        timer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) timer.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent != null ? Parent.BackColor : BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (items.Count == 0) return;

        int max = Math.Max(1, items.Max(i => i.Value));
        int labelW = 92, valueW = 40;
        int y = 4;
        foreach (var it in items)
        {
            TextRenderer.DrawText(g, it.Label, Theme.Normal, new Rectangle(8, y, labelW, 26),
                Theme.Text, TextFormatFlags.VerticalCenter);

            var track = new Rectangle(8 + labelW, y + 7, Width - 8 - labelW - valueW - 8, 12);
            if (track.Width > 24)
            {
                using (var path = Visuals.Rounded(track, 6))
                using (var br = new SolidBrush(Color.FromArgb(34, 34, 50)))
                    g.FillPath(br, path);

                int bw = (int)(track.Width * (it.Value / (float)max) * progress);
                if (bw >= 12)
                {
                    var bar = new Rectangle(track.X, track.Y, bw, track.Height);
                    using (var path = Visuals.Rounded(bar, 6))
                    using (var br = new LinearGradientBrush(bar, ControlPaint.Light(it.Color, 0.25f), it.Color, 0f))
                        g.FillPath(br, path);
                }
            }

            TextRenderer.DrawText(g, it.Value.ToString(), Theme.Bold, new Rectangle(Width - valueW - 8, y, valueW, 26),
                Theme.Text, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            y += 30;
        }
    }
}

public class HeroBanner : Control
{
    float t;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 33 };
    readonly Bitmap logo = Visuals.Logo(72);
    readonly Font titleFont = new Font("Segoe UI", 17F, FontStyle.Bold);
    readonly Font smallFont = new Font("Segoe UI", 8F, FontStyle.Bold);
    readonly float[] starX = new float[48];
    readonly float[] starY = new float[48];
    readonly float[] starPhase = new float[48];

    public HeroBanner()
    {
        var rnd = new Random(7);
        for (int i = 0; i < starX.Length; i++)
        {
            starX[i] = (float)rnd.NextDouble();
            starY[i] = (float)rnd.NextDouble();
            starPhase[i] = (float)(rnd.NextDouble() * 6.28);
        }
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        timer.Tick += (s, e) => { t += 0.03f; Invalidate(); };
        timer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            timer.Dispose();
            logo.Dispose();
            titleFont.Dispose();
            smallFont.Dispose();
        }
        base.Dispose(disposing);
    }

    static void Orb(Graphics g, float cx, float cy, float r, Color c)
    {
        using var path = new GraphicsPath();
        path.AddEllipse(cx - r, cy - r, r * 2f, r * 2f);
        using var br = new PathGradientBrush(path)
        {
            CenterColor = Color.FromArgb(150, c),
            SurroundColors = new[] { Color.FromArgb(0, c) }
        };
        g.FillPath(br, path);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var rect = ClientRectangle;
        if (rect.Width <= 0 || rect.Height <= 0) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var br = new LinearGradientBrush(rect, Color.FromArgb(20, 12, 42), Color.FromArgb(4, 4, 8), 90f))
            g.FillRectangle(br, rect);

        Orb(g, Width * 0.28f + (float)Math.Sin(t) * 40f, Height * 0.22f + (float)Math.Cos(t * 0.8f) * 30f, 150f, Color.FromArgb(120, 80, 255));
        Orb(g, Width * 0.78f + (float)Math.Cos(t * 0.9f) * 50f, Height * 0.55f + (float)Math.Sin(t * 1.1f) * 40f, 160f, Color.FromArgb(255, 70, 170));
        Orb(g, Width * 0.40f + (float)Math.Sin(t * 0.7f) * 60f, Height * 0.92f + (float)Math.Cos(t) * 30f, 150f, Color.FromArgb(40, 200, 255));

        for (int i = 0; i < starX.Length; i++)
        {
            int alpha = (int)(110 + 100 * Math.Sin(t * 1.5f + starPhase[i]));
            float size = 1.5f + (i % 3);
            using (var br = new SolidBrush(Color.FromArgb(alpha, 255, 255, 255)))
                g.FillEllipse(br, starX[i] * Width, starY[i] * Height, size, size);
        }

        g.DrawImage(logo, (Width - 72) / 2, 34);
        TextRenderer.DrawText(g, "Планировщик задач", titleFont, new Rectangle(0, 116, Width, 36),
            Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, "Организуй дела — достигай целей", Theme.Normal, new Rectangle(0, 150, Width, 24),
            Color.FromArgb(190, 195, 228), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        var card = new Rectangle(36, 200, Width - 72, 156);
        using (var path = Visuals.Rounded(card, 16))
        {
            using (var br = new SolidBrush(Color.FromArgb(30, 255, 255, 255))) g.FillPath(br, path);
            using (var pen = new Pen(Color.FromArgb(55, 255, 255, 255), 1f)) g.DrawPath(pen, path);
        }

        string[] tags = { "Готово", "В работе", "Новая" };
        Color[] tagColors = { Color.FromArgb(46, 204, 128), Color.FromArgb(255, 184, 77), Color.FromArgb(130, 140, 255) };
        int[] widths = { 110, 85, 100 };
        for (int i = 0; i < 3; i++)
        {
            int ry = card.Y + 14 + i * 46;
            var circ = new Rectangle(card.X + 18, ry + 6, 22, 22);
            if (i == 0)
            {
                using (var br = new SolidBrush(Color.FromArgb(46, 204, 128))) g.FillEllipse(br, circ);
                using (var pen = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                    g.DrawLines(pen, new[]
                    {
                        new PointF(circ.X + 6f, circ.Y + 11f),
                        new PointF(circ.X + 10f, circ.Y + 15f),
                        new PointF(circ.X + 16f, circ.Y + 7f)
                    });
            }
            else
            {
                using (var pen = new Pen(Color.FromArgb(120, 255, 255, 255), 2f)) g.DrawEllipse(pen, circ);
            }

            var line = new Rectangle(card.X + 52, ry + 12, widths[i], 8);
            using (var path = Visuals.Rounded(line, 4))
            using (var br = new SolidBrush(Color.FromArgb(i == 0 ? 150 : 100, 255, 255, 255)))
                g.FillPath(br, path);

            var pill = new Rectangle(card.Right - 80, ry + 6, 64, 22);
            using (var path = Visuals.Rounded(pill, 11))
            using (var br = new SolidBrush(Color.FromArgb(60, tagColors[i])))
                g.FillPath(br, path);
            TextRenderer.DrawText(g, tags[i], smallFont, pill, tagColors[i],
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        TextRenderer.DrawText(g, "Роли · Статусы · Аналитика · Отчёты", Theme.Normal,
            new Rectangle(0, Height - 56, Width, 24), Color.FromArgb(140, 146, 180),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

public static class Art
{
    public static void Glow(Graphics g, float cx, float cy, float r, Color c)
    {
        using var path = new GraphicsPath();
        path.AddEllipse(cx - r, cy - r, r * 2f, r * 2f);
        using var br = new PathGradientBrush(path)
        {
            CenterColor = Color.FromArgb(150, c),
            SurroundColors = new[] { Color.FromArgb(0, c) }
        };
        g.FillPath(br, path);
    }

    public static Bitmap Avatar(string fullName, int size)
    {
        string name = fullName ?? "";
        var parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        string initials = parts.Length >= 2 ? parts[0].Substring(0, 1) + parts[1].Substring(0, 1)
                        : parts.Length == 1 ? parts[0].Substring(0, 1) : "?";
        initials = initials.ToUpper();

        Color[][] palette =
        {
            new[] { Color.FromArgb(255, 120, 160), Color.FromArgb(150, 90, 255) },
            new[] { Color.FromArgb(70, 200, 255), Color.FromArgb(90, 110, 255) },
            new[] { Color.FromArgb(60, 220, 150), Color.FromArgb(30, 160, 200) },
            new[] { Color.FromArgb(255, 190, 80), Color.FromArgb(255, 100, 120) }
        };
        int sum = 0;
        foreach (char ch in name) sum += ch;
        var pair = palette[sum % palette.Length];

        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, size - 1, size - 1);
        using (var br = new LinearGradientBrush(rect, pair[0], pair[1], 45f))
            g.FillEllipse(br, rect);
        using (var pen = new Pen(Color.FromArgb(90, 255, 255, 255), 1.5f))
            g.DrawEllipse(pen, rect);
        using var f = new Font("Segoe UI", size * 0.38f, FontStyle.Bold, GraphicsUnit.Pixel);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(initials, f, Brushes.White, new RectangleF(0, 0, size, size), sf);
        return bmp;
    }

    public static Bitmap EmptyArt(int size)
    {
        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = size / 160f;
        g.ScaleTransform(s, s);

        using (var path = new GraphicsPath())
        {
            path.AddEllipse(5f, 5f, 150f, 150f);
            using var pg = new PathGradientBrush(path)
            {
                CenterColor = Color.FromArgb(95, 110, 90, 255),
                SurroundColors = new[] { Color.FromArgb(0, 110, 90, 255) }
            };
            g.FillPath(pg, path);
        }

        var board = new Rectangle(45, 28, 70, 96);
        using (var path = Visuals.Rounded(board, 10))
        {
            using (var br = new SolidBrush(Color.FromArgb(30, 30, 46))) g.FillPath(br, path);
            using (var pen = new Pen(Color.FromArgb(130, 110, 255), 3f)) g.DrawPath(pen, path);
        }
        var clip = new Rectangle(65, 20, 30, 16);
        using (var path = Visuals.Rounded(clip, 6))
        using (var br = new SolidBrush(Color.FromArgb(130, 110, 255)))
            g.FillPath(br, path);

        using (var pen = new Pen(Color.FromArgb(90, 94, 128), 4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawLine(pen, 58f, 58f, 102f, 58f);
            g.DrawLine(pen, 58f, 76f, 102f, 76f);
            g.DrawLine(pen, 58f, 94f, 84f, 94f);
        }

        using (var pen = new Pen(Color.White, 4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawEllipse(pen, 92f, 88f, 36f, 36f);
            using var thick = new Pen(Color.FromArgb(255, 70, 170), 6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(thick, 120f, 116f, 136f, 132f);
        }
        return bmp;
    }
}


public class FeedItem
{
    public string Name, Status, Title;
    public DateTime Time;
    public Color Color;
    public FeedItem(string name, string status, string title, DateTime time, Color color)
    {
        Name = name; Status = status; Title = title; Time = time; Color = color;
    }
}

public class ActivityFeed : Control
{
    List<FeedItem> items = new List<FeedItem>();
    readonly Dictionary<string, Bitmap> avatars = new Dictionary<string, Bitmap>();

    public ActivityFeed()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public void SetData(List<FeedItem> data)
    {
        items = data;
        Height = 8 + 42 * Math.Max(1, items.Count);
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            foreach (var b in avatars.Values) b.Dispose();
        base.Dispose(disposing);
    }

    static string Ago(DateTime t)
    {
        var d = DateTime.Now - t;
        if (d.TotalMinutes < 1) return "только что";
        if (d.TotalMinutes < 60) return (int)d.TotalMinutes + " мин назад";
        if (d.TotalHours < 24) return (int)d.TotalHours + " ч назад";
        return (int)d.TotalDays + " дн назад";
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent != null ? Parent.BackColor : BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (items.Count == 0)
        {
            TextRenderer.DrawText(g, "Пока нет событий", Theme.Normal, new Rectangle(0, 8, Width, 30),
                Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        int y = 4;
        foreach (var it in items)
        {
            if (!avatars.TryGetValue(it.Name, out Bitmap av))
            {
                av = Art.Avatar(it.Name, 30);
                avatars[it.Name] = av;
            }
            g.DrawImage(av, 4, y + 5);

            TextRenderer.DrawText(g, it.Name, Theme.Bold, new Rectangle(44, y, Width - 44 - 96, 20),
                Theme.Text, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, Ago(it.Time), Theme.Normal, new Rectangle(Width - 96, y, 92, 20),
                Theme.Muted, TextFormatFlags.Right);

            Size ss = TextRenderer.MeasureText(g, it.Status, Theme.Bold);
            TextRenderer.DrawText(g, it.Status, Theme.Bold, new Point(40, y + 19), it.Color);
            int tx = 44 + ss.Width - 6;
            TextRenderer.DrawText(g, it.Title, Theme.Normal, new Rectangle(tx, y + 19, Math.Max(10, Width - tx - 4), 20),
                Theme.Muted, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            using (var pen = new Pen(Color.FromArgb(32, 32, 46)))
                g.DrawLine(pen, 44, y + 41, Width - 4, y + 41);
            y += 42;
        }
    }
}
