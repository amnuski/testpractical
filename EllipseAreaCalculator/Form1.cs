using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EllipseAreaCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

                private void btnCalculate_Click(object sender, EventArgs e)
        {
            double a, b;

            // Check for blank inputs
            if (string.IsNullOrWhiteSpace(txtA.Text) || string.IsNullOrWhiteSpace(txtB.Text))
            {
                MessageBox.Show("Please enter values for both A and B.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check for non-numeric or invalid input
            if (!double.TryParse(txtA.Text, out a) || !double.TryParse(txtB.Text, out b))
            {
                MessageBox.Show("Please enter valid numeric values for A and B.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check for zero or negative input
            if (a <= 0 || b <= 0)
            {
                MessageBox.Show("Values for A and B must be greater than zero.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Perform calculation
            double area = Math.PI * a * b;
            lblResult.Text = "Area: " + area.ToString("F2");
            // Add to history
            string record = "A=" + a + ", B= " + b + ", Area=" + area.ToString("F2");
            history.Add(record);
        }
       
        
        // To store calculation history
        private List<string> history = new List<string>();


        private void isHistory_Click(object sender, EventArgs e)
        {
         

        }

    

        private void btnHistory_Click_1(object sender, EventArgs e)
        {
            hoistory.Items.Clear();
            foreach (var item in history)
            {
                hoistory.Items.Add(item);
            }

        }

        private void clear_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            lblResult.Text = "";
            hoistory.Items.Clear();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
