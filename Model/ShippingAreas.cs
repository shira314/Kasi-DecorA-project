using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
      public class ShippingAreas : BaseEntity
    {
        private Items Item;
        private Countries country;
        private int shippingPrice;
        private int shippingTime;

        public Items Item1 { get => Item; set => Item = value; }
        public Countries Country { get => country; set => country = value; }
        public int ShippingPrice { get => shippingPrice; set => shippingPrice = value; }
        public int ShippingTime { get => shippingTime; set => shippingTime = value; }
        public override string ToString()
        {
            return base.ToString() + Item +" ,"+ country + " ," + shippingPrice + " ," +shippingTime;
        }
    }
}
