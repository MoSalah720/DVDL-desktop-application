namespace DVLD_My_Project
{
    partial class frmInternationalDrivingLicenseApplication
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
            this.btnIssueLicense = new System.Windows.Forms.Button();
            this.lbCreatedByUser = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lbExpirationDate = new System.Windows.Forms.Label();
            this.llShowNewLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.llShowLicenseHistory = new System.Windows.Forms.LinkLabel();
            this.label16 = new System.Windows.Forms.Label();
            this.lbLocalLicenseID = new System.Windows.Forms.Label();
            this.lbInterNationalLicenseID = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.btnCLose = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.ctrlDriverLicenseInfoWithFilter1 = new DVLD_My_Project.ctrlDriverLicenseInfoWithFilter();
            this.lbFees = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbIssueDate = new System.Windows.Forms.Label();
            this.lbApplicationDate = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbInternationalApplicationID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.gbRenewAppInfo = new System.Windows.Forms.GroupBox();
            this.gbRenewAppInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnIssueLicense
            // 
            this.btnIssueLicense.Location = new System.Drawing.Point(703, 648);
            this.btnIssueLicense.Name = "btnIssueLicense";
            this.btnIssueLicense.Size = new System.Drawing.Size(75, 23);
            this.btnIssueLicense.TabIndex = 29;
            this.btnIssueLicense.Text = "Issue";
            this.btnIssueLicense.UseVisualStyleBackColor = true;
            this.btnIssueLicense.Click += new System.EventHandler(this.btnIssueLicense_Click);
            // 
            // lbCreatedByUser
            // 
            this.lbCreatedByUser.AutoSize = true;
            this.lbCreatedByUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCreatedByUser.Location = new System.Drawing.Point(532, 106);
            this.lbCreatedByUser.Name = "lbCreatedByUser";
            this.lbCreatedByUser.Size = new System.Drawing.Size(39, 15);
            this.lbCreatedByUser.TabIndex = 17;
            this.lbCreatedByUser.Text = "????";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(399, 106);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(95, 15);
            this.label18.TabIndex = 16;
            this.label18.Text = "Created User:";
            // 
            // lbExpirationDate
            // 
            this.lbExpirationDate.AutoSize = true;
            this.lbExpirationDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbExpirationDate.Location = new System.Drawing.Point(532, 80);
            this.lbExpirationDate.Name = "lbExpirationDate";
            this.lbExpirationDate.Size = new System.Drawing.Size(39, 15);
            this.lbExpirationDate.TabIndex = 15;
            this.lbExpirationDate.Text = "????";
            // 
            // llShowNewLicenseInfo
            // 
            this.llShowNewLicenseInfo.AutoSize = true;
            this.llShowNewLicenseInfo.Location = new System.Drawing.Point(218, 653);
            this.llShowNewLicenseInfo.Name = "llShowNewLicenseInfo";
            this.llShowNewLicenseInfo.Size = new System.Drawing.Size(117, 13);
            this.llShowNewLicenseInfo.TabIndex = 32;
            this.llShowNewLicenseInfo.TabStop = true;
            this.llShowNewLicenseInfo.Text = "Show New LicenseInfo";
            this.llShowNewLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowNewLicenseInfo_LinkClicked);
            // 
            // llShowLicenseHistory
            // 
            this.llShowLicenseHistory.AutoSize = true;
            this.llShowLicenseHistory.Location = new System.Drawing.Point(38, 653);
            this.llShowLicenseHistory.Name = "llShowLicenseHistory";
            this.llShowLicenseHistory.Size = new System.Drawing.Size(109, 13);
            this.llShowLicenseHistory.TabIndex = 31;
            this.llShowLicenseHistory.TabStop = true;
            this.llShowLicenseHistory.Text = "Show License History";
            this.llShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseHistory_LinkClicked);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(399, 80);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(110, 15);
            this.label16.TabIndex = 14;
            this.label16.Text = "Expiration Date:";
            // 
            // lbLocalLicenseID
            // 
            this.lbLocalLicenseID.AutoSize = true;
            this.lbLocalLicenseID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLocalLicenseID.Location = new System.Drawing.Point(532, 54);
            this.lbLocalLicenseID.Name = "lbLocalLicenseID";
            this.lbLocalLicenseID.Size = new System.Drawing.Size(39, 15);
            this.lbLocalLicenseID.TabIndex = 13;
            this.lbLocalLicenseID.Text = "????";
            // 
            // lbInterNationalLicenseID
            // 
            this.lbInterNationalLicenseID.AutoSize = true;
            this.lbInterNationalLicenseID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbInterNationalLicenseID.Location = new System.Drawing.Point(532, 28);
            this.lbInterNationalLicenseID.Name = "lbInterNationalLicenseID";
            this.lbInterNationalLicenseID.Size = new System.Drawing.Size(39, 15);
            this.lbInterNationalLicenseID.TabIndex = 11;
            this.lbInterNationalLicenseID.Text = "????";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(399, 28);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(95, 15);
            this.label12.TabIndex = 10;
            this.label12.Text = "I.L LicenseID:";
            // 
            // btnCLose
            // 
            this.btnCLose.Location = new System.Drawing.Point(606, 648);
            this.btnCLose.Name = "btnCLose";
            this.btnCLose.Size = new System.Drawing.Size(75, 23);
            this.btnCLose.TabIndex = 30;
            this.btnCLose.Text = "Close";
            this.btnCLose.UseVisualStyleBackColor = true;
            this.btnCLose.Click += new System.EventHandler(this.btnCLose_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(399, 54);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(114, 15);
            this.label14.TabIndex = 12;
            this.label14.Text = "Local LicenseID:";
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            this.ctrlDriverLicenseInfoWithFilter1.FilterEnabled = true;
            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(7, 77);
            this.ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            this.ctrlDriverLicenseInfoWithFilter1.Size = new System.Drawing.Size(787, 375);
            this.ctrlDriverLicenseInfoWithFilter1.TabIndex = 27;
            this.ctrlDriverLicenseInfoWithFilter1.onLicenseSelected += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_onLicenseSelected);
            // 
            // lbFees
            // 
            this.lbFees.AutoSize = true;
            this.lbFees.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFees.Location = new System.Drawing.Point(160, 106);
            this.lbFees.Name = "lbFees";
            this.lbFees.Size = new System.Drawing.Size(39, 15);
            this.lbFees.TabIndex = 7;
            this.lbFees.Text = "????";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(20, 106);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(42, 15);
            this.label8.TabIndex = 6;
            this.label8.Text = "Fees:";
            // 
            // lbIssueDate
            // 
            this.lbIssueDate.AutoSize = true;
            this.lbIssueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbIssueDate.Location = new System.Drawing.Point(160, 80);
            this.lbIssueDate.Name = "lbIssueDate";
            this.lbIssueDate.Size = new System.Drawing.Size(39, 15);
            this.lbIssueDate.TabIndex = 5;
            this.lbIssueDate.Text = "????";
            // 
            // lbApplicationDate
            // 
            this.lbApplicationDate.AutoSize = true;
            this.lbApplicationDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbApplicationDate.Location = new System.Drawing.Point(160, 54);
            this.lbApplicationDate.Name = "lbApplicationDate";
            this.lbApplicationDate.Size = new System.Drawing.Size(39, 15);
            this.lbApplicationDate.TabIndex = 3;
            this.lbApplicationDate.Text = "????";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Application Date:";
            // 
            // lbInternationalApplicationID
            // 
            this.lbInternationalApplicationID.AutoSize = true;
            this.lbInternationalApplicationID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbInternationalApplicationID.Location = new System.Drawing.Point(157, 28);
            this.lbInternationalApplicationID.Name = "lbInternationalApplicationID";
            this.lbInternationalApplicationID.Size = new System.Drawing.Size(39, 15);
            this.lbInternationalApplicationID.TabIndex = 1;
            this.lbInternationalApplicationID.Text = "????";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "I.L.ApplicationID:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.ForeColor = System.Drawing.Color.Firebrick;
            this.label22.Location = new System.Drawing.Point(253, 49);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(356, 25);
            this.label22.TabIndex = 33;
            this.label22.Text = "International License Application";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(20, 80);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 15);
            this.label6.TabIndex = 4;
            this.label6.Text = "Issue Date:";
            // 
            // gbRenewAppInfo
            // 
            this.gbRenewAppInfo.Controls.Add(this.lbCreatedByUser);
            this.gbRenewAppInfo.Controls.Add(this.label18);
            this.gbRenewAppInfo.Controls.Add(this.lbExpirationDate);
            this.gbRenewAppInfo.Controls.Add(this.label16);
            this.gbRenewAppInfo.Controls.Add(this.lbLocalLicenseID);
            this.gbRenewAppInfo.Controls.Add(this.label14);
            this.gbRenewAppInfo.Controls.Add(this.lbInterNationalLicenseID);
            this.gbRenewAppInfo.Controls.Add(this.label12);
            this.gbRenewAppInfo.Controls.Add(this.lbFees);
            this.gbRenewAppInfo.Controls.Add(this.label8);
            this.gbRenewAppInfo.Controls.Add(this.lbIssueDate);
            this.gbRenewAppInfo.Controls.Add(this.label6);
            this.gbRenewAppInfo.Controls.Add(this.lbApplicationDate);
            this.gbRenewAppInfo.Controls.Add(this.label4);
            this.gbRenewAppInfo.Controls.Add(this.lbInternationalApplicationID);
            this.gbRenewAppInfo.Controls.Add(this.label1);
            this.gbRenewAppInfo.Location = new System.Drawing.Point(18, 467);
            this.gbRenewAppInfo.Name = "gbRenewAppInfo";
            this.gbRenewAppInfo.Size = new System.Drawing.Size(760, 164);
            this.gbRenewAppInfo.TabIndex = 28;
            this.gbRenewAppInfo.TabStop = false;
            this.gbRenewAppInfo.Text = "Application New LicenseInfo";
            // 
            // frmInternationalDrivingLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 687);
            this.Controls.Add(this.btnIssueLicense);
            this.Controls.Add(this.llShowNewLicenseInfo);
            this.Controls.Add(this.llShowLicenseHistory);
            this.Controls.Add(this.btnCLose);
            this.Controls.Add(this.ctrlDriverLicenseInfoWithFilter1);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.gbRenewAppInfo);
            this.Name = "frmInternationalDrivingLicenseApplication";
            this.Text = "frmInternationalDrivingLicenseApplication";
            this.Load += new System.EventHandler(this.frmInternationalDrivingLicenseApplication_Load);
            this.gbRenewAppInfo.ResumeLayout(false);
            this.gbRenewAppInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnIssueLicense;
        private System.Windows.Forms.Label lbCreatedByUser;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lbExpirationDate;
        private System.Windows.Forms.LinkLabel llShowNewLicenseInfo;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lbLocalLicenseID;
        private System.Windows.Forms.Label lbInterNationalLicenseID;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnCLose;
        private System.Windows.Forms.Label label14;
        private ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.Label lbFees;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbIssueDate;
        private System.Windows.Forms.Label lbApplicationDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbInternationalApplicationID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox gbRenewAppInfo;
    }
}