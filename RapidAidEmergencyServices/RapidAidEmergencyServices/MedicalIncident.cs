

namespace RapidAidEmergencyServices
{// Start namespace RapidAidEmergencyServices

    /// <summary>
    /// Represents a medical emergency incident.
    /// Implements the IEmergencyIncident interface.
    /// </summary>

    public class MedicalIncident : IEmergencyIncident
    {// Start class MedicalIncident

        // Private fields to store incident details
        // (Encapsulation)
        private string incidentNum;
        private string locationLocated;
        private int numOfPeopleAffected;
        private int numOfSeverityLevel;
        private double takenResponseTime;
        private int numAssignedUnits;


        //Non - Default Constructor
        public MedicalIncident(string incidentID, string location, int peopleAffected, int severityLevel, double responseTime, int assignedUnits)
        {
            this.incidentNum = incidentID;
            this.locationLocated = location;
            this.numOfPeopleAffected = peopleAffected;
            this.numOfSeverityLevel = severityLevel;
            this.takenResponseTime = responseTime;
            this.numAssignedUnits = assignedUnits;
        }

        // Public properties to access private fields
        public string IncidentID
        {
            get { return incidentNum; }
            set { incidentNum = value; }
        }

        public string Location
        {
            get { return locationLocated; }
            set { locationLocated = value; }
        }

        public string EmergencyType
        {
            get { return "Medical"; }
        }


        public int PeopleAffected
        {
            get { return numOfPeopleAffected; }
            set { numOfPeopleAffected = value; }
        }

        public int SeverityLevel
        {
            get { return numOfSeverityLevel; }
            set { numOfSeverityLevel = value; }
        }

        public double ResponseTime
        {
            get { return takenResponseTime; }
            set { takenResponseTime = value; }
        }

        public int AssignedUnits
        {
            get { return numAssignedUnits; }
            set { numAssignedUnits = value; }
        }

        public int RequiredUnits
        {
            get { return 2; }
        }

        public double PriorityScore
        {
            get { return CalculatePriorityScore(); }
        }

        public string ResponseLevel
        {
            get { return DetermineResponseLevel(); }
        }
        public string ResourceStatus
        {
            get { return CheckResourceStatus(); }
        }

        public int AdditionalUnitsRequired
        {
            get { return CalculateAdditionalUnits(); }
        }


        // Methods to implement the interface

        public double CalculatePriorityScore()
        {
            // Calculates the priority score using the required formula
            double score = (SeverityLevel * 20) + (PeopleAffected * 2) - (ResponseTime /5);

            if (score < 0) score = 0;
            return score;

        }

        public string DetermineResponseLevel()
        {
            double score = CalculatePriorityScore();

            if (score < 40)
                return "Routine";
            else if (score < 70)
                return "Urgent";
            else
                return "Critical";
        }

        public string CheckResourceStatus()
        {
            if (AssignedUnits >= RequiredUnits) return "Sufficient Resources";
            else return "Insufficient Resources";
        }

        public int CalculateAdditionalUnits()
        {

            if (AssignedUnits >= RequiredUnits)
                return 0;
            else
                return RequiredUnits - AssignedUnits;

        }

        // This method returns a formatted string containing all the details of the incident.
        public string GetDetails()
        {
            return $"Incident ID: {IncidentID}\n" +
                   $"Location: {Location}\n" +
                   $"Emergency Type: {EmergencyType}\n" +
                   $"People Affected: {PeopleAffected}\n" +
                   $"Severity Level: {SeverityLevel}\n" +
                   $"Response Time: {ResponseTime} minutes\n" +
                   $"Assigned Units: {AssignedUnits}\n" +
                   $"Required Units: {RequiredUnits}\n" +
                   $"Priority Score: {PriorityScore:F2}\n" +
                   $"Response Level: {ResponseLevel}\n" +
                   $"Resource Status: {ResourceStatus}\n" +
                   $"Additional Units Required: {AdditionalUnitsRequired}";
        }


    }// End class MedicalIncident

}// End namespace RapidAidEmergencyServices
