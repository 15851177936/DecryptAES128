using LMStringConvertLib;
using System;
using System.Windows.Forms;

namespace DecryptAES128
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button_translate_Click(object sender, EventArgs e)
        {
            if (textBox_translate_before.Text == String.Empty)
            {
                MessageBox.Show("转换字符为空！");
                return;
            }
            textBox_translate_after.Text = LMStringConvertManager.DecryptAES128(textBox_translate_before.Text);
        }
    }
}
