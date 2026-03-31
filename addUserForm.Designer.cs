namespace Food_Pass
{
    partial class addUserForm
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
            namel = new Label();
            name = new TextBox();
            branchl = new Label();
            branch = new TextBox();
            seml = new Label();
            sem = new TextBox();
            institutel = new Label();
            institute = new TextBox();
            mobilel = new Label();
            mobile = new TextBox();
            student = new RadioButton();
            faculty = new RadioButton();
            usertypel = new Label();
            button1 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // namel
            // 
            namel.AutoSize = true;
            namel.Location = new Point(149, 113);
            namel.Name = "namel";
            namel.Size = new Size(46, 20);
            namel.TabIndex = 0;
            namel.Text = "name";
            // 
            // name
            // 
            name.Location = new Point(334, 106);
            name.Name = "name";
            name.Size = new Size(182, 27);
            name.TabIndex = 3;
            // 
            // branchl
            // 
            branchl.AutoSize = true;
            branchl.Location = new Point(149, 171);
            branchl.Name = "branchl";
            branchl.Size = new Size(54, 20);
            branchl.TabIndex = 0;
            branchl.Text = "branch";
            // 
            // branch
            // 
            branch.Location = new Point(334, 164);
            branch.Name = "branch";
            branch.Size = new Size(182, 27);
            branch.TabIndex = 4;
            // 
            // seml
            // 
            seml.AutoSize = true;
            seml.Location = new Point(149, 232);
            seml.Name = "seml";
            seml.Size = new Size(36, 20);
            seml.TabIndex = 0;
            seml.Text = "sem";
            // 
            // sem
            // 
            sem.Location = new Point(334, 225);
            sem.Name = "sem";
            sem.Size = new Size(182, 27);
            sem.TabIndex = 5;
            // 
            // institutel
            // 
            institutel.AutoSize = true;
            institutel.Location = new Point(149, 300);
            institutel.Name = "institutel";
            institutel.Size = new Size(62, 20);
            institutel.TabIndex = 0;
            institutel.Text = "Institute";
            // 
            // institute
            // 
            institute.Location = new Point(334, 293);
            institute.Name = "institute";
            institute.Size = new Size(182, 27);
            institute.TabIndex = 6;
            // 
            // mobilel
            // 
            mobilel.AutoSize = true;
            mobilel.Location = new Point(149, 366);
            mobilel.Name = "mobilel";
            mobilel.Size = new Size(56, 20);
            mobilel.TabIndex = 0;
            mobilel.Text = "mobile";
            // 
            // mobile
            // 
            mobile.Location = new Point(334, 359);
            mobile.Name = "mobile";
            mobile.Size = new Size(182, 27);
            mobile.TabIndex = 7;
            // 
            // student
            // 
            student.AutoSize = true;
            student.Location = new Point(334, 61);
            student.Name = "student";
            student.Size = new Size(79, 24);
            student.TabIndex = 1;
            student.TabStop = true;
            student.Text = "student";
            student.UseVisualStyleBackColor = true;
            student.CheckedChanged += student_CheckedChanged;
            // 
            // faculty
            // 
            faculty.AutoSize = true;
            faculty.Location = new Point(461, 61);
            faculty.Name = "faculty";
            faculty.Size = new Size(74, 24);
            faculty.TabIndex = 2;
            faculty.TabStop = true;
            faculty.Text = "faculty";
            faculty.UseVisualStyleBackColor = true;
            // 
            // usertypel
            // 
            usertypel.AutoSize = true;
            usertypel.Location = new Point(149, 65);
            usertypel.Name = "usertypel";
            usertypel.Size = new Size(69, 20);
            usertypel.TabIndex = 3;
            usertypel.Text = "user type";
            // 
            // button1
            // 
            button1.Location = new Point(292, 410);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 8;
            button1.Text = "ADD USER";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(259, 9);
            label1.Name = "label1";
            label1.Size = new Size(154, 20);
            label1.TabIndex = 5;
            label1.Text = "New User Information";
            // 
            // addUserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 489);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(usertypel);
            Controls.Add(faculty);
            Controls.Add(student);
            Controls.Add(mobile);
            Controls.Add(mobilel);
            Controls.Add(institute);
            Controls.Add(institutel);
            Controls.Add(sem);
            Controls.Add(seml);
            Controls.Add(branch);
            Controls.Add(branchl);
            Controls.Add(name);
            Controls.Add(namel);
            Name = "addUserForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "addUserForm";
            Load += addUserForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label namel;
        private TextBox name;
        private Label branchl;
        private TextBox branch;
        private Label seml;
        private TextBox sem;
        private Label institutel;
        private TextBox institute;
        private Label mobilel;
        private TextBox mobile;
        private RadioButton student;
        private RadioButton faculty;
        private Label usertypel;
        private Button button1;
        private Label label1;
    }
}