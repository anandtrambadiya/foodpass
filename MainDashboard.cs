using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices.JavaScript;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Food_Pass
{
    public partial class MainDashboard : Form
    {
        private string _userid;
        private string _utype;
        private bool isExpanded = false;
        private bool logout = false;

        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public MainDashboard()
        {
            InitializeComponent();

        }



        private void MainDashboard_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            SystemConfig.Load();

            LoadCurrentMealStats();
            LoadCashStats();

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            logout = true;
            this.Close(); // Close dashboard

            Form loginForm = Application.OpenForms["Login"];

            if (loginForm != null)
            {
                loginForm.Show(); // Show the original login form
            }
            else
            {
                // Create a new one if original is gone
                Login login = new Login();
                login.Show();
            }

        }






        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!logout)
            {
                Application.Exit();
            }

        }

        private void addUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addUserForm addUser = new addUserForm();


            addUser.StartPosition = FormStartPosition.CenterParent;
            addUser.ShowDialog(this);
            LoadCashStats();

        }


        private void UpdateMealCount(SqlConnection con, SqlTransaction tx,
                             DateTime date, string meal, string category)
        {
            string query = @"
IF EXISTS (SELECT 1 FROM MealCount 
           WHERE EntryDate=@date AND MealType=@meal AND Category=@cat)
BEGIN
    UPDATE MealCount
    SET Count = Count + 1
    WHERE EntryDate=@date AND MealType=@meal AND Category=@cat
END
ELSE
BEGIN
    INSERT INTO MealCount (EntryDate, MealType, Category, Count)
    VALUES (@date,@meal,@cat,1)
END";

            SqlCommand cmd = new SqlCommand(query, con, tx);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.Parameters.AddWithValue("@meal", meal);
            cmd.Parameters.AddWithValue("@cat", category);
            cmd.ExecuteNonQuery();
        }

        private void LoadCashStats()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Pass Revenue (all passes sold today)
                string passCashQuery = @"
SELECT ISNULL(SUM(AmountPaid),0)
FROM Passes
WHERE CAST(StartDate AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand passCmd = new SqlCommand(passCashQuery, con);
                int passCash = Convert.ToInt32(passCmd.ExecuteScalar());

                // One Time Revenue (today)
                string oneTimeQuery = @"
SELECT ISNULL(SUM(Amount),0)
FROM OneTimeCollection
WHERE Date = CAST(GETDATE() AS DATE)";

                SqlCommand oneCmd = new SqlCommand(oneTimeQuery, con);
                int oneTimeCash = Convert.ToInt32(oneCmd.ExecuteScalar());

                lblPassCash.Text = "₹ " + passCash;
                lblOneTimeCash.Text = "₹ " + oneTimeCash;
                lblTotalCash.Text = "₹ " + (passCash + oneTimeCash);
            }
        }

        private void LoadCurrentMealStats()
        {
            string meal = GetCurrentMealType();

            if (meal == "Closed") return;

            lblHostel.Text = "0";
            lblOneTime.Text = "0";
            lblStudent.Text = "0";
            lblFaculty.Text = "0";
            lblTotal.Text = "0";

            cmeal.Text = meal.ToUpper() + " STATS";
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"SELECT Category, SUM(Count) AS Total
                     FROM MealCount
                     WHERE EntryDate=@today AND MealType=@meal
                     GROUP BY Category";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@today", DateTime.Today);
                cmd.Parameters.AddWithValue("@meal", meal);

                SqlDataReader dr = cmd.ExecuteReader();

                int total = 0;

                while (dr.Read())
                {
                    string cat = dr["Category"].ToString();
                    int val = Convert.ToInt32(dr["Total"]);

                    if (cat == "Hostel") lblHostel.Text = val.ToString();
                    if (cat == "OneTime") lblOneTime.Text = val.ToString();
                    if (cat == "StudentPass") lblStudent.Text = val.ToString();
                    if (cat == "FacultyPass") lblFaculty.Text = val.ToString();
                    if (cat == "SpecialGuest") lblSpecialGuest.Text = val.ToString();


                    total += val;
                }

                lblTotal.Text = total.ToString();
            }
        }

        private void LoadMonthlyStats()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"SELECT Category, SUM(Count) AS Total
                     FROM MealCount
                     WHERE MONTH(EntryDate)=@m AND YEAR(EntryDate)=@y
                     GROUP BY Category";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@m", DateTime.Today.Month);
                cmd.Parameters.AddWithValue("@y", DateTime.Today.Year);

                SqlDataReader dr = cmd.ExecuteReader();

                int total = 0;
                while (dr.Read())
                {
                    string cat = dr["Category"].ToString();
                    int val = Convert.ToInt32(dr["Total"]);

                    if (cat == "Hostel") lblMHostel.Text = val.ToString();
                    if (cat == "OneTime") lblMOneTime.Text = val.ToString();
                    if (cat == "StudentPass") lblMStudent.Text = val.ToString();
                    if (cat == "FacultyPass") lblMFaculty.Text = val.ToString();

                    total += val;

                }
                lblMTotal.Text = total.ToString();
            }
        }


        private void serach_Click(object sender, EventArgs e)
        {
            if (uid.Text == string.Empty)
            {
                MessageBox.Show("Please Enter User ID!");
                clear();
                return;
            }
            SqlConnection con = new SqlConnection(cs);

            string query = "select * from users where userid = @uid";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@uid", uid.Text);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                _utype = dr["usertype"].ToString();
                _userid = uid.Text;


                name.Text = dr["name"].ToString();
                branch.Text = dr["branch"].ToString();
                institute.Text = dr["institute"].ToString();
                mobile.Text = dr["mobile"].ToString();
                type.Text = dr["usertype"].ToString();
                if (type.Text == "student")
                {
                    sem.Text = dr["sem"].ToString();
                    sem.Visible = true;
                    semlabel.Visible = true;
                }
                else
                {
                    sem.Visible = false;
                    semlabel.Visible = false;
                }

                panel2.Visible = true;
                btnToggle.Visible = true;


                btnEditUser.Visible = true;



            }
            else
            {
                MessageBox.Show("No User Found!");
                clear();
                return;

            }

            dr.Close();

            string expireQuery = @"UPDATE Passes
                SET Status='Expired'
                WHERE Status='Active'
                AND (EndDate < GETDATE() OR UsedSlots >= TotalSlots)";

            new SqlCommand(expireQuery, con).ExecuteNonQuery();


            string passQuery = @"SELECT TOP 1 * FROM Passes 
                     WHERE UserID = @uid AND Status = 'Active'
                     ORDER BY PassID DESC";


            SqlCommand passCmd = new SqlCommand(passQuery, con);
            passCmd.Parameters.AddWithValue("@uid", uid.Text);

            SqlDataReader pr = passCmd.ExecuteReader();

            if (pr.Read())
            {

                lblPassType.Text = pr["PassType"].ToString();

                int total = Convert.ToInt32(pr["TotalSlots"]);
                int used = Convert.ToInt32(pr["UsedSlots"]);

                lblRemainingSlots.Text = (total - used).ToString();

                DateTime endDate = Convert.ToDateTime(pr["EndDate"]);
                lblValidity.Text = endDate.ToShortDateString();

                // Save PassID for later use
                panel2.Tag = pr["PassID"];
                panel6.Visible = true;
                addpassb.Visible = false;

                pstatus.Visible = true;
                pstatus.Text = "Active";
                pstatus.ForeColor = Color.Green;

            }
            else
            {
                panel6.Visible = false;
                addpassb.Visible = true;
                pstatus.Visible = true;
                pstatus.Text = "No Active Pass";
                pstatus.ForeColor = Color.Red;
                MessageBox.Show("No Active Pass Found!");
            }
            pr.Close();
            con.Close();
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (isExpanded)
            {
                panel3.Visible = false;
                btnToggle.Text = "▶";   // collapsed arrow
                isExpanded = false;
            }
            else
            {
                panel3.Visible = true;
                btnToggle.Text = "▼";   // expanded arrow
                isExpanded = true;
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void type_Click(object sender, EventArgs e)
        {

        }
        private string GetCurrentMealType()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;

            TimeSpan lunchStart = SystemConfig.LunchStart;
            TimeSpan lunchEnd = SystemConfig.LunchEnd;

            TimeSpan dinnerStart = SystemConfig.DinnerStart;
            TimeSpan dinnerEnd = SystemConfig.DinnerEnd;

            if (now >= lunchStart && now <= lunchEnd)
                return "Lunch";

            if (now >= dinnerStart && now <= dinnerEnd)
                return "Dinner";

            return "Closed";
        }

        private void LoadPassDetails(int userID)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT TOP 1 * FROM Passes
                         WHERE UserID=@uid AND Status='Active'
                         ORDER BY PassID DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@uid", userID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblPassType.Text = dr["PassType"].ToString();

                    int total = Convert.ToInt32(dr["TotalSlots"]);
                    int used = Convert.ToInt32(dr["UsedSlots"]);

                    lblRemainingSlots.Text = (total - used).ToString();
                    lblValidity.Text = Convert.ToDateTime(dr["EndDate"]).ToShortDateString();

                    panel2.Tag = dr["PassID"];
                }

                con.Close();
            }
        }

        private void UseMeal(string mealType)
        {
            int passID = Convert.ToInt32(panel2.Tag);
            int userID = Convert.ToInt32(uid.Text);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlTransaction tx = con.BeginTransaction();

                try
                {
                    // 🔴 Get Pass Details FIRST
                    string passQuery = "SELECT * FROM Passes WHERE PassID=@pid";
                    SqlCommand passCmd = new SqlCommand(passQuery, con, tx);
                    passCmd.Parameters.AddWithValue("@pid", passID);

                    SqlDataReader dr = passCmd.ExecuteReader();

                    if (!dr.Read())
                    {
                        MessageBox.Show("Pass Not Found!");
                        tx.Rollback();
                        return;
                    }

                    string passType = dr["PassType"].ToString();
                    int used = Convert.ToInt32(dr["UsedSlots"]);
                    int total = Convert.ToInt32(dr["TotalSlots"]);
                    DateTime endDate = Convert.ToDateTime(dr["EndDate"]);

                    dr.Close();

                    // 🔴 Expiry Check (DATE OR SLOT)
                    if (DateTime.Today > endDate || used >= total)
                    {
                        string expire = "UPDATE Passes SET Status='Expired' WHERE PassID=@pid";
                        new SqlCommand(expire, con, tx)
                        {
                            Parameters = { new SqlParameter("@pid", passID) }
                        }.ExecuteNonQuery();

                        MessageBox.Show("Pass Expired!");
                        tx.Rollback();
                        return;
                    }

                    // 🔴 Check Meal Allowed for Pass Type
                    if (passType == "Lunch" && mealType != "Lunch")
                    {
                        MessageBox.Show("Lunch Pass Only!");
                        tx.Rollback();
                        return;
                    }

                    if (passType == "Dinner" && mealType != "Dinner")
                    {
                        MessageBox.Show("Dinner Pass Only!");
                        tx.Rollback();
                        return;
                    }

                    // 🔴 Check already used THIS meal today
                    string checkQuery = @"SELECT COUNT(*) FROM PassUsageLog
                                  WHERE UserID=@uid AND Date=@date AND MealType=@meal";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, con, tx);
                    checkCmd.Parameters.AddWithValue("@uid", userID);
                    checkCmd.Parameters.AddWithValue("@date", DateTime.Today);
                    checkCmd.Parameters.AddWithValue("@meal", mealType);

                    int alreadyUsed = (int)checkCmd.ExecuteScalar();

                    if (alreadyUsed > 0)
                    {
                        MessageBox.Show("Meal Already Used Today!");
                        tx.Rollback();
                        return;
                    }

                    // 🔴 Sunday Dinner = 2 Slots
                    int slotsToUse = 1;
                    if (mealType == "Dinner" && DateTime.Today.DayOfWeek == DayOfWeek.Sunday)
                        slotsToUse = 2;

                    // 🔴 Check slot balance BEFORE deduction
                    if (used + slotsToUse > total)
                    {
                        MessageBox.Show("Not enough slots remaining!");
                        tx.Rollback();
                        return;
                    }

                    // 🔴 Deduct Slots
                    string updateQuery = @"UPDATE Passes 
                                   SET UsedSlots = UsedSlots + @slots
                                   WHERE PassID=@pid";

                    SqlCommand updateCmd = new SqlCommand(updateQuery, con, tx);
                    updateCmd.Parameters.AddWithValue("@slots", slotsToUse);
                    updateCmd.Parameters.AddWithValue("@pid", passID);
                    updateCmd.ExecuteNonQuery();

                    // 🔴 Insert Usage Log
                    string logQuery = @"INSERT INTO PassUsageLog
                               (UserID, PassID, Date, MealType, SlotsUsed, AdminID)
                               VALUES(@uid,@pid,@date,@meal,@slots,1)";

                    SqlCommand logCmd = new SqlCommand(logQuery, con, tx);
                    logCmd.Parameters.AddWithValue("@uid", userID);
                    logCmd.Parameters.AddWithValue("@pid", passID);
                    logCmd.Parameters.AddWithValue("@date", DateTime.Today);
                    logCmd.Parameters.AddWithValue("@meal", mealType);
                    logCmd.Parameters.AddWithValue("@slots", slotsToUse);
                    logCmd.ExecuteNonQuery();

                    // 🔴 Update Dashboard Count
                    string category = (type.Text == "student") ? "StudentPass" : "FacultyPass";
                    UpdateMealCount(con, tx, DateTime.Today, mealType, category);

                    tx.Commit();

                    LoadPassDetails(userID);
                    MessageBox.Show("Meal Allowed ✔");
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    MessageBox.Show(ex.Message);
                }

                clear();
            }
        }

        private void allow_Click(object sender, EventArgs e)
        {
            string meal = GetCurrentMealType();

            if (meal == "Closed")
            {
                MessageBox.Show("Mess is Closed Now!");

                return;
            }

            UseMeal(meal);
            LoadCurrentMealStats();
        }

        private bool AddManualCount(string category)
        {
            string meal = GetCurrentMealType();

            if (meal == "Closed")
            {
                MessageBox.Show("Mess Closed!");
                return false;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                UpdateMealCount(con, null, DateTime.Today, meal, category);

                LoadCurrentMealStats();
            }
            return true;


        }

        private void AddOneTime()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string meal = GetCurrentMealType();
                decimal amount = SystemConfig.OneTimePrice;

                string q = @"INSERT INTO OneTimeCollection(Date, MealType, Amount)
                     VALUES(@date,@meal,@amt)";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@date", DateTime.Today);
                cmd.Parameters.AddWithValue("@meal", meal);
                cmd.Parameters.AddWithValue("@amt", amount);


                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F3)
            {
                AddManualCount("Hostel");
                return true;
            }

            if (keyData == Keys.F7)
            {
                AddManualCount("SpecialGuest");
                return true;
            }

            if (keyData == Keys.F9)
            {
                if (AddManualCount("OneTime"))
                {
                    AddOneTime();
                    LoadCashStats();
                }


                return true;
            }
            if (keyData == Keys.F5)
            {
                // add user form
                addUserForm addUser = new addUserForm();


                addUser.StartPosition = FormStartPosition.CenterParent;
                addUser.ShowDialog(this);
                LoadCashStats();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void mButton_Click(object sender, EventArgs e)
        {
            LoadMonthlyStats();
            panel5.Visible = true;
        }

        private void clear()
        {
            panel2.Visible = false;
            panel3.Visible = false;
            btnToggle.Visible = false;
            btnEditUser.Visible = false;
            addpassb.Visible = false;
            uid.Text = string.Empty;
            uid.Focus();
        }
        private void deny_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void pricingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PriceandTime pt = new PriceandTime();


            pt.StartPosition = FormStartPosition.CenterParent;
            pt.ShowDialog(this);
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }





        private void btnSearchByName_Click(object sender, EventArgs e)
        {
            UserSearchForm frm = new UserSearchForm();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Load selected user using ID returned from popup
                uid.Text = frm.SelectedUserId;
                serach_Click(null, null);
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            int userID = Convert.ToInt32(_userid);

            EditUserForm edit = new EditUserForm(userID);
            edit.ShowDialog();

            // reload updated data after editing
            serach_Click(null, null);
        }

        private void addpassb_Click(object sender, EventArgs e)
        {
            int usrid = Convert.ToInt32(_userid);
            PassForm pf = new PassForm(usrid, _utype);
            pf.ShowDialog();
            serach_Click(null, null);
            LoadCashStats();
        }

        private void uid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // block the character
            }
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void analysisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnalysisForm af = new AnalysisForm();
            af.ShowDialog(this);
        }
    }
}
