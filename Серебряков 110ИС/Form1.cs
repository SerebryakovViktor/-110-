using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Серебряков_110ИС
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

        private void button1_Click(object sender, EventArgs e)
        {
            int x, y, ot;
            x = int.Parse(textBox1.Text);
            y = int.Parse(textBox2.Text);
            ot = 2 * (5 * x + 6 * y) / 5;
            string otvStr = ot.ToString();
            label12.Text = otvStr;
        }
    }
}
