using System;
using System.Linq;
using Mini_Student_Management_System.Helpers;

namespace Mini_Student_Management_System
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblMessage.Text = "Username və Password doldurun!";
                return;
            }

            string path = Server.MapPath("~/App_Data/users.txt");
            var users = TxtFileHelper.ReadUsers(path);

            var user = users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            if (user == null)
            {
                lblMessage.Text = "Username və ya Password yanlışdır!";
                return;
            }

            Session["username"] = user.Username;

            var ck = new System.Web.HttpCookie("username", user.Username);
            ck.Expires = DateTime.Now.AddDays(7);
            Response.Cookies.Add(ck);

            Response.Redirect("Students.aspx");
        }

        protected void btnGoRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }
    }
}