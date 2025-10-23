using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using static ViewModel.BaseDB;

namespace ViewModel
{
    public class CategoriesDB : BaseDB

    {
        public CategoriesList SelectAll()
        {
            command.CommandText = $"SELECT *  FROM Categories";

            CategoriesList CategoriesList = new CategoriesList(base.Select());
            return CategoriesList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Categories c = entity as Categories;
            c.CategoryName = reader["categoryName"].ToString();
            base.CreateModel(entity);
            return entity;
        }
        protected override BaseEntity NewEntity()
        {
            return new Categories();
        }
        static private CategoriesList listC = new CategoriesList();
        public static Categories SelectById(int id)
        {
            CategoriesDB db = new CategoriesDB();
            listC = db.SelectAll();

            Categories C = listC.Find(item => item.Id == id);
            return C;
        }

    }
}
