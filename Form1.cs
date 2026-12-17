using System;
using System.Windows.Forms;

namespace calculator
{
    public partial class Form1 : Form
    {
        private double firstNumber = 0;
        private string currentOperator = "";
        private bool isNewEntry = true;
        private long progFirstNumber = 0;
        private string progOperator = "";
        private int currentBase = 10; 
        private bool isProgNewEntry = true;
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

        
        private void btn0_Click(object sender, EventArgs e) 
        { 
            AppendDigit("0"); 
        }
        private void btn1_Click(object sender, EventArgs e) 
        { 
            AppendDigit("1"); 
        }
        private void btn2_Click(object sender, EventArgs e) 
        {
            AppendDigit("2"); 
        }
        private void button11_Click(object sender, EventArgs e) 
        { 
            AppendDigit("3"); 
        }
        private void btn4_Click(object sender, EventArgs e) 
        { 
            AppendDigit("4"); 
        }
        private void btn5_Click(object sender, EventArgs e) 
        { 
            AppendDigit("5"); 
        }
        private void btn6_Click(object sender, EventArgs e) 
        { 
            AppendDigit("6");
        }
        private void btn7_Click(object sender, EventArgs e) 
        { 
            AppendDigit("7"); 
        }
        private void btn8_Click(object sender, EventArgs e) 
        { 
            AppendDigit("8"); 
        }
        private void btn9_Click(object sender, EventArgs e) 
        { 
            AppendDigit("9"); 
        }

        
        private void btnAdd_Click(object sender, EventArgs e) 
        { 
            SetOperator("+"); 
        }
        private void btnSubtract_Click(object sender, EventArgs e) 
        { 
            SetOperator("-"); 
        }
        private void btnMultiply_Click(object sender, EventArgs e) 
        { 
            SetOperator("*"); 
        }
        private void btnDivide_Click(object sender, EventArgs e) 
        { 
            SetOperator("/"); 
        }

        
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
                    case "pow": result = Math.Pow(firstNumber, secondNumber); break;
                    case "mod":
                        if (secondNumber == 0)
                            throw new DivideByZeroException("Cannot divide by zero.");
                        result = firstNumber % secondNumber;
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
            progFirstNumber = 0;
            progOperator = "";
            SetProgrammerBase(10);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double deg))
            {
                txtDisplay.Text = Math.Cos(deg * Math.PI / 180).ToString();
                isNewEntry = true;
            }
        }

        private void btnSciSin_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double deg))
            {
                txtDisplay.Text = Math.Sin(deg * Math.PI / 180).ToString();
                isNewEntry = true;
            }
        }

        private void btnSciTan_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double deg))
            {
                txtDisplay.Text = Math.Tan(deg * Math.PI / 180).ToString();
                isNewEntry = true;
            }
        }

        private void btnSciClear_Click(object sender, EventArgs e)
        {
            btnClear_Click(sender, e);
        }

        private void btnSciBack_Click(object sender, EventArgs e)
        {
            btnBackspace_Click(sender, e);
        }

        private void btnSciPi_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = Math.PI.ToString();
            isNewEntry = true;
        }

        private void btnSciE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = Math.E.ToString();
            isNewEntry = true;
        }


        private void btnSciAbs_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double num))
            {
                txtDisplay.Text = Math.Abs(num).ToString();
                isNewEntry = true;
            }
        }

        private void btnSciFact_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtDisplay.Text, out int n))
            {
                if (n < 0 || n > 20)
                {
                    MessageBox.Show("Enter a whole number between 0 and 20.", "Math Error");
                    return;
                }

                long fact = 1;
                for (int i = 2; i <= n; i++)
                {
                    fact *= i;
                }
                txtDisplay.Text = fact.ToString();
                isNewEntry = true;
            }
            else
            {
                MessageBox.Show("Factorial requires a whole integer.", "Invalid Input");
            }
        }

        private void btnSciMod_Click(object sender, EventArgs e)
        {
            SetOperator("mod");
        }

        private void btnSciPow_Click(object sender, EventArgs e)
        {
            SetOperator("pow");
        }

        private void btnSci7_Click(object sender, EventArgs e)
        {
            AppendDigit("7");
        }

        private void btnSci8_Click(object sender, EventArgs e)
        {
            AppendDigit("8");
        }


        private void btnSci9_Click(object sender, EventArgs e)
        {
            AppendDigit("9");   
        }

        private void btnSciDiv_Click(object sender, EventArgs e)
        {
            SetOperator("/");
        }

        private void btnSci10Pow_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double num))
            {
                txtDisplay.Text = Math.Pow(10, num).ToString();
                isNewEntry = true;
            }
        }

        private void btnSci4_Click(object sender, EventArgs e)
        {
            AppendDigit("4");
        }

        

        private void btnSci5_Click(object sender, EventArgs e)
        {
            AppendDigit("5");
        }

        private void btnSci6_Click(object sender, EventArgs e)
        {
            AppendDigit("6");
        }

        private void btnSciMul_Click(object sender, EventArgs e)
        {
            SetOperator("*");
        }

        private void btnSciLog_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double num))
            {
                if (num <= 0)
                {
                    MessageBox.Show("Invalid input for log.", "Math Error");
                    return;
                }
                txtDisplay.Text = Math.Log10(num).ToString();
                isNewEntry = true;
            }
        }

        private void btnSci1_Click(object sender, EventArgs e)
        {
            AppendDigit("1");
        }

        private void btnSci2_Click(object sender, EventArgs e)
        {
            AppendDigit("2");
        }

        

        private void btnSci3_Click(object sender, EventArgs e)
        {
            AppendDigit("3");
        }

        private void btnSciSub_Click(object sender, EventArgs e)
        {
            SetOperator("-");
        }

        private void btnSciLn_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double num))
            {
                if (num <= 0)
                {
                    MessageBox.Show("Invalid input for ln.", "Math Error");
                    return;
                }
                txtDisplay.Text = Math.Log(num).ToString();
                isNewEntry = true;
            }
        }

        private void btnSci0_Click(object sender, EventArgs e)
        {
            AppendDigit("0");
        }

        private void btnSciDecimal_Click(object sender, EventArgs e)
        {
            btnDecimal_Click(sender, e);
        }

        private void btnSciAdd_Click(object sender, EventArgs e)
        {
            SetOperator("+");
        }

        private void btnSciEq_Click(object sender, EventArgs e)
        {
            btnEquals_Click(sender, e);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            AppendProgDigit("5");
        }

        private void button19_Click(object sender, EventArgs e)
        {
            AppendProgDigit("2");
        }

        private void button20_Click(object sender, EventArgs e)
        {
            AppendProgDigit("3");
        }

        private void btnBaseHex_Click(object sender, EventArgs e)
        {
            SetProgrammerBase(16);
        }

        private void btnBaseDec_Click(object sender, EventArgs e)
        {
            SetProgrammerBase(10);
        }

        private void btnBaseOct_Click(object sender, EventArgs e)
        {
            SetProgrammerBase(8);
        }

        private void btnBaseBin_Click(object sender, EventArgs e)
        {
            SetProgrammerBase(2);
        }

        private void lblHex_Click(object sender, EventArgs e)
        {

        }

        private void lblDec_Click(object sender, EventArgs e)
        {

        }

        private void lblOct_Click(object sender, EventArgs e)
        {

        }

        private void lblBin_Click(object sender, EventArgs e)
        {

        }

        private void btnProgA_Click(object sender, EventArgs e)
        {
            AppendProgDigit("A");
        }

        private void btnProgB_Click(object sender, EventArgs e)
        {
            AppendProgDigit("B");
        }

        private void btnProgLShift_Click(object sender, EventArgs e)
        {
            SetProgOperator("<<");
        }

        private void btnProgRShift_Click(object sender, EventArgs e)
        {
            SetProgOperator(">>");
        }

        private void btnProgClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            progFirstNumber = 0;
            progOperator = "";
            UpdateBaseDisplays(0);
            isProgNewEntry = true;
        }

        private void btnProgC_Click(object sender, EventArgs e)
        {
            AppendProgDigit("C");
        }

        private void btnProgD_Click(object sender, EventArgs e)
        {
            AppendProgDigit("D");
        }

        private void btnProg7_Click(object sender, EventArgs e)
        {
            AppendProgDigit("7");
        }

        private void btnProg8_Click(object sender, EventArgs e)
        {
            AppendProgDigit("8");
        }

        private void btnProg9_Click(object sender, EventArgs e)
        {
            AppendProgDigit("9");

        }

        private void btnProgE_Click(object sender, EventArgs e)
        {
            AppendProgDigit("E");
        }

        private void btnProgF_Click(object sender, EventArgs e)
        {
            AppendProgDigit("F");

        }

        private void btnProg4_Click(object sender, EventArgs e)
        {
            AppendProgDigit("4");
        }

        private void btnProg6_Click(object sender, EventArgs e)
        {
            AppendProgDigit("6");

        }

        private void btnProgAnd_Click(object sender, EventArgs e)
        {
            SetProgOperator("AND");
        }

        private void btnProgOr_Click(object sender, EventArgs e)
        {
            SetProgOperator("OR");

        }

        private void btnProg1_Click(object sender, EventArgs e)
        {
            AppendProgDigit("1");
        }

        private void btnProgXor_Click(object sender, EventArgs e)
        {
            SetProgOperator("XOR");
        }

        private void btnProgAdd_Click(object sender, EventArgs e)
        {
            SetProgOperator("+");
        }

        private void btnProgSub_Click(object sender, EventArgs e)
        {
            SetProgOperator("-");
        }

        private void btnProg0_Click(object sender, EventArgs e)
        {
            AppendProgDigit("0");
        }

        private void btnProgEq_Click(object sender, EventArgs e)
        {
            try
            {
                long secondNumber = Convert.ToInt64(txtDisplay.Text, currentBase);
                long result = 0;
                
                switch (progOperator)
                {
                    case "+": 
                        result = progFirstNumber + secondNumber; 
                        break;
                    case "-": 
                        result = progFirstNumber - secondNumber;
                        break;
                    case "AND": 
                        result = progFirstNumber & secondNumber; 
                        break;
                    case "OR": 
                        result = progFirstNumber | secondNumber; 
                        break;
                    case "XOR": 
                        result = progFirstNumber ^ secondNumber; 
                        break;
                    case "<<": 
                        result = progFirstNumber << (int)secondNumber; 
                        break;
                    case ">>": 
                        result = progFirstNumber >> (int)secondNumber; 
                        break;
                    default: 
                        return;
                }

                txtDisplay.Text = Convert.ToString(result, currentBase).ToUpper();
                UpdateBaseDisplays(result);
                progOperator = "";
                isProgNewEntry = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Programmer Error");
                txtDisplay.Text = "0";
                UpdateBaseDisplays(0);
                isProgNewEntry = true;
            }
        }
        private void UpdateBaseDisplays(long value)
        {
            lblHex.Text = Convert.ToString(value, 16).ToUpper();
            lblDec.Text = Convert.ToString(value, 10);
            lblOct.Text = Convert.ToString(value, 8);
            lblBin.Text = Convert.ToString(value, 2);
        }

        private void SetProgrammerBase(int newBase)
        {
            long currentValue = 0;
            try
            {
                currentValue = Convert.ToInt64(txtDisplay.Text, currentBase);
            }
            catch
            {
                currentValue = 0;
            }

            currentBase = newBase;
            txtDisplay.Text = Convert.ToString(currentValue, currentBase).ToUpper();
            UpdateBaseDisplays(currentValue);

            // Enable/disable buttons based on active number base
            btnProg2.Enabled = newBase >= 8;
            btnProg3.Enabled = newBase >= 8;
            btnProg4.Enabled = newBase >= 8;
            btnProg5.Enabled = newBase >= 8;
            btnProg6.Enabled = newBase >= 8;
            btnProg7.Enabled = newBase >= 8;
            btnProg8.Enabled = newBase >= 10;
            btnProg9.Enabled = newBase >= 10;

            btnProgA.Enabled = newBase == 16;
            btnProgB.Enabled = newBase == 16;
            btnProgC.Enabled = newBase == 16;
            btnProgD.Enabled = newBase == 16;
            btnProgE.Enabled = newBase == 16;
            btnProgF.Enabled = newBase == 16;

            isProgNewEntry = true;
        }

        private void AppendProgDigit(string digit)
        {
            if (isProgNewEntry || txtDisplay.Text == "0")
            {
                txtDisplay.Text = digit;
                isProgNewEntry = false;
            }
            else
            {
                txtDisplay.Text += digit;
            }

            try
            {
                long val = Convert.ToInt64(txtDisplay.Text, currentBase);
                UpdateBaseDisplays(val);
            }
            catch
            {
                MessageBox.Show("Number is too large for 64-bit integer.", "Overflow Error");
            }
        }

        private void SetProgOperator(string op)
        {
            try
            {
                progFirstNumber = Convert.ToInt64(txtDisplay.Text, currentBase);
                progOperator = op;
                isProgNewEntry = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Input Error");
            }
        }
    }
}