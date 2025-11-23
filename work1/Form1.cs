using System;
using System.Windows.Forms;

namespace work1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2(this);
            frm2.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}