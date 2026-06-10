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
            tlpButtonsPanel.Location = new Point(0, 80);
            tlpButtonsPanel.Name = "tlpButtonsPanel";
            tlpButtonsPanel.RowCount = 5;
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tlpButtonsPanel.Size = new Size(420, 440);
            tlpButtonsPanel.TabIndex = 1;
            tlpButtonsPanel.SetColumnSpan(btnEquals, 2);
            // 
            // btnClearEntry
            // 
            btnClearEntry.Dock = DockStyle.Fill;
            btnClearEntry.Font = new Font("Segoe UI", 16F);
            btnClearEntry.ForeColor = Color.OrangeRed;
            btnClearEntry.Margin = new Padding(2);
            btnClearEntry.Name = "btnClearEntry";
            btnClearEntry.Text = "CE";
            btnClearEntry.UseVisualStyleBackColor = true;
            // 
            // btnBackspace
            // 
            btnBackspace.Dock = DockStyle.Fill;
            btnBackspace.Font = new Font("Segoe UI", 16F);
            btnBackspace.Margin = new Padding(2);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Text = "←";
            btnBackspace.UseVisualStyleBackColor = true;
            // 
            // btnPercent
            // 
            btnPercent.Dock = DockStyle.Fill;
            btnPercent.Font = new Font("Segoe UI", 16F);
            btnPercent.Margin = new Padding(2);
            btnPercent.Name = "btnPercent";
            btnPercent.Text = "%";
            btnPercent.UseVisualStyleBackColor = true;
            // 
            // btnDivide
            // 
            btnDivide.Dock = DockStyle.Fill;
            btnDivide.Font = new Font("Segoe UI", 16F);
            btnDivide.Margin = new Padding(2);
            btnDivide.Name = "btnDivide";
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = true;
            // 
            // btnSeven
            // 
            btnSeven.Dock = DockStyle.Fill;
            btnSeven.Font = new Font("Segoe UI", 16F);
            btnSeven.Margin = new Padding(2);
            btnSeven.Name = "btnSeven";
            btnSeven.Text = "7";
            btnSeven.UseVisualStyleBackColor = true;
            // 
            // btnEight
            // 
            btnEight.Dock = DockStyle.Fill;
            btnEight.Font = new Font("Segoe UI", 16F);
            btnEight.Margin = new Padding(2);
            btnEight.Name = "btnEight";
            btnEight.Text = "8";
            btnEight.UseVisualStyleBackColor = true;
            // 
            // btnNine
            // 
            btnNine.Dock = DockStyle.Fill;
            btnNine.Font = new Font("Segoe UI", 16F);
            btnNine.Margin = new Padding(2);
            btnNine.Name = "btnNine";
            btnNine.Text = "9";
            btnNine.UseVisualStyleBackColor = true;
            // 
            // btnMultiply
            // 
            btnMultiply.Dock = DockStyle.Fill;
            btnMultiply.Font = new Font("Segoe UI", 16F);
            btnMultiply.Margin = new Padding(2);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Text = "*";
            btnMultiply.UseVisualStyleBackColor = true;
            // 
            // btnFour
            // 
            btnFour.Dock = DockStyle.Fill;
            btnFour.Font = new Font("Segoe UI", 16F);
            btnFour.Margin = new Padding(2);
            btnFour.Name = "btnFour";
            btnFour.Text = "4";
            btnFour.UseVisualStyleBackColor = true;
            // 
            // btnFive
            // 
            btnFive.Dock = DockStyle.Fill;
            btnFive.Font = new Font("Segoe UI", 16F);
            btnFive.Margin = new Padding(2);
            btnFive.Name = "btnFive";
            btnFive.Text = "5";
            btnFive.UseVisualStyleBackColor = true;
            // 
            // btnSix
            // 
            btnSix.Dock = DockStyle.Fill;
            btnSix.Font = new Font("Segoe UI", 16F);
            btnSix.Margin = new Padding(2);
            btnSix.Name = "btnSix";
            btnSix.Text = "6";
            btnSix.UseVisualStyleBackColor = true;
            // 
            // btnSubtract
            // 
            btnSubtract.Dock = DockStyle.Fill;
            btnSubtract.Font = new Font("Segoe UI", 16F);
            btnSubtract.Margin = new Padding(2);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Text = "-";
            btnSubtract.UseVisualStyleBackColor = true;
            // 
            // btnOne
            // 
            btnOne.Dock = DockStyle.Fill;
            btnOne.Font = new Font("Segoe UI", 16F);
            btnOne.Margin = new Padding(2);
            btnOne.Name = "btnOne";
            btnOne.Text = "1";
            btnOne.UseVisualStyleBackColor = true;
            // 
            // btnTwo
            // 
            btnTwo.Dock = DockStyle.Fill;
            btnTwo.Font = new Font("Segoe UI", 16F);
            btnTwo.Margin = new Padding(2);
            btnTwo.Name = "btnTwo";
            btnTwo.Text = "2";
            btnTwo.UseVisualStyleBackColor = true;
            // 
            // btnThree
            // 
            btnThree.Dock = DockStyle.Fill;
            btnThree.Font = new Font("Segoe UI", 16F);
            btnThree.Margin = new Padding(2);
            btnThree.Name = "btnThree";
            btnThree.Text = "3";
            btnThree.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Font = new Font("Segoe UI", 16F);
            btnAdd.Margin = new Padding(2);
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnZero
            // 
            btnZero.Dock = DockStyle.Fill;
            btnZero.Font = new Font("Segoe UI", 16F);
            btnZero.Margin = new Padding(2);
            btnZero.Name = "btnZero";
            btnZero.Text = "0";
            btnZero.UseVisualStyleBackColor = true;
            // 
            // btnDecimal
            // 
            btnDecimal.Dock = DockStyle.Fill;
            btnDecimal.Font = new Font("Segoe UI", 16F);
            btnDecimal.Margin = new Padding(2);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = true;
            // 
            // btnEquals
            // 
            btnEquals.Dock = DockStyle.Fill;
            btnEquals.Font = new Font("Segoe UI", 16F);
            btnEquals.Margin = new Padding(2);
            btnEquals.Name = "btnEquals";
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 520);
            Controls.Add(tlpButtonsPanel);
            Controls.Add(pnlDisplay);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Калькулятор";
            pnlDisplay.ResumeLayout(false);
            tlpButtonsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDisplay;
        private Label lblDisplay;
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
