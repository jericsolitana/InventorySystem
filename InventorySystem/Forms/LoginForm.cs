using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventorySystem.Forms;


namespace InventorySystem.Forms
{
    public partial class LoginForm : Form
    {

        public static InventorySystem.Models.User CurrentUser { get; private set; }
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter username and password.";
                lblError.Visible = true;
                return;
            }

            string sql = "SELECT Id, Username, Role FROM Users WHERE Username=@u AND Password=@p";
            var parameters = new[]
            {
        new System.Data.SQLite.SQLiteParameter("@u", username),
        new System.Data.SQLite.SQLiteParameter("@p", password)
    };

            var result = InventorySystem.Database.DatabaseHelper.ExecuteQuery(sql, parameters);

            if (result.Rows.Count > 0)
            {
                CurrentUser = new InventorySystem.Models.User
                {
                    Id = Convert.ToInt32(result.Rows[0]["Id"]),
                    Username = result.Rows[0]["Username"].ToString(),
                    Role = result.Rows[0]["Role"].ToString()
                };

                new MainForm().Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "Invalid username or password.";
                lblError.Visible = true;
                txtPassword.Clear();
            }
        }
    }
}
