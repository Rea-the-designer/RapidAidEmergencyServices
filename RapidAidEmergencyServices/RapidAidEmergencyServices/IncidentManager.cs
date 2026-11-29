using System;
using System.Collections;


namespace RapidAidEmergencyServices
{// Start namespace RapidAidEmergencyServices

    /// <summary>
    /// Manages all registered emergency incidents.
    /// Uses an ArrayList to store both Medical and Fire incidents polymorphically.
    /// </summary>

    public class IncidentManager
    {// Start class IncidentManager

        // ArrayList to store all incidents (as IEmergencyIncident objects)
        private ArrayList incidents;

        //Non - Default constructor initializes the ArrayList
        public IncidentManager() 
        {
            incidents = new ArrayList();
        }

        // Property to get the number of incidents
        public int IncidentCount
        {
            get { return incidents.Count; }
        }

        // Add an incident to the ArrayList
        public void AddIncident(IEmergencyIncident incident)
        {
            incidents.Add(incident);
        }

        // Check if an Incident ID already exists (uniqueness validation)
        public bool IncidentIDExists(string incidentID)
        {
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                if (inc.IncidentID.Equals(incidentID, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Find an incident by Incident ID
        public IEmergencyIncident FindIncident(string incidentID)
        {
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                if (inc.IncidentID.Equals(incidentID, StringComparison.OrdinalIgnoreCase))
                    return inc;
            }
            return null;
        }

        // Get all incidents (for display)
        public ArrayList GetAllIncidents()
        {
            return incidents;
        }

        // Update assigned units for an incident
        public bool UpdateAssignedUnits(string incidentID, int newUnits)
        {
            // Find the incident and update its assigned units
            IEmergencyIncident inc = FindIncident(incidentID);
            if (inc != null)
            {
                inc.AssignedUnits = newUnits;
                return true;
            }
            return false;
        }

        // Generate report statistics
        public int GetTotalIncidents()
        {
            return incidents.Count;
        }

        public double GetAveragePriorityScore()
        {
            if (incidents.Count == 0) return 0;
            double total = 0;
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                total += inc.PriorityScore;
            }
            return total / incidents.Count;
        }

        public double GetHighestPriorityScore()
        {
            if (incidents.Count == 0) return 0;
            double highest = double.MinValue;
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                if (inc.PriorityScore > highest)
                    highest = inc.PriorityScore;
            }
            return highest;
        }

        public double GetLowestPriorityScore()
        {
            if (incidents.Count == 0) return 0;
            double lowest = double.MaxValue;
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                if (inc.PriorityScore < lowest)
                    lowest = inc.PriorityScore;
            }
            return lowest;
        }

        public int GetRoutineCount()
        {
            int count = 0;
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                if (inc.ResponseLevel == "Routine")
                    count++;
            }
            return count;
        }

        public int GetUrgentCount()
        {
            int count = 0;
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                if (inc.ResponseLevel == "Urgent")
                    count++;
            }
            return count;
        }

        public int GetCriticalCount()
        {
            int count = 0;
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                if (inc.ResponseLevel == "Critical")
                    count++;
            }
            return count;
        }

        public int GetMedicalCount()
        {
            int count = 0;
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                if (inc.EmergencyType == "Medical")
                    count++;
            }
            return count;
        }

        public int GetFireCount()
        {
            int count = 0;
            for (int i = 0; i < incidents.Count; i++)
            {
                IEmergencyIncident inc = (IEmergencyIncident)incidents[i];
                if (inc.EmergencyType == "Fire")
                    count++;
            }
            return count;
        }

    }// End class IncidentManager

}// End namespace RapidAidEmergencyServices
