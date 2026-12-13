namespace Example17.UserInterface
{
    partial class Form1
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
            label1 = new Label();
            txtCustomerNumber = new TextBox();
            txtName = new TextBox();
            label2 = new Label();
            txtAddress = new TextBox();
            label3 = new Label();
            txtPhone = new TextBox();
            label4 = new Label();
            txtMail = new TextBox();
            label5 = new Label();
            txtBalance = new TextBox();
            label6 = new Label();
            pnlIndividual = new Panel();
            dtBirthday = new DateTimePicker();
            txtIdentity = new TextBox();
            label7 = new Label();
            label8 = new Label();
            txtMomSurname = new TextBox();
            label9 = new Label();
            txtSurname = new TextBox();
            label10 = new Label();
            pnlCorparate = new Panel();
            txtAuthorized = new TextBox();
            label12 = new Label();
            txtTaxOffice = new TextBox();
            label13 = new Label();
            txtTaxNumber = new TextBox();
            label14 = new Label();
            btnSave = new Button();
            btnClear = new Button();
            lbxCustomers = new ListBox();
            btnGetMoney = new Button();
            btnPutMoney = new Button();
            btnTransfer = new Button();
            pnlTransfer = new Panel();
            cmbCustomers = new ComboBox();
            btnCustomer = new Button();
            label16 = new Label();
            rbtnIndividual = new RadioButton();
            rbtnCorparate = new RadioButton();
            pnlIndividual.SuspendLayout();
            pnlCorparate.SuspendLayout();
            pnlTransfer.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label1.Location = new Point(33, 63);
            label1.Name = "label1";
            label1.Size = new Size(132, 24);
            label1.TabIndex = 0;
            label1.Text = "Müşteri No:";
            // 
            // txtCustomerNumber
            // 
            txtCustomerNumber.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtCustomerNumber.Location = new Point(183, 57);
            txtCustomerNumber.Name = "txtCustomerNumber";
            txtCustomerNumber.Size = new Size(163, 30);
            txtCustomerNumber.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtName.Location = new Point(183, 93);
            txtName.Name = "txtName";
            txtName.Size = new Size(163, 30);
            txtName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label2.Location = new Point(120, 99);
            label2.Name = "label2";
            label2.Size = new Size(45, 24);
            label2.TabIndex = 2;
            label2.Text = "Ad:";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtAddress.Location = new Point(183, 129);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(163, 30);
            txtAddress.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label3.Location = new Point(89, 135);
            label3.Name = "label3";
            label3.Size = new Size(76, 24);
            label3.TabIndex = 4;
            label3.Text = "Adres:";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtPhone.Location = new Point(183, 165);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(163, 30);
            txtPhone.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label4.Location = new Point(70, 171);
            label4.Name = "label4";
            label4.Size = new Size(95, 24);
            label4.TabIndex = 6;
            label4.Text = "Telefon:";
            // 
            // txtMail
            // 
            txtMail.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtMail.Location = new Point(183, 201);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(163, 30);
            txtMail.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label5.Location = new Point(102, 207);
            label5.Name = "label5";
            label5.Size = new Size(63, 24);
            label5.TabIndex = 8;
            label5.Text = "Mail:";
            // 
            // txtBalance
            // 
            txtBalance.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtBalance.Location = new Point(183, 237);
            txtBalance.Name = "txtBalance";
            txtBalance.Size = new Size(163, 30);
            txtBalance.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label6.Location = new Point(79, 243);
            label6.Name = "label6";
            label6.Size = new Size(86, 24);
            label6.TabIndex = 10;
            label6.Text = "Bakiye:";
            // 
            // pnlIndividual
            // 
            pnlIndividual.Controls.Add(dtBirthday);
            pnlIndividual.Controls.Add(txtIdentity);
            pnlIndividual.Controls.Add(label7);
            pnlIndividual.Controls.Add(label8);
            pnlIndividual.Controls.Add(txtMomSurname);
            pnlIndividual.Controls.Add(label9);
            pnlIndividual.Controls.Add(txtSurname);
            pnlIndividual.Controls.Add(label10);
            pnlIndividual.Location = new Point(3, 273);
            pnlIndividual.Name = "pnlIndividual";
            pnlIndividual.Size = new Size(373, 156);
            pnlIndividual.TabIndex = 12;
            // 
            // dtBirthday
            // 
            dtBirthday.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            dtBirthday.Format = DateTimePickerFormat.Short;
            dtBirthday.Location = new Point(180, 73);
            dtBirthday.Name = "dtBirthday";
            dtBirthday.Size = new Size(163, 30);
            dtBirthday.TabIndex = 20;
            // 
            // txtIdentity
            // 
            txtIdentity.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtIdentity.Location = new Point(180, 111);
            txtIdentity.Name = "txtIdentity";
            txtIdentity.Size = new Size(163, 30);
            txtIdentity.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label7.Location = new Point(10, 117);
            label7.Name = "label7";
            label7.Size = new Size(155, 24);
            label7.TabIndex = 18;
            label7.Text = "TC Kimlik No:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label8.Location = new Point(3, 81);
            label8.Name = "label8";
            label8.Size = new Size(162, 24);
            label8.TabIndex = 16;
            label8.Text = "Doğum Tarihi:";
            // 
            // txtMomSurname
            // 
            txtMomSurname.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtMomSurname.Location = new Point(180, 39);
            txtMomSurname.Name = "txtMomSurname";
            txtMomSurname.Size = new Size(163, 30);
            txtMomSurname.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label9.Location = new Point(27, 45);
            label9.Name = "label9";
            label9.Size = new Size(138, 24);
            label9.TabIndex = 14;
            label9.Text = "Anne Soyad:";
            // 
            // txtSurname
            // 
            txtSurname.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtSurname.Location = new Point(180, 3);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(163, 30);
            txtSurname.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label10.Location = new Point(86, 9);
            label10.Name = "label10";
            label10.Size = new Size(79, 24);
            label10.TabIndex = 12;
            label10.Text = "Soyad:";
            // 
            // pnlCorparate
            // 
            pnlCorparate.Controls.Add(txtAuthorized);
            pnlCorparate.Controls.Add(label12);
            pnlCorparate.Controls.Add(txtTaxOffice);
            pnlCorparate.Controls.Add(label13);
            pnlCorparate.Controls.Add(txtTaxNumber);
            pnlCorparate.Controls.Add(label14);
            pnlCorparate.Location = new Point(399, 312);
            pnlCorparate.Name = "pnlCorparate";
            pnlCorparate.Size = new Size(353, 117);
            pnlCorparate.TabIndex = 20;
            pnlCorparate.Visible = false;
            // 
            // txtAuthorized
            // 
            txtAuthorized.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtAuthorized.Location = new Point(180, 75);
            txtAuthorized.Name = "txtAuthorized";
            txtAuthorized.Size = new Size(163, 30);
            txtAuthorized.TabIndex = 17;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label12.Location = new Point(78, 81);
            label12.Name = "label12";
            label12.Size = new Size(85, 24);
            label12.TabIndex = 16;
            label12.Text = "Yetkili:";
            // 
            // txtTaxOffice
            // 
            txtTaxOffice.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtTaxOffice.Location = new Point(180, 39);
            txtTaxOffice.Name = "txtTaxOffice";
            txtTaxOffice.Size = new Size(163, 30);
            txtTaxOffice.TabIndex = 15;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label13.Location = new Point(10, 45);
            label13.Name = "label13";
            label13.Size = new Size(151, 24);
            label13.TabIndex = 14;
            label13.Text = "Vergi Dairesi:";
            // 
            // txtTaxNumber
            // 
            txtTaxNumber.Font = new Font("Georgia", 12F, FontStyle.Bold);
            txtTaxNumber.Location = new Point(180, 3);
            txtTaxNumber.Name = "txtTaxNumber";
            txtTaxNumber.Size = new Size(163, 30);
            txtTaxNumber.TabIndex = 13;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label14.Location = new Point(54, 9);
            label14.Name = "label14";
            label14.Size = new Size(107, 24);
            label14.TabIndex = 12;
            label14.Text = "Vergi No:";
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.GradientInactiveCaption;
            btnSave.Font = new Font("Georgia", 12F, FontStyle.Bold);
            btnSave.Location = new Point(182, 435);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(163, 35);
            btnSave.TabIndex = 21;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.GradientInactiveCaption;
            btnClear.Font = new Font("Georgia", 12F, FontStyle.Bold);
            btnClear.Location = new Point(13, 435);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(163, 35);
            btnClear.TabIndex = 22;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lbxCustomers
            // 
            lbxCustomers.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lbxCustomers.FormattingEnabled = true;
            lbxCustomers.ItemHeight = 24;
            lbxCustomers.Location = new Point(362, 60);
            lbxCustomers.Name = "lbxCustomers";
            lbxCustomers.Size = new Size(219, 196);
            lbxCustomers.TabIndex = 23;
            lbxCustomers.SelectedIndexChanged += lbxCustomers_SelectedIndexChanged;
            // 
            // btnGetMoney
            // 
            btnGetMoney.BackColor = SystemColors.GradientInactiveCaption;
            btnGetMoney.Font = new Font("Georgia", 12F, FontStyle.Bold);
            btnGetMoney.Location = new Point(589, 63);
            btnGetMoney.Name = "btnGetMoney";
            btnGetMoney.Size = new Size(163, 35);
            btnGetMoney.TabIndex = 24;
            btnGetMoney.Text = "Para Çek";
            btnGetMoney.UseVisualStyleBackColor = false;
            btnGetMoney.Click += btnGetMoney_Click;
            // 
            // btnPutMoney
            // 
            btnPutMoney.BackColor = SystemColors.GradientInactiveCaption;
            btnPutMoney.Font = new Font("Georgia", 12F, FontStyle.Bold);
            btnPutMoney.Location = new Point(589, 99);
            btnPutMoney.Name = "btnPutMoney";
            btnPutMoney.Size = new Size(163, 35);
            btnPutMoney.TabIndex = 25;
            btnPutMoney.Text = "Para Yatır";
            btnPutMoney.UseVisualStyleBackColor = false;
            btnPutMoney.Click += btnPutMoney_Click;
            // 
            // btnTransfer
            // 
            btnTransfer.BackColor = SystemColors.GradientInactiveCaption;
            btnTransfer.Font = new Font("Georgia", 12F, FontStyle.Bold);
            btnTransfer.Location = new Point(589, 135);
            btnTransfer.Name = "btnTransfer";
            btnTransfer.Size = new Size(163, 35);
            btnTransfer.TabIndex = 26;
            btnTransfer.Text = "Havale Yap";
            btnTransfer.UseVisualStyleBackColor = false;
            btnTransfer.Click += btnTransfer_Click;
            // 
            // pnlTransfer
            // 
            pnlTransfer.Controls.Add(cmbCustomers);
            pnlTransfer.Controls.Add(btnCustomer);
            pnlTransfer.Controls.Add(label16);
            pnlTransfer.Location = new Point(589, 170);
            pnlTransfer.Name = "pnlTransfer";
            pnlTransfer.Size = new Size(189, 114);
            pnlTransfer.TabIndex = 21;
            pnlTransfer.Visible = false;
            // 
            // cmbCustomers
            // 
            cmbCustomers.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            cmbCustomers.FormattingEnabled = true;
            cmbCustomers.Location = new Point(5, 33);
            cmbCustomers.Name = "cmbCustomers";
            cmbCustomers.Size = new Size(163, 32);
            cmbCustomers.TabIndex = 26;
            // 
            // btnCustomer
            // 
            btnCustomer.BackColor = SystemColors.GradientInactiveCaption;
            btnCustomer.Font = new Font("Georgia", 12F, FontStyle.Bold);
            btnCustomer.Location = new Point(5, 72);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(163, 35);
            btnCustomer.TabIndex = 25;
            btnCustomer.Text = "Müşteri Seç";
            btnCustomer.UseVisualStyleBackColor = false;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Georgia", 12F, FontStyle.Bold);
            label16.Location = new Point(5, 6);
            label16.Name = "label16";
            label16.Size = new Size(64, 24);
            label16.TabIndex = 12;
            label16.Text = "Alıcı:";
            // 
            // rbtnIndividual
            // 
            rbtnIndividual.AutoSize = true;
            rbtnIndividual.Checked = true;
            rbtnIndividual.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rbtnIndividual.Location = new Point(236, 19);
            rbtnIndividual.Name = "rbtnIndividual";
            rbtnIndividual.Size = new Size(113, 28);
            rbtnIndividual.TabIndex = 27;
            rbtnIndividual.TabStop = true;
            rbtnIndividual.Text = "Bireysel";
            rbtnIndividual.UseVisualStyleBackColor = true;
            rbtnIndividual.CheckedChanged += rbtnIndividual_CheckedChanged;
            // 
            // rbtnCorparate
            // 
            rbtnCorparate.AutoSize = true;
            rbtnCorparate.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rbtnCorparate.Location = new Point(410, 19);
            rbtnCorparate.Name = "rbtnCorparate";
            rbtnCorparate.Size = new Size(134, 28);
            rbtnCorparate.TabIndex = 28;
            rbtnCorparate.Text = "Kurumsal";
            rbtnCorparate.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(791, 527);
            Controls.Add(rbtnCorparate);
            Controls.Add(rbtnIndividual);
            Controls.Add(pnlTransfer);
            Controls.Add(btnTransfer);
            Controls.Add(btnPutMoney);
            Controls.Add(btnGetMoney);
            Controls.Add(lbxCustomers);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(pnlCorparate);
            Controls.Add(pnlIndividual);
            Controls.Add(txtBalance);
            Controls.Add(label6);
            Controls.Add(txtMail);
            Controls.Add(label5);
            Controls.Add(txtPhone);
            Controls.Add(label4);
            Controls.Add(txtAddress);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(txtCustomerNumber);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            pnlIndividual.ResumeLayout(false);
            pnlIndividual.PerformLayout();
            pnlCorparate.ResumeLayout(false);
            pnlCorparate.PerformLayout();
            pnlTransfer.ResumeLayout(false);
            pnlTransfer.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCustomerNumber;
        private TextBox txtName;
        private Label label2;
        private TextBox txtAddress;
        private Label label3;
        private TextBox txtPhone;
        private Label label4;
        private TextBox txtMail;
        private Label label5;
        private TextBox txtBalance;
        private Label label6;
        private Panel pnlIndividual;
        private TextBox txtIdentity;
        private Label label7;
        private Label label8;
        private TextBox txtMomSurname;
        private Label label9;
        private TextBox txtSurname;
        private Label label10;
        private Panel pnlCorparate;
        private TextBox txtAuthorized;
        private Label label12;
        private TextBox txtTaxOffice;
        private Label label13;
        private TextBox txtTaxNumber;
        private Label label14;
        private Button btnSave;
        private DateTimePicker dtBirthday;
        private Button btnClear;
        private ListBox lbxCustomers;
        private Button btnGetMoney;
        private Button btnPutMoney;
        private Button btnTransfer;
        private Panel pnlTransfer;
        private ComboBox cmbCustomers;
        private Button btnCustomer;
        private Label label16;
        private RadioButton rbtnIndividual;
        private RadioButton rbtnCorparate;
    }
}
