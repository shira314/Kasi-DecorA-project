using Model;
using System;
using System.Data;
using System.Data.OleDb;
using static ViewModel.BaseDB;


namespace ViewModel
{
    public class PaymentDB : BaseDB
    {
        public PaymentList SelectAll()
        {
            command.CommandText = $"SELECT Payment.id, Payment.idCustomer, Payment.cardNumber, Payment.expirationDate, Customer.id AS Expr1, Customer.userName, Customer.customerPassword, Customer.mail\r\nFROM     (Payment INNER JOIN\r\n                  Customer ON Payment.idCustomer = Customer.id)";
            PaymentList PaymentList = new PaymentList(base.Select());
            return PaymentList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Payment p = entity as Payment;
            p.ExpirationDate = DateTime.Parse(reader["expirationDate"].ToString());
            p.Customer = CustomerDB.SelectById((int)reader["idCustomer"]);
            base.CreateModel(entity);
            return p;
        }
        protected override BaseEntity NewEntity()
        {
            return new Payment();
        }
        static private PaymentList list = new PaymentList();
        public static Payment SelectById(int id)
        {
            PaymentDB db = new PaymentDB();
            list = db.SelectAll();

            Payment g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            throw new NotImplementedException();
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            throw new NotImplementedException();
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            throw new NotImplementedException();
        }

        //שלב ב
        //protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Person c = entity as Person;
        //    if (c != null)
        //    {
        //        string sqlStr = $"DELETE FROM PersonTbl where id=@pid";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@pid", c.Id));
        //    }
        //}
        //protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Person c = entity as Person;
        //    if (c != null)
        //    {
        //        string sqlStr = $"Insert INTO  PersonTbl (PersonName) VALUES (@cName)";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.PersonName));
        //    }
        //}

        //protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        //{
        //    Person c = entity as Person;
        //    if (c != null)
        //    {
        //        string sqlStr = $"UPDATE PersonTbl  SET PersonName=@cName WHERE ID=@id";

        //        command.CommandText = sqlStr;
        //        command.Parameters.Add(new OleDbParameter("@cName", c.PersonName));
        //        command.Parameters.Add(new OleDbParameter("@id", c.Id));
        //    }
        //}
    }
}
