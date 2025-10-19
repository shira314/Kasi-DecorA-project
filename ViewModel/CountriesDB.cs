using static ViewModel.BaseDB;
using System.Data;
using System.Data.OleDb;
using Model;

namespace ViewModel
{
    public class CountriesDB : BaseDB

    {
        public CountriesList SelectAll()
        {
            command.CommandText = $"SELECT *  FROM CountriesTbl";

          CountriesList CountriesList = new CountriesList(base.Select());
            return CountriesList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Countries c = entity as Countries;
            c.CountryName = reader["countryName"].ToString();
            base.CreateModel(entity);
            return entity;
        }


        protected override BaseEntity NewEntity()
        {
            return new Countries();
        }

    }
}
