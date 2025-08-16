using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel
{
    public partial class DailyCheckOut : Form
    {
        public DailyCheckOut()
        {
            InitializeComponent();
        }

        private void DailyCheckOut_Load(object sender, EventArgs e)
        {
            var customers = CustomerRepository.GetCustomers();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = customers;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home home = new Home();
            home.ShowDialog();

        }
    }
}
