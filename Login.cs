using System.Configuration;
using Microsoft.Data.SqlClient;


namespace Food_Pass
{
    public partial class Login : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" && textBox2.Text != "")
            {
                if (!int.TryParse(textBox1.Text, out int userId))
                {
                    MessageBox.Show("UserID must be numeric!");
                    textBox1.Focus();
                    return;
                }

                SqlConnection con = new SqlConnection(cs);

                string query = "select * from admin where UserID = @userid and Password = @pass";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@userid", textBox1.Text);
                cmd.Parameters.AddWithValue("@pass", textBox2.Text);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.HasRows == true)
                {
                    textBox1.Clear();
                    textBox2.Clear();
                    // Hide login form
                    this.Hide();

                    MainDashboard dashboard = new MainDashboard();
                    dashboard.Show();





                }
                else
                {
                    MessageBox.Show("Wrong Credential!");
                }
                con.Close();
            }
            else
            {
                MessageBox.Show("Please Fill Both Fields");
            }

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and Backspace
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // block the character
            }
        }
    }
}
