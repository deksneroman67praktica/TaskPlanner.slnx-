using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

public class Item
{
    public int Id;
    public string Name;
    public Item(int id, string name) { Id = id; Name = name; }
    public override string ToString() { return Name; }
}

public static class Theme
{
    public static readonly Color Navy = Color.FromArgb(5, 5, 9);
    public static readonly Color Back = Color.FromArgb(8, 8, 13);
    public static readonly Color Card = Color.FromArgb(17, 17, 26);
    public static readonly Color Input = Color.FromArgb(26, 26, 38);
    public static readonly Color Text = Color.FromArgb(238, 240, 250);
    public static readonly Color Muted = Color.FromArgb(132, 136, 164);
    public static readonly Color Blue = Color.FromArgb(112, 122, 255);
    public static readonly Color Green = Color.FromArgb(46, 204, 128);
    public static readonly Color Red = Color.FromArgb(255, 92, 110);
    public static readonly Color Orange = Color.FromArgb(255, 184, 77);
    public static readonly Color Gray = Color.FromArgb(62, 64, 88);
    public static readonly Font Normal = new Font("Segoe UI", 10F);
    public static readonly Font Bold = new Font("Segoe UI", 10F, FontStyle.Bold);
    public static readonly Font Title = new Font("Segoe UI", 15F, FontStyle.Bold);
}

public static class Ui
{
    public static void Error(string text)
    {
        MessageBox.Show(text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Info(string text)
    {
        MessageBox.Show(text, "Планировщик задач", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static bool Confirm(string text)
    {
        return MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public static bool Try(Action a)
    {
        try { a(); return true; }
        catch (Exception ex) { Error(Db.Friendly(ex)); return false; }
    }

    public static void Prepare(Form f)
    {
        f.Font = Theme.Normal;
        f.BackColor = Theme.Back;
        f.ForeColor = Theme.Text;
        f.Icon = Visuals.AppIcon;
        FadeIn(f);
    }

    public static void FadeIn(Form f)
    {
        f.Opacity = 0;
        var t = new System.Windows.Forms.Timer { Interval = 15 };
        t.Tick += (s, e) =>
        {
            if (f.IsDisposed) { t.Stop(); t.Dispose(); return; }
            f.Opacity = Math.Min(1.0, f.Opacity + 0.12);
            if (f.Opacity >= 1.0) { t.Stop(); t.Dispose(); }
        };
        f.Shown += (s, e) => t.Start();
    }

    public static void StyleInput(Control c)
    {
        c.BackColor = Theme.Input;
        c.ForeColor = Theme.Text;
        if (c is TextBox tb) tb.BorderStyle = BorderStyle.FixedSingle;
        if (c is ComboBox cb) cb.FlatStyle = FlatStyle.Flat;
    }

    public static Panel Header(Form f, string title, string subtitle, int height)
    {
        var p = new GradientPanel { Dock = DockStyle.Top, Height = height, AccentLine = true };
        p.Controls.Add(new PictureBox
        {
            Image = Visuals.Logo(32), Left = 18, Top = (height - 32) / 2,
            Width = 32, Height = 32, BackColor = Color.Transparent
        });
        p.Controls.Add(new Label
        {
            Text = title, ForeColor = Color.White, Font = Theme.Title, AutoSize = true,
            Left = 62, Top = subtitle == null ? (height - 30) / 2 : 8, BackColor = Color.Transparent
        });
        if (subtitle != null)
            p.Controls.Add(new Label
            {
                Text = subtitle, ForeColor = Color.FromArgb(205, 212, 238), AutoSize = true,
                Left = 64, Top = 42, BackColor = Color.Transparent
            });
        f.Controls.Add(p);
        return p;
    }

    public static Panel Body(Form f)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Back };
        f.Controls.Add(p);
        p.BringToFront();
        return p;
    }

    public static Label Lbl(Control parent, string text, int x, int y, int w, Color? color = null)
    {
        var l = new Label
        {
            Text = text, Left = x, Top = y, Width = w, Height = 24, AutoSize = false,
            ForeColor = color ?? Theme.Text
        };
        parent.Controls.Add(l);
        return l;
    }

    public static TextBox Field(Control parent, string label, int y, bool password = false, string icon = null)
    {
        Lbl(parent, label, 24, y + 4, 136);
        var box = new InputBox(icon, password) { Left = 160, Top = y - 3, Width = 250, Height = 36 };
        parent.Controls.Add(box);
        return box.Box;
    }

    public static ComboBox Combo(Control parent, string label, int y)
    {
        Lbl(parent, label, 24, y + 3, 136);
        var cb = new ComboBox { Left = 160, Top = y, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
        StyleInput(cb);
        parent.Controls.Add(cb);
        return cb;
    }

    public static TextBox Stacked(Control parent, string label, int x, int y, int w, bool password = false, string icon = null)
    {
        Lbl(parent, label, x, y, w, Theme.Muted);
        var box = new InputBox(icon, password) { Left = x, Top = y + 24, Width = w, Height = 44 };
        parent.Controls.Add(box);
        return box.Box;
    }

    public static Button Btn(Control parent, string text, int x, int y, int w, Action click,
                             string kind = "primary", string icon = null)
    {
        Color c = kind == "success" ? Theme.Green
                : kind == "danger" ? Theme.Red
                : kind == "neutral" ? Theme.Gray
                : Theme.Blue;
        var b = new FancyButton
        {
            Text = text, Left = x, Top = y, Width = w, Height = 40,
            BaseColor = c, Font = Theme.Bold, Margin = new Padding(0, 0, 8, 0)
        };
        if (icon != null) b.Glyph = Visuals.Icon(icon, Color.White);
        b.Click += (s, e) => click();
        parent.Controls.Add(b);
        return b;
    }

    public static DataGridView Grid()
    {
        var g = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Theme.Back,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(36, 36, 52),
            EnableHeadersVisualStyles = false,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 38
        };
        g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Theme.Navy, ForeColor = Color.White, Font = Theme.Bold,
            SelectionBackColor = Theme.Navy, SelectionForeColor = Color.White,
            Alignment = DataGridViewContentAlignment.MiddleLeft, Padding = new Padding(6, 0, 0, 0)
        };
        g.DefaultCellStyle.BackColor = Color.FromArgb(11, 11, 18);
        g.DefaultCellStyle.ForeColor = Theme.Text;
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(58, 54, 128);
        g.DefaultCellStyle.SelectionForeColor = Color.White;
        g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(17, 17, 27);
        g.RowTemplate.Height = 36;
        typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(g, true);
        return g;
    }

    public static List<Item> LoadItems(string sql)
    {
        var list = new List<Item>();
        foreach (DataRow r in Db.Query(sql).Rows)
            list.Add(new Item(Convert.ToInt32(r[0]), Convert.ToString(r[1])));
        return list;
    }

    public static Item Pick(string title, List<Item> items)
    {
        using var f = new Form
        {
            Text = title, ClientSize = new Size(340, 120),
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false
        };
        Prepare(f);
        var cb = new ComboBox { Left = 20, Top = 20, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        StyleInput(cb);
        cb.Items.AddRange(items.ToArray());
        if (cb.Items.Count > 0) cb.SelectedIndex = 0;
        f.Controls.Add(cb);
        var ok = Btn(f, "OK", 120, 65, 100, () => f.DialogResult = DialogResult.OK);
        f.AcceptButton = ok;
        return f.ShowDialog() == DialogResult.OK ? cb.SelectedItem as Item : null;
    }

    public static void ShowTable(string title, DataTable dt)
    {
        using var f = new Form { Text = title, ClientSize = new Size(760, 400), StartPosition = FormStartPosition.CenterScreen };
        Prepare(f);
        var g = Grid();
        g.DataSource = dt;
        f.Controls.Add(g);
        f.ShowDialog();
    }
}
