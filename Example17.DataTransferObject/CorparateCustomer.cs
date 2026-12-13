using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example17.DataTransferObject
{
    public class CorparateCustomer : Customer
    {
        string taxNumber;
        string taxOffice;
        string authorized;

        public string TaxNumber { get; set; }
        public string TaxOffice { get; set; }
        public string Authorized { get; set; }

        public override string ToString()
        {
            return Name.ToUpper();
        }
        public override string TransferMoney(double amount, Customer customer)
        {
            if (amount > Balance)
            {
                return $"HATA!\nMax transfer tutarı: {Balance}";
            }
            else
            {
                Balance -= amount;
                customer.Balance += amount;
                return $"İşlem TAMAM!\nYeni Bakiyeniz: {Balance}";
            }
        }
    }
}
