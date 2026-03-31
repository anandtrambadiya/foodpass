namespace Food_Pass
{
    partial class PriceandTime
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            dtLunchStart = new DateTimePicker();
            dtLunchEnd = new DateTimePicker();
            label7 = new Label();
            label8 = new Label();
            dtDinnerStart = new DateTimePicker();
            dtDinnerEnd = new DateTimePicker();
            button1 = new Button();
            student = new TextBox();
            faculty = new TextBox();
            label9 = new Label();
            studentboth = new TextBox();
            facultyboth = new TextBox();
            label10 = new Label();
            label11 = new Label();
            onetime = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 62);
            label1.Name = "label1";
            label1.Size = new Size(96, 20);
            label1.TabIndex = 0;
            label1.Text = "Student Price";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 122);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 0;
            label2.Text = "Faculty Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(44, 260);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 0;
            label3.Text = "Lunch";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(493, 260);
            label4.Name = "label4";
            label4.Size = new Size(53, 20);
            label4.TabIndex = 0;
            label4.Text = "Dinner";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(44, 307);
            label5.Name = "label5";
            label5.Size = new Size(77, 20);
            label5.TabIndex = 0;
            label5.Text = "Start TIme";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(44, 358);
            label6.Name = "label6";
            label6.Size = new Size(71, 20);
            label6.TabIndex = 0;
            label6.Text = "End TIme";
            // 
            // dtLunchStart
            // 
            dtLunchStart.Format = DateTimePickerFormat.Time;
            dtLunchStart.Location = new Point(171, 307);
            dtLunchStart.Name = "dtLunchStart";
            dtLunchStart.Size = new Size(250, 27);
            dtLunchStart.TabIndex = 1;
            // 
            // dtLunchEnd
            // 
            dtLunchEnd.Format = DateTimePickerFormat.Time;
            dtLunchEnd.Location = new Point(171, 358);
            dtLunchEnd.Name = "dtLunchEnd";
            dtLunchEnd.Size = new Size(250, 27);
            dtLunchEnd.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(495, 307);
            label7.Name = "label7";
            label7.Size = new Size(77, 20);
            label7.TabIndex = 0;
            label7.Text = "Start TIme";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(495, 358);
            label8.Name = "label8";
            label8.Size = new Size(71, 20);
            label8.TabIndex = 0;
            label8.Text = "End TIme";
            // 
            // dtDinnerStart
            // 
            dtDinnerStart.Format = DateTimePickerFormat.Time;
            dtDinnerStart.Location = new Point(622, 307);
            dtDinnerStart.Name = "dtDinnerStart";
            dtDinnerStart.Size = new Size(250, 27);
            dtDinnerStart.TabIndex = 1;
            // 
            // dtDinnerEnd
            // 
            dtDinnerEnd.Format = DateTimePickerFormat.Time;
            dtDinnerEnd.Location = new Point(622, 358);
            dtDinnerEnd.Name = "dtDinnerEnd";
            dtDinnerEnd.Size = new Size(250, 27);
            dtDinnerEnd.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(452, 415);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "SAVE";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // student
            // 
            student.Location = new Point(221, 52);
            student.Name = "student";
            student.Size = new Size(125, 27);
            student.TabIndex = 3;
            // 
            // faculty
            // 
            faculty.Location = new Point(221, 112);
            faculty.Name = "faculty";
            faculty.Size = new Size(125, 27);
            faculty.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(221, 9);
            label9.Name = "label9";
            label9.Size = new Size(122, 20);
            label9.TabIndex = 4;
            label9.Text = "For Lunch/Dinner";
            label9.Click += label9_Click;
            // 
            // studentboth
            // 
            studentboth.Location = new Point(468, 52);
            studentboth.Name = "studentboth";
            studentboth.Size = new Size(125, 27);
            studentboth.TabIndex = 3;
            // 
            // facultyboth
            // 
            facultyboth.Location = new Point(468, 112);
            facultyboth.Name = "facultyboth";
            facultyboth.Size = new Size(125, 27);
            facultyboth.TabIndex = 3;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(468, 9);
            label10.Name = "label10";
            label10.Size = new Size(65, 20);
            label10.TabIndex = 4;
            label10.Text = "For Both";
            label10.Click += label9_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(44, 179);
            label11.Name = "label11";
            label11.Size = new Size(109, 20);
            label11.TabIndex = 0;
            label11.Text = "One TIme Price";
            // 
            // onetime
            // 
            onetime.Location = new Point(221, 179);
            onetime.Name = "onetime";
            onetime.Size = new Size(125, 27);
            onetime.TabIndex = 3;
            // 
            // PriceandTime
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(922, 487);
            Controls.Add(label10);
            Controls.Add(facultyboth);
            Controls.Add(label9);
            Controls.Add(studentboth);
            Controls.Add(onetime);
            Controls.Add(faculty);
            Controls.Add(student);
            Controls.Add(button1);
            Controls.Add(dtDinnerEnd);
            Controls.Add(dtDinnerStart);
            Controls.Add(dtLunchEnd);
            Controls.Add(dtLunchStart);
            Controls.Add(label8);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label11);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PriceandTime";
            Text = "Pricing And Timing Setting";
            Load += PriceandTime_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private DateTimePicker dtLunchStart;
        private DateTimePicker dtLunchEnd;
        private Label label7;
        private Label label8;
        private DateTimePicker dtDinnerStart;
        private DateTimePicker dtDinnerEnd;
        private Button button1;
        private TextBox student;
        private TextBox faculty;
        private Label label9;
        private TextBox studentboth;
        private TextBox facultyboth;
        private Label label10;
        private Label label11;
        private TextBox onetime;
    }
}