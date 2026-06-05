using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SomarNumeros
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void somar_Click(object sender, EventArgs e)
        {
            int num1, num2, result;

            num1 = Convert.ToInt32(textBox1.Text);
            num2 = Convert.ToInt32(textBox2.Text);

            result = num1 + num2;

            label2.Text = result.ToString();

        }

        private void limpar_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            textBox2.Text = "0";

            label2.Text = "0";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 novoform = new Form2();

            novoform.Show();
        }
    }
}
