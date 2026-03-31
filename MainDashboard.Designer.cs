namespace Food_Pass
{
    partial class MainDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            homeToolStripMenuItem = new ToolStripMenuItem();
            addUserToolStripMenuItem = new ToolStripMenuItem();
            pricingToolStripMenuItem = new ToolStripMenuItem();
            logoutToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            addpassb = new Button();
            btnEditUser = new Button();
            btnSearchByName = new Button();
            btnToggle = new Button();
            panel3 = new Panel();
            branch = new Label();
            semlabel = new Label();
            sem = new Label();
            label2 = new Label();
            mobile = new Label();
            institute = new Label();
            label4 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            pstatus = new Label();
            label24 = new Label();
            panel6 = new Panel();
            deny = new Button();
            lblPassType = new Label();
            allow = new Button();
            label6 = new Label();
            lblRemainingSlots = new Label();
            lblValidity = new Label();
            label7 = new Label();
            label8 = new Label();
            name = new Label();
            type = new Label();
            label5 = new Label();
            label1 = new Label();
            serach = new Button();
            uid = new TextBox();
            userid = new Label();
            lblTotal = new Label();
            label13 = new Label();
            label12 = new Label();
            label10 = new Label();
            label11 = new Label();
            lblStudent = new Label();
            lblFaculty = new Label();
            lblOneTime = new Label();
            lblHostel = new Label();
            label9 = new Label();
            panel4 = new Panel();
            mButton = new Button();
            label23 = new Label();
            label19 = new Label();
            lblTotalCash = new Label();
            lblOneTimeCash = new Label();
            lblPassCash = new Label();
            label17 = new Label();
            label16 = new Label();
            cmeal = new Label();
            label15 = new Label();
            lblSpecialGuest = new Label();
            label_specialguest = new Label();
            panel5 = new Panel();
            label14 = new Label();
            lblMTotal = new Label();
            lblMOneTime = new Label();
            lblMStudent = new Label();
            label18 = new Label();
            lblMHostel = new Label();
            label20 = new Label();
            label21 = new Label();
            label22 = new Label();
            lblMFaculty = new Label();
            analysisToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { homeToolStripMenuItem, addUserToolStripMenuItem, pricingToolStripMenuItem, logoutToolStripMenuItem, analysisToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1531, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // homeToolStripMenuItem
            // 
            homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            homeToolStripMenuItem.Size = new Size(61, 24);
            homeToolStripMenuItem.Text = "home";
            // 
            // addUserToolStripMenuItem
            // 
            addUserToolStripMenuItem.Name = "addUserToolStripMenuItem";
            addUserToolStripMenuItem.Size = new Size(80, 24);
            addUserToolStripMenuItem.Text = "add user";
            addUserToolStripMenuItem.Click += addUserToolStripMenuItem_Click;
            // 
            // pricingToolStripMenuItem
            // 
            pricingToolStripMenuItem.Name = "pricingToolStripMenuItem";
            pricingToolStripMenuItem.Size = new Size(132, 24);
            pricingToolStripMenuItem.Text = "pricing and time";
            pricingToolStripMenuItem.Click += pricingToolStripMenuItem_Click;
            // 
            // logoutToolStripMenuItem
            // 
            logoutToolStripMenuItem.Alignment = ToolStripItemAlignment.Right;
            logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            logoutToolStripMenuItem.Size = new Size(67, 24);
            logoutToolStripMenuItem.Text = "logout";
            logoutToolStripMenuItem.Click += logoutToolStripMenuItem_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(addpassb);
            panel1.Controls.Add(btnEditUser);
            panel1.Controls.Add(btnSearchByName);
            panel1.Controls.Add(btnToggle);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(serach);
            panel1.Controls.Add(uid);
            panel1.Controls.Add(userid);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(741, 647);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint_1;
            // 
            // addpassb
            // 
            addpassb.Location = new Point(333, 415);
            addpassb.Name = "addpassb";
            addpassb.Size = new Size(94, 29);
            addpassb.TabIndex = 10;
            addpassb.Text = "Add Pass";
            addpassb.UseVisualStyleBackColor = true;
            addpassb.Visible = false;
            addpassb.Click += addpassb_Click;
            // 
            // btnEditUser
            // 
            btnEditUser.Location = new Point(192, 415);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(94, 29);
            btnEditUser.TabIndex = 9;
            btnEditUser.Text = "Edit User";
            btnEditUser.UseVisualStyleBackColor = true;
            btnEditUser.Visible = false;
            btnEditUser.Click += btnEditUser_Click;
            // 
            // btnSearchByName
            // 
            btnSearchByName.Location = new Point(394, 34);
            btnSearchByName.Name = "btnSearchByName";
            btnSearchByName.Size = new Size(146, 29);
            btnSearchByName.TabIndex = 8;
            btnSearchByName.Text = "Search By Name";
            btnSearchByName.UseVisualStyleBackColor = true;
            btnSearchByName.Click += btnSearchByName_Click;
            // 
            // btnToggle
            // 
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.Location = new Point(12, 415);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(120, 29);
            btnToggle.TabIndex = 7;
            btnToggle.Text = "More Info ...";
            btnToggle.UseVisualStyleBackColor = true;
            btnToggle.Visible = false;
            btnToggle.Click += button1_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(branch);
            panel3.Controls.Add(semlabel);
            panel3.Controls.Add(sem);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(mobile);
            panel3.Controls.Add(institute);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(3, 450);
            panel3.Name = "panel3";
            panel3.Size = new Size(371, 151);
            panel3.TabIndex = 6;
            panel3.Visible = false;
            // 
            // branch
            // 
            branch.AutoSize = true;
            branch.Location = new Point(145, 16);
            branch.Name = "branch";
            branch.Size = new Size(50, 20);
            branch.TabIndex = 3;
            branch.Text = "label1";
            // 
            // semlabel
            // 
            semlabel.AutoSize = true;
            semlabel.Location = new Point(28, 125);
            semlabel.Name = "semlabel";
            semlabel.Size = new Size(70, 20);
            semlabel.TabIndex = 4;
            semlabel.Text = "Semester";
            // 
            // sem
            // 
            sem.AutoSize = true;
            sem.Location = new Point(145, 125);
            sem.Name = "sem";
            sem.Size = new Size(50, 20);
            sem.TabIndex = 3;
            sem.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 16);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 4;
            label2.Text = "Branch";
            // 
            // mobile
            // 
            mobile.AutoSize = true;
            mobile.Location = new Point(145, 89);
            mobile.Name = "mobile";
            mobile.Size = new Size(50, 20);
            mobile.TabIndex = 3;
            mobile.Text = "label1";
            // 
            // institute
            // 
            institute.AutoSize = true;
            institute.Location = new Point(145, 54);
            institute.Name = "institute";
            institute.Size = new Size(50, 20);
            institute.TabIndex = 3;
            institute.Text = "label1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 89);
            label4.Name = "label4";
            label4.Size = new Size(83, 20);
            label4.TabIndex = 4;
            label4.Text = "Mobile No.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 54);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 4;
            label3.Text = "Institute";
            // 
            // panel2
            // 
            panel2.Controls.Add(pstatus);
            panel2.Controls.Add(label24);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(name);
            panel2.Controls.Add(type);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(3, 141);
            panel2.Name = "panel2";
            panel2.Size = new Size(646, 251);
            panel2.TabIndex = 5;
            panel2.Visible = false;
            // 
            // pstatus
            // 
            pstatus.AutoSize = true;
            pstatus.Location = new Point(447, 92);
            pstatus.Name = "pstatus";
            pstatus.Size = new Size(80, 20);
            pstatus.TabIndex = 7;
            pstatus.Text = "Pass Status";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(330, 92);
            label24.Name = "label24";
            label24.Size = new Size(80, 20);
            label24.TabIndex = 7;
            label24.Text = "Pass Status";
            // 
            // panel6
            // 
            panel6.Controls.Add(deny);
            panel6.Controls.Add(lblPassType);
            panel6.Controls.Add(allow);
            panel6.Controls.Add(label6);
            panel6.Controls.Add(lblRemainingSlots);
            panel6.Controls.Add(lblValidity);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(label8);
            panel6.Location = new Point(26, 46);
            panel6.Name = "panel6";
            panel6.Size = new Size(272, 189);
            panel6.TabIndex = 6;
            panel6.Visible = false;
            // 
            // deny
            // 
            deny.BackColor = Color.Red;
            deny.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deny.Location = new Point(172, 148);
            deny.Name = "deny";
            deny.Size = new Size(94, 29);
            deny.TabIndex = 5;
            deny.Text = "Deny";
            deny.UseVisualStyleBackColor = false;
            deny.Click += deny_Click;
            // 
            // lblPassType
            // 
            lblPassType.AutoSize = true;
            lblPassType.Location = new Point(142, 15);
            lblPassType.Name = "lblPassType";
            lblPassType.Size = new Size(71, 20);
            lblPassType.TabIndex = 4;
            lblPassType.Text = "Pass Type";
            // 
            // allow
            // 
            allow.BackColor = Color.LawnGreen;
            allow.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            allow.Location = new Point(32, 148);
            allow.Name = "allow";
            allow.Size = new Size(94, 29);
            allow.TabIndex = 5;
            allow.Text = "Allow";
            allow.UseVisualStyleBackColor = false;
            allow.Click += allow_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(1, 15);
            label6.Name = "label6";
            label6.Size = new Size(71, 20);
            label6.TabIndex = 4;
            label6.Text = "Pass Type";
            // 
            // lblRemainingSlots
            // 
            lblRemainingSlots.AutoSize = true;
            lblRemainingSlots.Location = new Point(142, 57);
            lblRemainingSlots.Name = "lblRemainingSlots";
            lblRemainingSlots.Size = new Size(71, 20);
            lblRemainingSlots.TabIndex = 4;
            lblRemainingSlots.Text = "Pass Type";
            // 
            // lblValidity
            // 
            lblValidity.AutoSize = true;
            lblValidity.Location = new Point(142, 96);
            lblValidity.Name = "lblValidity";
            lblValidity.Size = new Size(71, 20);
            lblValidity.TabIndex = 4;
            lblValidity.Text = "Pass Type";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(1, 57);
            label7.Name = "label7";
            label7.Size = new Size(116, 20);
            label7.TabIndex = 4;
            label7.Text = "Remaining Slots";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(1, 96);
            label8.Name = "label8";
            label8.Size = new Size(58, 20);
            label8.TabIndex = 4;
            label8.Text = "Validity";
            // 
            // name
            // 
            name.AutoSize = true;
            name.Location = new Point(447, 23);
            name.Name = "name";
            name.Size = new Size(50, 20);
            name.TabIndex = 3;
            name.Text = "label1";
            // 
            // type
            // 
            type.AutoSize = true;
            type.Location = new Point(167, 23);
            type.Name = "type";
            type.Size = new Size(50, 20);
            type.TabIndex = 3;
            type.Text = "label1";
            type.Click += type_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 23);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 4;
            label5.Text = "User Type";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(330, 23);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 4;
            label1.Text = "Name";
            // 
            // serach
            // 
            serach.Location = new Point(113, 98);
            serach.Name = "serach";
            serach.Size = new Size(94, 29);
            serach.TabIndex = 2;
            serach.Text = "search";
            serach.UseVisualStyleBackColor = true;
            serach.Click += serach_Click;
            // 
            // uid
            // 
            uid.Location = new Point(171, 34);
            uid.Name = "uid";
            uid.PlaceholderText = "1234";
            uid.Size = new Size(125, 27);
            uid.TabIndex = 1;
            uid.KeyPress += uid_KeyPress;
            // 
            // userid
            // 
            userid.AutoSize = true;
            userid.Location = new Point(54, 34);
            userid.Name = "userid";
            userid.Size = new Size(53, 20);
            userid.TabIndex = 0;
            userid.Text = "user Id";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(225, 314);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(17, 20);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "0";
            lblTotal.Click += lblTotal_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(32, 314);
            label13.Name = "label13";
            label13.Size = new Size(42, 20);
            label13.TabIndex = 8;
            label13.Text = "Total";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(28, 233);
            label12.Name = "label12";
            label12.Size = new Size(60, 20);
            label12.TabIndex = 8;
            label12.Text = "Student";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(28, 185);
            label10.Name = "label10";
            label10.Size = new Size(54, 20);
            label10.TabIndex = 8;
            label10.Text = "Faculty";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(28, 140);
            label11.Name = "label11";
            label11.Size = new Size(73, 20);
            label11.TabIndex = 8;
            label11.Text = "One Time";
            // 
            // lblStudent
            // 
            lblStudent.AutoSize = true;
            lblStudent.Location = new Point(225, 233);
            lblStudent.Name = "lblStudent";
            lblStudent.Size = new Size(17, 20);
            lblStudent.TabIndex = 8;
            lblStudent.Text = "0";
            lblStudent.Click += label15_Click;
            // 
            // lblFaculty
            // 
            lblFaculty.AutoSize = true;
            lblFaculty.Location = new Point(225, 185);
            lblFaculty.Name = "lblFaculty";
            lblFaculty.Size = new Size(17, 20);
            lblFaculty.TabIndex = 8;
            lblFaculty.Text = "0";
            lblFaculty.Click += label15_Click;
            // 
            // lblOneTime
            // 
            lblOneTime.AutoSize = true;
            lblOneTime.Location = new Point(225, 140);
            lblOneTime.Name = "lblOneTime";
            lblOneTime.Size = new Size(17, 20);
            lblOneTime.TabIndex = 8;
            lblOneTime.Text = "0";
            // 
            // lblHostel
            // 
            lblHostel.AutoSize = true;
            lblHostel.Location = new Point(225, 98);
            lblHostel.Name = "lblHostel";
            lblHostel.Size = new Size(17, 20);
            lblHostel.TabIndex = 8;
            lblHostel.Text = "0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(28, 98);
            label9.Name = "label9";
            label9.Size = new Size(52, 20);
            label9.TabIndex = 8;
            label9.Text = "Hostel";
            // 
            // panel4
            // 
            panel4.Controls.Add(mButton);
            panel4.Controls.Add(label23);
            panel4.Controls.Add(label19);
            panel4.Controls.Add(lblTotalCash);
            panel4.Controls.Add(lblOneTimeCash);
            panel4.Controls.Add(lblPassCash);
            panel4.Controls.Add(label17);
            panel4.Controls.Add(label16);
            panel4.Controls.Add(cmeal);
            panel4.Controls.Add(label15);
            panel4.Controls.Add(label9);
            panel4.Controls.Add(lblSpecialGuest);
            panel4.Controls.Add(lblTotal);
            panel4.Controls.Add(lblOneTime);
            panel4.Controls.Add(label_specialguest);
            panel4.Controls.Add(lblStudent);
            panel4.Controls.Add(label13);
            panel4.Controls.Add(lblHostel);
            panel4.Controls.Add(label11);
            panel4.Controls.Add(label12);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(lblFaculty);
            panel4.Dock = DockStyle.Right;
            panel4.Location = new Point(759, 28);
            panel4.Name = "panel4";
            panel4.Size = new Size(772, 647);
            panel4.TabIndex = 9;
            panel4.Paint += panel4_Paint;
            // 
            // mButton
            // 
            mButton.Location = new Point(3, 347);
            mButton.Name = "mButton";
            mButton.Size = new Size(165, 29);
            mButton.TabIndex = 11;
            mButton.Text = "Monthly Summary";
            mButton.UseVisualStyleBackColor = true;
            mButton.Click += mButton_Click;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(436, 185);
            label23.Name = "label23";
            label23.Size = new Size(86, 20);
            label23.TabIndex = 9;
            label23.Text = "Total Today";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(436, 141);
            label19.Name = "label19";
            label19.Size = new Size(133, 20);
            label19.TabIndex = 9;
            label19.Text = "Revenue One TIme";
            // 
            // lblTotalCash
            // 
            lblTotalCash.AutoSize = true;
            lblTotalCash.Location = new Point(627, 185);
            lblTotalCash.Name = "lblTotalCash";
            lblTotalCash.Size = new Size(17, 20);
            lblTotalCash.TabIndex = 9;
            lblTotalCash.Text = "0";
            // 
            // lblOneTimeCash
            // 
            lblOneTimeCash.AutoSize = true;
            lblOneTimeCash.Location = new Point(627, 141);
            lblOneTimeCash.Name = "lblOneTimeCash";
            lblOneTimeCash.Size = new Size(17, 20);
            lblOneTimeCash.TabIndex = 9;
            lblOneTimeCash.Text = "0";
            // 
            // lblPassCash
            // 
            lblPassCash.AutoSize = true;
            lblPassCash.Location = new Point(627, 98);
            lblPassCash.Name = "lblPassCash";
            lblPassCash.Size = new Size(17, 20);
            lblPassCash.TabIndex = 9;
            lblPassCash.Text = "0";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(436, 98);
            label17.Name = "label17";
            label17.Size = new Size(164, 20);
            label17.TabIndex = 9;
            label17.Text = "Revenue from Pass Sale";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(436, 34);
            label16.Name = "label16";
            label16.Size = new Size(110, 20);
            label16.TabIndex = 9;
            label16.Text = "Daily Revenvue";
            // 
            // cmeal
            // 
            cmeal.AutoSize = true;
            cmeal.Location = new Point(170, 34);
            cmeal.Name = "cmeal";
            cmeal.Size = new Size(91, 20);
            cmeal.TabIndex = 9;
            cmeal.Text = "Mess Closed";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(32, 34);
            label15.Name = "label15";
            label15.Size = new Size(94, 20);
            label15.TabIndex = 9;
            label15.Text = "Current Meal";
            // 
            // lblSpecialGuest
            // 
            lblSpecialGuest.AutoSize = true;
            lblSpecialGuest.Location = new Point(225, 283);
            lblSpecialGuest.Name = "lblSpecialGuest";
            lblSpecialGuest.Size = new Size(17, 20);
            lblSpecialGuest.TabIndex = 8;
            lblSpecialGuest.Text = "0";
            lblSpecialGuest.Click += lblTotal_Click;
            // 
            // label_specialguest
            // 
            label_specialguest.AutoSize = true;
            label_specialguest.Location = new Point(32, 283);
            label_specialguest.Name = "label_specialguest";
            label_specialguest.Size = new Size(98, 20);
            label_specialguest.TabIndex = 8;
            label_specialguest.Text = "Special Guest";
            // 
            // panel5
            // 
            panel5.Controls.Add(label14);
            panel5.Controls.Add(lblMTotal);
            panel5.Controls.Add(lblMOneTime);
            panel5.Controls.Add(lblMStudent);
            panel5.Controls.Add(label18);
            panel5.Controls.Add(lblMHostel);
            panel5.Controls.Add(label20);
            panel5.Controls.Add(label21);
            panel5.Controls.Add(label22);
            panel5.Controls.Add(lblMFaculty);
            panel5.Location = new Point(756, 402);
            panel5.Name = "panel5";
            panel5.Size = new Size(772, 261);
            panel5.TabIndex = 10;
            panel5.Visible = false;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(273, 25);
            label14.Name = "label14";
            label14.Size = new Size(52, 20);
            label14.TabIndex = 9;
            label14.Text = "Hostel";
            // 
            // lblMTotal
            // 
            lblMTotal.AutoSize = true;
            lblMTotal.Location = new Point(470, 215);
            lblMTotal.Name = "lblMTotal";
            lblMTotal.Size = new Size(17, 20);
            lblMTotal.TabIndex = 10;
            lblMTotal.Text = "0";
            // 
            // lblMOneTime
            // 
            lblMOneTime.AutoSize = true;
            lblMOneTime.Location = new Point(470, 67);
            lblMOneTime.Name = "lblMOneTime";
            lblMOneTime.Size = new Size(17, 20);
            lblMOneTime.TabIndex = 11;
            lblMOneTime.Text = "0";
            // 
            // lblMStudent
            // 
            lblMStudent.AutoSize = true;
            lblMStudent.Location = new Point(470, 160);
            lblMStudent.Name = "lblMStudent";
            lblMStudent.Size = new Size(17, 20);
            lblMStudent.TabIndex = 12;
            lblMStudent.Text = "0";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(273, 215);
            label18.Name = "label18";
            label18.Size = new Size(42, 20);
            label18.TabIndex = 13;
            label18.Text = "Total";
            // 
            // lblMHostel
            // 
            lblMHostel.AutoSize = true;
            lblMHostel.Location = new Point(470, 25);
            lblMHostel.Name = "lblMHostel";
            lblMHostel.Size = new Size(17, 20);
            lblMHostel.TabIndex = 14;
            lblMHostel.Text = "0";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(273, 67);
            label20.Name = "label20";
            label20.Size = new Size(73, 20);
            label20.TabIndex = 15;
            label20.Text = "One Time";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(273, 160);
            label21.Name = "label21";
            label21.Size = new Size(60, 20);
            label21.TabIndex = 16;
            label21.Text = "Student";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(273, 112);
            label22.Name = "label22";
            label22.Size = new Size(54, 20);
            label22.TabIndex = 17;
            label22.Text = "Faculty";
            // 
            // lblMFaculty
            // 
            lblMFaculty.AutoSize = true;
            lblMFaculty.Location = new Point(470, 112);
            lblMFaculty.Name = "lblMFaculty";
            lblMFaculty.Size = new Size(17, 20);
            lblMFaculty.TabIndex = 18;
            lblMFaculty.Text = "0";
            // 
            // analysisToolStripMenuItem
            // 
            analysisToolStripMenuItem.Name = "analysisToolStripMenuItem";
            analysisToolStripMenuItem.Size = new Size(76, 24);
            analysisToolStripMenuItem.Text = "Analysis";
            analysisToolStripMenuItem.Click += analysisToolStripMenuItem_Click;
            // 
            // MainDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1531, 675);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            KeyPreview = true;
            MainMenuStrip = menuStrip1;
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "MainDashboard";
            Text = "Main Dashboard";
            FormClosing += MainDashboard_FormClosing;
            Load += MainDashboard_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem homeToolStripMenuItem;
        private ToolStripMenuItem addUserToolStripMenuItem;
        private ToolStripMenuItem pricingToolStripMenuItem;
        private ToolStripMenuItem logoutToolStripMenuItem;
        private Panel panel1;
        private Label userid;
        private Button serach;
        private TextBox uid;
        private Label mobile;
        private Label institute;
        private Label sem;
        private Label branch;
        private Label name;
        private Label semlabel;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label5;
        private Label label1;
        private Label type;
        private Panel panel2;
        private Panel panel3;
        private Button btnToggle;
        private Label label8;
        private Label label7;
        private Label label6;
        private Button deny;
        private Button allow;
        private Label lblPassType;
        private Label lblValidity;
        private Label lblRemainingSlots;
        private Label label12;
        private Label label11;
        private Label lblFaculty;
        private Label lblOneTime;
        private Label lblHostel;
        private Label label9;
        private Label lblStudent;
        private Label label10;
        private Label lblTotal;
        private Label label13;
        private Panel panel4;
        private Panel panel5;
        private Label label14;
        private Label lblMTotal;
        private Label lblMOneTime;
        private Label lblMStudent;
        private Label label18;
        private Label lblMHostel;
        private Label label20;
        private Label label21;
        private Label label22;
        private Label lblMFaculty;
        private Button mButton;
        private Label label23;
        private Label label19;
        private Label lblTotalCash;
        private Label lblOneTimeCash;
        private Label lblPassCash;
        private Label label17;
        private Label label16;
        private Label cmeal;
        private Label label15;
        private Panel panel6;
        private Button btnSearchByName;
        private Button btnEditUser;
        private Button addpassb;
        private Label pstatus;
        private Label label24;
        private Label lblSpecialGuest;
        private Label label_specialguest;
        private ToolStripMenuItem analysisToolStripMenuItem;
    }
}