using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoFinal
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
        }

        private void LogInForm_Load(object sender, EventArgs e)
        {
            passwordTextBox.UseSystemPasswordChar = true;
            passwordCheckBox.Checked = false;
        }

        private void passwordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (passwordCheckBox.Checked == false)
            {
                passwordTextBox.UseSystemPasswordChar = true;
            }
            else
            {
                passwordTextBox.UseSystemPasswordChar= false;
            }
        }

        private void enterBtn_Click(object sender, EventArgs e)
        {
            string login = loginTextBox.Text;
            string password = passwordTextBox.Text;

            SqlConnection connection = new SqlConnection(Properties.Settings.Default.ShoeShopConnectionString);

            connection.Open();
            string querry = $"select Id, username, password, RoleId from Users where username = '{login}' and password = '{password}'";
            SqlCommand command = new SqlCommand(querry, connection);

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count == 1)
            {
                MessageBox.Show("Вы успешно вошли!", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int userRoleId = Convert.ToInt32(table.Rows[0]["RoleId"]);

                if (userRoleId == 1)
                {
                    GuestForm frmC = new GuestForm(); //нужная форма
                    this.Hide();
                    frmC.ShowDialog();

                }
                else if (userRoleId == 2)
                {
                    GuestForm frmM = new GuestForm(); //нужная форма
                    this.Hide();
                    frmM.ShowDialog();
                }
                else if (userRoleId == 3)
                {
                    GuestForm frmA = new GuestForm(); //нужная форма
                    this.Hide();
                    frmA.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Такого аккаунта не существует!", "Аккаунта не существует!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void guestMode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            GuestForm gFrm = new GuestForm();
            this.Hide();
            gFrm.ShowDialog();
        }




        private void loginTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
