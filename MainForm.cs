using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;

public class MainForm : Form
{
    public bool LoggedOut;

    TextBox tbSearch;
    ComboBox cbCat, cbPri, cbStat, cbSort1, cbSort2;
    DataGridView grid;
    Label lblCount;
    DataTable table;
    StatCard cardAll, cardNew, cardAccepted, cardWork, cardDone, cardCancel;
    ActivityFeed feed;
    KpiBar kpi;
    readonly Dictionary<string, Bitmap> avatarCache = new Dictionary<string, Bitmap>();
    DonutChart donut;
    BarChart bars;
    Panel emptyPanel;
    Label toast;
    System.Windows.Forms.Timer toastTimer;

    static readonly Dictionary<string, string> Sorts = new Dictionary<string, string>
    {
        ["Срок: раньше"] = "t.due_date ASC NULLS LAST",
        ["Срок: позже"] = "t.due_date DESC NULLS LAST",
        ["Приоритет: высокий сначала"] = "t.priority_id DESC",
        ["Название: А–Я"] = "t.title ASC",
        ["Новые сначала"] = "t.created_at DESC",
        ["Статус"] = "t.status_id ASC"
    };

    public MainForm()
    {
        Ui.Prepare(this);
        Text = "Планировщик задач — " + Session.FullName + " (" + Session.Role + ")";
        ClientSize = new Size(1280, 860);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;

        var header = new GradientPanel { Dock = DockStyle.Top, Height = 64, AccentLine = true };
        header.Controls.Add(new PictureBox
        {
            Image = Visuals.Logo(38), Left = 18, Top = 13, Width = 38, Height = 38, BackColor = Color.Transparent
        });
        header.Controls.Add(new Label
        {
            Dock = DockStyle.Fill, AutoSize = false, Text = "Планировщик задач",
            ForeColor = Color.White, Font = Theme.Title, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(70, 0, 0, 0), BackColor = Color.Transparent
        });
        header.Controls.Add(new Label
        {
            Dock = DockStyle.Right, AutoSize = false, Width = 480,
            Text = Session.FullName + "  ·  " + Session.Role,
            ForeColor = Color.FromArgb(215, 220, 240), Font = Theme.Bold, TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 4, 0), BackColor = Color.Transparent
        });
        header.Controls.Add(new PictureBox
        {
            Dock = DockStyle.Right, Width = 64, Image = Art.Avatar(Session.FullName, 40),
            SizeMode = PictureBoxSizeMode.CenterImage, BackColor = Color.Transparent
        });

        var cards = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = Theme.Back };
        cardAll = NewCard(cards, "Всего", Color.FromArgb(176, 112, 255), "doc", 0);
        cardNew = NewCard(cards, "Новые", StatusColor("Новая"), "plus", 1);
        cardAccepted = NewCard(cards, "Принятые", StatusColor("Принята"), "flag", 2);
        cardWork = NewCard(cards, "В работе", StatusColor("В работе"), "clock", 3);
        cardDone = NewCard(cards, "Выполнено", StatusColor("Выполнена"), "check", 4);
        cardCancel = NewCard(cards, "Отменено", StatusColor("Отменена"), "cross", 5);
        cardAll.Tag = "";
        cardNew.Tag = "Новая";
        cardAccepted.Tag = "Принята";
        cardWork.Tag = "В работе";
        cardDone.Tag = "Выполнена";
        cardCancel.Tag = "Отменена";
        foreach (var card in new[] { cardAll, cardNew, cardAccepted, cardWork, cardDone, cardCancel })
        {
            var c2 = card;
            c2.Click += (s, e) => FilterByStatus(Convert.ToString(c2.Tag));
        }

        var dash = new Panel { Dock = DockStyle.Right, Width = 352, BackColor = Theme.Card, AutoScroll = true };
        kpi = new KpiBar { Left = 16, Top = 14, Width = 316, Height = 70 };
        dash.Controls.Add(kpi);
        Ui.Lbl(dash, "Задачи по статусам", 16, 94, 320, Theme.Muted);
        donut = new DonutChart { Left = 16, Top = 118, Width = 316, Height = 264 };
        dash.Controls.Add(donut);
        Ui.Lbl(dash, "Задачи по приоритетам", 16, 390, 320, Theme.Muted);
        bars = new BarChart { Left = 16, Top = 414, Width = 316, Height = 98 };
        dash.Controls.Add(bars);
        Ui.Lbl(dash, "Последняя активность", 16, 522, 320, Theme.Muted);
        feed = new ActivityFeed { Left = 16, Top = 548, Width = 316, Height = 176 };
        dash.Controls.Add(feed);

        var filters = new Panel { Dock = DockStyle.Top, Height = 116, BackColor = Theme.Card };
        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 66, BackColor = Theme.Card,
            Padding = new Padding(12, 10, 0, 0)
        };
        grid = Ui.Grid();
        grid.CellFormatting += GridCellFormatting;
        grid.CellPainting += GridCellPainting;
        emptyPanel = BuildEmptyPanel();
        var gridHost = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Back };
        gridHost.Controls.Add(grid);
        gridHost.Controls.Add(emptyPanel);
        emptyPanel.BringToFront();

        var searchBox = new InputBox("search", false) { Height = 30 };
        tbSearch = searchBox.Box;
        cbCat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        cbPri = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        cbStat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        cbSort1 = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        cbSort2 = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (Control c in new Control[] { cbCat, cbPri, cbStat, cbSort1, cbSort2 })
            Ui.StyleInput(c);

        Place(filters, "Поиск (название, описание, автор)", searchBox, 12, 8, 280);
        Place(filters, "Категория", cbCat, 304, 8, 160);
        Place(filters, "Приоритет", cbPri, 476, 8, 140);
        Place(filters, "Статус", cbStat, 628, 8, 140);
        Place(filters, "Сортировка 1", cbSort1, 12, 60, 280);
        Place(filters, "Сортировка 2", cbSort2, 304, 60, 250);
        Ui.Btn(filters, "Найти", 570, 70, 110, () => Ui.Try(Reload), "primary", "search");
        Ui.Btn(filters, "Сбросить", 690, 70, 120, ResetFilters, "neutral", "reset");
        lblCount = new Label { Left = 830, Top = 84, Width = 300, Height = 24, AutoSize = false, ForeColor = Theme.Muted };
        filters.Controls.Add(lblCount);

        tbSearch.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Ui.Try(Reload); }
        };

        string role = Session.Role;
        var bCreate = Ui.Btn(bottom, "Создать", 0, 0, 120, Create, "success", "plus");
        var bEdit = Ui.Btn(bottom, "Изменить", 0, 0, 125, Edit, "primary", "edit");
        var bDelete = Ui.Btn(bottom, "Удалить", 0, 0, 120, Delete, "danger", "trash");
        var bAccept = Ui.Btn(bottom, "Принять", 0, 0, 125, Accept, "success", "check");
        var bStatus = Ui.Btn(bottom, "Сменить статус", 0, 0, 175, ChangeStatus, "primary", "swap");
        Ui.Btn(bottom, "История", 0, 0, 120, History, "neutral", "clock");
        Ui.Btn(bottom, "Отчёт Excel", 0, 0, 155, Report, "success", "doc");
        var bUsers = Ui.Btn(bottom, "Пользователи", 0, 0, 170, OpenUsers, "primary", "users");
        Ui.Btn(bottom, "Выйти", 0, 0, 110, () => { LoggedOut = true; Close(); }, "neutral", "logout");

        bCreate.Visible = role != "Менеджер";
        bEdit.Visible = role != "Менеджер";
        bDelete.Visible = role != "Менеджер";
        bAccept.Visible = role == "Менеджер";
        bStatus.Visible = role != "Пользователь";
        bUsers.Visible = role == "Администратор";

        toast = new Label
        {
            AutoSize = false, Width = 340, Height = 44, Visible = false,
            TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.White, Font = Theme.Bold,
            BackColor = Theme.Green, Padding = new Padding(16, 0, 0, 0),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right
        };
        toastTimer = new System.Windows.Forms.Timer { Interval = 2500 };
        toastTimer.Tick += (s, e) => { toastTimer.Stop(); toast.Visible = false; };

        Controls.Add(gridHost);
        Controls.Add(filters);
        Controls.Add(cards);
        Controls.Add(dash);
        Controls.Add(header);
        Controls.Add(bottom);
        Controls.Add(toast);
        gridHost.BringToFront();
        toast.Location = new Point(ClientSize.Width - toast.Width - 24, ClientSize.Height - 130);

        Load += (s, e) => Ui.Try(Init);
    }

    static StatCard NewCard(Panel p, string caption, Color accent, string icon, int index)
    {
        var c = new StatCard
        {
            Caption = caption, Accent = accent, Glyph = Visuals.Icon(icon, accent, 28),
            Left = 14 + index * 148, Top = 12, Width = 140, Height = 80
        };
        p.Controls.Add(c);
        return c;
    }

    void Toast(string text)
    {
        toast.Text = text;
        toast.Visible = true;
        toast.BringToFront();
        toastTimer.Stop();
        toastTimer.Start();
    }

    static Panel BuildEmptyPanel()
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Back, Visible = false };
        var pic = new PictureBox { Image = Art.EmptyArt(170), Width = 170, Height = 170, BackColor = Theme.Back };
        var l1 = new Label
        {
            Text = "Задач не найдено", AutoSize = false, Width = 420, Height = 34,
            TextAlign = ContentAlignment.MiddleCenter, ForeColor = Theme.Text, BackColor = Theme.Back,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold)
        };
        var l2 = new Label
        {
            Text = "Измените фильтры или создайте новую задачу", AutoSize = false, Width = 420, Height = 24,
            TextAlign = ContentAlignment.MiddleCenter, ForeColor = Theme.Muted, BackColor = Theme.Back
        };
        p.Controls.Add(pic);
        p.Controls.Add(l1);
        p.Controls.Add(l2);
        p.Resize += (s, e) =>
        {
            int cx = p.Width / 2;
            int top = Math.Max(10, p.Height / 2 - 130);
            pic.Left = cx - pic.Width / 2; pic.Top = top;
            l1.Left = cx - l1.Width / 2; l1.Top = top + 176;
            l2.Left = cx - l2.Width / 2; l2.Top = top + 212;
        };
        return p;
    }

    string RoleFilter(List<(string, object)> ps)
    {
        if (Session.Role == "Администратор") return "TRUE";
        ps.Add(("me", Session.UserId));
        return Session.Role == "Менеджер"
            ? "(t.status_id = 1 OR t.manager_id = @me)"
            : "t.author_id = @me";
    }

    void LoadStats()
    {
        var ps = new List<(string, object)>();
        string filter = RoleFilter(ps);
        var dt = Db.Query(
            "SELECT s.name AS st, p.name AS pr, count(*) AS n " +
            "FROM tasks t " +
            "JOIN statuses s ON s.status_id = t.status_id " +
            "JOIN priorities p ON p.priority_id = t.priority_id " +
            "WHERE " + filter + " GROUP BY s.name, p.name",
            ps.ToArray());
        var rows = dt.AsEnumerable()
            .Select(r => new { St = Convert.ToString(r["st"]), Pr = Convert.ToString(r["pr"]), N = Convert.ToInt32(r["n"]) })
            .ToList();
        int total = rows.Sum(r => r.N);
        int N(string status) { return rows.Where(r => r.St == status).Sum(r => r.N); }

        cardAll.SetValue(total);
        cardNew.SetValue(N("Новая"));
        cardAccepted.SetValue(N("Принята"));
        cardWork.SetValue(N("В работе"));
        cardDone.SetValue(N("Выполнена"));
        cardCancel.SetValue(N("Отменена"));
        kpi.SetPercent(total == 0 ? 0 : (int)Math.Round(100.0 * N("Выполнена") / total));

        string[] statuses = { "Новая", "Принята", "В работе", "Выполнена", "Отменена" };
        donut.SetData(statuses.Select(st => new ChartItem(st, N(st), StatusColor(st))).ToList());
        string[] prios = { "Высокий", "Средний", "Низкий" };
        bars.SetData(prios
            .Select(pr => new ChartItem(pr, rows.Where(r => r.Pr == pr).Sum(r => r.N), PriorityColor(pr)))
            .ToList());
    }

    void HighlightCards()
    {
        string sel = cbStat.SelectedItem is Item chosen && chosen.Id != 0 ? chosen.Name : "";
        foreach (var c in new[] { cardAll, cardNew, cardAccepted, cardWork, cardDone, cardCancel })
        {
            c.Active = Convert.ToString(c.Tag) == sel;
            c.Invalidate();
        }
    }

    void FilterByStatus(string status)
    {
        if (status.Length == 0)
            cbStat.SelectedIndex = 0;
        else
            foreach (var it in cbStat.Items)
                if (it is Item i && i.Name == status) { cbStat.SelectedItem = it; break; }
        Ui.Try(Reload);
    }

    void GridCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        string col = grid.Columns[e.ColumnIndex].Name;
        if (col != "Статус" && col != "Приоритет" && col != "Автор" && col != "Менеджер") return;

        e.PaintBackground(e.ClipBounds, (e.State & DataGridViewElementStates.Selected) != 0);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        string text = e.Value == null || e.Value == DBNull.Value ? "" : Convert.ToString(e.Value);
        var cell = e.CellBounds;

        if (col == "Статус" || col == "Приоритет")
        {
            Color c = col == "Статус" ? StatusColor(text) : PriorityColor(text);
            Size ts = TextRenderer.MeasureText(g, text, Theme.Bold);
            var pill = new Rectangle(cell.X + 8, cell.Y + (cell.Height - 24) / 2, Math.Min(ts.Width + 30, cell.Width - 14), 24);
            if (pill.Width > 26)
            {
                using (var path = Visuals.Rounded(pill, 12))
                using (var br = new SolidBrush(Color.FromArgb(46, c)))
                    g.FillPath(br, path);
                using (var br = new SolidBrush(c))
                    g.FillEllipse(br, pill.X + 10, pill.Y + 9, 7, 7);
                TextRenderer.DrawText(g, text, Theme.Bold,
                    new Rectangle(pill.X + 20, pill.Y, pill.Width - 22, pill.Height), c,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }
        else if (text.Length == 0)
        {
            TextRenderer.DrawText(g, "—", Theme.Normal, new Rectangle(cell.X + 8, cell.Y, cell.Width - 10, cell.Height),
                Theme.Muted, TextFormatFlags.VerticalCenter);
        }
        else
        {
            if (!avatarCache.TryGetValue(text, out Bitmap av))
            {
                av = Art.Avatar(text, 24);
                avatarCache[text] = av;
            }
            g.DrawImage(av, cell.X + 8, cell.Y + (cell.Height - 24) / 2);
            TextRenderer.DrawText(g, text, Theme.Normal,
                new Rectangle(cell.X + 38, cell.Y, Math.Max(10, cell.Width - 42), cell.Height),
                Theme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
        e.Handled = true;
    }

    void LoadActivity()
    {
        string filter = Session.Role == "Администратор" ? "TRUE"
                      : Session.Role == "Менеджер" ? "(t.status_id = 1 OR t.manager_id = @me)"
                      : "t.author_id = @me";
        var ps = new List<(string, object)>();
        if (Session.Role != "Администратор") ps.Add(("me", Session.UserId));
        var dt = Db.Query(
            "SELECT u.full_name, ns.name AS st, h.changed_at, t.title " +
            "FROM task_history h " +
            "JOIN users u ON u.user_id = h.user_id " +
            "JOIN statuses ns ON ns.status_id = h.new_status_id " +
            "JOIN tasks t ON t.task_id = h.task_id " +
            "WHERE " + filter + " ORDER BY h.changed_at DESC, h.history_id DESC LIMIT 4",
            ps.ToArray());
        feed.SetData(dt.AsEnumerable()
            .Select(r => new FeedItem(
                Convert.ToString(r["full_name"]), Convert.ToString(r["st"]), Convert.ToString(r["title"]),
                Convert.ToDateTime(r["changed_at"]), StatusColor(Convert.ToString(r["st"]))))
            .ToList());
    }

    static void Place(Panel p, string label, Control c, int x, int y, int w)
    {
        p.Controls.Add(new Label
        {
            Text = label, Left = x, Top = y, Width = w, Height = 20,
            AutoSize = false, ForeColor = Theme.Muted
        });
        c.Left = x; c.Top = y + 22; c.Width = w;
        p.Controls.Add(c);
    }

    static Color StatusColor(string s)
    {
        switch (s)
        {
            case "Новая": return Theme.Muted;
            case "Принята": return Theme.Blue;
            case "В работе": return Theme.Orange;
            case "Выполнена": return Theme.Green;
            case "Отменена": return Theme.Red;
            default: return Theme.Text;
        }
    }

    static Color PriorityColor(string s)
    {
        switch (s)
        {
            case "Высокий": return Theme.Red;
            case "Средний": return Theme.Orange;
            case "Низкий": return Theme.Green;
            default: return Theme.Text;
        }
    }

    void GridCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
        string col = grid.Columns[e.ColumnIndex].Name;
        string v = Convert.ToString(e.Value);
        if (col == "Статус")
        {
            e.CellStyle.ForeColor = StatusColor(v);
            e.CellStyle.SelectionForeColor = StatusColor(v);
            e.CellStyle.Font = Theme.Bold;
        }
        else if (col == "Приоритет")
        {
            e.CellStyle.ForeColor = PriorityColor(v);
            e.CellStyle.SelectionForeColor = PriorityColor(v);
        }
    }

    void FillCombo(ComboBox cb, string sql)
    {
        cb.Items.Clear();
        cb.Items.Add(new Item(0, "Все"));
        foreach (var it in Ui.LoadItems(sql)) cb.Items.Add(it);
        cb.SelectedIndex = 0;
    }

    void Init()
    {
        FillCombo(cbCat, "SELECT category_id, name FROM categories ORDER BY name");
        FillCombo(cbPri, "SELECT priority_id, name FROM priorities ORDER BY priority_id");
        FillCombo(cbStat, "SELECT status_id, name FROM statuses ORDER BY status_id");
        foreach (var cb in new[] { cbSort1, cbSort2 })
        {
            cb.Items.Add("— нет —");
            foreach (var k in Sorts.Keys) cb.Items.Add(k);
            cb.SelectedIndex = 0;
        }
        cbSort1.SelectedItem = "Новые сначала";
        Reload();
    }

    void ResetFilters()
    {
        tbSearch.Text = "";
        cbCat.SelectedIndex = 0;
        cbPri.SelectedIndex = 0;
        cbStat.SelectedIndex = 0;
        cbSort1.SelectedItem = "Новые сначала";
        cbSort2.SelectedIndex = 0;
        Ui.Try(Reload);
    }

    void Reload()
    {
        var where = new List<string>();
        var ps = new List<(string, object)>();

        if (Session.Role == "Администратор")
            where.Add("TRUE");
        else if (Session.Role == "Менеджер")
        {
            where.Add("(t.status_id = 1 OR t.manager_id = @me)");
            ps.Add(("me", Session.UserId));
        }
        else
        {
            where.Add("t.author_id = @me");
            ps.Add(("me", Session.UserId));
        }

        string search = tbSearch.Text.Trim();
        if (search.Length > 0)
        {
            where.Add("(t.title ILIKE @search OR t.description ILIKE @search OR a.full_name ILIKE @search)");
            ps.Add(("search", "%" + search + "%"));
        }
        if (cbCat.SelectedItem is Item ci && ci.Id != 0) { where.Add("t.category_id = @cat"); ps.Add(("cat", ci.Id)); }
        if (cbPri.SelectedItem is Item pi && pi.Id != 0) { where.Add("t.priority_id = @pri"); ps.Add(("pri", pi.Id)); }
        if (cbStat.SelectedItem is Item si && si.Id != 0) { where.Add("t.status_id = @st"); ps.Add(("st", si.Id)); }

        var order = new List<string>();
        foreach (var cb in new[] { cbSort1, cbSort2 })
            if (cb.SelectedItem is string key && Sorts.ContainsKey(key)) order.Add(Sorts[key]);
        order.Add("t.task_id");

        string sql =
            "SELECT t.task_id AS \"ID\", t.title AS \"Название\", c.name AS \"Категория\", " +
            "p.name AS \"Приоритет\", s.name AS \"Статус\", t.due_date AS \"Срок\", " +
            "a.full_name AS \"Автор\", m.full_name AS \"Менеджер\" " +
            "FROM tasks t " +
            "JOIN categories c ON c.category_id = t.category_id " +
            "JOIN priorities p ON p.priority_id = t.priority_id " +
            "JOIN statuses s ON s.status_id = t.status_id " +
            "JOIN users a ON a.user_id = t.author_id " +
            "LEFT JOIN users m ON m.user_id = t.manager_id " +
            "WHERE " + string.Join(" AND ", where) +
            " ORDER BY " + string.Join(", ", order);

        table = Db.Query(sql, ps.ToArray());
        grid.DataSource = table;
        if (grid.Columns["Срок"] != null)
            grid.Columns["Срок"].DefaultCellStyle.Format = "dd.MM.yyyy";
        if (grid.Columns["ID"] != null) grid.Columns["ID"].FillWeight = 30;
        if (grid.Columns["Название"] != null) grid.Columns["Название"].FillWeight = 150;
        lblCount.Text = "Найдено задач: " + table.Rows.Count;
        emptyPanel.Visible = table.Rows.Count == 0;
        if (emptyPanel.Visible) emptyPanel.BringToFront();
        HighlightCards();
        LoadStats();
        LoadActivity();
    }

    int? SelectedId()
    {
        if (grid.CurrentRow == null)
        {
            Ui.Info("Выберите задачу в таблице.");
            return null;
        }
        return Convert.ToInt32(grid.CurrentRow.Cells["ID"].Value);
    }

    void Create()
    {
        Ui.Try(() =>
        {
            using var f = new TaskEditForm(null);
            if (f.ShowDialog(this) == DialogResult.OK) { Reload(); Toast("Задача сохранена"); }
        });
    }

    void Edit()
    {
        var id = SelectedId();
        if (id == null) return;
        if (Session.Role == "Пользователь" && Convert.ToString(grid.CurrentRow.Cells["Статус"].Value) != "Новая")
        {
            Ui.Error("Изменить можно только новую задачу, которую ещё не принял менеджер.");
            return;
        }
        Ui.Try(() =>
        {
            using var f = new TaskEditForm(id);
            if (f.ShowDialog(this) == DialogResult.OK) { Reload(); Toast("Задача сохранена"); }
        });
    }

    void Delete()
    {
        var id = SelectedId();
        if (id == null) return;
        if (!Ui.Confirm("Удалить задачу №" + id + "?")) return;
        Ui.Try(() =>
        {
            int n = Db.Exec(
                "DELETE FROM tasks WHERE task_id = @id AND (@admin OR (author_id = @me AND status_id = 1))",
                ("id", id.Value), ("admin", Session.Role == "Администратор"), ("me", Session.UserId));
            if (n == 0)
                throw new UserMessageException("Удалить можно только свою новую задачу.");
            Reload();
            Toast("Задача удалена");
        });
    }

    void Accept()
    {
        var id = SelectedId();
        if (id == null) return;
        Ui.Try(() =>
        {
            using var c = Db.Open();
            using var tx = c.BeginTransaction();
            int n = Db.Exec(c, tx,
                "UPDATE tasks SET manager_id = @me, status_id = 2 WHERE task_id = @id AND status_id = 1",
                ("me", Session.UserId), ("id", id.Value));
            if (n == 0)
                throw new UserMessageException("Задача уже принята.");
            Db.Exec(c, tx,
                "INSERT INTO task_history(user_id, task_id, old_status_id, new_status_id) VALUES (@me, @id, 1, 2)",
                ("me", Session.UserId), ("id", id.Value));
            tx.Commit();
            Reload();
            Toast("Задача принята");
        });
    }

    void ChangeStatus()
    {
        var id = SelectedId();
        if (id == null) return;
        Ui.Try(() =>
        {
            var items = Ui.LoadItems("SELECT status_id, name FROM statuses WHERE name <> 'Новая' ORDER BY status_id");
            var pick = Ui.Pick("Новый статус", items);
            if (pick == null) return;

            using var c = Db.Open();
            using var tx = c.BeginTransaction();
            var dt = Db.Query(c, tx, "SELECT status_id, manager_id FROM tasks WHERE task_id = @id FOR UPDATE", ("id", id.Value));
            if (dt.Rows.Count == 0)
                throw new UserMessageException("Задача не найдена.");

            int old = Convert.ToInt32(dt.Rows[0]["status_id"]);
            bool mine = dt.Rows[0]["manager_id"] != DBNull.Value &&
                        Convert.ToInt32(dt.Rows[0]["manager_id"]) == Session.UserId;
            if (Session.Role != "Администратор" && !mine)
                throw new UserMessageException("Менять статус можно только у задач, которые вы приняли.");
            if (old == pick.Id)
                throw new UserMessageException("У задачи уже установлен этот статус.");

            Db.Exec(c, tx, "UPDATE tasks SET status_id = @st WHERE task_id = @id", ("st", pick.Id), ("id", id.Value));
            Db.Exec(c, tx,
                "INSERT INTO task_history(user_id, task_id, old_status_id, new_status_id) VALUES (@me, @id, @old, @new)",
                ("me", Session.UserId), ("id", id.Value), ("old", old), ("new", pick.Id));
            tx.Commit();
            Reload();
            Toast("Статус изменён");
        });
    }

    void History()
    {
        var id = SelectedId();
        if (id == null) return;
        Ui.Try(() =>
        {
            var dt = Db.Query(
                "SELECT h.changed_at AS \"Дата\", u.full_name AS \"Кто изменил\", " +
                "COALESCE(os.name, '—') AS \"Был статус\", ns.name AS \"Стал статус\" " +
                "FROM task_history h " +
                "JOIN users u ON u.user_id = h.user_id " +
                "LEFT JOIN statuses os ON os.status_id = h.old_status_id " +
                "JOIN statuses ns ON ns.status_id = h.new_status_id " +
                "WHERE h.task_id = @id ORDER BY h.changed_at, h.history_id",
                ("id", id.Value));
            Ui.ShowTable("История задачи №" + id, dt);
        });
    }

    void Report()
    {
        if (table == null || table.Rows.Count == 0)
        {
            Ui.Info("Нет данных для отчёта.");
            return;
        }
        using var dlg = new SaveFileDialog
        {
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = "Отчёт по задачам " + DateTime.Now.ToString("yyyy-MM-dd") + ".xlsx"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        Ui.Try(() =>
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Задачи");
            for (int c = 0; c < table.Columns.Count; c++)
            {
                ws.Cell(1, c + 1).Value = table.Columns[c].ColumnName;
                ws.Cell(1, c + 1).Style.Font.Bold = true;
            }
            for (int r = 0; r < table.Rows.Count; r++)
                for (int c = 0; c < table.Columns.Count; c++)
                {
                    object v = table.Rows[r][c];
                    if (v == DBNull.Value) continue;
                    string text = v is DateTime d ? d.ToString("dd.MM.yyyy")
                                : v is DateOnly dOnly ? dOnly.ToString("dd.MM.yyyy")
                                : Convert.ToString(v);
                    ws.Cell(r + 2, c + 1).Value = text;
                }

            var st = wb.Worksheets.Add("Статистика");
            st.Cell(1, 1).Value = "Статус";
            st.Cell(1, 2).Value = "Количество задач";
            st.Cell(1, 1).Style.Font.Bold = true;
            st.Cell(1, 2).Style.Font.Bold = true;
            int row = 2;
            foreach (var g in table.AsEnumerable()
                         .GroupBy(x => Convert.ToString(x["Статус"]))
                         .OrderByDescending(grp => grp.Count()))
            {
                st.Cell(row, 1).Value = g.Key;
                st.Cell(row, 2).Value = g.Count();
                row++;
            }

            ws.Columns().AdjustToContents();
            st.Columns().AdjustToContents();
            wb.SaveAs(dlg.FileName);
            Toast("Отчёт сохранён");
        });
    }

    void OpenUsers()
    {
        using var f = new UsersForm();
        f.ShowDialog(this);
    }
}
