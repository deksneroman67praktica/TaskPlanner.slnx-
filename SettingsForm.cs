using System;
using System.Drawing;
using System.Windows.Forms;

public class SettingsForm : Form
{
    TextBox tbHost, tbPort, tbUser, tbPass;
    ComboBox cbDb;
    readonly string[] old;

    public SettingsForm()
    {
        old = new[] { Db.Host, Db.Port, Db.Database, Db.Username, Db.Password };

        Ui.Prepare(this);
        Text = "Подключение к базе";
        ClientSize = new Size(440, 430);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;

        Ui.Header(this, "Подключение к базе", "Данные те же, что в pgAdmin", 70);
        var body = Ui.Body(this);

        tbHost = Ui.Field(body, "Сервер (Host)", 24, false, "db");
        tbPort = Ui.Field(body, "Порт", 64);

        Ui.Lbl(body, "База данных", 24, 107, 136);
        cbDb = new ComboBox { Left = 160, Top = 104, Width = 160, DropDownStyle = ComboBoxStyle.DropDown };
        Ui.StyleInput(cbDb);
        body.Controls.Add(cbDb);
        Ui.Btn(body, "Список", 330, 100, 80, ShowDatabases, "neutral");

        tbUser = Ui.Field(body, "Пользователь", 144, false, "user");
        tbPass = Ui.Field(body, "Пароль", 184, true, "lock");

        tbHost.Text = Db.Host;
        tbPort.Text = Db.Port;
        cbDb.Text = Db.Database;
        tbUser.Text = Db.Username;
        tbPass.Text = Db.Password;

        Ui.Btn(body, "Проверить", 24, 240, 120, Check, "primary", "check");
        Ui.Btn(body, "Сохранить", 154, 240, 120, SaveAndClose, "success");
        Ui.Btn(body, "Отмена", 284, 240, 126, Cancel, "neutral");
        Ui.Btn(body, "Создать таблицы и тестовые данные", 24, 288, 386, CreateTables, "neutral", "db");
        Ui.Lbl(body, "Сначала нажмите «Список» и выберите свою базу.", 24, 338, 390, Theme.Muted);
    }

    void Apply()
    {
        Db.Host = tbHost.Text.Trim();
        Db.Port = tbPort.Text.Trim();
        Db.Database = cbDb.Text.Trim();
        Db.Username = tbUser.Text.Trim();
        Db.Password = tbPass.Text;
    }

    void ShowDatabases()
    {
        Apply();
        Ui.Try(() =>
        {
            var list = Db.ListDatabases();
            cbDb.Items.Clear();
            cbDb.Items.AddRange(list.ToArray());
            cbDb.DroppedDown = true;
        });
    }

    void Check()
    {
        Apply();
        Ui.Try(() =>
        {
            string problem = Schema.Diagnose();
            if (problem != null)
            {
                if (Ui.Confirm(problem + "\n\nСоздать таблицы и тестовые данные автоматически?"))
                {
                    Schema.Run();
                    Ui.Info("Готово: таблицы и тестовые данные созданы.");
                }
                return;
            }
            int users = Convert.ToInt32(Db.Scalar("SELECT count(*) FROM users"));
            int tasks = Convert.ToInt32(Db.Scalar("SELECT count(*) FROM tasks"));
            Ui.Info("Подключение успешно. Пользователей: " + users + ", задач: " + tasks + ".");
        });
    }

    void CreateTables()
    {
        Apply();
        Ui.Try(() =>
        {
            if (!Ui.Confirm("В базе «" + Db.Database + "» таблицы приложения будут созданы заново вместе с тестовыми данными. Продолжить?"))
                return;
            Schema.Run();
            Ui.Info("Готово: таблицы и тестовые данные созданы.");
        });
    }

    void SaveAndClose()
    {
        Apply();
        if (Ui.Try(Db.SaveSettings))
            DialogResult = DialogResult.OK;
    }

    void Cancel()
    {
        Db.Host = old[0]; Db.Port = old[1]; Db.Database = old[2]; Db.Username = old[3]; Db.Password = old[4];
        DialogResult = DialogResult.Cancel;
    }
}
