using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Food_Pass
{
    public partial class EditUserForm : Form
    {
        int _userID;
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public EditUserForm(int userID)
        {
            InitializeComponent();
            _userID = userID;
        }

        private void EditUserForm_Load(object sender, EventArgs e)
        {

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Users WHERE UserID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", _userID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtName.Text = dr["Name"].ToString();
                    txtBranch.Text = dr["Branch"].ToString();
                    txtInstitute.Text = dr["Institute"].ToString();
                    txtMobile.Text = dr["Mobile"].ToString();
                    txtSem.Text = dr["Sem"].ToString();
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"UPDATE Users SET
                        Name=@name,
                        Branch=@branch,
                        Institute=@inst,
                        Mobile=@mob,
                        Sem=@sem
                        WHERE UserID=@id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@branch", txtBranch.Text);
                cmd.Parameters.AddWithValue("@inst", txtInstitute.Text);
                cmd.Parameters.AddWithValue("@mob", txtMobile.Text);
                cmd.Parameters.AddWithValue("@sem", txtSem.Text);
                cmd.Parameters.AddWithValue("@id", _userID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("User Updated Successfully!");
            this.Close();
        }
    }
}
