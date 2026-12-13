using Example17.DataTransferObject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Example17.UserInterface
{
    public partial class frmBalanceOperation : Form
    {
        Customer CUSTOMER, CUSTOMERBUYER;
        BalanceOperation OPR;

        public delegate void MyEventHandler(Customer customer);
        public event MyEventHandler refreshBalance;


        public frmBalanceOperation(Customer customer, BalanceOperation opr)
        {
            InitializeComponent();
            CUSTOMER = customer;
            OPR = opr;
        }

        public frmBalanceOperation(Customer customer, Customer customerBuyer)
        {
            InitializeComponent();
            CUSTOMER = customer;
            CUSTOMERBUYER = customerBuyer;
            OPR = BalanceOperation.Transfer;
        }

        private void frmBalanceOperation_Load(object sender, EventArgs e)
        {
            this.Text = CUSTOMER.CustomerNumber;

            switch (OPR)
            {
                case BalanceOperation.GetMoney: lblMessage.Text = "Çekilecek Tutarı Giriniz.."; break;
                case BalanceOperation.PutMoney: lblMessage.Text = "Yatırılacak Tutarı Giriniz.."; break;
                case BalanceOperation.Transfer: lblMessage.Text = "Transfer Tutarını Giriniz.."; break;
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (txtAmount.Text == null) return;

            double amount = double.Parse(txtAmount.Text);

            switch (OPR)
            {
                case BalanceOperation.GetMoney: MessageBox.Show(CUSTOMER.GetMoney(amount)); break;
                case BalanceOperation.PutMoney: MessageBox.Show(CUSTOMER.PutMoney(amount)); break;
                case BalanceOperation.Transfer: MessageBox.Show(CUSTOMER.TransferMoney(amount, CUSTOMERBUYER)); break;
            }

            refreshBalance(CUSTOMER);
            this.Close();
        }
    }
}
