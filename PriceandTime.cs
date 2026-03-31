using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Food_Pass
{
    public partial class PriceandTime : Form
    {
        public PriceandTime()
        {
            InitializeComponent();
        }

        private void PriceandTime_Load(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM SystemSettings", con);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    student.Text = dr["StudentPrice"].ToString();
                    faculty.Text = dr["FacultyPrice"].ToString();
                    studentboth.Text = dr["StudentBoth"].ToString();
                    facultyboth.Text = dr["FacultyBoth"].ToString();

                    onetime.Text = dr["OneTimePrice"].ToString();

                    dtLunchStart.Value = DateTime.Today + (TimeSpan)dr["LunchStart"];
                    dtLunchEnd.Value = DateTime.Today + (TimeSpan)dr["LunchEnd"];

                    dtDinnerStart.Value = DateTime.Today + (TimeSpan)dr["DinnerStart"];
                    dtDinnerEnd.Value = DateTime.Today + (TimeSpan)dr["DinnerEnd"];
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
        UPDATE SystemSettings SET
            StudentPrice = @StudentPrice,
            FacultyPrice = @FacultyPrice,
            LunchStart = @LunchStart,
            LunchEnd = @LunchEnd,
            DinnerStart = @DinnerStart,
            DinnerEnd = @DinnerEnd,
            StudentBoth = @StudentBoth,
            FacultyBoth = @FacultyBoth,
            OneTimePrice = @OneTimePrice
        WHERE Id = 1", con);

                cmd.Parameters.AddWithValue("@StudentPrice", student.Text);
                cmd.Parameters.AddWithValue("@FacultyPrice", faculty.Text);
                cmd.Parameters.AddWithValue("@LunchStart", dtLunchStart.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@LunchEnd", dtLunchEnd.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@DinnerStart", dtDinnerStart.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@DinnerEnd", dtDinnerEnd.Value.TimeOfDay);
                cmd.Parameters.AddWithValue("@StudentBoth", studentboth.Text);
                cmd.Parameters.AddWithValue("@FacultyBoth", facultyboth.Text);
                cmd.Parameters.AddWithValue("@OneTimePrice", onetime.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Settings Saved Successfully!");
            SystemConfig.Load();

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
