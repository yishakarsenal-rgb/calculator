namespace calculator
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnMenu = new System.Windows.Forms.Button();
            this.lblMode = new System.Windows.Forms.Label();
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnNavProgrammer = new System.Windows.Forms.Button();
            this.btnNavScientific = new System.Windows.Forms.Button();
            this.btnNavStandard = new System.Windows.Forms.Button();
            this.panelProgrammer = new System.Windows.Forms.Panel();
            this.panelScientific = new System.Windows.Forms.Panel();
            this.panelStandard = new System.Windows.Forms.Panel();
            this.btnPlusMinus = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btnDecimal = new System.Windows.Forms.Button();
            this.btnEquals = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();
            this.btnSqrt = new System.Windows.Forms.Button();
            this.btnSquare = new System.Windows.Forms.Button();
            this.btnReciprocal = new System.Windows.Forms.Button();
            this.btnBackspace = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCE = new System.Windows.Forms.Button();
            this.btnPercent = new System.Windows.Forms.Button();
            this.btnSciSin = new System.Windows.Forms.Button();
            this.btnSciBack = new System.Windows.Forms.Button();
            this.btnSciClear = new System.Windows.Forms.Button();
            this.btnSciTan = new System.Windows.Forms.Button();
            this.btnSciCos = new System.Windows.Forms.Button();
            this.btnSciMod = new System.Windows.Forms.Button();
            this.btnSciFact = new System.Windows.Forms.Button();
            this.btnSciAbs = new System.Windows.Forms.Button();
            this.btnSciE = new System.Windows.Forms.Button();
            this.btnSciPi = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.button16 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.button18 = new System.Windows.Forms.Button();
            this.button19 = new System.Windows.Forms.Button();
            this.button20 = new System.Windows.Forms.Button();
            this.button21 = new System.Windows.Forms.Button();
            this.button22 = new System.Windows.Forms.Button();
            this.button23 = new System.Windows.Forms.Button();
            this.button24 = new System.Windows.Forms.Button();
            this.button25 = new System.Windows.Forms.Button();
            this.button26 = new System.Windows.Forms.Button();
            this.button27 = new System.Windows.Forms.Button();
            this.button28 = new System.Windows.Forms.Button();
            this.button29 = new System.Windows.Forms.Button();
            this.panelMenu.SuspendLayout();
            this.panelScientific.SuspendLayout();
            this.panelStandard.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMenu
            // 
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenu.Location = new System.Drawing.Point(10, 10);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(40, 35);
            this.btnMenu.TabIndex = 0;
            this.btnMenu.Text = "☰";
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // lblMode
            // 
            this.lblMode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMode.Location = new System.Drawing.Point(58, 46);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(110, 31);
            this.lblMode.TabIndex = 1;
            this.lblMode.Text = "Standard";
            // 
            // txtDisplay
            // 
            this.txtDisplay.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtDisplay.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDisplay.Location = new System.Drawing.Point(10, 85);
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.ReadOnly = true;
            this.txtDisplay.Size = new System.Drawing.Size(322, 38);
            this.txtDisplay.TabIndex = 2;
            this.txtDisplay.Text = "0";
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // panelMenu
            // 
            this.panelMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMenu.Controls.Add(this.btnNavProgrammer);
            this.panelMenu.Controls.Add(this.btnNavScientific);
            this.panelMenu.Controls.Add(this.btnNavStandard);
            this.panelMenu.Location = new System.Drawing.Point(10, 50);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(180, 150);
            this.panelMenu.TabIndex = 3;
            this.panelMenu.Visible = false;
            // 
            // btnNavProgrammer
            // 
            this.btnNavProgrammer.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavProgrammer.Location = new System.Drawing.Point(0, 90);
            this.btnNavProgrammer.Name = "btnNavProgrammer";
            this.btnNavProgrammer.Size = new System.Drawing.Size(178, 45);
            this.btnNavProgrammer.TabIndex = 2;
            this.btnNavProgrammer.Text = "Programmer";
            this.btnNavProgrammer.UseVisualStyleBackColor = true;
            this.btnNavProgrammer.Click += new System.EventHandler(this.btnNavProgrammer_Click);
            // 
            // btnNavScientific
            // 
            this.btnNavScientific.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavScientific.Location = new System.Drawing.Point(0, 45);
            this.btnNavScientific.Name = "btnNavScientific";
            this.btnNavScientific.Size = new System.Drawing.Size(178, 45);
            this.btnNavScientific.TabIndex = 1;
            this.btnNavScientific.Text = "Scientific";
            this.btnNavScientific.UseVisualStyleBackColor = true;
            this.btnNavScientific.Click += new System.EventHandler(this.btnNavScientific_Click);
            // 
            // btnNavStandard
            // 
            this.btnNavStandard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavStandard.Location = new System.Drawing.Point(0, 0);
            this.btnNavStandard.Name = "btnNavStandard";
            this.btnNavStandard.Size = new System.Drawing.Size(178, 45);
            this.btnNavStandard.TabIndex = 0;
            this.btnNavStandard.Text = "Standard";
            this.btnNavStandard.UseVisualStyleBackColor = true;
            this.btnNavStandard.Click += new System.EventHandler(this.btnNavStandard_Click);
            // 
            // panelProgrammer
            // 
            this.panelProgrammer.Location = new System.Drawing.Point(10, 163);
            this.panelProgrammer.Name = "panelProgrammer";
            this.panelProgrammer.Size = new System.Drawing.Size(322, 297);
            this.panelProgrammer.TabIndex = 4;
            this.panelProgrammer.Visible = false;
            // 
            // panelScientific
            // 
            this.panelScientific.Controls.Add(this.button29);
            this.panelScientific.Controls.Add(this.button28);
            this.panelScientific.Controls.Add(this.button27);
            this.panelScientific.Controls.Add(this.button26);
            this.panelScientific.Controls.Add(this.button25);
            this.panelScientific.Controls.Add(this.button24);
            this.panelScientific.Controls.Add(this.button23);
            this.panelScientific.Controls.Add(this.button22);
            this.panelScientific.Controls.Add(this.button21);
            this.panelScientific.Controls.Add(this.button20);
            this.panelScientific.Controls.Add(this.button19);
            this.panelScientific.Controls.Add(this.button18);
            this.panelScientific.Controls.Add(this.button17);
            this.panelScientific.Controls.Add(this.button16);
            this.panelScientific.Controls.Add(this.button15);
            this.panelScientific.Controls.Add(this.button14);
            this.panelScientific.Controls.Add(this.button13);
            this.panelScientific.Controls.Add(this.button12);
            this.panelScientific.Controls.Add(this.button11);
            this.panelScientific.Controls.Add(this.button10);
            this.panelScientific.Controls.Add(this.btnSciPi);
            this.panelScientific.Controls.Add(this.btnSciE);
            this.panelScientific.Controls.Add(this.btnSciAbs);
            this.panelScientific.Controls.Add(this.btnSciFact);
            this.panelScientific.Controls.Add(this.btnSciMod);
            this.panelScientific.Controls.Add(this.btnSciCos);
            this.panelScientific.Controls.Add(this.btnSciTan);
            this.panelScientific.Controls.Add(this.btnSciClear);
            this.panelScientific.Controls.Add(this.btnSciBack);
            this.panelScientific.Controls.Add(this.btnSciSin);
            this.panelScientific.Location = new System.Drawing.Point(10, 115);
            this.panelScientific.Name = "panelScientific";
            this.panelScientific.Size = new System.Drawing.Size(322, 345);
            this.panelScientific.TabIndex = 5;
            // 
            // panelStandard
            // 
            this.panelStandard.Controls.Add(this.btnPlusMinus);
            this.panelStandard.Controls.Add(this.btn0);
            this.panelStandard.Controls.Add(this.btnDecimal);
            this.panelStandard.Controls.Add(this.btnEquals);
            this.panelStandard.Controls.Add(this.btnAdd);
            this.panelStandard.Controls.Add(this.btn3);
            this.panelStandard.Controls.Add(this.btn2);
            this.panelStandard.Controls.Add(this.btn1);
            this.panelStandard.Controls.Add(this.btn4);
            this.panelStandard.Controls.Add(this.btn5);
            this.panelStandard.Controls.Add(this.btnSubtract);
            this.panelStandard.Controls.Add(this.btn6);
            this.panelStandard.Controls.Add(this.btnMultiply);
            this.panelStandard.Controls.Add(this.btn7);
            this.panelStandard.Controls.Add(this.btn8);
            this.panelStandard.Controls.Add(this.btn9);
            this.panelStandard.Controls.Add(this.btnDivide);
            this.panelStandard.Controls.Add(this.btnSqrt);
            this.panelStandard.Controls.Add(this.btnSquare);
            this.panelStandard.Controls.Add(this.btnReciprocal);
            this.panelStandard.Controls.Add(this.btnBackspace);
            this.panelStandard.Controls.Add(this.btnClear);
            this.panelStandard.Controls.Add(this.btnCE);
            this.panelStandard.Controls.Add(this.btnPercent);
            this.panelStandard.Location = new System.Drawing.Point(10, 121);
            this.panelStandard.Name = "panelStandard";
            this.panelStandard.Size = new System.Drawing.Size(322, 281);
            this.panelStandard.TabIndex = 6;
            // 
            // btnPlusMinus
            // 
            this.btnPlusMinus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlusMinus.Location = new System.Drawing.Point(3, 301);
            this.btnPlusMinus.Name = "btnPlusMinus";
            this.btnPlusMinus.Size = new System.Drawing.Size(76, 52);
            this.btnPlusMinus.TabIndex = 24;
            this.btnPlusMinus.Text = "+/-";
            this.btnPlusMinus.UseVisualStyleBackColor = true;
            this.btnPlusMinus.Click += new System.EventHandler(this.btnPlusMinus_Click);
            // 
            // btn0
            // 
            this.btn0.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn0.Location = new System.Drawing.Point(85, 301);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(76, 52);
            this.btn0.TabIndex = 23;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = true;
            this.btn0.Click += new System.EventHandler(this.btn0_Click);
            // 
            // btnDecimal
            // 
            this.btnDecimal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDecimal.Location = new System.Drawing.Point(161, 301);
            this.btnDecimal.Name = "btnDecimal";
            this.btnDecimal.Size = new System.Drawing.Size(76, 52);
            this.btnDecimal.TabIndex = 22;
            this.btnDecimal.Text = ".";
            this.btnDecimal.UseVisualStyleBackColor = true;
            this.btnDecimal.Click += new System.EventHandler(this.btnDecimal_Click);
            // 
            // btnEquals
            // 
            this.btnEquals.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEquals.Location = new System.Drawing.Point(239, 301);
            this.btnEquals.Name = "btnEquals";
            this.btnEquals.Size = new System.Drawing.Size(76, 52);
            this.btnEquals.TabIndex = 21;
            this.btnEquals.Text = "=";
            this.btnEquals.UseVisualStyleBackColor = true;
            this.btnEquals.Click += new System.EventHandler(this.btnEquals_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(239, 246);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(76, 52);
            this.btnAdd.TabIndex = 20;
            this.btnAdd.Text = "+";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btn3
            // 
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3.Location = new System.Drawing.Point(161, 246);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(76, 52);
            this.btn3.TabIndex = 19;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.button11_Click);
            // 
            // btn2
            // 
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn2.Location = new System.Drawing.Point(85, 246);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(76, 52);
            this.btn2.TabIndex = 18;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // btn1
            // 
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn1.Location = new System.Drawing.Point(3, 246);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(76, 52);
            this.btn1.TabIndex = 17;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btn4
            // 
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn4.Location = new System.Drawing.Point(3, 188);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(76, 52);
            this.btn4.TabIndex = 16;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            // 
            // btn5
            // 
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn5.Location = new System.Drawing.Point(85, 188);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(76, 52);
            this.btn5.TabIndex = 15;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.btn5_Click);
            // 
            // btnSubtract
            // 
            this.btnSubtract.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubtract.Location = new System.Drawing.Point(239, 188);
            this.btnSubtract.Name = "btnSubtract";
            this.btnSubtract.Size = new System.Drawing.Size(76, 52);
            this.btnSubtract.TabIndex = 14;
            this.btnSubtract.Text = "-";
            this.btnSubtract.UseVisualStyleBackColor = true;
            this.btnSubtract.Click += new System.EventHandler(this.btnSubtract_Click);
            // 
            // btn6
            // 
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn6.Location = new System.Drawing.Point(161, 188);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(76, 52);
            this.btn6.TabIndex = 13;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.btn6_Click);
            // 
            // btnMultiply
            // 
            this.btnMultiply.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMultiply.Location = new System.Drawing.Point(239, 130);
            this.btnMultiply.Name = "btnMultiply";
            this.btnMultiply.Size = new System.Drawing.Size(76, 52);
            this.btnMultiply.TabIndex = 12;
            this.btnMultiply.Text = "*";
            this.btnMultiply.UseVisualStyleBackColor = true;
            this.btnMultiply.Click += new System.EventHandler(this.btnMultiply_Click);
            // 
            // btn7
            // 
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn7.Location = new System.Drawing.Point(3, 130);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(76, 52);
            this.btn7.TabIndex = 11;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.btn7_Click);
            // 
            // btn8
            // 
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn8.Location = new System.Drawing.Point(82, 130);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(76, 52);
            this.btn8.TabIndex = 10;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.btn8_Click);
            // 
            // btn9
            // 
            this.btn9.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn9.Location = new System.Drawing.Point(161, 130);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(76, 52);
            this.btn9.TabIndex = 9;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            this.btn9.Click += new System.EventHandler(this.btn9_Click);
            // 
            // btnDivide
            // 
            this.btnDivide.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDivide.Location = new System.Drawing.Point(239, 72);
            this.btnDivide.Name = "btnDivide";
            this.btnDivide.Size = new System.Drawing.Size(76, 52);
            this.btnDivide.TabIndex = 8;
            this.btnDivide.Text = "/";
            this.btnDivide.UseVisualStyleBackColor = true;
            this.btnDivide.Click += new System.EventHandler(this.btnDivide_Click);
            // 
            // btnSqrt
            // 
            this.btnSqrt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSqrt.Location = new System.Drawing.Point(161, 72);
            this.btnSqrt.Name = "btnSqrt";
            this.btnSqrt.Size = new System.Drawing.Size(76, 52);
            this.btnSqrt.TabIndex = 7;
            this.btnSqrt.Text = "√x";
            this.btnSqrt.UseVisualStyleBackColor = true;
            this.btnSqrt.Click += new System.EventHandler(this.btnSqrt_Click);
            // 
            // btnSquare
            // 
            this.btnSquare.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSquare.Location = new System.Drawing.Point(82, 72);
            this.btnSquare.Name = "btnSquare";
            this.btnSquare.Size = new System.Drawing.Size(76, 52);
            this.btnSquare.TabIndex = 6;
            this.btnSquare.Text = "x²";
            this.btnSquare.UseVisualStyleBackColor = true;
            this.btnSquare.Click += new System.EventHandler(this.btnSquare_Click);
            // 
            // btnReciprocal
            // 
            this.btnReciprocal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReciprocal.Location = new System.Drawing.Point(2, 72);
            this.btnReciprocal.Name = "btnReciprocal";
            this.btnReciprocal.Size = new System.Drawing.Size(76, 52);
            this.btnReciprocal.TabIndex = 4;
            this.btnReciprocal.Text = "1/x";
            this.btnReciprocal.UseVisualStyleBackColor = true;
            this.btnReciprocal.Click += new System.EventHandler(this.btnReciprocal_Click);
            // 
            // btnBackspace
            // 
            this.btnBackspace.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackspace.Location = new System.Drawing.Point(239, 14);
            this.btnBackspace.Name = "btnBackspace";
            this.btnBackspace.Size = new System.Drawing.Size(76, 52);
            this.btnBackspace.TabIndex = 3;
            this.btnBackspace.Text = "⌫";
            this.btnBackspace.UseVisualStyleBackColor = true;
            this.btnBackspace.Click += new System.EventHandler(this.btnBackspace_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(161, 14);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(76, 52);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "C";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnCE
            // 
            this.btnCE.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCE.Location = new System.Drawing.Point(82, 14);
            this.btnCE.Name = "btnCE";
            this.btnCE.Size = new System.Drawing.Size(76, 52);
            this.btnCE.TabIndex = 1;
            this.btnCE.Text = "CE";
            this.btnCE.UseVisualStyleBackColor = true;
            this.btnCE.Click += new System.EventHandler(this.btnCE_Click);
            // 
            // btnPercent
            // 
            this.btnPercent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPercent.Location = new System.Drawing.Point(0, 14);
            this.btnPercent.Name = "btnPercent";
            this.btnPercent.Size = new System.Drawing.Size(76, 52);
            this.btnPercent.TabIndex = 0;
            this.btnPercent.Text = "%";
            this.btnPercent.UseVisualStyleBackColor = true;
            this.btnPercent.Click += new System.EventHandler(this.btnPercent_Click);
            // 
            // btnSciSin
            // 
            this.btnSciSin.Location = new System.Drawing.Point(3, 6);
            this.btnSciSin.Name = "btnSciSin";
            this.btnSciSin.Size = new System.Drawing.Size(60, 52);
            this.btnSciSin.TabIndex = 0;
            this.btnSciSin.Text = "sin";
            this.btnSciSin.UseVisualStyleBackColor = true;
            // 
            // btnSciBack
            // 
            this.btnSciBack.Location = new System.Drawing.Point(260, 6);
            this.btnSciBack.Name = "btnSciBack";
            this.btnSciBack.Size = new System.Drawing.Size(60, 52);
            this.btnSciBack.TabIndex = 1;
            this.btnSciBack.Text = "⌫";
            this.btnSciBack.UseVisualStyleBackColor = true;
            // 
            // btnSciClear
            // 
            this.btnSciClear.Location = new System.Drawing.Point(197, 6);
            this.btnSciClear.Name = "btnSciClear";
            this.btnSciClear.Size = new System.Drawing.Size(60, 52);
            this.btnSciClear.TabIndex = 2;
            this.btnSciClear.Text = "C";
            this.btnSciClear.UseVisualStyleBackColor = true;
            // 
            // btnSciTan
            // 
            this.btnSciTan.Location = new System.Drawing.Point(131, 6);
            this.btnSciTan.Name = "btnSciTan";
            this.btnSciTan.Size = new System.Drawing.Size(60, 52);
            this.btnSciTan.TabIndex = 3;
            this.btnSciTan.Text = "tan";
            this.btnSciTan.UseVisualStyleBackColor = true;
            // 
            // btnSciCos
            // 
            this.btnSciCos.Location = new System.Drawing.Point(69, 6);
            this.btnSciCos.Name = "btnSciCos";
            this.btnSciCos.Size = new System.Drawing.Size(60, 52);
            this.btnSciCos.TabIndex = 4;
            this.btnSciCos.Text = "cos";
            this.btnSciCos.UseVisualStyleBackColor = true;
            this.btnSciCos.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnSciMod
            // 
            this.btnSciMod.Location = new System.Drawing.Point(260, 64);
            this.btnSciMod.Name = "btnSciMod";
            this.btnSciMod.Size = new System.Drawing.Size(60, 52);
            this.btnSciMod.TabIndex = 5;
            this.btnSciMod.Text = "mod";
            this.btnSciMod.UseVisualStyleBackColor = true;
            // 
            // btnSciFact
            // 
            this.btnSciFact.Location = new System.Drawing.Point(197, 64);
            this.btnSciFact.Name = "btnSciFact";
            this.btnSciFact.Size = new System.Drawing.Size(60, 52);
            this.btnSciFact.TabIndex = 6;
            this.btnSciFact.Text = "n!";
            this.btnSciFact.UseVisualStyleBackColor = true;
            // 
            // btnSciAbs
            // 
            this.btnSciAbs.Location = new System.Drawing.Point(131, 64);
            this.btnSciAbs.Name = "btnSciAbs";
            this.btnSciAbs.Size = new System.Drawing.Size(60, 52);
            this.btnSciAbs.TabIndex = 7;
            this.btnSciAbs.Text = "|x|";
            this.btnSciAbs.UseVisualStyleBackColor = true;
            // 
            // btnSciE
            // 
            this.btnSciE.Location = new System.Drawing.Point(70, 64);
            this.btnSciE.Name = "btnSciE";
            this.btnSciE.Size = new System.Drawing.Size(60, 52);
            this.btnSciE.TabIndex = 8;
            this.btnSciE.Text = "e";
            this.btnSciE.UseVisualStyleBackColor = true;
            // 
            // btnSciPi
            // 
            this.btnSciPi.Location = new System.Drawing.Point(4, 64);
            this.btnSciPi.Name = "btnSciPi";
            this.btnSciPi.Size = new System.Drawing.Size(60, 52);
            this.btnSciPi.TabIndex = 9;
            this.btnSciPi.Text = "π";
            this.btnSciPi.UseVisualStyleBackColor = true;
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(131, 122);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(60, 52);
            this.button10.TabIndex = 10;
            this.button10.Text = "sin";
            this.button10.UseVisualStyleBackColor = true;
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(197, 122);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(60, 52);
            this.button11.TabIndex = 11;
            this.button11.Text = "sin";
            this.button11.UseVisualStyleBackColor = true;
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(260, 122);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(60, 52);
            this.button12.TabIndex = 12;
            this.button12.Text = "sin";
            this.button12.UseVisualStyleBackColor = true;
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(69, 122);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(60, 52);
            this.button13.TabIndex = 13;
            this.button13.Text = "sin";
            this.button13.UseVisualStyleBackColor = true;
            // 
            // button14
            // 
            this.button14.Location = new System.Drawing.Point(4, 122);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(60, 52);
            this.button14.TabIndex = 14;
            this.button14.Text = "sin";
            this.button14.UseVisualStyleBackColor = true;
            // 
            // button15
            // 
            this.button15.Location = new System.Drawing.Point(136, 180);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(60, 52);
            this.button15.TabIndex = 15;
            this.button15.Text = "sin";
            this.button15.UseVisualStyleBackColor = true;
            // 
            // button16
            // 
            this.button16.Location = new System.Drawing.Point(70, 180);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(60, 52);
            this.button16.TabIndex = 16;
            this.button16.Text = "sin";
            this.button16.UseVisualStyleBackColor = true;
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(4, 180);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(60, 52);
            this.button17.TabIndex = 17;
            this.button17.Text = "sin";
            this.button17.UseVisualStyleBackColor = true;
            // 
            // button18
            // 
            this.button18.Location = new System.Drawing.Point(197, 180);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(60, 52);
            this.button18.TabIndex = 18;
            this.button18.Text = "sin";
            this.button18.UseVisualStyleBackColor = true;
            // 
            // button19
            // 
            this.button19.Location = new System.Drawing.Point(262, 180);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(60, 52);
            this.button19.TabIndex = 19;
            this.button19.Text = "sin";
            this.button19.UseVisualStyleBackColor = true;
            // 
            // button20
            // 
            this.button20.Location = new System.Drawing.Point(197, 235);
            this.button20.Name = "button20";
            this.button20.Size = new System.Drawing.Size(60, 52);
            this.button20.TabIndex = 20;
            this.button20.Text = "sin";
            this.button20.UseVisualStyleBackColor = true;
            // 
            // button21
            // 
            this.button21.Location = new System.Drawing.Point(260, 235);
            this.button21.Name = "button21";
            this.button21.Size = new System.Drawing.Size(60, 52);
            this.button21.TabIndex = 21;
            this.button21.Text = "sin";
            this.button21.UseVisualStyleBackColor = true;
            // 
            // button22
            // 
            this.button22.Location = new System.Drawing.Point(136, 235);
            this.button22.Name = "button22";
            this.button22.Size = new System.Drawing.Size(60, 52);
            this.button22.TabIndex = 22;
            this.button22.Text = "sin";
            this.button22.UseVisualStyleBackColor = true;
            // 
            // button23
            // 
            this.button23.Location = new System.Drawing.Point(69, 235);
            this.button23.Name = "button23";
            this.button23.Size = new System.Drawing.Size(60, 52);
            this.button23.TabIndex = 23;
            this.button23.Text = "sin";
            this.button23.UseVisualStyleBackColor = true;
            // 
            // button24
            // 
            this.button24.Location = new System.Drawing.Point(4, 235);
            this.button24.Name = "button24";
            this.button24.Size = new System.Drawing.Size(60, 52);
            this.button24.TabIndex = 24;
            this.button24.Text = "sin";
            this.button24.UseVisualStyleBackColor = true;
            // 
            // button25
            // 
            this.button25.Location = new System.Drawing.Point(136, 290);
            this.button25.Name = "button25";
            this.button25.Size = new System.Drawing.Size(60, 52);
            this.button25.TabIndex = 25;
            this.button25.Text = "sin";
            this.button25.UseVisualStyleBackColor = true;
            // 
            // button26
            // 
            this.button26.Location = new System.Drawing.Point(197, 290);
            this.button26.Name = "button26";
            this.button26.Size = new System.Drawing.Size(60, 52);
            this.button26.TabIndex = 26;
            this.button26.Text = "sin";
            this.button26.UseVisualStyleBackColor = true;
            // 
            // button27
            // 
            this.button27.Location = new System.Drawing.Point(259, 290);
            this.button27.Name = "button27";
            this.button27.Size = new System.Drawing.Size(60, 52);
            this.button27.TabIndex = 27;
            this.button27.Text = "sin";
            this.button27.UseVisualStyleBackColor = true;
            // 
            // button28
            // 
            this.button28.Location = new System.Drawing.Point(70, 290);
            this.button28.Name = "button28";
            this.button28.Size = new System.Drawing.Size(60, 52);
            this.button28.TabIndex = 28;
            this.button28.Text = "sin";
            this.button28.UseVisualStyleBackColor = true;
            // 
            // button29
            // 
            this.button29.Location = new System.Drawing.Point(4, 290);
            this.button29.Name = "button29";
            this.button29.Size = new System.Drawing.Size(60, 52);
            this.button29.TabIndex = 29;
            this.button29.Text = "sin";
            this.button29.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(342, 532);
            this.Controls.Add(this.panelScientific);
            this.Controls.Add(this.panelStandard);
            this.Controls.Add(this.panelProgrammer);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.txtDisplay);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.btnMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Calculator";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelMenu.ResumeLayout(false);
            this.panelScientific.ResumeLayout(false);
            this.panelStandard.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnNavProgrammer;
        private System.Windows.Forms.Button btnNavScientific;
        private System.Windows.Forms.Button btnNavStandard;
        private System.Windows.Forms.Panel panelProgrammer;
        private System.Windows.Forms.Panel panelScientific;
        private System.Windows.Forms.Panel panelStandard;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnCE;
        private System.Windows.Forms.Button btnPercent;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btnSqrt;
        private System.Windows.Forms.Button btnSquare;
        private System.Windows.Forms.Button btnReciprocal;
        private System.Windows.Forms.Button btnPlusMinus;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btnDecimal;
        private System.Windows.Forms.Button btnEquals;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btnSciSin;
        private System.Windows.Forms.Button btnSciPi;
        private System.Windows.Forms.Button btnSciE;
        private System.Windows.Forms.Button btnSciAbs;
        private System.Windows.Forms.Button btnSciFact;
        private System.Windows.Forms.Button btnSciMod;
        private System.Windows.Forms.Button btnSciCos;
        private System.Windows.Forms.Button btnSciTan;
        private System.Windows.Forms.Button btnSciClear;
        private System.Windows.Forms.Button btnSciBack;
        private System.Windows.Forms.Button button29;
        private System.Windows.Forms.Button button28;
        private System.Windows.Forms.Button button27;
        private System.Windows.Forms.Button button26;
        private System.Windows.Forms.Button button25;
        private System.Windows.Forms.Button button24;
        private System.Windows.Forms.Button button23;
        private System.Windows.Forms.Button button22;
        private System.Windows.Forms.Button button21;
        private System.Windows.Forms.Button button20;
        private System.Windows.Forms.Button button19;
        private System.Windows.Forms.Button button18;
        private System.Windows.Forms.Button button17;
        private System.Windows.Forms.Button button16;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button10;
    }
}

