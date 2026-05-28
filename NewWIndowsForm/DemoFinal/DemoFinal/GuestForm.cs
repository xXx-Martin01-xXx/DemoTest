using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoFinal
{
    public partial class GuestForm : Form
    {
        public GuestForm()
        {
            InitializeComponent();
            dataGridView1.CellFormatting += DataGridView1_CellFormatting;
        }

        private void GuestForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "shoeShopDataSet.Products". При необходимости она может быть перемещена или удалена.
            this.productsTableAdapter.Fill(this.shoeShopDataSet.Products);

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogInForm lgFrm = new LogInForm();
            this.Hide();
            lgFrm.ShowDialog();
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Проверяем, что обрабатывается столбец "Discount" и значение не null
            if (dataGridView1.Columns[e.ColumnIndex].Name == "discountDataGridViewTextBoxColumn" && e.Value != null)
            {
                int discount = Convert.ToInt32(e.Value);
                if (discount >= 15)
                {
                    // Устанавливаем цвет фона ячейки
                    e.CellStyle.BackColor = Color.Orange;
                    // (опционально) Можно также изменить цвет текста
                    // e.CellStyle.ForeColor = Color.DarkGreen;
                }
                else
                {
                    // Можно сбросить стиль для остальных ячеек, чтобы не сохранялась заливка от предыдущих проходов
                    e.CellStyle.BackColor = dataGridView1.DefaultCellStyle.BackColor;
                }
            }
        }
    }
}
