using Model;
using System;
using System.Data;
using System.Data.OleDb;
using static ViewModel.BaseDB;


namespace ViewModel
{
    public class ItemsDB : BaseDB
    {
        public ItemsList SelectAll()
        {
            command.CommandText = $"SELECT Items.Id, Items.productName, Items.idCategories, Items.price, Items.picture, Items.quantityInStock, Categories.CategoryName, ItemCart.idOrder, ItemCart.idItems, ItemCart.idCustomer, ItemCart.amount, ItemCart.idItemColor, \r\n                  ItemCart.idItemPattern, ItemCart.lettering, Items.description, ShippingAreas.idItems AS Expr1, ShippingAreas.idCountry, ShippingAreas.shippingPrice, ShippingAreas.shippingTime\r\nFROM     (((Items INNER JOIN\r\n                  Categories ON Items.idCategories = Categories.id) INNER JOIN\r\n                  ShippingAreas ON Items.Id = ShippingAreas.idItems) INNER JOIN\r\n                  ItemCart ON Items.Id = ItemCart.idItems)";
            ItemsList ItemsList = new ItemsList(base.Select());
            return ItemsList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Items p = entity as Items;
            p.ProductName = reader["productName"].ToString();
            p.Price = reader["price"].ToString();
            p.Picture = reader["picture"].ToString();
            p.Description = reader["description"].ToString();
            p.QuantityInStock = reader["quantityInStock"].ToString();
            p.Category = CategoriesDB.SelectById((int)reader["idCategories"]);
            base.CreateModel(entity);
            return p;
        }
        protected override BaseEntity NewEntity()
        {
            return new Items();
        }
        static private ItemsList list = new ItemsList();
        public static Items SelectById(int id)
        {
            ItemsDB db = new ItemsDB();
            list = db.SelectAll();

            Items g = list.Find(item => item.Id == id);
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
