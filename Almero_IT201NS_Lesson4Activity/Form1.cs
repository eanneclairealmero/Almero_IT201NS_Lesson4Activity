using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Almero_IT201NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void label33_Click(object sender, EventArgs e)
        {

        }

        private void label34_Click(object sender, EventArgs e)
        {

        }

        private void label38_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtSSS.Text = "0.00";
            txtPH.Text = "0.00";
            txtPagibig.Text = "0.00";
            txtTax.Text = "0.00";
            txtSSSL.Text = "0.00";
            txtPI.Text = "0.00";
            txtDeposit.Text = "0.00";
            txtSavings.Text = "0.00";
            txtSalaryL.Text = "0.00";
            txtOthersL.Text = "0.00";
            cboxOther.Text = "Select other deduction";
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void txtRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                    !char.IsControl(e.KeyChar) &&
                    e.KeyChar != '.')
            {e.Handled = true;
            }
        }

        private void txtRateO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                    !char.IsControl(e.KeyChar) &&
                    e.KeyChar != '.')

                { e.Handled = true; }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (txtRate.Text == "" ||
                txtHours.Text == "")
            {
                MessageBox.Show("Please fill out all required fields.");
                return;
            }
            double rate = Convert.ToDouble(txtRate.Text);
            double hours = Convert.ToDouble(txtHours.Text);
            double income = rate * hours;

            txtIncome.Text = income.ToString();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
