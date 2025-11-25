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
    public partial class Form2 : Form
    {
        public event Action<string,string,string,string> OnAddRow;
        public Form2()
        {
            InitializeComponent();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txbID.Text == "" || txbName.Text == "" || cbbKhoa.SelectedItem == null || txbDiem.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!","Lỗi",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            if (!Double.TryParse(txbDiem.Text, out double diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm số không hợp lệ!","Lỗi",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            OnAddRow?.Invoke(txbID.Text, txbName.Text, cbbKhoa.SelectedItem.ToString(), txbDiem.Text);
            this.Close();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
