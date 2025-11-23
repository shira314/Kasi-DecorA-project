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
            command.CommandText =
                @"SELECT ShippingAreas.id, ShippingAreas.idItems, ShippingAreas.idCountry, 
                     ShippingAreas.shippingPrice, ShippingAreas.shippingTime
              FROM ShippingAreas";

            return new ShippingAreasList(base.Select());
        }

        // --- CreateModel ---
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ShippingAreas p = entity as ShippingAreas;

            // ❗ חובה – הגדרת ה-ID
            p.Id = (int)reader["id"];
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

        // --- SelectById ---
        public static ShippingAreas SelectById(int id)
        {
            ShippingAreasDB db = new ShippingAreasDB();
            ShippingAreasList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        // --- Insert ---
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ShippingAreas p = entity as ShippingAreas;
            if (p != null)
            {
                string sqlStr =
                    "INSERT INTO ShippingAreas (ShippingPrice, ShippingTime, idItems, idCountry) " +
                    "VALUES (@ShippingPrice, @ShippingTime, @idItems, @idCountry)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@ShippingPrice", p.ShippingPrice));
                cmd.Parameters.Add(new OleDbParameter("@ShippingTime", p.ShippingTime));
                cmd.Parameters.Add(new OleDbParameter("@idItems", p.Item.Id));
                cmd.Parameters.Add(new OleDbParameter("@idCountry", p.Country.Id));
            }
        }

        // --- Update ---
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ShippingAreas p = entity as ShippingAreas;
            if (p != null)
            {
                string sqlStr =
                    "UPDATE ShippingAreas SET ShippingPrice=@ShippingPrice, ShippingTime=@ShippingTime, " +
                    "idItems=@idItems, idCountry=@idCountry WHERE id=@id";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@ShippingPrice", p.ShippingPrice));
                cmd.Parameters.Add(new OleDbParameter("@ShippingTime", p.ShippingTime));
                cmd.Parameters.Add(new OleDbParameter("@idItems", p.Item.Id));
                cmd.Parameters.Add(new OleDbParameter("@idCountry", p.Country.Id));
                cmd.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }

        // --- Delete ---
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            ShippingAreas p = entity as ShippingAreas;
            if (p != null)
            {
                string sqlStr = "DELETE FROM ShippingAreas WHERE id=@id";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@id", p.Id));
            }
        }
    }

}



