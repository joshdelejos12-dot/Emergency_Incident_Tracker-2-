using Emergency_Incident_Tracker.DataService;
using Emergency_Incident_Tracker.Model;

namespace Emergency_Incident_Tracker.Service
{
    public class IncidentService
    {
        private readonly IncidentDataService _data = new IncidentDataService();
        private readonly List<Incident> _incidents;

        public IncidentService()
        {
            _incidents = _data.Load();
        }

        // Newest first
        public List<Incident> GetAll()
        {
            return _incidents.OrderByDescending(i => i.ReportedAt).ToList();
        }

        // Returns an error message, or null if the input is valid
        public string? Validate(int typeIndex, string location)
        {
            if (typeIndex < 0)
                return "Please select an emergency type!";
            if (string.IsNullOrWhiteSpace(location))
                return "Please enter the location!";
            return null;
        }

        public Incident AddIncident(string type, string location)
        {
            var incident = new Incident
            {
                Id = _incidents.Count == 0 ? 1 : _incidents.Max(i => i.Id) + 1,
                Type = type,
                Location = location.Trim(),
                ReportedAt = DateTime.Now
            };

            _incidents.Add(incident);
            _data.Save(_incidents);
            return incident;
        }

        public string GetAlertMessage(string type)
        {
            return type switch
            {
                "Fire" => "MAY NASUSUNOG NA BAHAY!",
                "Medical Emergency" => "MEDICAL EMERGENCY!",
                "Accident" => "ROAD ACCIDENT!",
                "Flood" => "FLOOD EMERGENCY!",
                "Security" => "SECURITY EMERGENCY!",
                "Emergency Evacuation" => "EMERGENCY EVACUATION!",
                "Electrical Hazard" => "ELECTRICAL PROBLEM!",
                _ => "UNKNOWN EMERGENCY!"
            };
        }
    }
}