using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp2
{
    public partial class log_in : Form
    {
        public log_in()
        {
            InitializeComponent();
        }

        private void log_in_Load(object sender, EventArgs e)
        {
            textBox_password.UseSystemPasswordChar = true;
            checkBox1.Checked = false;
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            string login = textBox_login.Text;
            string password = textBox_password.Text;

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
                    FormAdmin frmAdmin = new FormAdmin();
                    this.Hide();
                    frmAdmin.ShowDialog();

                }
                else if (userRoleId == 2)
                {
                    FormManager frmManager = new FormManager();
                    this.Hide();
                    frmManager.ShowDialog();
                }
                else if (userRoleId == 3)
                {
                    FormAdmin frmA = new FormAdmin();
                    this.Hide();
                    frmA.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Такого аккаунта не существует!", "Аккаунта не существует!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                textBox_password.UseSystemPasswordChar = true;
            }
            else
            {
                textBox_password.UseSystemPasswordChar = false;
            }
        }

        private void linkLabel_Guest_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormGuest frmG = new FormGuest();
            this.Hide();
            frmG.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
