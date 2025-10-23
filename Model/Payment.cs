using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Payment : BaseEntity
    {
        private Customer customer;
        private int cardNumber;
        private DateTime expirationDate;
        private int backdigits;

        public Customer Customer { get => customer; set => customer = value; }
        public int CardNumber { get => cardNumber; set => cardNumber = value; }
        public DateTime ExpirationDate { get => expirationDate; set => expirationDate = value; }
        public int Backdigits { get => backdigits; set => backdigits = value; }
        public override string ToString()
        {
            return base.ToString() + customer + "," + cardNumber + "," + expirationDate + "," + backdigits;
        }
    }
}
