using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Calculator
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
            
        }


        void SetProblem(Button button)
        {
            string Input = button.Text;
            string Operators = "+-/*";
            if (lblProblem.Text.Length == 0 && Operators.Contains(Input))
                return;
            int MathProblemLength = lblProblem.Text.Length - 1;
            string LastChar = lblProblem.Text.Length > 0 ? lblProblem.Text[MathProblemLength].ToString() : "";

            if (Operators.Contains(Input) && Operators.Contains(LastChar))
                return;

            lblProblem.Text += button.Text;
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            lblProblem.Text = "";
        }
        void CalculateResult()
        {
            string MathProblem = lblProblem.Text;
            var result = new DataTable().Compute(MathProblem, null);
            lblProblem.Text = result.ToString();
        }
        private void button_Click(object sender, EventArgs e)
        {
            SetProblem((Button)sender);
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            CalculateResult();
        }
    }
}
