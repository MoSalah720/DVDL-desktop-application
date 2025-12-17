namespace DVLD_My_Project
{
    partial class frmReplaceLicenseForLostOrDamage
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
            this.ctrlDriverLicenseInfoWithFilter1 = new DVLD_My_Project.ctrlDriverLicenseInfoWithFilter();
            this.llShowNewLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.llShowLicenseHistory = new System.Windows.Forms.LinkLabel();
            this.btnReplace = new System.Windows.Forms.Button();
            this.btnCLose = new System.Windows.Forms.Button();
            this.gbReplaceAppInfo = new System.Windows.Forms.GroupBox();
            this.lbCreatedByUser = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lbOldLicenseID = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lbReplaceLicenseID = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lbApplicationFees = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbApplicationDate = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbRenewApplicationID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbReplacementIssue = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbDamagedLicense = new System.Windows.Forms.RadioButton();
            this.rbLostLicense = new System.Windows.Forms.RadioButton();
            this.gbReplaceAppInfo.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            this.ctrlDriverLicenseInfoWithFilter1.FilterEnabled = true;
            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(1, 92);
            this.ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            this.ctrlDriverLicenseInfoWithFilter1.Size = new System.Drawing.Size(787, 410);
            this.ctrlDriverLicenseInfoWithFilter1.TabIndex = 0;
            this.ctrlDriverLicenseInfoWithFilter1.onLicenseSelected += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_onLicenseSelected);
            this.ctrlDriverLicenseInfoWithFilter1.Load += new System.EventHandler(this.frmReplaceLicenseForLostOrDamage_Load);
            // 
            // llShowNewLicenseInfo
            // 
            this.llShowNewLicenseInfo.AutoSize = true;
            this.llShowNewLicenseInfo.Location = new System.Drawing.Point(212, 657);
            this.llShowNewLicenseInfo.Name = "llShowNewLicenseInfo";
            this.llShowNewLicenseInfo.Size = new System.Drawing.Size(117, 13);
            this.llShowNewLicenseInfo.TabIndex = 30;
            this.llShowNewLicenseInfo.TabStop = true;
            this.llShowNewLicenseInfo.Text = "Show New LicenseInfo";
            this.llShowNewLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowNewLicenseInfo_LinkClicked);
            // 
            // llShowLicenseHistory
            // 
            this.llShowLicenseHistory.AutoSize = true;
            this.llShowLicenseHistory.Location = new System.Drawing.Point(32, 657);
            this.llShowLicenseHistory.Name = "llShowLicenseHistory";
            this.llShowLicenseHistory.Size = new System.Drawing.Size(109, 13);
            this.llShowLicenseHistory.TabIndex = 29;
            this.llShowLicenseHistory.TabStop = true;
            this.llShowLicenseHistory.Text = "Show License History";
            this.llShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseHistory_LinkClicked);
            // 
            // btnReplace
            // 
            this.btnReplace.Location = new System.Drawing.Point(697, 652);
            this.btnReplace.Name = "btnReplace";
            this.btnReplace.Size = new System.Drawing.Size(75, 23);
            this.btnReplace.TabIndex = 27;
            this.btnReplace.Text = "Replace";
            this.btnReplace.UseVisualStyleBackColor = true;
            this.btnReplace.Click += new System.EventHandler(this.btnReplace_Click);
            // 
            // btnCLose
            // 
            this.btnCLose.Location = new System.Drawing.Point(600, 652);
            this.btnCLose.Name = "btnCLose";
            this.btnCLose.Size = new System.Drawing.Size(75, 23);
            this.btnCLose.TabIndex = 28;
            this.btnCLose.Text = "Close";
            this.btnCLose.UseVisualStyleBackColor = true;
            this.btnCLose.Click += new System.EventHandler(this.btnCLose_Click);
            // 
            // gbReplaceAppInfo
            // 
            this.gbReplaceAppInfo.Controls.Add(this.lbCreatedByUser);
            this.gbReplaceAppInfo.Controls.Add(this.label18);
            this.gbReplaceAppInfo.Controls.Add(this.lbOldLicenseID);
            this.gbReplaceAppInfo.Controls.Add(this.label14);
            this.gbReplaceAppInfo.Controls.Add(this.lbReplaceLicenseID);
            this.gbReplaceAppInfo.Controls.Add(this.label12);
            this.gbReplaceAppInfo.Controls.Add(this.lbApplicationFees);
            this.gbReplaceAppInfo.Controls.Add(this.label8);
            this.gbReplaceAppInfo.Controls.Add(this.lbApplicationDate);
            this.gbReplaceAppInfo.Controls.Add(this.label4);
            this.gbReplaceAppInfo.Controls.Add(this.lbRenewApplicationID);
            this.gbReplaceAppInfo.Controls.Add(this.label1);
            this.gbReplaceAppInfo.Location = new System.Drawing.Point(12, 508);
            this.gbReplaceAppInfo.Name = "gbReplaceAppInfo";
            this.gbReplaceAppInfo.Size = new System.Drawing.Size(760, 127);
            this.gbReplaceAppInfo.TabIndex = 26;
            this.gbReplaceAppInfo.TabStop = false;
            this.gbReplaceAppInfo.Text = "Application Replace LicenseInfo";
            // 
            // lbCreatedByUser
            // 
            this.lbCreatedByUser.AutoSize = true;
            this.lbCreatedByUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCreatedByUser.Location = new System.Drawing.Point(532, 81);
            this.lbCreatedByUser.Name = "lbCreatedByUser";
            this.lbCreatedByUser.Size = new System.Drawing.Size(39, 15);
            this.lbCreatedByUser.TabIndex = 17;
            this.lbCreatedByUser.Text = "????";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(399, 81);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(95, 15);
            this.label18.TabIndex = 16;
            this.label18.Text = "Created User:";
            // 
            // lbOldLicenseID
            // 
            this.lbOldLicenseID.AutoSize = true;
            this.lbOldLicenseID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOldLicenseID.Location = new System.Drawing.Point(532, 54);
            this.lbOldLicenseID.Name = "lbOldLicenseID";
            this.lbOldLicenseID.Size = new System.Drawing.Size(39, 15);
            this.lbOldLicenseID.TabIndex = 13;
            this.lbOldLicenseID.Text = "????";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(399, 54);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(101, 15);
            this.label14.TabIndex = 12;
            this.label14.Text = "Old LicenseID:";
            // 
            // lbReplaceLicenseID
            // 
            this.lbReplaceLicenseID.AutoSize = true;
            this.lbReplaceLicenseID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbReplaceLicenseID.Location = new System.Drawing.Point(532, 28);
            this.lbReplaceLicenseID.Name = "lbReplaceLicenseID";
            this.lbReplaceLicenseID.Size = new System.Drawing.Size(39, 15);
            this.lbReplaceLicenseID.TabIndex = 11;
            this.lbReplaceLicenseID.Text = "????";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(399, 28);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(132, 15);
            this.label12.TabIndex = 10;
            this.label12.Text = "Replace LicenseID:";
            // 
            // lbApplicationFees
            // 
            this.lbApplicationFees.AutoSize = true;
            this.lbApplicationFees.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbApplicationFees.Location = new System.Drawing.Point(160, 81);
            this.lbApplicationFees.Name = "lbApplicationFees";
            this.lbApplicationFees.Size = new System.Drawing.Size(39, 15);
            this.lbApplicationFees.TabIndex = 7;
            this.lbApplicationFees.Text = "????";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(20, 81);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 15);
            this.label8.TabIndex = 6;
            this.label8.Text = "Application Fees:";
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
            // lbRenewApplicationID
            // 
            this.lbRenewApplicationID.AutoSize = true;
            this.lbRenewApplicationID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRenewApplicationID.Location = new System.Drawing.Point(157, 28);
            this.lbRenewApplicationID.Name = "lbRenewApplicationID";
            this.lbRenewApplicationID.Size = new System.Drawing.Size(39, 15);
            this.lbRenewApplicationID.TabIndex = 1;
            this.lbRenewApplicationID.Text = "????";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "R.L.ApplicationID:";
            // 
            // lbReplacementIssue
            // 
            this.lbReplacementIssue.AutoSize = true;
            this.lbReplacementIssue.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbReplacementIssue.ForeColor = System.Drawing.Color.Firebrick;
            this.lbReplacementIssue.Location = new System.Drawing.Point(186, 32);
            this.lbReplacementIssue.Name = "lbReplacementIssue";
            this.lbReplacementIssue.Size = new System.Drawing.Size(379, 25);
            this.lbReplacementIssue.TabIndex = 31;
            this.lbReplacementIssue.Text = "Replacement for Damaged License";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbDamagedLicense);
            this.groupBox1.Controls.Add(this.rbLostLicense);
            this.groupBox1.Location = new System.Drawing.Point(588, 92);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(184, 84);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Replacement For";
            // 
            // rbDamagedLicense
            // 
            this.rbDamagedLicense.AutoSize = true;
            this.rbDamagedLicense.Checked = true;
            this.rbDamagedLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbDamagedLicense.Location = new System.Drawing.Point(12, 57);
            this.rbDamagedLicense.Name = "rbDamagedLicense";
            this.rbDamagedLicense.Size = new System.Drawing.Size(141, 19);
            this.rbDamagedLicense.TabIndex = 1;
            this.rbDamagedLicense.TabStop = true;
            this.rbDamagedLicense.Text = "Damaged License";
            this.rbDamagedLicense.UseVisualStyleBackColor = true;
            this.rbDamagedLicense.CheckedChanged += new System.EventHandler(this.rbDamagedLicense_CheckedChanged);
            // 
            // rbLostLicense
            // 
            this.rbLostLicense.AutoSize = true;
            this.rbLostLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbLostLicense.Location = new System.Drawing.Point(12, 19);
            this.rbLostLicense.Name = "rbLostLicense";
            this.rbLostLicense.Size = new System.Drawing.Size(106, 19);
            this.rbLostLicense.TabIndex = 0;
            this.rbLostLicense.Text = "Lost License";
            this.rbLostLicense.UseVisualStyleBackColor = true;
            this.rbLostLicense.CheckedChanged += new System.EventHandler(this.rbLostLicense_CheckedChanged);
            // 
            // frmReplaceLicenseForLostOrDamage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 685);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lbReplacementIssue);
            this.Controls.Add(this.llShowNewLicenseInfo);
            this.Controls.Add(this.llShowLicenseHistory);
            this.Controls.Add(this.btnReplace);
            this.Controls.Add(this.btnCLose);
            this.Controls.Add(this.gbReplaceAppInfo);
            this.Controls.Add(this.ctrlDriverLicenseInfoWithFilter1);
            this.Name = "frmReplaceLicenseForLostOrDamage";
            this.Text = "frmReplaceLicenseForLostOrDamage";
            this.Activated += new System.EventHandler(this.frmReplaceLicenseForLostOrDamage_Activated);
            this.Load += new System.EventHandler(this.frmReplaceLicenseForLostOrDamage_Load);
            this.gbReplaceAppInfo.ResumeLayout(false);
            this.gbReplaceAppInfo.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.LinkLabel llShowNewLicenseInfo;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private System.Windows.Forms.Button btnReplace;
        private System.Windows.Forms.Button btnCLose;
        private System.Windows.Forms.GroupBox gbReplaceAppInfo;
        private System.Windows.Forms.Label lbCreatedByUser;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lbOldLicenseID;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lbReplaceLicenseID;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbApplicationFees;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbApplicationDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbRenewApplicationID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbReplacementIssue;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbDamagedLicense;
        private System.Windows.Forms.RadioButton rbLostLicense;
    }
}