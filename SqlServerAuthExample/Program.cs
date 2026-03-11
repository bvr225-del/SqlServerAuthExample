using System;
using System.Data.SqlClient;

namespace SqlServerAuthExample
{
    class Program
    {
        static void Main()
        {
            //create reference variable
            SqlConnection cn;

            //create object
            cn = new SqlConnection();

            //calling properties
            cn.ConnectionString = "data source=DESKTOP-S8CP3CH; user id=sa; password=S@12345; initial catalog=hotelmanagement";

            //calling methods
            Console.WriteLine(cn.State); //Output: Closed
            cn.Open();
            Console.WriteLine(cn.State); //Output: Open
            cn.Close();
            Console.WriteLine(cn.State); //Output: Closed

            Console.ReadKey();
        }
    }
}


