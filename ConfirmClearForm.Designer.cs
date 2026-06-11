namespace WindowsForms
{
    partial class ConfirmClearForm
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
            lblConfirmationMessage = new Label();
            buttonYes = new Button();
            buttonNo = new Button();
            SuspendLayout();
            // 
            // lblConfirmationMessage
            // 
            lblConfirmationMessage.AutoSize = true;
            lblConfirmationMessage.Location = new Point(31, 28);
            lblConfirmationMessage.Name = "lblConfirmationMessage";
            lblConfirmationMessage.Size = new Size(297, 15);
            lblConfirmationMessage.TabIndex = 0;
            lblConfirmationMessage.Text = "Ви дійсно хочете очистити вміст калькулятора?";
            // 
            // buttonYes
            // 
            buttonYes.Location = new Point(83, 68);
            buttonYes.Name = "buttonYes";
            buttonYes.Size = new Size(85, 32);
            buttonYes.TabIndex = 1;
            buttonYes.Text = "Так";
            buttonYes.UseVisualStyleBackColor = true;
            buttonYes.Click += ButtonYes_Click;
            // 
            // buttonNo
            // 
            buttonNo.Location = new Point(192, 68);
            buttonNo.Name = "buttonNo";
            buttonNo.Size = new Size(85, 32);
            buttonNo.TabIndex = 2;
            buttonNo.Text = "Ні";
            buttonNo.UseVisualStyleBackColor = true;
            buttonNo.Click += ButtonNo_Click;
            // 
            // ConfirmClearForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 125);
            Controls.Add(buttonNo);
            Controls.Add(buttonYes);
            Controls.Add(lblConfirmationMessage);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConfirmClearForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Підтвердження очищення";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblConfirmationMessage;
        private Button buttonYes;
        private Button buttonNo;
    }
}
