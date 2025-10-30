using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;
namespace ViewModel
{
    public class ShippingAreasDB : BaseDB
    {
        public ShippingAreasList SelectAll()
        {
            command.CommandText = $"SELECT ShippingAreas.id, ShippingAreas.idItems, ShippingAreas.idCountry, ShippingAreas.shippingPrice, ShippingAreas.shippingTime, Items.Id AS Expr1, Items.productName, Items.idCategories, Items.price, Items.picture, Items.description, \r\n                  Items.quantityInStock, Countries.id AS Expr2, Countries.countryName\r\nFROM     ((ShippingAreas INNER JOIN\r\n                  Items ON ShippingAreas.idItems = Items.Id) INNER JOIN\r\n                  Countries ON ShippingAreas.idCountry = Countries.id)";
            ShippingAreasList ShippingAreasList = new ShippingAreasList(base.Select());
            return ShippingAreasList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ShippingAreas p = entity as ShippingAreas;
            p.ShippingPrice = reader["shippingPrice"].ToString();
            p.ShippingTime = reader["shippingTime"].ToString();
            p.Item = ItemsDB.SelectById((int)reader["idItems"]);
            p.Country = CountriesDB.SelectById((int)reader["idCountry"]);
            base.CreateModel(entity);
            return p;
        }
        protected override BaseEntity NewEntity()
        {
            return new ShippingAreas();
        }
        static private ShippingAreasList list = new ShippingAreasList();
        public static ShippingAreas SelectById(int id)
        {
            ShippingAreasDB db = new ShippingAreasDB();
            list = db.SelectAll();

            ShippingAreas g = list.Find(item => item.Id == id);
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
