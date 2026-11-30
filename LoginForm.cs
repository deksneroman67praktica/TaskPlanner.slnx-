using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

public class LoginForm : Form
{
    TextBox tbLogin, tbPass;

    public LoginForm()
    {
        Ui.Prepare(this);
        Text = "Планировщик задач — вход";
        ClientSize = new Size(820, 460);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var left = new HeroBanner { Dock = DockStyle.Left, Width = 340 };
        Controls.Add(left);

        var body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Back };
        Controls.Add(body);
        body.BringToFront();

        body.Controls.Add(new Label
        {
            Text = "Добро пожаловать", Left = 50, Top = 40, AutoSize = true,
            ForeColor = Theme.Text, Font = new Font("Segoe UI", 18F, FontStyle.Bold)
        });
        Ui.Lbl(body, "Войдите, чтобы продолжить", 52, 84, 380, Theme.Muted);
        tbLogin = Ui.Stacked(body, "Логин", 50, 130, 380, false, "user");
        tbPass = Ui.Stacked(body, "Пароль", 50, 204, 380, true, "lock");
        var enter = Ui.Btn(body, "Войти", 50, 290, 380, DoLogin, "primary", "user");
        Ui.Btn(body, "Регистрация", 50, 338, 184, DoRegister, "neutral", "users");
        Ui.Btn(body, "Настройки", 246, 338, 184, () => OpenSettings(), "neutral", "gear");
        Ui.Lbl(body, "Тестовый вход: user1 / pass1 (администратор)", 50, 392, 380, Theme.Muted);
        AcceptButton = enter;
        Shown += (s, e) => StartupCheck();
    }

    static void AddFeature(Control p, string icon, string text, int y)
    {
        p.Controls.Add(new PictureBox
        {
            Image = Visuals.Icon(icon, Color.White, 20), Left = 44, Top = y, Width = 20, Height = 20,
            BackColor = Color.Transparent
        });
        p.Controls.Add(new Label
        {
            Text = text, Left = 74, Top = y - 1, Width = 220, Height = 24, AutoSize = false,
            ForeColor = Color.White, BackColor = Color.Transparent
        });
    }

    DialogResult OpenSettings()
    {
        using var f = new SettingsForm();
        return f.ShowDialog(this);
    }

    void StartupCheck()
    {
        if (!Db.HasSettings)
        {
            if (OpenSettings() != DialogResult.OK) return;
        }
        try
        {
            string problem = Schema.Diagnose();
            if (problem != null &&
                Ui.Confirm(problem + "\n\nСоздать таблицы и тестовые данные автоматически?"))
            {
                if (Ui.Try(Schema.Run))
                    Ui.Info("Готово: таблицы и тестовые данные созданы. Войдите как user1 / pass1.");
            }
        }
        catch (Exception ex)
        {
            Ui.Error(Db.Friendly(ex));
            OpenSettings();
        }
    }

    void DoLogin()
    {
        string login = tbLogin.Text.Trim();
        string pass = tbPass.Text;
        if (login.Length == 0 || pass.Length == 0)
        {
            Ui.Error("Введите логин и пароль.");
            return;
        }

        DataTable dt = null;
        bool ok = Ui.Try(() => dt = Db.Query(
            "SELECT u.user_id, u.full_name, r.name AS role " +
            "FROM users u JOIN roles r ON r.role_id = u.role_id " +
            "WHERE u.login = @login AND u.password_hash = @hash",
            ("login", login), ("hash", Db.Md5(pass))));
        if (!ok) return;

        if (dt.Rows.Count == 0)
        {
            Ui.Error("Неверный логин или пароль.");
            return;
        }

        Session.UserId = Convert.ToInt32(dt.Rows[0]["user_id"]);
        Session.FullName = Convert.ToString(dt.Rows[0]["full_name"]);
        Session.Role = Convert.ToString(dt.Rows[0]["role"]);
        DialogResult = DialogResult.OK;
    }

    void DoRegister()
    {
        using var f = new RegisterForm();
        if (f.ShowDialog() == DialogResult.OK)
            tbLogin.Text = f.RegisteredLogin;
    }
}
