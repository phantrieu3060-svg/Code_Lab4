using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSource_Click(object sender, EventArgs e)
        {
           folderBrowserDialog1.Description = "Chọn thư mục nguồn";
           if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
              {
                txbSource.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void btnDes_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.Description = "Chọn thư mục đích";
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txbDes.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            string sourcePath = txbSource.Text;
            string desPath = txbDes.Text;
            if (sourcePath == "" || desPath == "")
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thư mục nguồn và thư mục đích!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(Directory.Exists(sourcePath) == false)
            {
                MessageBox.Show("Thư mục nguồn không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(!Directory.Exists(desPath))
            {
                Directory.CreateDirectory(desPath);
            }
            string[] files = Directory.GetFiles(sourcePath);
            int count = files.Length;
            int copied = 0;
            foreach (string file in files)
            {
                lbStatus.Text = $"Đang sao chép " + file;
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(desPath, fileName);
                File.Copy(file, destFile, true);
                copied++;
                int progress = (int)((double)copied / count * 100);
                progressBar1.Value = progress;
                toolTip1.SetToolTip(progressBar1, "Đang sao chép "+file);
                Application.DoEvents();
            }
            MessageBox.Show("Sao chép hoàn tất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            progressBar1.Value = 0;
            txbSource.Text = "";
            txbDes.Text = "";
            lbStatus.Text = "";
        }
    }
}
