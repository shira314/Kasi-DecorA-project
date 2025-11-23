using Model;
using System;
using System.Data;
using System.Data.OleDb;
using static ViewModel.BaseDB;


namespace ViewModel
{
    using System;
    using System.Data.OleDb;

    public class PaymentDB : BaseDB
    {
        // --- SelectAll ---
        public PaymentList SelectAll()
        {
            command.CommandText =
                @"SELECT Payment.id, Payment.cardNumber, Payment.expirationDate, Payment.backdigits, Payment.idCustomer
              FROM Payment";

            return new PaymentList(base.Select());
        }

        // --- CreateModel ---
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Payment p = entity as Payment;

            // ❗ חובה – הגדרת ה-ID
            p.Id = (int)reader["id"];
            p.CardNumber = reader["cardNumber"].ToString();
            p.Backdigits = reader["backdigits"].ToString();
            p.ExpirationDate = DateTime.Parse(reader["expirationDate"].ToString());
            p.Customer = CustomerDB.SelectById((int)reader["idCustomer"]);

            base.CreateModel(entity);
            return p;
        }

        protected override BaseEntity NewEntity()
        {
            return new Payment();
        }

        // --- SelectById ---
        public static Payment SelectById(int id)
        {
            PaymentDB db = new PaymentDB();
            PaymentList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        // --- Insert ---
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Payment p = entity as Payment;
            if (p != null)
            {
                string sqlStr =
                    "INSERT INTO Payment (CardNumber, ExpirationDate, Backdigits, idCustomer) " +
                    "VALUES (@cardNumber, @expirationDate, @backdigits, @idCustomer)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@cardNumber", p.CardNumber));
                cmd.Parameters.Add(new OleDbParameter("@expirationDate", p.ExpirationDate));
                cmd.Parameters.Add(new OleDbParameter("@backdigits", p.Backdigits));
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", p.Customer.Id));
            }
        }

        // --- Update ---
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Payment p = entity as Payment;
            if (p != null)
            {
                string sqlStr =
                    "UPDATE Payment SET CardNumber=@cardNumber, ExpirationDate=@expirationDate, Backdigits=@backdigits, idCustomer=@idCustomer " +
                    "WHERE id=@id";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@cardNumber", p.CardNumber));
                cmd.Parameters.Add(new OleDbParameter("@expirationDate", p.ExpirationDate));
                cmd.Parameters.Add(new OleDbParameter("@backdigits", p.Backdigits));
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", p.Customer.Id));
                cmd.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }

        // --- Delete ---
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Payment p = entity as Payment;
            if (p != null)
            {
                string sqlStr = "DELETE FROM Payment WHERE id=@id";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }
    }

}
