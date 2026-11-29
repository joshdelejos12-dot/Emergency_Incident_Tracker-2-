using Emergency_Incident_Tracker.Service;

namespace Emergency_Incident_Tracker
{
    public partial class Form1 : Form
    {
        private readonly IncidentService _service = new IncidentService();

        public Form1()
        {
            InitializeComponent();
            RefreshHistory();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            string? error = _service.Validate(cmbType.SelectedIndex, txtLocation.Text);
            if (error != null)
            {
                MessageBox.Show(error, "Invalid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string type = cmbType.SelectedItem!.ToString()!;
            _service.AddIncident(type, txtLocation.Text);

            lblResult.Text = _service.GetAlertMessage(type) + "\nOTW";
            lblResult.ForeColor = Color.Red;
            txtLocation.Clear();

            RefreshHistory();
        }

        private void RefreshHistory()
        {
            lstHistory.Items.Clear();
            foreach (var i in _service.GetAll())
            {
                lstHistory.Items.Add(
                    $"#{i.Id} | {i.Type} | {i.Location} | {i.ReportedAt:MMM dd, yyyy hh:mm tt}");
            }
        }
        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}