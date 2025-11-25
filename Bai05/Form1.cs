using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Add_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            
            form2.OnAddRow += (id, name, khoa, diem) =>
            {
                dataGridView1.Rows.Add((dataGridView1.Rows.Count).ToString(),id, name, khoa, diem);
            };
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txbSearch_TextChanged(object sender, EventArgs e)
        {
            string filterText = txbSearch.Text;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                bool isVisible = string.IsNullOrEmpty(filterText) ||
                                 row.Cells["colName"].Value.ToString().IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;
                row.Visible = isVisible;
            }
        }
    }
}
