using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;
namespace ViewModel
{
    public class ItemCartDB : BaseDB
    {
        public ItemCartList SelectAll()
        {
            command.CommandText = 
                $"SELECT Customer.userName, Customer.customerPassword, Customer.mail, Customer.address, Customer.phoneNumber, Customer.idCountry, ItemCart.id, ItemCart.idOrder, ItemCart.idItems, ItemCart.idCustomer, ItemCart.amount, " +
                $"ItemCart.idItemColor, ItemCart.idItemPattern, ItemCart.lettering, ItemColor.colorName, ItemPattern.pattern, [Order].idCustomer, [Order].orderDate, Items.productName, Items.idCategories, Items.price, Items.picture,  Items.description, Items.quantityInStock " +
                $"FROM(((((Customer INNER JOIN ItemCart ON Customer.id = ItemCart.idCustomer) INNER JOIN " +
                $"ItemColor ON ItemCart.idItemColor = ItemColor.id) INNER JOIN " +
                $"ItemPattern ON ItemCart.idItemPattern = ItemPattern.id) INNER JOIN " +
                $"Items ON ItemCart.idItems = Items.Id) INNER JOIN " +
                $"[Order] ON Customer.id = [Order].idCustomer AND ItemCart.idOrder = [Order].id)";
            //command.CommandText = $"SELECT Customer.id, Customer.userName, Customer.customerPassword, Customer.mail, Customer.address, Customer.phoneNumber, Customer.idCountry, ItemCart.idOrder, ItemCart.idItems, ItemCart.idCustomer, ItemCart.amount, " +
            //                     $" ItemCart.idItemColor, ItemCart.idItemPattern, ItemCart.lettering, ItemColor.colorName, Items.productName, Items.idCategories, Items.price, Items.picture, Items.description, Items.quantityInStock, ItemPattern.pattern, " +
            //                     $" [Order].orderDate " +
            //                     $" FROM     (((((Customer INNER JOIN " +
            //                     $" ItemCart ON Customer.id = ItemCart.idCustomer) INNER JOIN " +
            //                     $" ItemColor ON ItemCart.idItemColor = ItemColor.id) INNER JOIN " +
            //                     $" ItemPattern ON ItemCart.idItemPattern = ItemPattern.id) INNER JOIN " +
            //                     $" Items ON ItemCart.idItems = Items.Id) INNER JOIN" +
            //                     $" [Order] ON Customer.id = [Order].idCustomer AND ItemCart.idOrder = [Order].id)";
            ItemCartList ItemCartList = new ItemCartList(base.Select());
            return ItemCartList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ItemCart p = entity as ItemCart;
            p.Amount = reader["amount"].ToString();
            p.Lettering = reader["lettering"].ToString();
            p.Item = ItemsDB.SelectById((int)reader["idItems"]);
            p.Customer = CustomerDB.SelectById((int)reader["ItemCart.idCustomer"]);
            p.Order = OrderDB.SelectById((int)reader["idOrder"]);
            p.Color = ItemColorDB.SelectById((int)reader["idItemColor"]);
            p.Pattern = ItemPatternDB.SelectById((int)reader["idItemPattern"]);
            base.CreateModel(entity);
            return p;
        }
        protected override BaseEntity NewEntity()
        {
            return new ItemCart();
        }
        static private ItemCartList list = new ItemCartList();
        public static ItemCart SelectById(int id)
        {
            ItemCartDB db = new ItemCartDB();
            list = db.SelectAll();

            ItemCart g = list.Find(item => item.Id == id);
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
            ItemCart c = entity as ItemCart;
            if (c != null)
            {
                string sqlStr = $"UPDATE ItemCart  SET Amount=@cName, Lettering=@aName, idOrder=@bName, idItems=@dName, idCustomer=@eName, idColor=@ccode, idPattern=@pcode " +
                    $"WHERE ID=@id";


                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cName", c.Amount));
                command.Parameters.Add(new OleDbParameter("@aName", c.Lettering));
                command.Parameters.Add(new OleDbParameter("@bName", c.Order.Id));
                command.Parameters.Add(new OleDbParameter("@dName", c.Item.Id));
                command.Parameters.Add(new OleDbParameter("@eName", c.Customer.Id));
                command.Parameters.Add(new OleDbParameter("@ccode", c.Color.Id));
                command.Parameters.Add(new OleDbParameter("@pcode", c.Pattern.Id));
                command.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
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
