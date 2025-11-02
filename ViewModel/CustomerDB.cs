using Model;
using System;
using System.Data;
using System.Data.OleDb;
using static ViewModel.BaseDB;


namespace ViewModel
{
    public class CustomerDB : BaseDB
    {
        public CustomerList SelectAll()
        {
            command.CommandText = $"SELECT * FROM Customer";
            CustomerList CustomerList = new CustomerList(base.Select());
            return CustomerList;
        }
        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Customer p = entity as Customer;
            p.UserName = reader["userName"].ToString();
            p.CustomerPassword = reader["CustomerPassword"].ToString();
            p.Mail = reader["mail"].ToString();
            p.Address = reader["address"].ToString();
            p.PhoneNumber = reader["phoneNumber"].ToString();
            p.Country = CountriesDB.SelectById((int)reader["idCountry"]);
            base.CreateModel(entity);
            return p;
        }
        protected override BaseEntity NewEntity()
        {
            return new Customer();
        }
        static private CustomerList list = new CustomerList();
        public static Customer SelectById(int id)
        {
            CustomerDB db = new CustomerDB();
            list = db.SelectAll();

            Customer g = list.Find(item => item.Id == id);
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
            Customer c = entity as Customer;
            if (c != null)
            {
                string sqlStr = $"UPDATE Customer  SET userName=@cName, CustomerPassword=@aName, Mail=@bName, address=@dName, PhoneNumber=@eName, idCountry=@code "+
                    $"WHERE ID=@id";


                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@cName", c.UserName));
                command.Parameters.Add(new OleDbParameter("@aName", c.CustomerPassword));
                command.Parameters.Add(new OleDbParameter("@bName", c.Mail));
                command.Parameters.Add(new OleDbParameter("@dName", c.Address));
                command.Parameters.Add(new OleDbParameter("@eName", c.PhoneNumber));
                command.Parameters.Add(new OleDbParameter("@code", c.Country.Id));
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
