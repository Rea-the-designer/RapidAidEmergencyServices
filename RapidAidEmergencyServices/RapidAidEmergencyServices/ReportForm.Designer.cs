namespace RapidAidEmergencyServices
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotalIncidents;
        private System.Windows.Forms.Label lblAveragePriority;
        private System.Windows.Forms.Label lblHighestPriority;
        private System.Windows.Forms.Label lblLowestPriority;
        private System.Windows.Forms.Label lblRoutineCount;
        private System.Windows.Forms.Label lblUrgentCount;
        private System.Windows.Forms.Label lblCriticalCount;
        private System.Windows.Forms.Label lblMedicalCount;
        private System.Windows.Forms.Label lblFireCount;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTotalIncidents = new System.Windows.Forms.Label();
            this.lblAveragePriority = new System.Windows.Forms.Label();
            this.lblHighestPriority = new System.Windows.Forms.Label();
            this.lblLowestPriority = new System.Windows.Forms.Label();
            this.lblRoutineCount = new System.Windows.Forms.Label();
            this.lblUrgentCount = new System.Windows.Forms.Label();
            this.lblCriticalCount = new System.Windows.Forms.Label();
            this.lblMedicalCount = new System.Windows.Forms.Label();
            this.lblFireCount = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(60, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(260, 24);
            this.lblTitle.Text = "Session Summary Report";

            // lblTotalIncidents
            this.lblTotalIncidents.AutoSize = true;
            this.lblTotalIncidents.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalIncidents.Location = new System.Drawing.Point(40, 70);
            this.lblTotalIncidents.Name = "lblTotalIncidents";
            this.lblTotalIncidents.Size = new System.Drawing.Size(150, 15);
            this.lblTotalIncidents.Text = "Total Incidents Registered: 0";

            // lblAveragePriority
            this.lblAveragePriority.AutoSize = true;
            this.lblAveragePriority.Location = new System.Drawing.Point(40, 105);
            this.lblAveragePriority.Name = "lblAveragePriority";
            this.lblAveragePriority.Size = new System.Drawing.Size(140, 13);
            this.lblAveragePriority.Text = "Average Priority Score: 0.00";

            // lblHighestPriority
            this.lblHighestPriority.AutoSize = true;
            this.lblHighestPriority.Location = new System.Drawing.Point(40, 130);
            this.lblHighestPriority.Name = "lblHighestPriority";
            this.lblHighestPriority.Size = new System.Drawing.Size(140, 13);
            this.lblHighestPriority.Text = "Highest Priority Score: 0.00";

            // lblLowestPriority
            this.lblLowestPriority.AutoSize = true;
            this.lblLowestPriority.Location = new System.Drawing.Point(40, 155);
            this.lblLowestPriority.Name = "lblLowestPriority";
            this.lblLowestPriority.Size = new System.Drawing.Size(140, 13);
            this.lblLowestPriority.Text = "Lowest Priority Score: 0.00";

            // lblRoutineCount
            this.lblRoutineCount.AutoSize = true;
            this.lblRoutineCount.Location = new System.Drawing.Point(40, 195);
            this.lblRoutineCount.Name = "lblRoutineCount";
            this.lblRoutineCount.Size = new System.Drawing.Size(100, 13);
            this.lblRoutineCount.Text = "Routine Incidents: 0";

            // lblUrgentCount
            this.lblUrgentCount.AutoSize = true;
            this.lblUrgentCount.Location = new System.Drawing.Point(40, 220);
            this.lblUrgentCount.Name = "lblUrgentCount";
            this.lblUrgentCount.Size = new System.Drawing.Size(100, 13);
            this.lblUrgentCount.Text = "Urgent Incidents: 0";

            // lblCriticalCount
            this.lblCriticalCount.AutoSize = true;
            this.lblCriticalCount.Location = new System.Drawing.Point(40, 245);
            this.lblCriticalCount.Name = "lblCriticalCount";
            this.lblCriticalCount.Size = new System.Drawing.Size(100, 13);
            this.lblCriticalCount.Text = "Critical Incidents: 0";

            // lblMedicalCount
            this.lblMedicalCount.AutoSize = true;
            this.lblMedicalCount.Location = new System.Drawing.Point(40, 285);
            this.lblMedicalCount.Name = "lblMedicalCount";
            this.lblMedicalCount.Size = new System.Drawing.Size(100, 13);
            this.lblMedicalCount.Text = "Medical Incidents: 0";

            // lblFireCount
            this.lblFireCount.AutoSize = true;
            this.lblFireCount.Location = new System.Drawing.Point(40, 310);
            this.lblFireCount.Name = "lblFireCount";
            this.lblFireCount.Size = new System.Drawing.Size(80, 13);
            this.lblFireCount.Text = "Fire Incidents: 0";

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(160, 355);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 30);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ReportForm
            this.ClientSize = new System.Drawing.Size(440, 410);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTotalIncidents);
            this.Controls.Add(this.lblAveragePriority);
            this.Controls.Add(this.lblHighestPriority);
            this.Controls.Add(this.lblLowestPriority);
            this.Controls.Add(this.lblRoutineCount);
            this.Controls.Add(this.lblUrgentCount);
            this.Controls.Add(this.lblCriticalCount);
            this.Controls.Add(this.lblMedicalCount);
            this.Controls.Add(this.lblFireCount);
            this.Controls.Add(this.btnClose);
            this.Name = "ReportForm";
            this.Text = "RapidAid - Session Report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}    