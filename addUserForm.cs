using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace Food_Pass
{
    public partial class addUserForm : Form
    {
        public addUserForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            SqlConnection con = new SqlConnection(cs);

            string query = "";
            string utype = "";
            if(student.Checked == true)
            {
                utype = "student";
                 query = @"insert into users values(@name, @branch, @sem, @institute, @mobile, 'student');SELECT SCOPE_IDENTITY()";
            }
            else if(faculty.Checked == true)
            {
                utype = "faculty";
                 query = @"insert into users values(@name, @branch, '0', @institute, @mobile, 'faculty');SELECT SCOPE_IDENTITY()";
            }

            SqlCommand cmd = new SqlCommand(query, con);
            
            cmd.Parameters.Add(new SqlParameter("@name", name.Text));
            cmd.Parameters.Add(new SqlParameter("@branch", branch.Text));
            cmd.Parameters.Add(new SqlParameter("@sem", sem.Text));
            cmd.Parameters.Add(new SqlParameter("@institute", institute.Text));
            cmd.Parameters.Add(new SqlParameter("@mobile", mobile.Text));

            con.Open();
            int newUserID = Convert.ToInt32(cmd.ExecuteScalar());


            con.Close();

            MessageBox.Show("User Added Successfully!\nUser ID: " + newUserID);

            // Ask admin whether to create pass now
            DialogResult result = MessageBox.Show(
                "Do you want to create a Pass for this user now?",
                "Create Pass",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Open Pass Form
                PassForm pf = new PassForm(newUserID, utype);
                pf.ShowDialog();
            }

            // Close Add User Form in both cases
            this.Close();


        }

        private void addUserForm_Load(object sender, EventArgs e)
        {

        }

        private void student_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
