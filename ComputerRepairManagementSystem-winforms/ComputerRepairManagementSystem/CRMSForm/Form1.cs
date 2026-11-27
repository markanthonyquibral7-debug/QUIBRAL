#nullable disable
using ComputerRepairManagementSystem;

namespace CRMSForm
{
    public partial class Form1 : Form
    {
        private readonly Database _db = new Database();
        private string _loggedInTech;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _db.Initialize();
            }
            catch (Exception ex)
            {
                tabMain.Enabled = false;
                MessageBox.Show(
                    "Could not connect to MySQL:\n" + ex.Message +
                    "\n\nMake sure MySQL is running (default port 3307) and, if needed, set the CRMS_DB " +
                    "environment variable, e.g.\nServer=localhost;Port=3307;User ID=root;Password=yourpassword;",
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            AcceptButton = btnCustSearch;
            ClearCustomerResult();
        }

        // ---------------- Customer portal ----------------

        private void btnCustSearch_Click(object sender, EventArgs e)
        {
            string number = txtCustTicket.Text.Trim();
            if (number.Length == 0)
            {
                ShowCustomerMessage("Please enter your repair ticket number.", true);
                return;
            }

            try
            {
                RepairTicket ticket = _db.GetTicket(number);
                if (ticket == null)
                {
                    ClearCustomerResult();
                    ShowCustomerMessage("Ticket number not found.", true);
                    return;
                }

                lblValTicket.Text = ticket.TicketNumber;
                lblValCustomer.Text = ticket.CustomerName;
                lblValDevice.Text = ticket.DeviceModel;
                lblValStatus.Text = ticket.Status;
                lblValStatus.ForeColor = StatusColor(ticket.Status);
                lblValCost.Text = ticket.EstimatedCost.ToString("C2");
                ShowCustomerMessage("Welcome, " + ticket.CustomerName + "!", false);
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void ClearCustomerResult()
        {
            lblValTicket.Text = lblValCustomer.Text = lblValDevice.Text = lblValStatus.Text = lblValCost.Text = "-";
            lblValStatus.ForeColor = SystemColors.ControlText;
        }

        private void ShowCustomerMessage(string text, bool error)
        {
            lblCustMessage.Text = text;
            lblCustMessage.ForeColor = error ? Color.Firebrick : Color.FromArgb(31, 56, 100);
        }

        // ---------------- Technician portal ----------------

        private void btnTechLogin_Click(object sender, EventArgs e)
        {
            string id = txtTechId.Text.Trim();
            try
            {
                if (id.Length == 0 || !_db.TechnicianExists(id))
                {
                    _loggedInTech = null;
                    pnlTechActions.Enabled = false;
                    gridTickets.DataSource = null;
                    lblTechState.Text = "Invalid Technician ID.";
                    lblTechState.ForeColor = Color.Firebrick;
                    return;
                }

                _loggedInTech = id;
                lblTechState.Text = "Logged in as " + id;
                lblTechState.ForeColor = Color.SeaGreen;
                pnlTechActions.Enabled = true;
                LoadTickets(null);
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void LoadTickets(string reselectTicket)
        {
            gridTickets.DataSource = _db.GetAllTickets();

            gridTickets.Columns["TicketNumber"].HeaderText = "Ticket";
            gridTickets.Columns["CustomerName"].HeaderText = "Customer";
            gridTickets.Columns["DeviceModel"].HeaderText = "Device";
            gridTickets.Columns["Status"].HeaderText = "Status";
            gridTickets.Columns["EstimatedCost"].HeaderText = "Estimated Cost";
            gridTickets.Columns["EstimatedCost"].DefaultCellStyle.Format = "C2";

            gridTickets.ClearSelection();
            foreach (DataGridViewRow row in gridTickets.Rows)
            {
                if (reselectTicket == null || (row.DataBoundItem as RepairTicket)?.TicketNumber == reselectTicket)
                {
                    row.Selected = true;
                    gridTickets.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private RepairTicket SelectedTicket()
        {
            if (gridTickets.SelectedRows.Count == 0)
            {
                return null;
            }
            return gridTickets.SelectedRows[0].DataBoundItem as RepairTicket;
        }

        private void gridTickets_SelectionChanged(object sender, EventArgs e)
        {
            RepairTicket ticket = SelectedTicket();
            if (ticket != null)
            {
                int idx = cmbStatus.Items.IndexOf(ticket.Status);
                cmbStatus.SelectedIndex = idx; // -1 clears the selection if the status is unknown
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            RepairTicket ticket = SelectedTicket();
            if (ticket == null)
            {
                MessageBox.Show("Select a ticket in the list first.", "No ticket selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Choose a new status.", "No status selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string newStatus = cmbStatus.SelectedItem.ToString();
                _db.UpdateStatus(ticket.TicketNumber, newStatus, _loggedInTech);
                LoadTickets(ticket.TicketNumber);
                lblTechState.Text = "Logged in as " + _loggedInTech + " - " + ticket.TicketNumber +
                                    " updated to " + newStatus;
                lblTechState.ForeColor = Color.SeaGreen;
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadTickets(SelectedTicket()?.TicketNumber);
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
        }

        // ---------------- Helpers ----------------

        private static Color StatusColor(string status)
        {
            switch (status)
            {
                case "Ready for Pickup": return Color.SeaGreen;
                case "Awaiting Parts": return Color.DarkOrange;
                case "In Progress": return Color.SteelBlue;
                default: return Color.DimGray;
            }
        }

        private static void ShowDbError(Exception ex)
        {
            MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
