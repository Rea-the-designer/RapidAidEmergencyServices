namespace RapidAidEmergencyServices
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblIncidentID;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Label lblIncidentType;
        private System.Windows.Forms.Label lblPeopleAffected;
        private System.Windows.Forms.Label lblSeverity;
        private System.Windows.Forms.Label lblResponseTime;
        private System.Windows.Forms.Label lblAssignedUnits;
        private System.Windows.Forms.TextBox txtIncidentID;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.ComboBox cmbIncidentType;
        private System.Windows.Forms.TextBox txtPeopleAffected;
        private System.Windows.Forms.ComboBox cmbSeverity;
        private System.Windows.Forms.TextBox txtResponseTime;
        private System.Windows.Forms.TextBox txtAssignedUnits;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.ListBox lstIncidents;
        private System.Windows.Forms.TextBox txtResults;
        private System.Windows.Forms.Label lblUpdateID;
        private System.Windows.Forms.TextBox txtUpdateID;
        private System.Windows.Forms.Label lblNewUnits;
        private System.Windows.Forms.TextBox txtNewUnits;
        private System.Windows.Forms.Button btnUpdateUnits;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Label lblIncidentList;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblIncidentID = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.lblIncidentType = new System.Windows.Forms.Label();
            this.lblPeopleAffected = new System.Windows.Forms.Label();
            this.lblSeverity = new System.Windows.Forms.Label();
            this.lblResponseTime = new System.Windows.Forms.Label();
            this.lblAssignedUnits = new System.Windows.Forms.Label();
            this.txtIncidentID = new System.Windows.Forms.TextBox();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.cmbIncidentType = new System.Windows.Forms.ComboBox();
            this.txtPeopleAffected = new System.Windows.Forms.TextBox();
            this.cmbSeverity = new System.Windows.Forms.ComboBox();
            this.txtResponseTime = new System.Windows.Forms.TextBox();
            this.txtAssignedUnits = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lstIncidents = new System.Windows.Forms.ListBox();
            this.txtResults = new System.Windows.Forms.TextBox();
            this.lblUpdateID = new System.Windows.Forms.Label();
            this.txtUpdateID = new System.Windows.Forms.TextBox();
            this.lblNewUnits = new System.Windows.Forms.Label();
            this.txtNewUnits = new System.Windows.Forms.TextBox();
            this.btnUpdateUnits = new System.Windows.Forms.Button();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.lblIncidentList = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(20, 15);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(200, 20);
            this.lblWelcome.Text = "Welcome!";

            // lblIncidentID
            this.lblIncidentID.AutoSize = true;
            this.lblIncidentID.Location = new System.Drawing.Point(20, 60);
            this.lblIncidentID.Name = "lblIncidentID";
            this.lblIncidentID.Text = "Incident ID:";
            this.txtIncidentID.Location = new System.Drawing.Point(150, 57);
            this.txtIncidentID.Name = "txtIncidentID";
            this.txtIncidentID.Size = new System.Drawing.Size(150, 20);

            // lblLocation
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(20, 95);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Text = "Location:";
            this.txtLocation.Location = new System.Drawing.Point(150, 92);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(150, 20);

            // lblIncidentType
            this.lblIncidentType.AutoSize = true;
            this.lblIncidentType.Location = new System.Drawing.Point(20, 130);
            this.lblIncidentType.Name = "lblIncidentType";
            this.lblIncidentType.Text = "Emergency Type:";
            this.cmbIncidentType.Location = new System.Drawing.Point(150, 127);
            this.cmbIncidentType.Name = "cmbIncidentType";
            this.cmbIncidentType.Size = new System.Drawing.Size(150, 21);

            // lblPeopleAffected
            this.lblPeopleAffected.AutoSize = true;
            this.lblPeopleAffected.Location = new System.Drawing.Point(20, 165);
            this.lblPeopleAffected.Name = "lblPeopleAffected";
            this.lblPeopleAffected.Text = "People Affected:";
            this.txtPeopleAffected.Location = new System.Drawing.Point(150, 162);
            this.txtPeopleAffected.Name = "txtPeopleAffected";
            this.txtPeopleAffected.Size = new System.Drawing.Size(150, 20);

            // lblSeverity
            this.lblSeverity.AutoSize = true;
            this.lblSeverity.Location = new System.Drawing.Point(20, 200);
            this.lblSeverity.Name = "lblSeverity";
            this.lblSeverity.Text = "Severity Level:";
            this.cmbSeverity.Location = new System.Drawing.Point(150, 197);
            this.cmbSeverity.Name = "cmbSeverity";
            this.cmbSeverity.Size = new System.Drawing.Size(150, 21);

            // lblResponseTime
            this.lblResponseTime.AutoSize = true;
            this.lblResponseTime.Location = new System.Drawing.Point(20, 235);
            this.lblResponseTime.Name = "lblResponseTime";
            this.lblResponseTime.Text = "Response Time (mins):";
            this.txtResponseTime.Location = new System.Drawing.Point(150, 232);
            this.txtResponseTime.Name = "txtResponseTime";
            this.txtResponseTime.Size = new System.Drawing.Size(150, 20);

            // lblAssignedUnits
            this.lblAssignedUnits.AutoSize = true;
            this.lblAssignedUnits.Location = new System.Drawing.Point(20, 270);
            this.lblAssignedUnits.Name = "lblAssignedUnits";
            this.lblAssignedUnits.Text = "Assigned Units:";
            this.txtAssignedUnits.Location = new System.Drawing.Point(150, 267);
            this.txtAssignedUnits.Name = "txtAssignedUnits";
            this.txtAssignedUnits.Size = new System.Drawing.Size(150, 20);

            // btnRegister
            this.btnRegister.Location = new System.Drawing.Point(150, 315);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(150, 30);
            this.btnRegister.Text = "Register Incident";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // txtResults
            this.txtResults.Location = new System.Drawing.Point(330, 60);
            this.txtResults.Multiline = true;
            this.txtResults.Name = "txtResults";
            this.txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResults.Size = new System.Drawing.Size(350, 250);
            this.txtResults.ReadOnly = true;
            this.txtResults.Font = new System.Drawing.Font("Consolas", 9F);

            // lblIncidentList
            this.lblIncidentList.AutoSize = true;
            this.lblIncidentList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblIncidentList.Location = new System.Drawing.Point(330, 320);
            this.lblIncidentList.Name = "lblIncidentList";
            this.lblIncidentList.Text = "Registered Incidents:";

            // lstIncidents
            this.lstIncidents.Location = new System.Drawing.Point(330, 340);
            this.lstIncidents.Name = "lstIncidents";
            this.lstIncidents.Size = new System.Drawing.Size(350, 120);
            this.lstIncidents.SelectedIndexChanged += new System.EventHandler(this.lstIncidents_SelectedIndexChanged);

            // lblUpdateID
            this.lblUpdateID.AutoSize = true;
            this.lblUpdateID.Location = new System.Drawing.Point(20, 480);
            this.lblUpdateID.Name = "lblUpdateID";
            this.lblUpdateID.Text = "Incident ID to Update:";
            this.txtUpdateID.Location = new System.Drawing.Point(150, 477);
            this.txtUpdateID.Name = "txtUpdateID";
            this.txtUpdateID.Size = new System.Drawing.Size(150, 20);

            // lblNewUnits
            this.lblNewUnits.AutoSize = true;
            this.lblNewUnits.Location = new System.Drawing.Point(20, 515);
            this.lblNewUnits.Name = "lblNewUnits";
            this.lblNewUnits.Text = "New Assigned Units:";
            this.txtNewUnits.Location = new System.Drawing.Point(150, 512);
            this.txtNewUnits.Name = "txtNewUnits";
            this.txtNewUnits.Size = new System.Drawing.Size(150, 20);

            // btnUpdateUnits
            this.btnUpdateUnits.Location = new System.Drawing.Point(150, 555);
            this.btnUpdateUnits.Name = "btnUpdateUnits";
            this.btnUpdateUnits.Size = new System.Drawing.Size(150, 30);
            this.btnUpdateUnits.Text = "Update Units";
            this.btnUpdateUnits.UseVisualStyleBackColor = true;
            this.btnUpdateUnits.Click += new System.EventHandler(this.btnUpdateUnits_Click);

            // btnGenerateReport
            this.btnGenerateReport.Location = new System.Drawing.Point(330, 480);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(200, 40);
            this.btnGenerateReport.Text = "Generate Report";
            this.btnGenerateReport.UseVisualStyleBackColor = true;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);

            // MainForm
            this.ClientSize = new System.Drawing.Size(710, 610);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblIncidentID);
            this.Controls.Add(this.txtIncidentID);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.lblIncidentType);
            this.Controls.Add(this.cmbIncidentType);
            this.Controls.Add(this.lblPeopleAffected);
            this.Controls.Add(this.txtPeopleAffected);
            this.Controls.Add(this.lblSeverity);
            this.Controls.Add(this.cmbSeverity);
            this.Controls.Add(this.lblResponseTime);
            this.Controls.Add(this.txtResponseTime);
            this.Controls.Add(this.lblAssignedUnits);
            this.Controls.Add(this.txtAssignedUnits);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.txtResults);
            this.Controls.Add(this.lblIncidentList);
            this.Controls.Add(this.lstIncidents);
            this.Controls.Add(this.lblUpdateID);
            this.Controls.Add(this.txtUpdateID);
            this.Controls.Add(this.lblNewUnits);
            this.Controls.Add(this.txtNewUnits);
            this.Controls.Add(this.btnUpdateUnits);
            this.Controls.Add(this.btnGenerateReport);
            this.Name = "MainForm";
            this.Text = "RapidAid - Main Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}