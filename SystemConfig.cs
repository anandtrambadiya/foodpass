using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace Food_Pass
{
    internal class SystemConfig
    {
        public static decimal StudentPrice;
        public static decimal FacultyPrice;

        public static decimal StudentBoth;
        public static decimal FacultyBoth;

        public static TimeSpan LunchStart;
        public static TimeSpan LunchEnd;

        public static TimeSpan DinnerStart;
        public static TimeSpan DinnerEnd;

        public static decimal OneTimePrice;

        public static void Load()
        {
            string connStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM SystemSettings", con);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    StudentPrice = Convert.ToDecimal(dr["StudentPrice"]);
                    FacultyPrice = Convert.ToDecimal(dr["FacultyPrice"]);

                    StudentBoth = Convert.ToDecimal(dr["StudentBoth"]);
                    FacultyBoth = Convert.ToDecimal(dr["FacultyBoth"]);
                    OneTimePrice = Convert.ToDecimal(dr["OneTimePrice"]);

                    LunchStart = (TimeSpan)dr["LunchStart"];
                    LunchEnd = (TimeSpan)dr["LunchEnd"];

                    DinnerStart = (TimeSpan)dr["DinnerStart"];
                    DinnerEnd = (TimeSpan)dr["DinnerEnd"];
                }
            }
        }
    }
}
