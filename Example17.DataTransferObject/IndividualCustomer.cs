using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example17.DataTransferObject
{
    public class IndividualCustomer : Customer
    {
        string surname;
        string momSurname;
        DateTime birthday;
        string identity;


        public string Surname { get => surname; set => surname = value.ToUpper(); }
        public string MomSurname { get; set; }
        public DateTime Birthday { get; set; }
        public string Identity { get; set; }

        public override string ToString()
        {
            return this.Name + " " + this.Surname;
        }
    }

}
