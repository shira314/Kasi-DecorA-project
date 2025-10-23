using Model;
using System;
using System.Data;
using System.Data.OleDb;
using static ViewModel.BaseDB;


namespace ViewModel
{
    public class OrderDB : BaseDB
    {
        public OrderList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Order";
            OrderList OrderList = new OrderList(base.Select());
            return OrderList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Order p = entity as Order;
            p.OrderDate = DateTime.Parse(reader["orderDate"].ToString());
            p.Customer = CustomerDB.SelectById((int)reader["idCustomer"]);
            base.CreateModel(entity);
            return p;
        }
        protected override BaseEntity NewEntity()
        {
            return new Order();
        }
        static private OrderList list = new OrderList();
        public static Order SelectById(int id)
        {
            OrderDB db = new OrderDB();
            list = db.SelectAll();

            Order g = list.Find(item => item.Id == id);
            return g;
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
