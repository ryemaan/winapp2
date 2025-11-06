using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Win1
{
    public partial class frmcalc : Form
    {
        public frmcalc()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmtest_Load(object sender, EventArgs e)
        {

        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
       
        private double summ(double a, double b)
        {
            return a + b;
        }
        private double subtraction(double a, double b)
        {
            return a - b;
        }
        private double multiplication(double a, double b)
        {
            return a * b;
        }
        private double division(double a, double b)
        {
            return a / b;
        }
        private void num1txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void num2lbl_Click(object sender, EventArgs e)
        {

        }
        private void summbtn_Click(object sender, EventArgs e)
        {
            if (num1txt.Text == "" || num2txt.Text == "")
            {
                MessageBox.Show("You need to write num1 or num2");
                return;
            }
            num3txt.Text = Convert.ToString(summ(Convert.ToDouble(num1txt.Text), Convert.ToDouble(num2txt.Text)));
        }
        private void substractionbtn_Click(object sender, EventArgs e)
        {
            if (num1txt.Text == "" || num2txt.Text == "")
            {
                MessageBox.Show("You need to write num1 or num2");
                return;
            }
            num3txt.Text = Convert.ToString(subtraction(Convert.ToDouble(num1txt.Text), Convert.ToDouble(num2txt.Text)));
        }
        private void multiplicationbtn_Click(object sender, EventArgs e)
        {
            if (num1txt.Text == "" || num2txt.Text == "")
            {
                MessageBox.Show("You need to write num1 or num2");
                return;
            }
            num3txt.Text = Convert.ToString(multiplication(Convert.ToDouble(num1txt.Text), Convert.ToDouble(num2txt.Text)));
        }
        private void divisionbtn_Click(object sender, EventArgs e)
        {
            if (num1txt.Text == "" || num2txt.Text == "")
            {
                MessageBox.Show("You need to write num1 or num2");
                return;
            }
            num3txt.Text = Convert.ToString(division(Convert.ToDouble(num1txt.Text), Convert.ToDouble(num2txt.Text)));
        }
    }
}
