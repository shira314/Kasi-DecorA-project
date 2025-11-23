using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;
namespace ViewModel
{
    using System;
    using System.Data.OleDb;

    public class ItemCartDB : BaseDB
    {
        // --- SelectAll ---
        public ItemCartList SelectAll()
        {
            command.CommandText =
                @"SELECT ItemCart.id, ItemCart.amount, ItemCart.lettering, ItemCart.idOrder, ItemCart.idItems, ItemCart.idCustomer, 
                     ItemCart.idItemColor, ItemCart.idItemPattern
              FROM ItemCart";

            return new ItemCartList(base.Select());
        }

        // --- CreateModel ---
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ItemCart p = entity as ItemCart;

            // ❗ חובה – הגדרת ה-ID
            p.Id = (int)reader["id"];
            p.Amount = reader["amount"].ToString();
            p.Lettering = reader["lettering"].ToString();
            p.Order = OrderDB.SelectById((int)reader["idOrder"]);
            p.Item = ItemsDB.SelectById((int)reader["idItems"]);
            p.Customer = CustomerDB.SelectById((int)reader["idCustomer"]);
            p.Color = ItemColorDB.SelectById((int)reader["idItemColor"]);
            p.Pattern = ItemPatternDB.SelectById((int)reader["idItemPattern"]);

            base.CreateModel(entity);
            return p;
        }

        protected override BaseEntity NewEntity()
        {
            return new ItemCart();
        }

        // --- SelectById ---
        public static ItemCart SelectById(int id)
        {
            ItemCartDB db = new ItemCartDB();
            ItemCartList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        // --- Insert ---
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemCart p = entity as ItemCart;
            if (p != null)
            {
                string sqlStr =
                    "INSERT INTO ItemCart (amount, lettering, idOrder, idItems, idCustomer, idItemColor, idItemPattern) " +
                    "VALUES (@amount, @lettering, @idOrder, @idItems, @idCustomer, @idItemColor, @idItemPattern)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@amount", p.Amount));
                cmd.Parameters.Add(new OleDbParameter("@lettering", p.Lettering));
                cmd.Parameters.Add(new OleDbParameter("@idOrder", p.Order.Id));
                cmd.Parameters.Add(new OleDbParameter("@idItems", p.Item.Id));
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", p.Customer.Id));
                cmd.Parameters.Add(new OleDbParameter("@idItemColor", p.Color.Id));
                cmd.Parameters.Add(new OleDbParameter("@idItemPattern", p.Pattern.Id));
            }
        }

        // --- Update ---
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemCart c = entity as ItemCart;
            if (c != null)
            {
                string sqlStr =
                    "UPDATE ItemCart SET amount=@amount, lettering=@lettering, idOrder=@idOrder, idItems=@idItems, " +
                    "idCustomer=@idCustomer, idItemColor=@idItemColor, idItemPattern=@idItemPattern WHERE id=@id";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@amount", c.Amount));
                cmd.Parameters.Add(new OleDbParameter("@lettering", c.Lettering));
                cmd.Parameters.Add(new OleDbParameter("@idOrder", c.Order.Id));
                cmd.Parameters.Add(new OleDbParameter("@idItems", c.Item.Id));
                cmd.Parameters.Add(new OleDbParameter("@idCustomer", c.Customer.Id));
                cmd.Parameters.Add(new OleDbParameter("@idItemColor", c.Color.Id));
                cmd.Parameters.Add(new OleDbParameter("@idItemPattern", c.Pattern.Id));
                cmd.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }

        // --- Delete ---
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ItemCart c = entity as ItemCart;
            if (c != null)
            {
                string sqlStr = "DELETE FROM ItemCart WHERE id=@pid";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }
    }

}
