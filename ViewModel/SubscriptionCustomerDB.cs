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
            command.CommandText =
                @"SELECT SubscriptionCustomer.id, SubscriptionCustomer.StartDate, 
                     Customer.userName, Customer.customerPassword, Customer.mail, 
                     Customer.address, Customer.phoneNumber, Customer.idCountry
              FROM SubscriptionCustomer 
              INNER JOIN Customer ON SubscriptionCustomer.id = Customer.id";

            SubscriptionCustomerList list = new SubscriptionCustomerList(base.Select());
            return list;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            SubscriptionCustomer c = entity as SubscriptionCustomer;

            // חובה! אחרת כל ה-ID הופכים ל-0
            c.Id = (int)reader["id"];

            c.StartDate = DateTime.Parse(reader["StartDate"].ToString());
            c.UserName = reader["userName"].ToString();
            c.CustomerPassword = reader["customerPassword"].ToString();
            c.Mail = reader["mail"].ToString();
            c.Address = reader["address"].ToString();
            c.PhoneNumber = reader["phoneNumber"].ToString();
            c.Country = CountriesDB.SelectById((int)reader["idCountry"]);

            return c;
        }

        protected override BaseEntity NewEntity()
        {
            return new SubscriptionCustomer();
        }

        public static SubscriptionCustomer SelectById(int id)
        {
            SubscriptionCustomerDB db = new SubscriptionCustomerDB();
            SubscriptionCustomerList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            SubscriptionCustomer p = entity as SubscriptionCustomer;
            if (p != null)
            {
                string sqlStr =
                    "INSERT INTO SubscriptionCustomer (StartDate, id) " +
                    "VALUES (@orderDate, @idCustomer)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@orderDate", p.StartDate));
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", p.Id));
            }
        }

        public override void Insert(BaseEntity entity)
        {
            SubscriptionCustomer sub = entity as SubscriptionCustomer;
            if (sub == null)
                return;

            CustomerDB customerDB = new CustomerDB();
            customerDB.Insert(sub);
            customerDB.SaveChanges();

            int newId = customerDB.SelectLastInsertedId();
            sub.Id = newId;

            inserted.Add(new ChangeEntity(this.CreateInsertdSQL, sub));
        }

        public void InsertForExistingCustomer(SubscriptionCustomer sub, int existingCustomerId)
        {
            sub.Id = existingCustomerId;
            inserted.Add(new ChangeEntity(this.CreateInsertdSQL, sub));
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            SubscriptionCustomer c = entity as SubscriptionCustomer;
            if (c != null)
            {
                string sqlStr =
                    "UPDATE SubscriptionCustomer SET StartDate=@startDate WHERE id=@id";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@startDate", c.StartDate));
                cmd.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }

        // מחיקה – רק מ-SubscriptionCustomer (לא מוחק Customer)
        public override void Delete(BaseEntity entity)
        {
            SubscriptionCustomer sub = entity as SubscriptionCustomer;
            if (sub == null) return;

            deleted.Add(new ChangeEntity(this.CreateDeletedSQL, sub));
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            SubscriptionCustomer c = entity as SubscriptionCustomer;
            if (c != null)
            {
                string sqlStr = "DELETE FROM SubscriptionCustomer WHERE id=@pid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }
    }

}
