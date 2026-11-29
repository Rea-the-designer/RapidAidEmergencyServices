using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RapidAidEmergencyServices
{// Start namespace RapidAidEmergencyServices

    /// <summary>
    /// The IEmergencyIncident interface defines the common properties and methods
    /// that every type of emergency incident must have. 
    /// This allows us to store both Medical and Fire incidents in the same list (Polymorphism).
    /// </summary>

    public interface IEmergencyIncident
    {// Start inferface IEmergencyIncident

        //Properties that every emergency incident must have
        string IncidentID { get; set; }

        string EmergencyType { get; }

        string Location { get; set; }

        int PeopleAffected { get; set; }

        int SeverityLevel { get; set; }

        // FIXED: Changed 'RespondTime' to 'ResponseTime' to match your classes
        double ResponseTime { get; set; }

        int AssignedUnits { get; set; }

        int RequiredUnits { get; }

        double PriorityScore { get; }

        string ResponseLevel { get; }

        string ResourceStatus { get; }

        int AdditionalUnitsRequired { get; }

        // These methods must be implemented by any class that inherits from this interface.
        double CalculatePriorityScore();

        string DetermineResponseLevel();

        string CheckResourceStatus();

        int CalculateAdditionalUnits();

        string GetDetails();

    }// End interface IEmergencyIncident

}// End namespace RapidAidEmergencyServices
