namespace Payot_Week08_Work09
{
    partial class frmSearchEmployee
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
            this.lblEnterID = new System.Windows.Forms.Label();
            this.grpPersonalProfile = new System.Windows.Forms.GroupBox();
            this.txtIDNumber = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblBirthday = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtBirthday = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtGender = new System.Windows.Forms.TextBox();
            this.txtLastname = new System.Windows.Forms.TextBox();
            this.txtMiddlename = new System.Windows.Forms.TextBox();
            this.grpPersonalProfile.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblEnterID
            // 
            this.lblEnterID.AutoSize = true;
            this.lblEnterID.Location = new System.Drawing.Point(12, 29);
            this.lblEnterID.Name = "lblEnterID";
            this.lblEnterID.Size = new System.Drawing.Size(86, 13);
            this.lblEnterID.TabIndex = 0;
            this.lblEnterID.Text = "Enter ID Number";
            // 
            // grpPersonalProfile
            // 
            this.grpPersonalProfile.BackColor = System.Drawing.Color.WhiteSmoke;
            this.grpPersonalProfile.Controls.Add(this.txtMiddlename);
            this.grpPersonalProfile.Controls.Add(this.txtLastname);
            this.grpPersonalProfile.Controls.Add(this.txtGender);
            this.grpPersonalProfile.Controls.Add(this.txtAddress);
            this.grpPersonalProfile.Controls.Add(this.txtBirthday);
            this.grpPersonalProfile.Controls.Add(this.lblAddress);
            this.grpPersonalProfile.Controls.Add(this.lblMiddleName);
            this.grpPersonalProfile.Controls.Add(this.lblLastName);
            this.grpPersonalProfile.Controls.Add(this.lblGender);
            this.grpPersonalProfile.Controls.Add(this.lblBirthday);
            this.grpPersonalProfile.Controls.Add(this.label2);
            this.grpPersonalProfile.Controls.Add(this.txtFirstname);
            this.grpPersonalProfile.Controls.Add(this.lblFirstName);
            this.grpPersonalProfile.Location = new System.Drawing.Point(12, 88);
            this.grpPersonalProfile.Name = "grpPersonalProfile";
            this.grpPersonalProfile.Size = new System.Drawing.Size(463, 350);
            this.grpPersonalProfile.TabIndex = 1;
            this.grpPersonalProfile.TabStop = false;
            this.grpPersonalProfile.Text = "Personal Profile";
            // 
            // txtIDNumber
            // 
            this.txtIDNumber.Location = new System.Drawing.Point(15, 45);
            this.txtIDNumber.Name = "txtIDNumber";
            this.txtIDNumber.Size = new System.Drawing.Size(341, 20);
            this.txtIDNumber.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(372, 45);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(103, 23);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(18, 41);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(52, 13);
            this.lblFirstName.TabIndex = 4;
            this.lblFirstName.Text = "Firstname";
            // 
            // txtFirstname
            // 
            this.txtFirstname.Location = new System.Drawing.Point(98, 34);
            this.txtFirstname.Name = "txtFirstname";
            this.txtFirstname.Size = new System.Drawing.Size(341, 20);
            this.txtFirstname.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 262);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 5;
            // 
            // lblBirthday
            // 
            this.lblBirthday.AutoSize = true;
            this.lblBirthday.Location = new System.Drawing.Point(17, 187);
            this.lblBirthday.Name = "lblBirthday";
            this.lblBirthday.Size = new System.Drawing.Size(45, 13);
            this.lblBirthday.TabIndex = 6;
            this.lblBirthday.Text = "Birthday";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(17, 151);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(42, 13);
            this.lblGender.TabIndex = 7;
            this.lblGender.Text = "Gender";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(17, 114);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(53, 13);
            this.lblLastName.TabIndex = 8;
            this.lblLastName.Text = "Lastname";
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.AutoSize = true;
            this.lblMiddleName.Location = new System.Drawing.Point(18, 77);
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Size = new System.Drawing.Size(64, 13);
            this.lblMiddleName.TabIndex = 9;
            this.lblMiddleName.Text = "Middlename";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(18, 221);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(45, 13);
            this.lblAddress.TabIndex = 10;
            this.lblAddress.Text = "Address";
            // 
            // txtBirthday
            // 
            this.txtBirthday.Location = new System.Drawing.Point(98, 180);
            this.txtBirthday.Name = "txtBirthday";
            this.txtBirthday.Size = new System.Drawing.Size(341, 20);
            this.txtBirthday.TabIndex = 11;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(98, 218);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(341, 101);
            this.txtAddress.TabIndex = 12;
            // 
            // txtGender
            // 
            this.txtGender.Location = new System.Drawing.Point(98, 144);
            this.txtGender.Name = "txtGender";
            this.txtGender.Size = new System.Drawing.Size(341, 20);
            this.txtGender.TabIndex = 14;
            // 
            // txtLastname
            // 
            this.txtLastname.Location = new System.Drawing.Point(98, 107);
            this.txtLastname.Name = "txtLastname";
            this.txtLastname.Size = new System.Drawing.Size(341, 20);
            this.txtLastname.TabIndex = 15;
            // 
            // txtMiddlename
            // 
            this.txtMiddlename.Location = new System.Drawing.Point(98, 70);
            this.txtMiddlename.Name = "txtMiddlename";
            this.txtMiddlename.Size = new System.Drawing.Size(341, 20);
            this.txtMiddlename.TabIndex = 16;
            // 
            // frmSearchEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(487, 450);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtIDNumber);
            this.Controls.Add(this.grpPersonalProfile);
            this.Controls.Add(this.lblEnterID);
            this.Name = "frmSearchEmployee";
            this.Text = "Search Employee";
            this.grpPersonalProfile.ResumeLayout(false);
            this.grpPersonalProfile.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEnterID;
        private System.Windows.Forms.GroupBox grpPersonalProfile;
        private System.Windows.Forms.TextBox txtIDNumber;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblBirthday;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFirstname;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtMiddlename;
        private System.Windows.Forms.TextBox txtLastname;
        private System.Windows.Forms.TextBox txtGender;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtBirthday;
    }
}