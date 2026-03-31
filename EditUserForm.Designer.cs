namespace Food_Pass
{
    partial class EditUserForm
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
            txtMobile = new TextBox();
            mobilel = new Label();
            txtInstitute = new TextBox();
            institutel = new Label();
            txtSem = new TextBox();
            seml = new Label();
            txtBranch = new TextBox();
            branchl = new Label();
            txtName = new TextBox();
            namel = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(378, 324);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(182, 27);
            txtMobile.TabIndex = 17;
            // 
            // mobilel
            // 
            mobilel.AutoSize = true;
            mobilel.Location = new Point(193, 331);
            mobilel.Name = "mobilel";
            mobilel.Size = new Size(56, 20);
            mobilel.TabIndex = 8;
            mobilel.Text = "mobile";
            // 
            // txtInstitute
            // 
            txtInstitute.Location = new Point(378, 258);
            txtInstitute.Name = "txtInstitute";
            txtInstitute.Size = new Size(182, 27);
            txtInstitute.TabIndex = 16;
            // 
            // institutel
            // 
            institutel.AutoSize = true;
            institutel.Location = new Point(193, 265);
            institutel.Name = "institutel";
            institutel.Size = new Size(62, 20);
            institutel.TabIndex = 9;
            institutel.Text = "Institute";
            // 
            // txtSem
            // 
            txtSem.Location = new Point(378, 190);
            txtSem.Name = "txtSem";
            txtSem.Size = new Size(182, 27);
            txtSem.TabIndex = 15;
            // 
            // seml
            // 
            seml.AutoSize = true;
            seml.Location = new Point(193, 197);
            seml.Name = "seml";
            seml.Size = new Size(36, 20);
            seml.TabIndex = 10;
            seml.Text = "sem";
            // 
            // txtBranch
            // 
            txtBranch.Location = new Point(378, 129);
            txtBranch.Name = "txtBranch";
            txtBranch.Size = new Size(182, 27);
            txtBranch.TabIndex = 14;
            // 
            // branchl
            // 
            branchl.AutoSize = true;
            branchl.Location = new Point(193, 136);
            branchl.Name = "branchl";
            branchl.Size = new Size(54, 20);
            branchl.TabIndex = 11;
            branchl.Text = "branch";
            // 
            // txtName
            // 
            txtName.Location = new Point(378, 71);
            txtName.Name = "txtName";
            txtName.Size = new Size(182, 27);
            txtName.TabIndex = 13;
            // 
            // namel
            // 
            namel.AutoSize = true;
            namel.Location = new Point(193, 78);
            namel.Name = "namel";
            namel.Size = new Size(46, 20);
            namel.TabIndex = 12;
            namel.Text = "name";
            // 
            // button1
            // 
            button1.Location = new Point(333, 379);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 18;
            button1.Text = "UPDATE";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // EditUserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(txtMobile);
            Controls.Add(mobilel);
            Controls.Add(txtInstitute);
            Controls.Add(institutel);
            Controls.Add(txtSem);
            Controls.Add(seml);
            Controls.Add(txtBranch);
            Controls.Add(branchl);
            Controls.Add(txtName);
            Controls.Add(namel);
            Name = "EditUserForm";
            Text = "EditUserForm";
            Load += EditUserForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMobile;
        private Label mobilel;
        private TextBox txtInstitute;
        private Label institutel;
        private TextBox txtSem;
        private Label seml;
        private TextBox txtBranch;
        private Label branchl;
        private TextBox txtName;
        private Label namel;
        private Button button1;
    }
}