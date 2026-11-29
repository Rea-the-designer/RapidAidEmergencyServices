using System;
using System.Collections;
using System.Windows.Forms;

namespace RapidAidEmergencyServices
{
    /// <summary>
    /// MainForm: Registers, validates, and manages emergency incidents.
    /// </summary>
    public partial class MainForm : Form
    {
        private string operatorName;
        private IncidentManager incidentManager; // Manages the ArrayList

        public MainForm(string operatorName)
        {
            InitializeComponent();
            this.operatorName = operatorName;
            incidentManager = new IncidentManager();
        }

        // It runs when the form first opens
        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = "RapidAid - Main Dashboard - Operator: " + operatorName;
            lblWelcome.Text = "Welcome, " + operatorName + "!";

            // Populate emergency type ComboBox
            cmbIncidentType.Items.Add("Medical");
            cmbIncidentType.Items.Add("Fire");
            cmbIncidentType.DropDownStyle = ComboBoxStyle.DropDownList;

            // Populate severity ComboBox
            cmbSeverity.Items.Add("1 - Minor");
            cmbSeverity.Items.Add("2 - Moderate");
            cmbSeverity.Items.Add("3 - Serious");
            cmbSeverity.Items.Add("4 - Severe");
            cmbSeverity.Items.Add("5 - Critical");
            cmbSeverity.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        /// <summary>
        /// Validates the Incident ID based on the strict rules (Starts with INC, contains only numbers).
        /// </summary>
        private bool ValidateIncidentID(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Incident ID cannot be empty.", "Validation Error");
                return false;
            }

            if (!id.StartsWith("INC"))
            {
                MessageBox.Show("Incident ID must start with 'INC'.", "Validation Error");
                return false;
            }

            string numericPart = id.Substring(3);
            if (numericPart.Length == 0)
            {
                MessageBox.Show("Incident ID must contain numbers after 'INC'.", "Validation Error");
                return false;
            }

            // Check that every character after "INC" is a digit
            for (int i = 0; i < numericPart.Length; i++)
            {
                if (!char.IsDigit(numericPart[i]))
                {
                    MessageBox.Show("Incident ID must contain only numbers after 'INC'.", "Validation Error");
                    return false;
                }
            }

            // Check uniqueness using the IncidentManager
            if (incidentManager.IncidentIDExists(id))
            {
                MessageBox.Show("Incident ID already exists. Please use a unique ID.", "Validation Error");
                return false;
            }

            return true;
        }

        // Triggers when the user clicks "Register Incident"
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Validate Incident ID
            string incidentID = txtIncidentID.Text.Trim();
            if (!ValidateIncidentID(incidentID))
                return;

            // Validate Location
            string location = txtLocation.Text.Trim();
            if (location == "")
            {
                MessageBox.Show("Location cannot be empty.", "Validation Error");
                return;
            }

            // Validate Emergency Type
            if (cmbIncidentType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an emergency type.", "Validation Error");
                return;
            }

            // Validate People Affected
            int peopleAffected;
            if (!int.TryParse(txtPeopleAffected.Text.Trim(), out peopleAffected) || peopleAffected <= 0)
            {
                MessageBox.Show("People affected must be a number greater than 0.", "Validation Error");
                return;
            }

            // Validate Severity
            if (cmbSeverity.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a severity level.", "Validation Error");
                return;
            }
            int severity = cmbSeverity.SelectedIndex + 1;

            // Validate Response Time
            double responseTime;
            if (!double.TryParse(txtResponseTime.Text.Trim(), out responseTime) || responseTime <= 0)
            {
                MessageBox.Show("Response time must be greater than 0.", "Validation Error");
                return;
            }

            // Validate Assigned Units
            int assignedUnits;
            if (!int.TryParse(txtAssignedUnits.Text.Trim(), out assignedUnits) || assignedUnits < 0)
            {
                MessageBox.Show("Assigned units must be 0 or greater.", "Validation Error");
                return;
            }

            // Create the appropriate incident object (Polymorphism)
            IEmergencyIncident incident;
            string emergencyType = cmbIncidentType.SelectedItem.ToString();

            if (emergencyType == "Medical")
            {
                incident = new MedicalIncident(incidentID, location, peopleAffected,
                                               severity, responseTime, assignedUnits);
            }
            else
            {
                incident = new FireIncident(incidentID, location, peopleAffected,
                                            severity, responseTime, assignedUnits);
            }

            // Store the incident
            incidentManager.AddIncident(incident);

            // Display results
            DisplayIncidentResults(incident);

            // Refresh incident list
            RefreshIncidentList();

            // Clear input fields
            ClearInputs();
        }

       

        // Shows all calculations in the results text box
        private void DisplayIncidentResults(IEmergencyIncident incident)
        {
            txtResults.Clear();
            txtResults.AppendText("===== INCIDENT ANALYSIS =====" + Environment.NewLine);
            txtResults.AppendText(incident.GetDetails() + Environment.NewLine);
        }

        // Refreshes the ListBox with all registered incidents
        private void RefreshIncidentList()
        {
            lstIncidents.Items.Clear();
            ArrayList allIncidents = incidentManager.GetAllIncidents();

            for (int i = 0; i < allIncidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)allIncidents[i];
                lstIncidents.Items.Add(inc.IncidentID + " | " + inc.EmergencyType +
                                       " | " + inc.Location +
                                       " | Score: " + inc.PriorityScore.ToString("F2") +
                                       " | " + inc.ResponseLevel);
            }
        }

        // Empties the input fields
        private void ClearInputs()
        {
            txtIncidentID.Clear();
            txtLocation.Clear();
            cmbIncidentType.SelectedIndex = -1;
            txtPeopleAffected.Clear();
            cmbSeverity.SelectedIndex = -1;
            txtResponseTime.Clear();
            txtAssignedUnits.Clear();
        }

        // Triggers when the user clicks "Update Units"
        private void btnUpdateUnits_Click(object sender, EventArgs e)
        {
            string incidentID = txtUpdateID.Text.Trim();

            if (incidentID == "")
            {
                MessageBox.Show("Please enter an Incident ID to update.", "Input Error");
                return;
            }

            // Search for the incident using the Manager
            IEmergencyIncident incident = incidentManager.FindIncident(incidentID);
            if (incident == null)
            {
                MessageBox.Show("Incident ID not found.", "Search Result");
                return;
            }

            // Validate the new unit amount
            int newUnits;
            if (!int.TryParse(txtNewUnits.Text.Trim(), out newUnits) || newUnits < 0)
            {
                MessageBox.Show("New units must be 0 or greater.", "Validation Error");
                return;
            }

            // Update the units and display the new resource status
            incidentManager.UpdateAssignedUnits(incidentID, newUnits);

            MessageBox.Show("Units updated successfully!\n\n" +
                            "Incident ID: " + incident.IncidentID + "\n" +
                            "Assigned Units: " + incident.AssignedUnits + "\n" +
                            "Required Units: " + incident.RequiredUnits + "\n" +
                            "Resource Status: " + incident.ResourceStatus + "\n" +
                            "Additional Units Required: " + incident.AdditionalUnitsRequired,
                            "Update Successful");

            RefreshIncidentList();// Refresh the visual list
            txtUpdateID.Clear();
            txtNewUnits.Clear();
        }

        // Triggers when the user clicks "Generate Report"
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (incidentManager.IncidentCount == 0)
            {
                MessageBox.Show("No incidents have been registered. Cannot generate report.",
                    "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Pass the manager to the ReportForm so it can read the stats
            ReportForm reportForm = new ReportForm(incidentManager);
            reportForm.ShowDialog();
            // ShowDialog makes it modal (user must close it before returning)
        }

        // Triggers when the user clicks an incident in the ListBox
        private void lstIncidents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstIncidents.SelectedIndex == -1) return;

            // Extract Incident ID from the list item
            string selected = lstIncidents.SelectedItem.ToString();
            string id = selected.Split('|')[0].Trim();

            // Find the incident and display its full details
            IEmergencyIncident incident = incidentManager.FindIncident(id);
            if (incident != null)
            {
                txtResults.Clear();
                txtResults.AppendText("===== INCIDENT DETAILS =====" + Environment.NewLine);
                txtResults.AppendText(incident.GetDetails() + Environment.NewLine);
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // This kills the whole app, including the hidden StartForm
        }

 
    }
}