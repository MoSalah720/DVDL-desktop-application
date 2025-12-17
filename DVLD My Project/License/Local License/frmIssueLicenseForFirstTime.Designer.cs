namespace DVLD_My_Project
{
    partial class frmIssueLicenseForFirstTime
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnIssus = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.ctrlDriverLicenseApplicationDetails1 = new DVLD_My_Project.ctrlDriverLicenseApplicationDetails();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 312);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Note";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(132, 312);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(612, 74);
            this.txtNotes.TabIndex = 2;
            // 
            // btnIssus
            // 
            this.btnIssus.Location = new System.Drawing.Point(713, 415);
            this.btnIssus.Name = "btnIssus";
            this.btnIssus.Size = new System.Drawing.Size(75, 23);
            this.btnIssus.TabIndex = 3;
            this.btnIssus.Text = "Issue";
            this.btnIssus.UseVisualStyleBackColor = true;
            this.btnIssus.Click += new System.EventHandler(this.btnIssus_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(620, 415);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ctrlDriverLicenseApplicationDetails1
            // 
            this.ctrlDriverLicenseApplicationDetails1.Location = new System.Drawing.Point(12, 12);
            this.ctrlDriverLicenseApplicationDetails1.Name = "ctrlDriverLicenseApplicationDetails1";
            this.ctrlDriverLicenseApplicationDetails1.Size = new System.Drawing.Size(776, 278);
            this.ctrlDriverLicenseApplicationDetails1.TabIndex = 0;
            // 
            // frmIssueLicenseForFirstTime
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnIssus);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ctrlDriverLicenseApplicationDetails1);
            this.Name = "frmIssueLicenseForFirstTime";
            this.Text = "frmIssueLicenseForFirstTime";
            this.Load += new System.EventHandler(this.frmIssueLicenseForFirstTime_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlDriverLicenseApplicationDetails ctrlDriverLicenseApplicationDetails1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnIssus;
        private System.Windows.Forms.Button btnClose;
    }
}