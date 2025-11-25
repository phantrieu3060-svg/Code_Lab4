using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Forms;

namespace Bai04
{
    public partial class Form1 : Form
    {
        private bool isNewFile= true;
        private string currentFilePath= string.Empty;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbbFont.Items.Clear();
            foreach (FontFamily font in FontFamily.Families)
                cbbFont.Items.Add(font.Name);
            cbbFont.SelectedItem = "Tahoma";
            cbbSize.SelectedItem = "14";
            rtbArea.Font = new Font(cbbFont.SelectedItem.ToString(), float.Parse(cbbSize.SelectedItem.ToString()));
        }

        private void mnuFont_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowDialog();
            if (fontDialog1.Font != null)
            {
                rtbArea.SelectionFont = fontDialog1.Font;
                cbbFont.SelectedItem = fontDialog1.Font.Name;
                cbbSize.SelectedItem = fontDialog1.Font.Size.ToString();
            }
        }

        private void cbbFont_SelecteđInexChanged (object sender, EventArgs e)
        {
            if (rtbArea.SelectionFont != null)
                rtbArea.SelectionFont= new Font(cbbFont.SelectedItem.ToString(), rtbArea.SelectionFont.Size, rtbArea.SelectionFont.Style);
            else
                rtbArea.SelectionFont = new Font(cbbFont.SelectedItem.ToString(), rtbArea.Font.Size, rtbArea.Font.Style);
        }
        private void cbbSize_SelectedIexChanged(object sender, EventArgs e)
        {
            if (rtbArea.SelectionFont != null)
                rtbArea.SelectionFont = new Font(rtbArea.SelectionFont.FontFamily.Name, float.Parse(cbbSize.SelectedItem.ToString()),rtbArea.SelectionFont.Style);
            else
                rtbArea.SelectionFont = new Font(rtbArea.Font.FontFamily.Name, float.Parse(cbbSize.SelectedItem.ToString()), rtbArea.Font.Style);
        }

        private void New_Click(object sender, EventArgs e)
        {
            rtbArea.Clear();
            cbbFont.SelectedItem= "Tahoma";
            cbbSize.SelectedItem = "14";
            rtbArea.Font= new Font(cbbFont.SelectedItem.ToString(), float.Parse(cbbSize.SelectedItem.ToString()));
            isNewFile = true;
        }
        private void Save_Click(object sender, EventArgs e)
        {
            if (!isNewFile)
            {
                rtbArea.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu thành công!","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }
            saveFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf";
            saveFileDialog1.Title = "Lưu nội dung";
            DialogResult result = saveFileDialog1.ShowDialog();
            currentFilePath= saveFileDialog1.FileName;
            if (result == DialogResult.OK)
            {
                rtbArea.SaveFile(saveFileDialog1.FileName,RichTextBoxStreamType.RichText);
            }
            isNewFile= false;
        }

        private void Open_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "File|*.rtf;*.txt";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog1.FileName;
                if (openFileDialog1.FileName != "")
                {
                    if (openFileDialog1.FileName.EndsWith(".txt"))
                        rtbArea.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                    else
                        rtbArea.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
                }
                isNewFile = false;
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Bold);
        }
        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }

        private void btnUnderlined_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Underline);
        }
        private void ToggleStyle(FontStyle style)
        {
            if (rtbArea.SelectionFont != null)
            {
                Font currentFont = rtbArea.SelectionFont;
                FontStyle newStyle;
                if (currentFont.Style.HasFlag(style))
                {
                    newStyle = currentFont.Style & ~style;
                }
                else
                {
                    newStyle = currentFont.Style | style;
                }

                rtbArea.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
            else
            {
                Font currentFont = new Font(rtbArea.Font.ToString(), rtbArea.Font.Size, rtbArea.Font.Style);
                FontStyle newStyle;
                if (currentFont.Style.HasFlag(style))
                {
                    newStyle = currentFont.Style & ~style;
                }
                else
                {
                    newStyle = currentFont.Style | style;
                }
                rtbArea.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
            
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
