namespace WindowsForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlDisplay = new Panel();
            lblDisplay = new Label();
            pnlPowerState = new Panel();
            radioOn = new RadioButton();
            radioOff = new RadioButton();
            tlpButtonsPanel = new TableLayoutPanel();
            btnClearEntry = new Button();
            btnBackspace = new Button();
            btnPercent = new Button();
            btnDivide = new Button();
            btnSeven = new Button();
            btnEight = new Button();
            btnNine = new Button();
            btnMultiply = new Button();
            btnFour = new Button();
            btnFive = new Button();
            btnSix = new Button();
            btnSubtract = new Button();
            btnOne = new Button();
            btnTwo = new Button();
            btnThree = new Button();
            btnAdd = new Button();
            btnZero = new Button();
            btnDecimal = new Button();
            btnEquals = new Button();
            pnlDisplay.SuspendLayout();
            pnlPowerState.SuspendLayout();
            tlpButtonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDisplay
            // 
            pnlDisplay.BackColor = SystemColors.Control;
            pnlDisplay.Controls.Add(lblDisplay);
            pnlDisplay.Dock = DockStyle.Top;
            pnlDisplay.Location = new Point(0, 0);
            pnlDisplay.Name = "pnlDisplay";
            pnlDisplay.Padding = new Padding(5);
            pnlDisplay.Size = new Size(420, 80);
            pnlDisplay.TabIndex = 0;
            // 
            // lblDisplay
            // 
            lblDisplay.BackColor = Color.White;
            lblDisplay.Dock = DockStyle.Fill;
            lblDisplay.Font = new Font("Segoe UI", 24F);
            lblDisplay.Location = new Point(5, 5);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new Size(410, 70);
            lblDisplay.TabIndex = 0;
            lblDisplay.Text = "0";
            lblDisplay.TextAlign = ContentAlignment.MiddleRight;
            lblDisplay.TextChanged += LblDisplay_TextChanged;
            //
            // pnlPowerState
            //
            pnlPowerState.Controls.Add(radioOff);
            pnlPowerState.Controls.Add(radioOn);
            pnlPowerState.Dock = DockStyle.Top;
            pnlPowerState.Location = new Point(0, 80);
            pnlPowerState.Name = "pnlPowerState";
            pnlPowerState.Size = new Size(420, 42);
            pnlPowerState.TabIndex = 1;
            //
            // radioOn
            //
            radioOn.AutoSize = true;
            radioOn.Checked = true;
            radioOn.Location = new Point(138, 11);
            radioOn.Name = "radioOn";
            radioOn.Size = new Size(43, 19);
            radioOn.TabIndex = 0;
            radioOn.TabStop = true;
            radioOn.Text = "ON";
            radioOn.UseVisualStyleBackColor = true;
            radioOn.CheckedChanged += PowerState_CheckedChanged;
            //
            // radioOff
            //
            radioOff.AutoSize = true;
            radioOff.Location = new Point(239, 11);
            radioOff.Name = "radioOff";
            radioOff.Size = new Size(46, 19);
            radioOff.TabIndex = 1;
            radioOff.Text = "OFF";
            radioOff.UseVisualStyleBackColor = true;
            radioOff.CheckedChanged += PowerState_CheckedChanged;
            // 
            // tlpButtonsPanel
            // 
            tlpButtonsPanel.ColumnCount = 4;
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtonsPanel.Controls.Add(btnClearEntry, 0, 0);
            tlpButtonsPanel.Controls.Add(btnBackspace, 1, 0);
            tlpButtonsPanel.Controls.Add(btnPercent, 2, 0);
            tlpButtonsPanel.Controls.Add(btnDivide, 3, 0);
            tlpButtonsPanel.Controls.Add(btnSeven, 0, 1);
            tlpButtonsPanel.Controls.Add(btnEight, 1, 1);
            tlpButtonsPanel.Controls.Add(btnNine, 2, 1);
            tlpButtonsPanel.Controls.Add(btnMultiply, 3, 1);
            tlpButtonsPanel.Controls.Add(btnFour, 0, 2);
            tlpButtonsPanel.Controls.Add(btnFive, 1, 2);
            tlpButtonsPanel.Controls.Add(btnSix, 2, 2);
            tlpButtonsPanel.Controls.Add(btnSubtract, 3, 2);
            tlpButtonsPanel.Controls.Add(btnOne, 0, 3);
            tlpButtonsPanel.Controls.Add(btnTwo, 1, 3);
            tlpButtonsPanel.Controls.Add(btnThree, 2, 3);
            tlpButtonsPanel.Controls.Add(btnAdd, 3, 3);
            tlpButtonsPanel.Controls.Add(btnZero, 0, 4);
            tlpButtonsPanel.Controls.Add(btnDecimal, 1, 4);
            tlpButtonsPanel.Controls.Add(btnEquals, 2, 4);
            tlpButtonsPanel.Dock = DockStyle.Fill;
            tlpButtonsPanel.Location = new Point(0, 122);
            tlpButtonsPanel.Name = "tlpButtonsPanel";
            tlpButtonsPanel.RowCount = 5;
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.Size = new Size(420, 440);
            tlpButtonsPanel.TabIndex = 2;
            // 
            // btnClearEntry
            // 
            btnClearEntry.Dock = DockStyle.Fill;
            btnClearEntry.Font = new Font("Segoe UI", 16F);
            btnClearEntry.ForeColor = Color.OrangeRed;
            btnClearEntry.Location = new Point(2, 2);
            btnClearEntry.Margin = new Padding(2);
            btnClearEntry.Name = "btnClearEntry";
            btnClearEntry.Size = new Size(101, 84);
            btnClearEntry.TabIndex = 0;
            btnClearEntry.Text = "CE";
            btnClearEntry.UseVisualStyleBackColor = true;
            btnClearEntry.Click += ClearEntryBtn_Click;
            // 
            // btnBackspace
            // 
            btnBackspace.Dock = DockStyle.Fill;
            btnBackspace.Font = new Font("Segoe UI", 16F);
            btnBackspace.Location = new Point(107, 2);
            btnBackspace.Margin = new Padding(2);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Size = new Size(101, 84);
            btnBackspace.TabIndex = 1;
            btnBackspace.Text = "←";
            btnBackspace.UseVisualStyleBackColor = true;
            // 
            // btnPercent
            // 
            btnPercent.Dock = DockStyle.Fill;
            btnPercent.Font = new Font("Segoe UI", 16F);
            btnPercent.Location = new Point(212, 2);
            btnPercent.Margin = new Padding(2);
            btnPercent.Name = "btnPercent";
            btnPercent.Size = new Size(101, 84);
            btnPercent.TabIndex = 2;
            btnPercent.Text = "%";
            btnPercent.UseVisualStyleBackColor = true;
            // 
            // btnDivide
            // 
            btnDivide.Dock = DockStyle.Fill;
            btnDivide.Font = new Font("Segoe UI", 16F);
            btnDivide.Location = new Point(317, 2);
            btnDivide.Margin = new Padding(2);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(101, 84);
            btnDivide.TabIndex = 3;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = true;
            btnDivide.Click += DivideBtn_Click;
            // 
            // btnSeven
            // 
            btnSeven.Dock = DockStyle.Fill;
            btnSeven.Font = new Font("Segoe UI", 16F);
            btnSeven.Location = new Point(2, 90);
            btnSeven.Margin = new Padding(2);
            btnSeven.Name = "btnSeven";
            btnSeven.Size = new Size(101, 84);
            btnSeven.TabIndex = 4;
            btnSeven.Text = "7";
            btnSeven.UseVisualStyleBackColor = true;
            btnSeven.Click += NumberBtn_Click;
            // 
            // btnEight
            // 
            btnEight.Dock = DockStyle.Fill;
            btnEight.Font = new Font("Segoe UI", 16F);
            btnEight.Location = new Point(107, 90);
            btnEight.Margin = new Padding(2);
            btnEight.Name = "btnEight";
            btnEight.Size = new Size(101, 84);
            btnEight.TabIndex = 5;
            btnEight.Text = "8";
            btnEight.UseVisualStyleBackColor = true;
            btnEight.Click += NumberBtn_Click;
            // 
            // btnNine
            // 
            btnNine.Dock = DockStyle.Fill;
            btnNine.Font = new Font("Segoe UI", 16F);
            btnNine.Location = new Point(212, 90);
            btnNine.Margin = new Padding(2);
            btnNine.Name = "btnNine";
            btnNine.Size = new Size(101, 84);
            btnNine.TabIndex = 6;
            btnNine.Text = "9";
            btnNine.UseVisualStyleBackColor = true;
            btnNine.Click += NumberBtn_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.Dock = DockStyle.Fill;
            btnMultiply.Font = new Font("Segoe UI", 16F);
            btnMultiply.Location = new Point(317, 90);
            btnMultiply.Margin = new Padding(2);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(101, 84);
            btnMultiply.TabIndex = 7;
            btnMultiply.Text = "*";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += MultiplyBtn_Click;
            // 
            // btnFour
            // 
            btnFour.Dock = DockStyle.Fill;
            btnFour.Font = new Font("Segoe UI", 16F);
            btnFour.Location = new Point(2, 178);
            btnFour.Margin = new Padding(2);
            btnFour.Name = "btnFour";
            btnFour.Size = new Size(101, 84);
            btnFour.TabIndex = 8;
            btnFour.Text = "4";
            btnFour.UseVisualStyleBackColor = true;
            btnFour.Click += NumberBtn_Click;
            // 
            // btnFive
            // 
            btnFive.Dock = DockStyle.Fill;
            btnFive.Font = new Font("Segoe UI", 16F);
            btnFive.Location = new Point(107, 178);
            btnFive.Margin = new Padding(2);
            btnFive.Name = "btnFive";
            btnFive.Size = new Size(101, 84);
            btnFive.TabIndex = 9;
            btnFive.Text = "5";
            btnFive.UseVisualStyleBackColor = true;
            btnFive.Click += NumberBtn_Click;
            // 
            // btnSix
            // 
            btnSix.Dock = DockStyle.Fill;
            btnSix.Font = new Font("Segoe UI", 16F);
            btnSix.Location = new Point(212, 178);
            btnSix.Margin = new Padding(2);
            btnSix.Name = "btnSix";
            btnSix.Size = new Size(101, 84);
            btnSix.TabIndex = 10;
            btnSix.Text = "6";
            btnSix.UseVisualStyleBackColor = true;
            btnSix.Click += NumberBtn_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.Dock = DockStyle.Fill;
            btnSubtract.Font = new Font("Segoe UI", 16F);
            btnSubtract.Location = new Point(317, 178);
            btnSubtract.Margin = new Padding(2);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(101, 84);
            btnSubtract.TabIndex = 11;
            btnSubtract.Text = "-";
            btnSubtract.UseVisualStyleBackColor = true;
            btnSubtract.Click += SubtractBtn_Click;
            // 
            // btnOne
            // 
            btnOne.Dock = DockStyle.Fill;
            btnOne.Font = new Font("Segoe UI", 16F);
            btnOne.Location = new Point(2, 266);
            btnOne.Margin = new Padding(2);
            btnOne.Name = "btnOne";
            btnOne.Size = new Size(101, 84);
            btnOne.TabIndex = 12;
            btnOne.Text = "1";
            btnOne.UseVisualStyleBackColor = true;
            btnOne.Click += NumberBtn_Click;
            // 
            // btnTwo
            // 
            btnTwo.Dock = DockStyle.Fill;
            btnTwo.Font = new Font("Segoe UI", 16F);
            btnTwo.Location = new Point(107, 266);
            btnTwo.Margin = new Padding(2);
            btnTwo.Name = "btnTwo";
            btnTwo.Size = new Size(101, 84);
            btnTwo.TabIndex = 13;
            btnTwo.Text = "2";
            btnTwo.UseVisualStyleBackColor = true;
            btnTwo.Click += NumberBtn_Click;
            // 
            // btnThree
            // 
            btnThree.Dock = DockStyle.Fill;
            btnThree.Font = new Font("Segoe UI", 16F);
            btnThree.Location = new Point(212, 266);
            btnThree.Margin = new Padding(2);
            btnThree.Name = "btnThree";
            btnThree.Size = new Size(101, 84);
            btnThree.TabIndex = 14;
            btnThree.Text = "3";
            btnThree.UseVisualStyleBackColor = true;
            btnThree.Click += NumberBtn_Click;
            // 
            // btnAdd
            // 
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Font = new Font("Segoe UI", 16F);
            btnAdd.Location = new Point(317, 266);
            btnAdd.Margin = new Padding(2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(101, 84);
            btnAdd.TabIndex = 15;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += AddBtn_Click;
            // 
            // btnZero
            // 
            btnZero.Dock = DockStyle.Fill;
            btnZero.Font = new Font("Segoe UI", 16F);
            btnZero.Location = new Point(2, 354);
            btnZero.Margin = new Padding(2);
            btnZero.Name = "btnZero";
            btnZero.Size = new Size(101, 84);
            btnZero.TabIndex = 16;
            btnZero.Text = "0";
            btnZero.UseVisualStyleBackColor = true;
            btnZero.Click += NumberBtn_Click;
            // 
            // btnDecimal
            // 
            btnDecimal.Dock = DockStyle.Fill;
            btnDecimal.Font = new Font("Segoe UI", 16F);
            btnDecimal.Location = new Point(107, 354);
            btnDecimal.Margin = new Padding(2);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(101, 84);
            btnDecimal.TabIndex = 17;
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = true;
            btnDecimal.Click += NumberBtn_Click;
            // 
            // btnEquals
            // 
            tlpButtonsPanel.SetColumnSpan(btnEquals, 2);
            btnEquals.Dock = DockStyle.Fill;
            btnEquals.Font = new Font("Segoe UI", 16F);
            btnEquals.Location = new Point(212, 354);
            btnEquals.Margin = new Padding(2);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(206, 84);
            btnEquals.TabIndex = 18;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = true;
            btnEquals.Click += EqualsBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 562);
            Controls.Add(tlpButtonsPanel);
            Controls.Add(pnlPowerState);
            Controls.Add(pnlDisplay);
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Калькулятор";
            KeyDown += Form1_KeyDown;
            pnlDisplay.ResumeLayout(false);
            pnlPowerState.ResumeLayout(false);
            pnlPowerState.PerformLayout();
            tlpButtonsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDisplay;
        private Label lblDisplay;
        private Panel pnlPowerState;
        private RadioButton radioOn;
        private RadioButton radioOff;
        private TableLayoutPanel tlpButtonsPanel;
        private Button btnClearEntry;
        private Button btnBackspace;
        private Button btnPercent;
        private Button btnDivide;
        private Button btnSeven;
        private Button btnEight;
        private Button btnNine;
        private Button btnMultiply;
        private Button btnFour;
        private Button btnFive;
        private Button btnSix;
        private Button btnSubtract;
        private Button btnOne;
        private Button btnTwo;
        private Button btnThree;
        private Button btnAdd;
        private Button btnZero;
        private Button btnDecimal;
        private Button btnEquals;
    }
}
