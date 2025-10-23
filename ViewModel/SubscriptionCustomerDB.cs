using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;

namespace ViewModel
{
    public class SubscriptionCustomerDB : BaseDB

    {
        public SubscriptionCustomerList SelectAll()
        {
            command.CommandText = $"SELECT *  FROM SubscriptionCustomer";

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
