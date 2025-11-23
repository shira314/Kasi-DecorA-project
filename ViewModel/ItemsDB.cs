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
            command.CommandText =
                @"SELECT Items.Id, Items.productName, Items.idCategories, Items.price, Items.picture,
                     Items.quantityInStock, Items.description, Categories.CategoryName
              FROM Items
              INNER JOIN Categories ON Items.idCategories = Categories.id";

            return new ItemsList(base.Select()); // base.Select() מבצע את קריאת הנתונים
        }

        // --- CreateModel: ממפה את השדות מה‑DataReader ל‑Items ---
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Items p = entity as Items;
            p.Id = (int)reader["Id"];
            p.ProductName = reader["productName"].ToString();
            p.Price = reader["price"].ToString();
            p.Picture = reader["picture"].ToString();
            p.Description = reader["description"].ToString();
            p.QuantityInStock = reader["quantityInStock"].ToString();
            p.Category = CategoriesDB.SelectById((int)reader["idCategories"]);

            base.CreateModel(entity); // אם BaseDB עושה עוד עיבוד
            return p;
        }

        protected override BaseEntity NewEntity()
        {
            return new Items();
        }

        // --- SelectById: מחזיר פריט לפי ID ---
        public static Items SelectById(int id)
        {
            ItemsDB db = new ItemsDB();
            ItemsList list = db.SelectAll();
            return list.Find(item => item.Id == id);
        }

        // --- Insert: יוצרת SQL עבור Insert ---
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Items p = entity as Items;
            if (p != null)
            {
                string sqlStr = @"INSERT INTO Items 
                              (productName, idCategories, price, picture, description, quantityInStock)
                              VALUES (@name, @cat, @price, @pic, @desc, @qty)";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@name", p.ProductName));
                cmd.Parameters.Add(new OleDbParameter("@cat", p.Category.Id));
                cmd.Parameters.Add(new OleDbParameter("@price", p.Price));
                cmd.Parameters.Add(new OleDbParameter("@pic", p.Picture));
                cmd.Parameters.Add(new OleDbParameter("@desc", p.Description));
                cmd.Parameters.Add(new OleDbParameter("@qty", p.QuantityInStock));
            }
        }

        // --- Update: יוצרת SQL עבור Update ---
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Items c = entity as Items;
            if (c != null)
            {
                string sqlStr = @"UPDATE Items SET productName=@name, price=@price, picture=@pic,
                              description=@desc, quantityInStock=@qty, idCategories=@cat
                              WHERE Id=@id";
                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@name", c.ProductName));
                cmd.Parameters.Add(new OleDbParameter("@price", c.Price));
                cmd.Parameters.Add(new OleDbParameter("@pic", c.Picture));
                cmd.Parameters.Add(new OleDbParameter("@desc", c.Description));
                cmd.Parameters.Add(new OleDbParameter("@qty", c.QuantityInStock));
                cmd.Parameters.Add(new OleDbParameter("@cat", c.Category.Id));
                cmd.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
        }

        // --- Delete: יוצרת SQL עבור Delete ---
        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Items c = entity as Items;
            if (c != null)
            {
                cmd.CommandText = "DELETE FROM Items WHERE Id=@pid";
                cmd.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }
    }
}
