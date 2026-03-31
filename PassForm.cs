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

    public partial class PassForm : Form
    {
        decimal amount = 0;
        int _userID;
        string _utype;
        public PassForm(int userID, string utype)
        {
            InitializeComponent();
            SystemConfig.Load();
            _userID = userID;
            uid.Text = userID.ToString();
            _utype = utype;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string passType = comboBox1.Text;

                int totalSlots = 0;

                if (passType == "Lunch") totalSlots = 30;
                else if (passType == "Dinner") totalSlots = 30;
                else if (passType == "Both") totalSlots = 60;

                DateTime start = dateTimePicker1.Value;
                DateTime end = start.AddDays(40);

                string query = @"INSERT INTO Passes
                     (UserID, PassType, StartDate, EndDate, TotalSlots, UsedSlots, Status, AmountPaid)
                     VALUES
                     (@uid, @ptype, @start, @end, @tslots, 0, 'Active', @amount)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@uid", _userID);
                cmd.Parameters.AddWithValue("@ptype", passType);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                cmd.Parameters.AddWithValue("@tslots", totalSlots);
                cmd.Parameters.AddWithValue("@amount", amount);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Pass Created Successfully!");
                this.Close();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
            if (comboBox1.SelectedItem == null) return;

            string passType = comboBox1.Text;

            if (passType == "Both")
            {
                if (_utype == "student")
                {
                    fee.Text = SystemConfig.StudentBoth.ToString();
                    amount = SystemConfig.StudentBoth;
                }
                else if (_utype == "faculty")
                {
                    fee.Text = SystemConfig.FacultyBoth.ToString();
                    amount = SystemConfig.StudentBoth;
                }
            }
            else
            {
                if (_utype == "student")
                {
                    fee.Text = SystemConfig.StudentPrice.ToString();
                    amount = SystemConfig.StudentBoth;
                }
                else
                {
                    fee.Text = SystemConfig.FacultyPrice.ToString();
                    amount = SystemConfig.StudentBoth;
                }
            }
        }

        private void PassForm_Load(object sender, EventArgs e)
        {
            // Allow selecting date up to 5 days back
            dateTimePicker1.MinDate = DateTime.Today.AddDays(-5);

            // Allow booking only for next 40 days
            dateTimePicker1.MaxDate = DateTime.Today.AddDays(5);

            // Default selected date = Today
            dateTimePicker1.Value = DateTime.Today;
        }
    }
}
