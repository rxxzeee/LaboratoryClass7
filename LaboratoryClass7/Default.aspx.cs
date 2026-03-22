using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

namespace LaboratoryClass7
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            string lastName = TextBox1.Text.Trim();
            string firstName = TextBox2.Text.Trim();
            string middleName = TextBox3.Text.Trim();
            string email = TextBox4.Text.Trim();

            string result = $"<strong>Ім'я:</strong> {firstName}<br/>";

            int lastNameLength = lastName.Replace(" ", "").Length;
            result += $"<strong>Кількість літер у прізвищі:</strong> {lastNameLength}<br/>";

            string[] words = { lastName, firstName, middleName };
            string longestWord = words.OrderByDescending(w => w.Length).FirstOrDefault();
            result += $"<strong>Найдовше слово:</strong> {longestWord}<br/>";

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            bool isEmailValid = Regex.IsMatch(email, emailPattern);

            if (isEmailValid)
            {
                result += "<strong>Email:</strong> Формат вірний.<br/>";
            }
            else
            {
                result += "<strong>Email:</strong> Не є валідною адресою.<br/>";
            }

            Label1.Text = result;
        }
    }
}