using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Op_Master
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            int number1, number2, total, cross, differance, division;
            number1 = Convert.ToInt16(textBox1.Text);
            number2 = Convert.ToInt16(textBox2.Text);
            total = number1 + number2;
            cross = number1 * number2;
            differance = number1 - number2;
            division = number1 / number2;
            MessageBox.Show("Total : " + total + "\n " + "Differance : " + differance + "\n" +  "Cross :" + cross + "\n " + "Division :" + division);


        }
    }
}
