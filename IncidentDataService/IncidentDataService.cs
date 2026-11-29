using System.Text.Json;
using Emergency_Incident_Tracker.Model;

namespace Emergency_Incident_Tracker.DataService
{
    public class IncidentDataService
    {
        private readonly string filePath =
            Path.Combine(AppContext.BaseDirectory, "incidents.json");

        public List<Incident> Load()
        {
            if (!File.Exists(filePath))
                return new List<Incident>();

            try
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<Incident>>(json)
                       ?? new List<Incident>();
            }
            catch (JsonException)
            {
                return new List<Incident>();
            }
        }

        public void Save(List<Incident> incidents)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(filePath, JsonSerializer.Serialize(incidents, options));
        }
    }
}