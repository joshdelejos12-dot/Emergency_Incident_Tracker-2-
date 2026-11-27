using System.Text.Json;

namespace Emergency_Incident_Tracker
{
    public partial class Form1 : Form
    {
        private List<Incident> incidents = new List<Incident>();

        private readonly string filePath =
            Path.Combine(AppContext.BaseDirectory, "incidents.json");

        public Form1()
        {
            InitializeComponent();
            LoadIncidents();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (cmbType.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an emergency type!", "Invalid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please enter the location!", "Invalid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string message;
            switch (cmbType.SelectedIndex + 1)
            {
                case 1: message = "MAY NASUSUNOG NA BAHAY!"; break;
                case 2: message = "MEDICAL EMERGENCY!"; break;
                case 3: message = "ROAD ACCIDENT!"; break;
                case 4: message = "FLOOD EMERGENCY!"; break;
                case 5: message = "SECURITY EMERGENCY!"; break;
                case 6: message = "EMERGENCY EVACUATION!"; break;
                default: message = "ELECTRICAL PROBLEM!"; break;
            }

            var incident = new Incident
            {
                Id = incidents.Count == 0 ? 1 : incidents.Max(i => i.Id) + 1,
                Type = cmbType.SelectedItem.ToString(),
                Location = txtLocation.Text.Trim(),
                ReportedAt = DateTime.Now
            };

            incidents.Add(incident);
            SaveIncidents();
            RefreshHistory();

            lblResult.Text = message + "\nOTW";
            lblResult.ForeColor = Color.Red;
            txtLocation.Clear();
        }

        private void SaveIncidents()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(filePath, JsonSerializer.Serialize(incidents, options));
        }

        private void LoadIncidents()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    incidents = JsonSerializer.Deserialize<List<Incident>>(json)
                                ?? new List<Incident>();
                }
                catch (JsonException)
                {
                    incidents = new List<Incident>();
                }
            }
            RefreshHistory();
        }

        private void RefreshHistory()
        {
            lstHistory.Items.Clear();
            foreach (var i in incidents.OrderByDescending(x => x.ReportedAt))
            {
                lstHistory.Items.Add(
                    $"#{i.Id} | {i.Type} | {i.Location} | {i.ReportedAt:MMM dd, yyyy hh:mm tt}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

    public class Incident
    {
        public int Id { get; set; }
        public string Type { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime ReportedAt { get; set; }
    }
}