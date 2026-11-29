using System;
using System.Windows.Forms;

namespace RapidAidEmergencyServices
{
    /// <summary>
    /// StartForm: Captures and validates the operator's name.
    /// </summary>
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent(); // This connects to the Designer file!
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string operatorName = txtName.Text.Trim();

            // Check if the name is empty
            if (operatorName == "")
            {
                MessageBox.Show("Please enter your name.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            // Validate: name must contain letters and spaces only
            bool isValid = true;
            for (int i = 0; i < operatorName.Length; i++)
            {
                char c = operatorName[i];
                if (!char.IsLetter(c) && c != ' ')
                {
                    isValid = false;
                    break;
                }
            }

            if (!isValid)
            {
                MessageBox.Show("Invalid name! The name may contain letters and spaces only.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Clear();
                txtName.Focus();
                return;
            }

            // 3. If valid, open MainForm and pass the operator's name
            MainForm mainForm = new MainForm(operatorName);
            mainForm.Show();
            this.Hide();// Hide the start form instead of closing it
        }

        
    }
}