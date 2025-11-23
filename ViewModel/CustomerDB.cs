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
            CustomerList customerList = new CustomerList(base.Select());
            return customerList;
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

        public static Customer SelectById(int id)
        {
            CustomerDB db = new CustomerDB();
            CustomerList list = db.SelectAll();
            Customer g = list.Find(item => item.Id == id);
            return g;
        }

        public int SelectLastInsertedId()
        {
            command.CommandText = "SELECT MAX(id) FROM Customer";
            if (connection.State != ConnectionState.Open)
                connection.Open();

            return (int)command.ExecuteScalar();
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Customer c = entity as Customer;
            if (c != null)
            {
                string sqlStr = "DELETE FROM Customer WHERE id=@pid";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@pid", c.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Customer p = entity as Customer;
            if (p != null)
            {
                string sqlStr =
                    "INSERT INTO Customer (userName, customerPassword, mail, address, phoneNumber, idCountry) " +
                    "VALUES (@cName, @aName, @bName, @dName, @eName, @code)";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@cName", p.UserName));
                cmd.Parameters.Add(new OleDbParameter("@aName", p.CustomerPassword));
                cmd.Parameters.Add(new OleDbParameter("@bName", p.Mail));
                cmd.Parameters.Add(new OleDbParameter("@dName", p.Address));
                cmd.Parameters.Add(new OleDbParameter("@eName", p.PhoneNumber));
                cmd.Parameters.Add(new OleDbParameter("@code", p.Country.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Customer c = entity as Customer;
            if (c != null)
            {
                string sqlStr =
                    $"UPDATE Customer SET userName=@cName, CustomerPassword=@aName, Mail=@bName, " +
                    $"address=@dName, PhoneNumber=@eName, idCountry=@code WHERE ID=@id";

                cmd.CommandText = sqlStr;
                cmd.Parameters.Add(new OleDbParameter("@cName", c.UserName));
                cmd.Parameters.Add(new OleDbParameter("@aName", c.CustomerPassword));
                cmd.Parameters.Add(new OleDbParameter("@bName", c.Mail));
                cmd.Parameters.Add(new OleDbParameter("@dName", c.Address));
                cmd.Parameters.Add(new OleDbParameter("@eName", c.PhoneNumber));
                cmd.Parameters.Add(new OleDbParameter("@code", c.Country.Id));
                cmd.Parameters.Add(new OleDbParameter("@id", c.Id));
            }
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
