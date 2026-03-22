using System;
using System.IO;

namespace LaboratoryClass7
{
    public partial class Registration : System.Web.UI.Page
    {
        private const int MaxAttempts = 3;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["Attempts"] = 0;
            }
        }

        protected void ButtonRegister_Click(object sender, EventArgs e)
        {
            int currentAttempts = (int)ViewState["Attempts"];

            if (currentAttempts >= MaxAttempts)
            {
                LabelStatus.Text = "Доступ заблоковано через перевищення ліміту спроб.";
                ButtonRegister.Enabled = false;
                return;
            }

            string inputLogin = TextBoxLogin.Text.Trim();
            string inputPass = TextBoxPass.Text.Trim();

            string loginFilePath = Server.MapPath("~/App_Data/login.txt");
            string passFilePath = Server.MapPath("~/App_Data/pass.txt");
            string dataFilePath = Server.MapPath("~/App_Data/users_data.txt");

            try
            {
                string validLogin = File.ReadAllText(loginFilePath).Trim();
                string validPass = File.ReadAllText(passFilePath).Trim();

                if (inputLogin == validLogin && inputPass == validPass)
                {
                    string userData = $"ПІБ: {TextBoxFullName.Text}, Вік: {TextBoxAge.Text}, Дата: {DateTime.Now}\n";
                    File.AppendAllText(dataFilePath, userData);

                    LabelStatus.ForeColor = System.Drawing.Color.Green;
                    LabelStatus.Text = "Реєстрація успішно завершена! Дані збережено.";

                    ViewState["Attempts"] = 0;
                }
                else
                {
                    currentAttempts++;
                    ViewState["Attempts"] = currentAttempts;

                    LabelStatus.ForeColor = System.Drawing.Color.Red;
                    int attemptsLeft = MaxAttempts - currentAttempts;

                    if (attemptsLeft > 0)
                    {
                        LabelStatus.Text = $"Пароль або логін невірні. Залишилось спроб: {attemptsLeft}.";
                    }
                    else
                    {
                        LabelStatus.Text = "Пароль або логін невірні. Форму заблоковано.";
                        ButtonRegister.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                LabelStatus.Text = $"Помилка читання/запису файлів: {ex.Message}. Перевірте чи існують login.txt та pass.txt у папці App_Data.";
            }
        }
    }
}