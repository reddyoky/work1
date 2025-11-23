using System;
using System.Windows.Forms;

namespace work1
{
    public partial class Form2 : Form
    {
        private Form1 _form1;

        public Form2(Form1 form1)
        {
            InitializeComponent();
            _form1 = form1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            _form1.textBox1.Text = textBox2.Text;

            this.Close();
        }
    }
}