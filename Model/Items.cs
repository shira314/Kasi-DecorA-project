using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Items : BaseEntity
    {
        private string productName;
        private Categories category;
        private int Price;
        private string picture;
        private string description;
        private int quantityInStock;

        public string ProductName { get => productName; set => productName = value; }
        public Categories Category { get => category; set => category = value; }
        public int Price1 { get => Price; set => Price = value; }
        public string Picture { get => picture; set => picture = value; }
        public string Description { get => description; set => description = value; }
        public int QuantityInStock { get => quantityInStock; set => quantityInStock = value; }
        public override string ToString()
        {
            return base.ToString() + productName + " ," +category + " ," +Price + " ," +picture + " ," +description + " ," +quantityInStock;
        }
    }
}
