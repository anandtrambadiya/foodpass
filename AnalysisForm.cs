using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace Food_Pass
{
    public class AnalysisForm : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        TabControl tabs;

        // Daily tab
        DateTimePicker dpDaily;
        DataGridView dgDaily;
        Label lblDailyCash;

        // Range tab
        DateTimePicker dpFrom, dpTo;
        DataGridView dgRange;
        Label lblRangeCash;
        ComboBox cmbMealFilter;

        // Monthly tab
        ComboBox cmbMonth, cmbYear;
        DataGridView dgMonthly;
        Label lblMonthTotal;

        public AnalysisForm()
        {
            this.Text = "Analysis";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;
            this.Controls.Add(tabs);

            BuildDailyTab();
            BuildRangeTab();
            BuildMonthlyTab();
        }

        // ─────────────────────────────────────────
        // TAB 1 — DAILY
        // ─────────────────────────────────────────
        void BuildDailyTab()
        {
            TabPage tab = new TabPage("Daily View");
            tabs.TabPages.Add(tab);

            // Date picker
            Label lbl = new Label() { Text = "Select Date:", Location = new Point(10, 15), AutoSize = true };
            dpDaily = new DateTimePicker() { Location = new Point(100, 10), Width = 180, Format = DateTimePickerFormat.Short };
            Button btn = new Button() { Text = "Load", Location = new Point(300, 10), Width = 80 };
            btn.Click += (s, e) => LoadDaily();

            lblDailyCash = new Label() { Location = new Point(10, 50), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            dgDaily = new DataGridView();
            dgDaily.Location = new Point(10, 80);
            dgDaily.Size = new Size(850, 430);
            dgDaily.AllowUserToAddRows = false;
            dgDaily.ReadOnly = true;
            dgDaily.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgDaily.RowHeadersVisible = false;

            tab.Controls.AddRange(new Control[] { lbl, dpDaily, btn, lblDailyCash, dgDaily });
        }

        void LoadDaily()
        {
            DateTime date = dpDaily.Value.Date;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Meal counts
                string q = @"
                    SELECT 
                        Category,
                        ISNULL(SUM(CASE WHEN MealType='Lunch' THEN Count END), 0) AS Lunch,
                        ISNULL(SUM(CASE WHEN MealType='Dinner' THEN Count END), 0) AS Dinner,
                        ISNULL(SUM(Count), 0) AS Total
                    FROM MealCount
                    WHERE EntryDate = @date
                    GROUP BY Category
                    UNION ALL
                    SELECT 
                        'TOTAL' AS Category,
                        ISNULL(SUM(CASE WHEN MealType='Lunch' THEN Count END), 0),
                        ISNULL(SUM(CASE WHEN MealType='Dinner' THEN Count END), 0),
                        ISNULL(SUM(Count), 0)
                    FROM MealCount
                    WHERE EntryDate = @date";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@date", date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgDaily.DataSource = dt;

                // Cash
                string cashQ = @"
                    SELECT 
                        ISNULL((SELECT SUM(AmountPaid) FROM Passes WHERE CAST(StartDate AS DATE)=@date), 0) AS PassCash,
                        ISNULL((SELECT SUM(Amount) FROM OneTimeCollection WHERE Date=@date), 0) AS OneTimeCash";

                SqlCommand cmd = new SqlCommand(cashQ, con);
                cmd.Parameters.AddWithValue("@date", date);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    decimal total = Convert.ToDecimal(dr["PassCash"]) + Convert.ToDecimal(dr["OneTimeCash"]);
                    lblDailyCash.Text = $"Pass Revenue: ₹{dr["PassCash"]}   |   OneTime Revenue: ₹{dr["OneTimeCash"]}   |   Total: ₹{total}";
                }
            }
        }

        // ─────────────────────────────────────────
        // TAB 2 — RANGE
        // ─────────────────────────────────────────
        void BuildRangeTab()
        {
            TabPage tab = new TabPage("Range View");
            tabs.TabPages.Add(tab);

            Label l1 = new Label() { Text = "From:", Location = new Point(10, 15), AutoSize = true };
            dpFrom = new DateTimePicker() { Location = new Point(55, 10), Width = 150, Format = DateTimePickerFormat.Short };

            Label l2 = new Label() { Text = "To:", Location = new Point(215, 15), AutoSize = true };
            dpTo = new DateTimePicker() { Location = new Point(240, 10), Width = 150, Format = DateTimePickerFormat.Short };

            Label l3 = new Label() { Text = "Meal:", Location = new Point(400, 15), AutoSize = true };
            cmbMealFilter = new ComboBox() { Location = new Point(445, 10), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMealFilter.Items.AddRange(new object[] { "All", "Lunch", "Dinner" });
            cmbMealFilter.SelectedIndex = 0;

            Button btn = new Button() { Text = "Load", Location = new Point(560, 10), Width = 80 };
            btn.Click += (s, e) => LoadRange();

            lblRangeCash = new Label() { Location = new Point(10, 50), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            dgRange = new DataGridView();
            dgRange.Location = new Point(10, 80);
            dgRange.Size = new Size(850, 430);
            dgRange.AllowUserToAddRows = false;
            dgRange.ReadOnly = true;
            dgRange.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgRange.RowHeadersVisible = false;

            tab.Controls.AddRange(new Control[] { l1, dpFrom, l2, dpTo, l3, cmbMealFilter, btn, lblRangeCash, dgRange });
        }

        void LoadRange()
        {
            DateTime from = dpFrom.Value.Date;
            DateTime to = dpTo.Value.Date;
            string meal = cmbMealFilter.Text;

            string mealFilter = meal == "All" ? "1=1" : "MealType=@meal";

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = $@"
                    SELECT 
                        EntryDate AS Date,
                        ISNULL(SUM(CASE WHEN MealType='Lunch' THEN Count END), 0) AS Lunch,
                        ISNULL(SUM(CASE WHEN MealType='Dinner' THEN Count END), 0) AS Dinner,
                        ISNULL(SUM(Count), 0) AS Total
                    FROM MealCount
                    WHERE EntryDate BETWEEN @from AND @to
                    AND {mealFilter}
                    GROUP BY EntryDate
                    ORDER BY EntryDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@from", from);
                da.SelectCommand.Parameters.AddWithValue("@to", to);
                if (meal != "All") da.SelectCommand.Parameters.AddWithValue("@meal", meal);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgRange.DataSource = dt;

                // Cash summary
                string cashQ = @"
                    SELECT 
                        ISNULL((SELECT SUM(AmountPaid) FROM Passes WHERE CAST(StartDate AS DATE) BETWEEN @from AND @to),0) AS PassCash,
                        ISNULL((SELECT SUM(Amount) FROM OneTimeCollection WHERE Date BETWEEN @from AND @to),0) AS OneTimeCash";

                SqlCommand cmd = new SqlCommand(cashQ, con);
                cmd.Parameters.AddWithValue("@from", from);
                cmd.Parameters.AddWithValue("@to", to);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    decimal total = Convert.ToDecimal(dr["PassCash"]) + Convert.ToDecimal(dr["OneTimeCash"]);
                    lblRangeCash.Text = $"Pass Revenue: ₹{dr["PassCash"]}   |   OneTime Revenue: ₹{dr["OneTimeCash"]}   |   Total: ₹{total}";
                }
            }
        }

        // ─────────────────────────────────────────
        // TAB 3 — MONTHLY
        // ─────────────────────────────────────────
        void BuildMonthlyTab()
        {
            TabPage tab = new TabPage("Monthly View");
            tabs.TabPages.Add(tab);

            Label l1 = new Label() { Text = "Month:", Location = new Point(10, 15), AutoSize = true };
            cmbMonth = new ComboBox() { Location = new Point(65, 10), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            for (int i = 1; i <= 12; i++)
                cmbMonth.Items.Add(new System.Globalization.DateTimeFormatInfo().GetMonthName(i));
            cmbMonth.SelectedIndex = DateTime.Today.Month - 1;

            Label l2 = new Label() { Text = "Year:", Location = new Point(180, 15), AutoSize = true };
            cmbYear = new ComboBox() { Location = new Point(220, 10), Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
            for (int y = DateTime.Today.Year; y >= DateTime.Today.Year - 3; y--)
                cmbYear.Items.Add(y);
            cmbYear.SelectedIndex = 0;

            Button btn = new Button() { Text = "Load", Location = new Point(330, 10), Width = 80 };
            btn.Click += (s, e) => LoadMonthly();

            lblMonthTotal = new Label() { Location = new Point(10, 50), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            dgMonthly = new DataGridView();
            dgMonthly.Location = new Point(10, 80);
            dgMonthly.Size = new Size(850, 430);
            dgMonthly.AllowUserToAddRows = false;
            dgMonthly.ReadOnly = true;
            dgMonthly.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgMonthly.RowHeadersVisible = false;

            tab.Controls.AddRange(new Control[] { l1, cmbMonth, l2, cmbYear, btn, lblMonthTotal, dgMonthly });
        }

        void LoadMonthly()
        {
            int month = cmbMonth.SelectedIndex + 1;
            int year = Convert.ToInt32(cmbYear.SelectedItem);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"
                    SELECT 
                        EntryDate AS Date,
                        DATENAME(WEEKDAY, EntryDate) AS Day,
                        ISNULL(SUM(CASE WHEN MealType='Lunch' THEN Count END), 0) AS Lunch,
                        ISNULL(SUM(CASE WHEN MealType='Dinner' THEN Count END), 0) AS Dinner,
                        ISNULL(SUM(Count), 0) AS Total
                    FROM MealCount
                    WHERE MONTH(EntryDate)=@m AND YEAR(EntryDate)=@y
                    GROUP BY EntryDate
                    ORDER BY EntryDate";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@m", month);
                da.SelectCommand.Parameters.AddWithValue("@y", year);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgMonthly.DataSource = dt;

                // Month totals
                string totalQ = @"
                    SELECT 
                        ISNULL(SUM(Count),0) AS TotalMeals,
                        ISNULL((SELECT SUM(AmountPaid) FROM Passes 
                                WHERE MONTH(StartDate)=@m AND YEAR(StartDate)=@y),0) AS PassCash,
                        ISNULL((SELECT SUM(Amount) FROM OneTimeCollection 
                                WHERE MONTH(Date)=@m AND YEAR(Date)=@y),0) AS OneTimeCash
                    FROM MealCount
                    WHERE MONTH(EntryDate)=@m AND YEAR(EntryDate)=@y";

                SqlCommand cmd = new SqlCommand(totalQ, con);
                cmd.Parameters.AddWithValue("@m", month);
                cmd.Parameters.AddWithValue("@y", year);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    decimal totalCash = Convert.ToDecimal(dr["PassCash"]) + Convert.ToDecimal(dr["OneTimeCash"]);
                    lblMonthTotal.Text = $"Total Meals: {dr["TotalMeals"]}   |   Pass Revenue: ₹{dr["PassCash"]}   |   OneTime: ₹{dr["OneTimeCash"]}   |   Total Cash: ₹{totalCash}";
                }
            }
        }
    }
}