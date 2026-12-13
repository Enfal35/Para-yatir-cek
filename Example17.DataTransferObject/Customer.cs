namespace Example17.DataTransferObject
{
    public class Customer
    {
        string customerNumber;
        string name;
        string address;
        string phone;
        string mail;
        double balance;

        public string CustomerNumber { get; set; }
        public string Name
        {
            get => this.name;
            set => this.name = value.Substring(0, 1).ToUpper() + value.Substring(1).ToLower();
        }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Mail { get; set; }
        public double Balance { get; set; }


        public string PutMoney(double amount)
        {
            Balance += amount;
            return $"İşlem TAMAM!\nYeni Bakiyeniz: {Balance}";
        }

        public string GetMoney(double amount)
        {
            if (amount > Balance)
            {
                return $"HATA!\nÇekebileceğiniz max tutar: {Balance}";
            }
            else
            {
                Balance -= amount;
                return $"İşlem TAMAM!\nYeni Bakiyeniz: {Balance}";
            }
        }
        public virtual string TransferMoney(double amount, Customer customer)
        {
            double cost = 200;
            if ((amount + cost) > Balance)
            {
                return $"HATA!\nMax transfer tutarı: {Balance - cost}";
            }
            else
            {
                Balance -= (amount + cost);
                customer.Balance += amount;
                return $"İşlem TAMAM!\nYeni Bakiyeniz: {Balance}";
            }
        }

    }
}
