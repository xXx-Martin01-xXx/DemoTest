using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {

            this.productsTableAdapter.Fill(this.shoeShopDataSet.Products);
            this.ordersTableAdapter.Fill(this.shoeShopDataSet1.Orders);
            dataGridView2.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            dataGridView2.Hide();
            dataGridView1.Show();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            dataGridView1.Hide();
            dataGridView2.Show();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {

        }

        private void reductBtn_Click(object sender, EventArgs e)
        {

        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            log_in lgn = new log_in();
            this.Hide();
            lgn.ShowDialog();
        }
    }
}
