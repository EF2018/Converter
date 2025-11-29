using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Converter;
using System.Data.Spatial;
using System.Collections;

namespace Test
{
    class Program
    {
        static void Main(string[] args)
        {
            //DbfBase dbffile = new DbfBase("DbfBase");

            //---Создаем таблицу компаний
            //DataTable tblCompanies = new DataTable("Companies");
            //DataColumn col1 = new DataColumn("IdCompany", typeof(int))
            //{
            //    Caption = "IdCompany",
            //AllowDBNull = false,
            //AutoIncrement = true,
            //AutoIncrementSeed = 0,
            //AutoIncrementStep = 1,
            //    Unique = true
            //};
            //tblCompanies.Columns.Add(col1);

            //DataColumn col2 = new DataColumn("NameCompany", typeof(string))
            //{
            //    Caption = "NameCompany",
            //AllowDBNull = true,
            //    MaxLength = 50,
            //};
            //tblCompanies.Columns.Add(col2);

            //DataColumn col3 = new DataColumn("IdCity", typeof(int))
            // {
            //    Caption = "IdCity",
            //    AllowDBNull = true
            //};
            //tblCompanies.Columns.Add(col3);

            //-----------------Создаем таблицу контактов
            //DataTable tblContacts = new DataTable("Contacts");
            //DataColumn col4 = new DataColumn("IdCompany", typeof(int))
            //{
            //    Caption = "IdCompany",
            //    AllowDBNull = false
            //};
            //tblContacts.Columns.Add(col4);

            //DataColumn col5 = new DataColumn("IdContact", typeof(int))
            //{
            //    Caption = "IdContact",
            //    AllowDBNull = false,
            //AutoIncrementSeed = 234,
            //AutoIncrement = true,
            //AutoIncrementStep = 1,
            //    Unique = true
            //};
            ///tblContacts.Columns.Add(col5);

            //DataColumn col6 = new DataColumn("NameContact", typeof(string))
            //{
            //    Caption = "NameContact",
            //    AllowDBNull = true,
            //    MaxLength = 100
            //};
            //tblContacts.Columns.Add(col6);

            //DataColumn col7 = new DataColumn("Double", typeof(double))
            //{
            //    Caption = "Double",
            //    AllowDBNull = true,
            //DataType = typeof(float)
            //MaxLength = 100
            //};
            //tblContacts.Columns.Add(col7);

            //DataColumn col8 = new DataColumn("Float", typeof(float))
            //{
            //    Caption = "Float",
            //    AllowDBNull = true,
            //    DataType = typeof(float)
            //MaxLength = 100
            //};
            //tblContacts.Columns.Add(col8);

            //DataColumn col9 = new DataColumn("Dicimal", typeof(decimal))
            //{
            //    Caption = "Float",
            //    AllowDBNull = true,
            //MaxLength = 100
            //};
            //tblContacts.Columns.Add(col9);

            //DataColumn col10 = new DataColumn("Real", typeof(Single))
            //{
            //    Caption = "Real",
            //    AllowDBNull = true,
            //MaxLength = 100
            //};
            //tblContacts.Columns.Add(col10);

            //dbffile.MyDataSet.Tables.Add(tblCompanies);
            //dbffile.MyDataSet.Tables.Add(tblContacts);
            //--
            //Создаем связь таблиц
            //dbffile.MyDataSet.Tables["Contacts"].Constraints.Add(new ForeignKeyConstraint(dbffile.MyDataSet.Tables["Company"].Columns["IdCompany"],
            //   dbffile.MyDataSet.Tables["Contacts"].Columns["IdCompany"]));

            //dbffile.MyDataSet.Tables["Company"].PrimaryKey = new DataColumn[1] { dbffile.MyDataSet.Tables["Contacts"].Columns["IdCompany"] };

            //dbffile.MyDataSet.Relations.Add("CompanyContact", dbffile.MyDataSet.Tables["Company"].Columns["IdCompany"], dbffile.MyDataSet.Tables["Contacts"].Columns["IdContact"]);
            //--
            //dbffile.Create();
            //--

            //dbffile.Conn.Open();
            //var sdf = dbffile.Conn.GetSchema("sdf");

            //----
            //SqlBase SqlBase = (SqlBase)dbffile.ConvertTo(new SqlBase("SqlBase"));
            //SqlBase.Create();

            //SqlBase SqlBase1 = new SqlBase("SqlBase");
            //SqlBase1.InitExistingBase();

            //DataTable tblnew = SqlBase1.MyDataSet.Tables["Companies"];
            //DataRow newrow = tblnew.NewRow();
            //newrow[0] = 1;
            //newrow[1] = "Company1";
            //newrow[2] = 1;
            //SqlBase1.MyDataSet.Tables["Companies"].Rows.Add(newrow);

            //DataRow newrow2 = tblnew.NewRow();
            //newrow2[0] = 2;
            //newrow2[1] = "Company2";
            //newrow2[2] = 2;
            //SqlBase1.MyDataSet.Tables["Companies"].Rows.Add(newrow2);

            //DataRow newrow3 = tblnew.NewRow();
            //newrow3[0] = 3;
            //newrow3[1] = "Company3";
            //newrow3[2] = 3;
            //SqlBase1.MyDataSet.Tables["Companies"].Rows.Add(newrow3);

            //DataTable tblnew1 = SqlBase1.MyDataSet.Tables["Contacts"];
            //DataRow newrow1 = tblnew1.NewRow();
            //newrow1[0] = 1;
            //newrow1[1] = 1;
            //newrow1[2] = "Contact1";
            //newrow1[3] = 1;
            //newrow1[4] = 1f;
            //newrow1[5] = 1;
            //newrow1[6] = 1;
            //SqlBase1.MyDataSet.Tables["Contacts"].Rows.Add(newrow1);

            //DataRow newrow4 = tblnew1.NewRow();
            //newrow4[0] = 2;
            //newrow4[1] = 2;
            //newrow4[2] = "Contact2";
            //newrow1[3] = 2;
            //newrow1[4] = 2f;
            //newrow1[5] = 2;
            //newrow1[6] = 2;
            //--SqlBase1.MyDataSet.Tables["Contacts"].Rows.Add(newrow4);

            //SqlBase1.MyDataSet.Tables["Contacts"].Constraints.Add(new ForeignKeyConstraint(SqlBase1.MyDataSet.Tables["Companies"].Columns["IdCompany"], SqlBase1.MyDataSet.Tables["Contacts"].Columns["IdCompany"]));

            //SqlBase1.MyDataSet.Tables["Companies"].PrimaryKey = new DataColumn[1] { SqlBase1.MyDataSet.Tables["Contacts"].Columns["IdCompany"] };

            //SqlBase1.MyDataSet.Relations.Add("CompanyContact", SqlBase1.MyDataSet.Tables["Companies"].Columns["IdCompany"], SqlBase1.MyDataSet.Tables["Contacts"].Columns["IdContact"]);


            //SqlBase1.Conn.Open();
            //var ff = SqlBase1.Conn.GetSchema();
            //foreach (DataRow tablesRow in ff.Rows)
            //{
            //    string tableName = tablesRow[0].ToString();
            //    //var f = tablesRow;
            //}

            //SqlBase1.ExportDataToBase();

            //Numbers numbers = new Numbers();
            //foreach (int n in numbers)
            //{
            //    Console.WriteLine(n);
            //}
            //Console.ReadKey();


            //SqlBase sqlBase2 = new SqlBase("SqlBase");
            //sqlBase2.InitExistingBase();

            //sqlBase2.Conn.Open();
            //var sdf1 = sqlBase2.Conn.GetSchema();

            //string sql = $"USE SqlBase select * from Contacts";
            //SqlCommand cmd = new SqlCommand(sql, (SqlConnection)sqlBase2.Conn);
            //SqlDataReader reader = cmd.ExecuteReader();
            //DataTable schema = reader.GetSchemaTable();
            
            
            //DataTable d = new DataTable();


            //int a = 1;
            //double b = 0.0;
            //bool nMax = (a > b) ? true : false;

            //sqlBase2.ImportDataToDataSet();
            //DbfFile d = new DbfFile("d");
            //var d = nn.ConvertTo(new DbfFile(nn.FileName));

            //public DbfBase(string basename, string dirPath = "C:\\Users\\Admin.Admin-ПК\\Desktop")
            //{
            //   BaseName = basename;
            //    DirPath = dirPath + "\\" + BaseName;
            //    Conn = new OdbcConnection(@"Dsn=dBASE Files;Driver={""Sybase ASE ODBC Driver""};dbq=" + DirPath + ";defaultdir=" + DirPath + ";driverid=533;maxbuffersize=2048;pagetimeout=5");
            //    Cmd = Conn.CreateCommand();
            //    "srvr=server_name;database=database_name;UID=user_name;PWD=pass;"
            //}

            //string dir = "C:\\Users\\Public\\Documents\\SQL Anywhere 16\\Samples\\demo.db";
            //            string conn = @"Driver={""Sybase ASE ODBC Driver""};dbq=" + dir + ";driverid=533;maxbuffersize=2048;pagetimeout=5";

            //          string conn = "Server=MyServer; Port=MyPort; Database=MyDatabase; User ID=MyUserID; Password=MyPassword"
            //string conn = @"Driver={""Sybase ASE ODBC Driver""}; Database=" + dir + "; User ID=DBA; Password=sql";
            //string conn = @"Driver={SYBASE ASE ODBC Driver};Server="";Uid=DBA;Pwd=sql";// Dbq =C:\\Users\\Public\\Documents\\SQL Anywhere 16\\Samples\\demo.db"+ //";Uid=ab" +
            //";Uid=DBA;Pwd=sql";
            //string conn = @"Driver ={SQL Anywhere 16}; uid =DBA; integrated = NO; filedsn = C:\Users\Public\Documents\SQL Anywhere 16\Samples\demo.db.dsn; encryption = NONE";
            OdbcConnectionStringBuilder builder = new OdbcConnectionStringBuilder();
            //OleDbConnectionStringBuilder builder = new OleDbConnectionStringBuilder();
            builder["Data Source"] = "MySAP";//"TestDbSybase";// "MyDBSybase";// "SQL Anywhere 12 Demo";//"C:\\Users\\Public\\Documents\\SQL Anywhere 16\\Samples\\demo.db";
            //builder["Provider"] = "ASEOLEDB";
            builder["Driver"] = "{Adaptive Server Enterprise}";//"Sybase.ASEOLEDBProvider";//"{SYBASE ASE ODBC Driver}";// "SYBASE ASE ODBC Driver"; //"{ SQL Anywhere 16}";
            builder["Uid"] = "sa";
            //builder["integrated"] = "NO";
            //builder["filedsn"] = "C:\\Users\\Public\\Documents\\SQL Anywhere 16\\Samples\\demo.db.dsn";
            //builder["dbq"] = "C:\\Users\\Public\\Documents\\SQL Anywhere 16\\Samples\\demo.db";
            builder["Pwd"] = "sqlsql";
            //builder["encryption"] = "true";
            //builder["Trace"] = "yes";
            builder["Database"] = "TestDb";
            //builder["DefaultDir"] = "C:\\Users\\Public\\Documents\\SQL Anywhere 16\\Samples\\";
            //builder["Dbf"]  = "demo.db";
            //builder["Dsn"] = "f1";
            //builder["Catalog"] = "ff";// "TestDbSybase";
            //builder["User Id"] = "sa";
            //builder["Password"] = "sqlsql";
            //builder["integrated"] = "NO";
            builder["Port"] = "5001";
            //builder["Server name"] = "SYBASE1";// "192.168.56.1";
            //builder["Initial Catalog"] = "f1";
            //builder["Srvr"] = "SYBASE1, 5000";
            //builder["SERVERNAME"] = "SYBASE1";//"Admin-ПК";

            //"HOSTNAME=Admin-^041f^041a;RETRY_WITH_NO_ENCRYPTION=true;SERVERNAME=SYBASE;ENCRYPT_PASSWORD=true;USER=sa;JCONNECT_VERSION=0;APPLICATIONNAME=DBISQL;PWD=***;<HOST>=Admin-^041f^041a;<PORT>=5000"

            //"Server=sybserver;User ID=MyUserID;Password=MyP@$$word;Provider=ASEOLEDB;Port=5000;"
            // Overwrite the existing value for the dbq value, 
            // because it already exists within the collection.
            //builder["dbq"] = "D:\\";

            //Sybase.Data.AseClient.AseConnection conn = new Sybase.Data.AseClient.AseConnection();
            //OleDbConnection oledb = new OleDbConnection(builder.ConnectionString);
            //OdbcConnection odbc = new OdbcConnection(builder.ConnectionString);
            OdbcConnection odbc = new OdbcConnection(builder.ConnectionString);

            //Dsn = TestDBSybase; uid = DBA; pwd = sql; databasename = TestDbSybase; integrated = NO; encryption = NONE
            //Dsn = myDb; uid = DBA; integrated = NO; encryption = NONE; pwd = sql
            //oledb.Open();
            odbc.Open();

            //DataTable schema = odbc.GetSchema("Tables", new string[4] { null, null, null, "TABLE" });
            DataTable schema = odbc.GetSchema("Restrictions");

            DataSet c = new DataSet();
            //string sql = $"USE TestDb; select * from People";
            //OdbcCommand cmd = new OdbcCommand("sp_columns People", odbc);
            OdbcCommand cmd = new OdbcCommand("sp_help People", odbc);

            //string[] restricts = new string[4];
            //restricts[2] = "People";
            //DataTable schema = odbc.GetSchema("Columns", restricts);
            cmd.CommandType = CommandType.StoredProcedure;
            OdbcDataAdapter adp = new OdbcDataAdapter(cmd);
            adp.Fill(c);//, "Result Set");

            

                //OdbcCommand cmd = new OdbcCommand(sql, odbc);
                //OdbcDataReader reader = cmd.ExecuteReader();
                //reader.Close();
                //var d = cmd.ExecuteScalar();

                //var d1 = cmd.ExecuteReader().get;





                //foreach (var item in d1.Rows)
                //{
                //    c.Rows.Add(item);
                //}   

                //var d2 = cmd.ExecuteNonQuery();
                //DataTable schema1 = reader.GetSchemaTable();

                odbc.Close();

            //SAConnection d = new SAConnection();

            //SQLAnywhere d = new Data.SQLAnywhere();
            //d.
        }

        
    }

    


}
