namespace Example17.UserInterface
{
    partial class frmBalanceOperation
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
            btnAccept = new Button();
            lblMessage = new Label();
            txtAmount = new TextBox();
            SuspendLayout();
            // 
            // btnAccept
            // 
            btnAccept.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAccept.Location = new Point(63, 111);
            btnAccept.Name = "btnAccept";
            btnAccept.Size = new Size(125, 38);
            btnAccept.TabIndex = 0;
            btnAccept.Text = "ONAY";
            btnAccept.UseVisualStyleBackColor = true;
            btnAccept.Click += btnAccept_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            lblMessage.Location = new Point(25, 28);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(240, 28);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "Çekilecek Tutarı Giriniz..";
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtAmount.Location = new Point(63, 71);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(125, 34);
            txtAmount.TabIndex = 2;
            // 
            // frmBalanceOperation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(301, 177);
            Controls.Add(txtAmount);
            Controls.Add(lblMessage);
            Controls.Add(btnAccept);
            Name = "frmBalanceOperation";
            Text = "frmBalanceOperation";
            Load += frmBalanceOperation_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAccept;
        private Label lblMessage;
        private TextBox txtAmount;
    }
}