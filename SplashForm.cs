using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class SplashForm : Form
{
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 20 };
    readonly Bitmap logo = Visuals.Logo(84);
    readonly Font titleFont = new Font("Segoe UI", 22F, FontStyle.Bold);
    float progress;

    public SplashForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(520, 300);
        ShowInTaskbar = false;
        DoubleBuffered = true;
        BackColor = Theme.Back;
        Icon = Visuals.AppIcon;
        Opacity = 0;

        timer.Tick += (s, e) =>
        {
            if (Opacity < 1) Opacity = Math.Min(1.0, Opacity + 0.1);
            progress += 0.012f;
            Invalidate();
            if (progress >= 1f) { timer.Stop(); Close(); }
        };
        Shown += (s, e) => timer.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            timer.Dispose();
            logo.Dispose();
            titleFont.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = ClientRectangle;

        using (var br = new LinearGradientBrush(rect, Color.FromArgb(22, 12, 46), Color.FromArgb(4, 4, 8), 90f))
            g.FillRectangle(br, rect);
        Art.Glow(g, Width * 0.25f, Height * 0.2f, 170f, Color.FromArgb(120, 80, 255));
        Art.Glow(g, Width * 0.8f, Height * 0.75f, 190f, Color.FromArgb(255, 70, 170));

        g.DrawImage(logo, (Width - 84) / 2, 48);
        TextRenderer.DrawText(g, "Планировщик задач", titleFont, new Rectangle(0, 146, Width, 40),
            Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        TextRenderer.DrawText(g, "Загрузка…", Theme.Normal, new Rectangle(0, 188, Width, 24),
            Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        var track = new Rectangle(90, 244, Width - 180, 6);
        using (var path = Visuals.Rounded(track, 3))
        using (var br = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
            g.FillPath(br, path);
        int w = (int)(track.Width * Math.Min(1f, progress));
        if (w >= 6)
        {
            var bar = new Rectangle(track.X, track.Y, w, track.Height);
            using (var path = Visuals.Rounded(bar, 3))
            using (var br = new LinearGradientBrush(bar, Color.FromArgb(120, 160, 255), Color.FromArgb(255, 90, 190), 0f))
                g.FillPath(br, path);
        }

        using (var pen = new Pen(Color.FromArgb(60, 255, 255, 255)))
            g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}
