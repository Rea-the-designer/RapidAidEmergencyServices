using System;
using System.Windows.Forms;

namespace RapidAidEmergencyServices
{
    /// <summary>
    /// ReportForm: Displays a summary of all incidents registered during the current session.
    /// Receives the IncidentManager from MainForm to access the statistics.
    /// </summary>
    public partial class ReportForm : Form
    {
        private IncidentManager incidentManager;

        // Constructor receives the IncidentManager so we can read the statistics
        public ReportForm(IncidentManager manager)
        {
            InitializeComponent();
            this.incidentManager = manager;
        }

        // Runs when the report form opens
        private void ReportForm_Load(object sender, EventArgs e)
        {
            // Safety check - if no incidents, show a message and close
            if (incidentManager.IncidentCount == 0)
            {
                MessageBox.Show("No incidents have been registered. Cannot generate report.",
                    "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                return;
            }

            // Display all report statistics by calling the methods in IncidentManager
            lblTotalIncidents.Text = "Total Incidents Registered: " + incidentManager.GetTotalIncidents();
            lblAveragePriority.Text = "Average Priority Score: " + incidentManager.GetAveragePriorityScore().ToString("F2");
            lblHighestPriority.Text = "Highest Priority Score: " + incidentManager.GetHighestPriorityScore().ToString("F2");
            lblLowestPriority.Text = "Lowest Priority Score: " + incidentManager.GetLowestPriorityScore().ToString("F2");

            lblRoutineCount.Text = "Routine Incidents: " + incidentManager.GetRoutineCount();
            lblUrgentCount.Text = "Urgent Incidents: " + incidentManager.GetUrgentCount();
            lblCriticalCount.Text = "Critical Incidents: " + incidentManager.GetCriticalCount();

            lblMedicalCount.Text = "Medical Incidents: " + incidentManager.GetMedicalCount();
            lblFireCount.Text = "Fire Incidents: " + incidentManager.GetFireCount();
        }

        // Closes the form
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}