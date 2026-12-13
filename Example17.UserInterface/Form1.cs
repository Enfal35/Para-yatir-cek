using Example17.DataTransferObject;

namespace Example17.UserInterface
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pnlCorparate.Location = pnlIndividual.Location;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            IndividualCustomer customer1 = new IndividualCustomer()
            {
                Address = "Karþýyaka",
                Balance = 25000,
                Birthday = new DateTime(1999, 5, 25),
                CustomerNumber = "125",
                Identity = "74185296300",
                Mail = "ali@mail.com",
                MomSurname = "Yýlmaz",
                Name = "Ali",
                Surname = "Veli",
                Phone = "532 555 55 55"
            };
            lbxCustomers.Items.Add(customer1);
            cmbCustomers.Items.Add(customer1);
            CorparateCustomer customer2 = new CorparateCustomer()
            {
                Address = "Alsancak",
                Balance = 85250000,
                CustomerNumber = "326",
                Mail = "emre@mail.com",
                Name = "Emre Tekstil",
                Phone = "232 111 11 11",
                Authorized = "Emre KOÇ",
                TaxNumber = "852582",
                TaxOffice = "KONAK"
            };
            lbxCustomers.Items.Add(customer2);
            cmbCustomers.Items.Add(customer2);
        }

        private void rbtnIndividual_CheckedChanged(object sender, EventArgs e)
        {
            pnlIndividual.Visible = rbtnIndividual.Checked;
            pnlCorparate.Visible = rbtnCorparate.Checked;
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            pnlTransfer.Visible = !pnlTransfer.Visible;
        }

        private void lbxCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            Customer customer = lbxCustomers.SelectedItem as Customer;
            if (customer == null) return;
            DisplayCustomer(customer);
        }

        private void DisplayCustomer(Customer customer)
        {
            if (customer is IndividualCustomer)
            {
                rbtnIndividual.Checked = true;
                IndividualCustomer individual = (IndividualCustomer)customer;
                txtSurname.Text = individual.Surname;
                txtMomSurname.Text = individual.MomSurname;
                txtIdentity.Text = individual.Identity;
                dtBirthday.Value = individual.Birthday;
            }
            else
            {
                rbtnCorparate.Checked = true;
                CorparateCustomer corparate = (CorparateCustomer)customer;
                txtTaxNumber.Text = corparate.TaxNumber;
                txtTaxOffice.Text = corparate.TaxOffice;
                txtAuthorized.Text = corparate.Authorized;
            }

            txtAddress.Text = customer.Address;
            txtBalance.Text = customer.Balance.ToString();
            txtCustomerNumber.Text = customer.CustomerNumber;
            txtMail.Text = customer.Mail;
            txtName.Text = customer.Name;
            txtPhone.Text = customer.Phone;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            CreateCustomer();
            ClearControls();
        }

        private void CreateCustomer()
        {
            Customer customer;
            if (rbtnIndividual.Checked)
            {
                customer = new IndividualCustomer()
                {
                    Surname = txtSurname.Text,
                    MomSurname = txtMomSurname.Text,
                    Identity = txtIdentity.Text,
                    Birthday = dtBirthday.Value
                };
            }
            else
            {
                customer = new CorparateCustomer()
                {
                    TaxNumber = txtTaxNumber.Text,
                    TaxOffice = txtTaxOffice.Text,
                    Authorized = txtAuthorized.Text
                };
            }
            customer.Balance = double.Parse(txtBalance.Text);
            customer.Address = txtAddress.Text;
            customer.Phone = txtPhone.Text;
            customer.Name = txtName.Text;
            customer.Mail = txtMail.Text;
            customer.CustomerNumber = txtCustomerNumber.Text;

            lbxCustomers.Items.Add(customer);
            cmbCustomers.Items.Add(customer);
            MessageBox.Show("Kayýt TAMAM!");
        }

        private void ClearControls()
        {
            foreach (Control item in this.Controls)
            {
                if (item is TextBox)
                {
                    //item.Text = "";
                    //item.Text = null;
                    item.Text = string.Empty;
                }
            }
            foreach (Control item in pnlIndividual.Controls)
            {
                if (item is TextBox)
                {
                    item.Text = string.Empty;
                }
            }
            foreach (Control item in pnlCorparate.Controls)
            {
                if (item is TextBox)
                {
                    item.Text = string.Empty;
                }
            }
            dtBirthday.Value = DateTime.Now;
            lbxCustomers.SelectedItem = null;
            cmbCustomers.SelectedItem = null;
            rbtnIndividual.Checked = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void btnGetMoney_Click(object sender, EventArgs e)
        {
            Customer customer = lbxCustomers.SelectedItem as Customer;

            if (customer == null) { MessageBox.Show("Müþteri seçiniz.."); return; }


            //frmBalanceOperation frm = new frmBalanceOperation(customer,BalanceOperation.GetMoney);
            frmBalanceOperation frm = new frmBalanceOperation(customer, (BalanceOperation)1);
            frm.refreshBalance += Frm_refreshBalance;
            frm.ShowDialog();
            //DisplayCustomer(customer);
        }

        private void Frm_refreshBalance(Customer customer)
        {
            DisplayCustomer(customer);
        }

        private void btnPutMoney_Click(object sender, EventArgs e)
        {
            Customer customer = lbxCustomers.SelectedItem as Customer;

            if (customer == null) { MessageBox.Show("Müþteri seçiniz.."); return; }


            //frmBalanceOperation frm = new frmBalanceOperation(customer,BalanceOperation.PutMoney);
            frmBalanceOperation frm = new frmBalanceOperation(customer, (BalanceOperation)2);
            frm.refreshBalance += Frm_refreshBalance;
            frm.ShowDialog();

        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            Customer customer = lbxCustomers.SelectedItem as Customer;
            Customer customerBuyer = cmbCustomers.SelectedItem as Customer;

            if (customer == null) { MessageBox.Show("Gönderici Müþteri seçiniz.."); return; }
            if (customerBuyer == null) { MessageBox.Show("Alýcý Müþteri seçiniz.."); return; }
            if (customerBuyer == customer) { MessageBox.Show("Gönderici-Alýcý ayný olamaz!"); return; }


            //frmBalanceOperation frm = new frmBalanceOperation(customer,BalanceOperation.PutMoney);
            frmBalanceOperation frm = new frmBalanceOperation(customer, customerBuyer);
            frm.refreshBalance += Frm_refreshBalance;
            frm.ShowDialog();
        }
    }
}
