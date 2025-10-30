using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;

namespace ViewModel
{
    public class SubscriptionCustomerDB : CustomerDB

    {
        public SubscriptionCustomerList SelectAll()
        {
            command.CommandText = $"SELECT SubscriptionCustomer.id, SubscriptionCustomer.startDate, Customer.id AS Expr1, Customer.userName, Customer.customerPassword, Customer.mail, Customer.address, Customer.phoneNumber, Customer.idCountry\r\nFROM     (SubscriptionCustomer INNER JOIN\r\n                  Customer ON SubscriptionCustomer.id = Customer.id)";

            SubscriptionCustomerList SubscriptionCustomerList = new SubscriptionCustomerList(base.Select());
            return SubscriptionCustomerList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            SubscriptionCustomer c = entity as SubscriptionCustomer;
            c.StartDate = DateTime.Parse( reader["startDate"].ToString());
            base.CreateModel(entity);
            return entity;
        }
        protected override BaseEntity NewEntity()
        {
            return new SubscriptionCustomer();
        }
        static private SubscriptionCustomerList listSC = new SubscriptionCustomerList();
        public static SubscriptionCustomer SelectById(int id)
        {
            SubscriptionCustomerDB db = new SubscriptionCustomerDB();
            listSC = db.SelectAll();

            SubscriptionCustomer sC = listSC.Find(item => item.Id == id);
            return sC;
        }


    }
}
