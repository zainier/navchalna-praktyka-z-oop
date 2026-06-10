namespace WinFormsApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mainPanel = new Panel();
            nameLabel = new Label();
            nameTextBox = new TextBox();
            greetButton = new Button();
            mainPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.BackColor = SystemColors.ControlDark;
            mainPanel.BorderStyle = BorderStyle.FixedSingle;
            mainPanel.Controls.Add(nameTextBox);
            mainPanel.Controls.Add(nameLabel);
            mainPanel.Location = new Point(12, 12);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(776, 382);
            mainPanel.TabIndex = 0;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(20, 23);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(98, 15);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Введіть своє ім’я";
            // 
            // nameTextBox
            // 
            nameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nameTextBox.Location = new Point(137, 20);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(618, 23);
            nameTextBox.TabIndex = 1;
            // 
            // greetButton
            // 
            greetButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            greetButton.Location = new Point(688, 406);
            greetButton.Name = "greetButton";
            greetButton.Size = new Size(100, 32);
            greetButton.TabIndex = 2;
            greetButton.Text = "Привітати";
            greetButton.UseVisualStyleBackColor = true;
            greetButton.Click += greetButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(greetButton);
            Controls.Add(mainPanel);
            Name = "MainForm";
            Text = "Форма привітання";
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel mainPanel;
        private Label nameLabel;
        private TextBox nameTextBox;
        private Button greetButton;
    }
}
