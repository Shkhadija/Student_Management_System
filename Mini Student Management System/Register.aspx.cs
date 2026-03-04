using System;
using System.Linq;
using Mini_Student_Management_System.Helpers;
using Mini_Student_Management_System.Models;

namespace Mini_Student_Management_System
{
    public partial class Register : System.Web.UI.Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(email))
            {
                lblMessage.Text = "Bütün xanaları doldurun!";
                return;
            }

            string path = Server.MapPath("~/App_Data/users.txt");

            var users = TxtFileHelper.ReadUsers(path);

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                lblMessage.Text = "Bu username artıq mövcuddur!";
                return;
            }

            TxtFileHelper.AddUser(path, new User
            {
                Username = username,
                Password = password,
                Email = email
            });

            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "Qeydiyyat uğurla tamamlandı!";
        }
    }
}