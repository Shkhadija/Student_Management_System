using Mini_Student_Management_System.Helpers;
using Mini_Student_Management_System.Models;
using System;
using System.Linq;

namespace Mini_Student_Management_System
{
    public partial class Students : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lblWelcome.Text = "Welcome back, " + Session["username"].ToString();

            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private string GetStudentsPath()
        {
            return Server.MapPath("~/App_Data/students.txt");
        }

        private void BindGrid()
        {
            string path = GetStudentsPath();
            gvStudents.DataSource = TxtFileHelper.ReadStudents(path);
            gvStudents.DataBind();
        }

        // ==========================
        // ADD
        // ==========================
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string surname = txtSurname.Text.Trim();
            string number = txtNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(number))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Bütün xanaları doldurun!";
                return;
            }

            string path = GetStudentsPath();
            var students = TxtFileHelper.ReadStudents(path);

            if (students.Any(s => s.Number.Trim().Equals(number, StringComparison.OrdinalIgnoreCase)))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Bu tələbə nömrəsi artıq mövcuddur!";
                return;
            }

            TxtFileHelper.AddStudent(path, new Student
            {
                Name = name,
                Surname = surname,
                Number = number
            });

            txtName.Text = "";
            txtSurname.Text = "";
            txtNumber.Text = "";

            lblMsg.ForeColor = System.Drawing.Color.Green;
            lblMsg.Text = "Tələbə əlavə olundu!";

            BindGrid();
        }

        // ==========================
        // DELETE
        // ==========================
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            var btn = (System.Web.UI.WebControls.Button)sender;
            string number = btn.CommandArgument.Trim();

            string path = GetStudentsPath();
            var students = TxtFileHelper.ReadStudents(path);

            students = students
                .Where(s => !s.Number.Trim().Equals(number, StringComparison.OrdinalIgnoreCase))
                .ToList();

            TxtFileHelper.WriteStudents(path, students);

            lblMsg.ForeColor = System.Drawing.Color.Green;
            lblMsg.Text = "Tələbə silindi!";

            BindGrid();
        }

        // ==========================
        // EDIT / CANCEL / UPDATE
        // ==========================
        protected void gvStudents_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvStudents.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvStudents_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvStudents.EditIndex = -1;
            BindGrid();
        }

        protected void gvStudents_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            string number = gvStudents.DataKeys[e.RowIndex].Value.ToString();

            var row = gvStudents.Rows[e.RowIndex];

         
            string newName = ((System.Web.UI.WebControls.TextBox)row.Cells[0].Controls[0]).Text.Trim();
            string newSurname = ((System.Web.UI.WebControls.TextBox)row.Cells[1].Controls[0]).Text.Trim();

            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newSurname))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Ad və Soyad boş ola bilməz!";
                return;
            }

            string path = GetStudentsPath();
            var students = TxtFileHelper.ReadStudents(path);

            var st = students.FirstOrDefault(s => s.Number.Trim().Equals(number.Trim(), StringComparison.OrdinalIgnoreCase));
            if (st != null)
            {
                st.Name = newName;
                st.Surname = newSurname;
            }

            TxtFileHelper.WriteStudents(path, students);

            gvStudents.EditIndex = -1;

            lblMsg.ForeColor = System.Drawing.Color.Green;
            lblMsg.Text = "Tələbə məlumatı yeniləndi!";

            BindGrid();
        }
    }
}