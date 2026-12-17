using System;
using System.Windows.Forms;

namespace calculator
{
    public partial class Form1 : Form
    {
        private double firstNumber = 0;
        private string currentOperator = "";
        private bool isNewEntry = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void AppendDigit(string digit)
        {
            if (isNewEntry || txtDisplay.Text == "0")
            {
                txtDisplay.Text = digit;
                isNewEntry = false;
            }
            else
            {
                txtDisplay.Text += digit;
            }
        }

        private void SetOperator(string op)
        {
            if (double.TryParse(txtDisplay.Text, out double num))
            {
                firstNumber = num;
                currentOperator = op;
                isNewEntry = true;
            }
        }

        // Digits (button11 is your "3" button)
        private void btn0_Click(object sender, EventArgs e) { AppendDigit("0"); }
        private void btn1_Click(object sender, EventArgs e) { AppendDigit("1"); }
        private void btn2_Click(object sender, EventArgs e) { AppendDigit("2"); }
        private void button11_Click(object sender, EventArgs e) { AppendDigit("3"); }
        private void btn4_Click(object sender, EventArgs e) { AppendDigit("4"); }
        private void btn5_Click(object sender, EventArgs e) { AppendDigit("5"); }
        private void btn6_Click(object sender, EventArgs e) { AppendDigit("6"); }
        private void btn7_Click(object sender, EventArgs e) { AppendDigit("7"); }
        private void btn8_Click(object sender, EventArgs e) { AppendDigit("8"); }
        private void btn9_Click(object sender, EventArgs e) { AppendDigit("9"); }

        // Operators
        private void btnAdd_Click(object sender, EventArgs e) { SetOperator("+"); }
        private void btnSubtract_Click(object sender, EventArgs e) { SetOperator("-"); }
        private void btnMultiply_Click(object sender, EventArgs e) { SetOperator("*"); }
        private void btnDivide_Click(object sender, EventArgs e) { SetOperator("/"); }

        // Decimal
        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (isNewEntry)
            {
                txtDisplay.Text = "0.";
                isNewEntry = false;
            }
            else if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        // Equals
        private void btnEquals_Click(object sender, EventArgs e)
        {
            try
            {
                double secondNumber = double.Parse(txtDisplay.Text);
                double result = 0;

                switch (currentOperator)
                {
                    case "+": result = firstNumber + secondNumber; break;
                    case "-": result = firstNumber - secondNumber; break;
                    case "*": result = firstNumber * secondNumber; break;
                    case "/":
                        if (secondNumber == 0)
                            throw new DivideByZeroException("Cannot divide by zero.");
                        result = firstNumber / secondNumber;
                        break;
                    default:
                        return;
                }

                txtDisplay.Text = result.ToString();
                currentOperator = "";
                isNewEntry = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Calculation Error");
                txtDisplay.Text = "0";
                isNewEntry = true;
            }
        }

        // Clear / CE / Backspace
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            firstNumber = 0;
            currentOperator = "";
            isNewEntry = true;
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            isNewEntry = true;
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
            else
            {
                txtDisplay.Text = "0";
                isNewEntry = true;
            }
        }

        // Percent / Sign / 1/x / x^2 / sqrt
        private void btnPercent_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double num))
            {
                txtDisplay.Text = (num / 100).ToString();
                isNewEntry = true;
            }
        }

        private void btnPlusMinus_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double num) && num != 0)
            {
                txtDisplay.Text = (-num).ToString();
            }
        }

        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double num))
            {
                if (num == 0)
                {
                    MessageBox.Show("Cannot divide by zero.", "Math Error");
                    return;
                }
                txtDisplay.Text = (1 / num).ToString();
                isNewEntry = true;
            }
        }

        private void btnSquare_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double num))
            {
                txtDisplay.Text = (num * num).ToString();
                isNewEntry = true;
            }
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double num))
            {
                if (num < 0)
                {
                    MessageBox.Show("Cannot calculate square root of a negative number.", "Math Error");
                    return;
                }
                txtDisplay.Text = Math.Sqrt(num).ToString();
                isNewEntry = true;
            }
        }

        // Menu Navigation
        private void btnMenu_Click(object sender, EventArgs e)
        {
            panelMenu.Visible = !panelMenu.Visible;
            if (panelMenu.Visible)
            {
                panelMenu.BringToFront();
            }
        }

        private void btnNavStandard_Click(object sender, EventArgs e)
        {
            lblMode.Text = "Standard";
            panelStandard.Visible = true;
            panelScientific.Visible = false;
            panelProgrammer.Visible = false;
            panelMenu.Visible = false;
            txtDisplay.Text = "0";
            isNewEntry = true;
        }

        private void btnNavScientific_Click(object sender, EventArgs e)
        {
            lblMode.Text = "Scientific";
            panelStandard.Visible = false;
            panelScientific.Visible = true;
            panelProgrammer.Visible = false;
            panelMenu.Visible = false;
            txtDisplay.Text = "0";
            isNewEntry = true;
        }

        private void btnNavProgrammer_Click(object sender, EventArgs e)
        {
            lblMode.Text = "Programmer";
            panelStandard.Visible = false;
            panelScientific.Visible = false;
            panelProgrammer.Visible = true;
            panelMenu.Visible = false;
            txtDisplay.Text = "0";
            isNewEntry = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}