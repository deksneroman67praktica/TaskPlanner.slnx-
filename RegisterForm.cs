using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

public class RegisterForm : Form
{
    TextBox tbLogin, tbFull, tbEmail, tbPass, tbPass2;
    public string RegisteredLogin = "";

    public RegisterForm()
    {
        Ui.Prepare(this);
        Text = "Регистрация";
        ClientSize = new Size(440, 360);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;

        Ui.Header(this, "Регистрация", null, 60);
        var body = Ui.Body(this);
        tbLogin = Ui.Field(body, "Логин *", 24, false, "user");
        tbFull = Ui.Field(body, "ФИО *", 64, false, "user");
        tbEmail = Ui.Field(body, "Email *", 104, false, "mail");
        tbPass = Ui.Field(body, "Пароль *", 144, true, "lock");
        tbPass2 = Ui.Field(body, "Повтор пароля *", 184, true, "lock");
        tbLogin.MaxLength = 50; tbFull.MaxLength = 100; tbEmail.MaxLength = 100;

        var ok = Ui.Btn(body, "Зарегистрироваться", 160, 240, 160, Register, "success");
        Ui.Btn(body, "Отмена", 330, 240, 80, () => DialogResult = DialogResult.Cancel, "neutral");
        Ui.Lbl(body, "Пароль — не короче 6 символов", 24, 290, 380, Theme.Muted);
        AcceptButton = ok;
    }

    void Register()
    {
        string login = tbLogin.Text.Trim();
        string full = tbFull.Text.Trim();
        string email = tbEmail.Text.Trim();
        string pass = tbPass.Text;

        if (login.Length < 3) { Ui.Error("Логин должен быть не короче 3 символов."); return; }
        if (full.Length == 0) { Ui.Error("Укажите ФИО."); return; }
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { Ui.Error("Некорректный email. Пример: name@mail.ru"); return; }
        if (pass.Length < 6) { Ui.Error("Пароль должен быть не короче 6 символов."); return; }
        if (pass != tbPass2.Text) { Ui.Error("Пароли не совпадают."); return; }

        bool ok = Ui.Try(() => Db.Exec(
            "INSERT INTO users(login, password_hash, full_name, email, role_id) " +
            "VALUES (@login, @hash, @full, @email, (SELECT role_id FROM roles WHERE name = 'Пользователь'))",
            ("login", login), ("hash", Db.Md5(pass)), ("full", full), ("email", email)));
        if (!ok) return;

        RegisteredLogin = login;
        Ui.Info("Регистрация выполнена. Теперь войдите в систему.");
        DialogResult = DialogResult.OK;
    }
}
