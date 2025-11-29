using System;
using System.Data;
using Converter;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConverterTest
{
    [TestClass]
    public class ConverterTest
    {
        DbfBase dbfBase = new DbfBase("DbfBase");
        

        [TestMethod]
        public void TestConvertDbfBaseToSqlBase()
        {
            SqlBase sqlBase = (SqlBase)dbfBase.ConvertTo(new SqlBase("SqlBase"));
        }

        public void TestInitExistingBase()
        {
            SqlBase SqlBase1 = new SqlBase("SqlBase");
            SqlBase1.InitExistingBase();
        }

        [TestMethod]
        public void TestCreateDbfFile()
        {
            DataTable tblCompanies = new DataTable("Companies");
            DataColumn col1 = new DataColumn("IdCompany", typeof(int))
            {
                Caption = "IdCompany",
                //AllowDBNull = false,
                //AutoIncrement = true,
                //AutoIncrementSeed = 0,
                //AutoIncrementStep = 1,
                Unique = true
            };
            tblCompanies.Columns.Add(col1);

            DataColumn col2 = new DataColumn("NameCompany", typeof(string))
            {
                Caption = "NameCompany",
                //AllowDBNull = true,
                MaxLength = 50,
            };
            tblCompanies.Columns.Add(col2);

            DataColumn col3 = new DataColumn("IdCity", typeof(int))
            {
                Caption = "IdCity",
                AllowDBNull = true
            };
            tblCompanies.Columns.Add(col3);

            //-----------------Создаем таблицу контактов
            DataTable tblContacts = new DataTable("Contacts");
            DataColumn col4 = new DataColumn("IdCompany", typeof(int))
            {
                Caption = "IdCompany",
                AllowDBNull = false
            };
            tblContacts.Columns.Add(col4);

            DataColumn col5 = new DataColumn("IdContact", typeof(int))
            {
                Caption = "IdContact",
                AllowDBNull = false,
                //AutoIncrementSeed = 234,
                //AutoIncrement = true,
                //AutoIncrementStep = 1,
                Unique = true
            };
            tblContacts.Columns.Add(col5);

            DataColumn col6 = new DataColumn("NameContact", typeof(string))
            {
                Caption = "NameContact",
                AllowDBNull = true,
                MaxLength = 100
            };
            tblContacts.Columns.Add(col6);

            DataColumn col7 = new DataColumn("Phone", typeof(string))
            {
                Caption = "Phone",
                AllowDBNull = true,
                MaxLength = 100
            };
            tblContacts.Columns.Add(col7);

            dbfBase.MyDataSet.Tables.Add(tblCompanies);
            dbfBase.MyDataSet.Tables.Add(tblContacts);

            //Создаем связь таблиц
            //dbffile.MyDataSet.Tables["Contacts"].Constraints.Add(new ForeignKeyConstraint(dbffile.MyDataSet.Tables["Company"].Columns["IdCompany"],
            //   dbffile.MyDataSet.Tables["Contacts"].Columns["IdCompany"]));

            //dbffile.MyDataSet.Tables["Company"].PrimaryKey = new DataColumn[1] { dbffile.MyDataSet.Tables["Contacts"].Columns["IdCompany"] };

            //dbffile.MyDataSet.Relations.Add("CompanyContact", dbffile.MyDataSet.Tables["Company"].Columns["IdCompany"], dbffile.MyDataSet.Tables["Contacts"].Columns["IdContact"]);
            dbfBase.Create();
        }


    }
}
