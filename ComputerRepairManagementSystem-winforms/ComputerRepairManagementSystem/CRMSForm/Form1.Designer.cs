#nullable disable
namespace CRMSForm
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            picLogo = new PictureBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            tabMain = new TabControl();
            tabCustomer = new TabPage();
            lblCustTicket = new Label();
            txtCustTicket = new TextBox();
            btnCustSearch = new Button();
            grpCustResult = new GroupBox();
            lblCapTicket = new Label();
            lblValTicket = new Label();
            lblCapCustomer = new Label();
            lblValCustomer = new Label();
            lblCapDevice = new Label();
            lblValDevice = new Label();
            lblCapStatus = new Label();
            lblValStatus = new Label();
            lblCapCost = new Label();
            lblValCost = new Label();
            lblCustMessage = new Label();
            tabTechnician = new TabPage();
            gridTickets = new DataGridView();
            pnlTechActions = new Panel();
            lblNewStatus = new Label();
            cmbStatus = new ComboBox();
            btnUpdate = new Button();
            btnRefresh = new Button();
            pnlTechLogin = new Panel();
            lblTechId = new Label();
            txtTechId = new TextBox();
            btnTechLogin = new Button();
            lblTechState = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            tabMain.SuspendLayout();
            tabCustomer.SuspendLayout();
            grpCustResult.SuspendLayout();
            tabTechnician.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridTickets).BeginInit();
            pnlTechActions.SuspendLayout();
            pnlTechLogin.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(31, 56, 100);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(picLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(860, 80);
            pnlHeader.TabIndex = 0;
            //
            // picLogo
            //
            picLogo.Image = Properties.Resources.computer;
            picLogo.Location = new Point(16, 8);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(64, 64);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabStop = false;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(92, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Computer Repair Management System";
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(200, 215, 240);
            lblSubtitle.Location = new Point(95, 48);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Track repairs, update statuses and view estimates";
            //
            // tabMain
            //
            tabMain.Controls.Add(tabCustomer);
            tabMain.Controls.Add(tabTechnician);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.TabIndex = 1;
            //
            // tabCustomer
            //
            tabCustomer.BackColor = Color.White;
            tabCustomer.Controls.Add(lblCustMessage);
            tabCustomer.Controls.Add(grpCustResult);
            tabCustomer.Controls.Add(btnCustSearch);
            tabCustomer.Controls.Add(txtCustTicket);
            tabCustomer.Controls.Add(lblCustTicket);
            tabCustomer.Name = "tabCustomer";
            tabCustomer.Padding = new Padding(3);
            tabCustomer.Text = "Customer Portal";
            //
            // lblCustTicket
            //
            lblCustTicket.AutoSize = true;
            lblCustTicket.Location = new Point(30, 34);
            lblCustTicket.Name = "lblCustTicket";
            lblCustTicket.Text = "Repair Ticket Number:";
            //
            // txtCustTicket
            //
            txtCustTicket.CharacterCasing = CharacterCasing.Upper;
            txtCustTicket.Location = new Point(200, 30);
            txtCustTicket.Name = "txtCustTicket";
            txtCustTicket.PlaceholderText = "e.g. REP-2026-001";
            txtCustTicket.Size = new Size(220, 25);
            txtCustTicket.TabIndex = 0;
            //
            // btnCustSearch
            //
            btnCustSearch.BackColor = Color.FromArgb(31, 56, 100);
            btnCustSearch.FlatStyle = FlatStyle.Flat;
            btnCustSearch.ForeColor = Color.White;
            btnCustSearch.Location = new Point(435, 27);
            btnCustSearch.Name = "btnCustSearch";
            btnCustSearch.Size = new Size(110, 32);
            btnCustSearch.TabIndex = 1;
            btnCustSearch.Text = "Look Up";
            btnCustSearch.UseVisualStyleBackColor = false;
            btnCustSearch.Click += btnCustSearch_Click;
            //
            // grpCustResult
            //
            grpCustResult.Controls.Add(lblValCost);
            grpCustResult.Controls.Add(lblCapCost);
            grpCustResult.Controls.Add(lblValStatus);
            grpCustResult.Controls.Add(lblCapStatus);
            grpCustResult.Controls.Add(lblValDevice);
            grpCustResult.Controls.Add(lblCapDevice);
            grpCustResult.Controls.Add(lblValCustomer);
            grpCustResult.Controls.Add(lblCapCustomer);
            grpCustResult.Controls.Add(lblValTicket);
            grpCustResult.Controls.Add(lblCapTicket);
            grpCustResult.Location = new Point(30, 110);
            grpCustResult.Name = "grpCustResult";
            grpCustResult.Size = new Size(515, 240);
            grpCustResult.TabStop = false;
            grpCustResult.Text = "Repair Details";
            //
            // lblCapTicket / lblValTicket
            //
            lblCapTicket.AutoSize = true;
            lblCapTicket.ForeColor = Color.DimGray;
            lblCapTicket.Location = new Point(20, 35);
            lblCapTicket.Name = "lblCapTicket";
            lblCapTicket.Text = "Ticket:";
            lblValTicket.AutoSize = true;
            lblValTicket.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValTicket.Location = new Point(160, 35);
            lblValTicket.Name = "lblValTicket";
            lblValTicket.Text = "-";
            //
            // lblCapCustomer / lblValCustomer
            //
            lblCapCustomer.AutoSize = true;
            lblCapCustomer.ForeColor = Color.DimGray;
            lblCapCustomer.Location = new Point(20, 75);
            lblCapCustomer.Name = "lblCapCustomer";
            lblCapCustomer.Text = "Customer:";
            lblValCustomer.AutoSize = true;
            lblValCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValCustomer.Location = new Point(160, 75);
            lblValCustomer.Name = "lblValCustomer";
            lblValCustomer.Text = "-";
            //
            // lblCapDevice / lblValDevice
            //
            lblCapDevice.AutoSize = true;
            lblCapDevice.ForeColor = Color.DimGray;
            lblCapDevice.Location = new Point(20, 115);
            lblCapDevice.Name = "lblCapDevice";
            lblCapDevice.Text = "Device:";
            lblValDevice.AutoSize = true;
            lblValDevice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValDevice.Location = new Point(160, 115);
            lblValDevice.Name = "lblValDevice";
            lblValDevice.Text = "-";
            //
            // lblCapStatus / lblValStatus
            //
            lblCapStatus.AutoSize = true;
            lblCapStatus.ForeColor = Color.DimGray;
            lblCapStatus.Location = new Point(20, 155);
            lblCapStatus.Name = "lblCapStatus";
            lblCapStatus.Text = "Repair Status:";
            lblValStatus.AutoSize = true;
            lblValStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValStatus.Location = new Point(160, 155);
            lblValStatus.Name = "lblValStatus";
            lblValStatus.Text = "-";
            //
            // lblCapCost / lblValCost
            //
            lblCapCost.AutoSize = true;
            lblCapCost.ForeColor = Color.DimGray;
            lblCapCost.Location = new Point(20, 195);
            lblCapCost.Name = "lblCapCost";
            lblCapCost.Text = "Estimated Cost:";
            lblValCost.AutoSize = true;
            lblValCost.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValCost.Location = new Point(160, 195);
            lblValCost.Name = "lblValCost";
            lblValCost.Text = "-";
            //
            // lblCustMessage
            //
            lblCustMessage.AutoSize = true;
            lblCustMessage.Location = new Point(30, 75);
            lblCustMessage.Name = "lblCustMessage";
            lblCustMessage.Text = "Enter your ticket number to see your repair status and estimate.";
            //
            // tabTechnician
            //
            tabTechnician.BackColor = Color.White;
            tabTechnician.Controls.Add(gridTickets);
            tabTechnician.Controls.Add(pnlTechActions);
            tabTechnician.Controls.Add(pnlTechLogin);
            tabTechnician.Name = "tabTechnician";
            tabTechnician.Padding = new Padding(3);
            tabTechnician.Text = "Technician Portal";
            //
            // gridTickets
            //
            gridTickets.AllowUserToAddRows = false;
            gridTickets.AllowUserToDeleteRows = false;
            gridTickets.AllowUserToResizeRows = false;
            gridTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTickets.BackgroundColor = Color.White;
            gridTickets.Dock = DockStyle.Fill;
            gridTickets.MultiSelect = false;
            gridTickets.Name = "gridTickets";
            gridTickets.ReadOnly = true;
            gridTickets.RowHeadersVisible = false;
            gridTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTickets.TabIndex = 2;
            gridTickets.SelectionChanged += gridTickets_SelectionChanged;
            //
            // pnlTechActions
            //
            pnlTechActions.Controls.Add(btnRefresh);
            pnlTechActions.Controls.Add(btnUpdate);
            pnlTechActions.Controls.Add(cmbStatus);
            pnlTechActions.Controls.Add(lblNewStatus);
            pnlTechActions.Dock = DockStyle.Bottom;
            pnlTechActions.Enabled = false;
            pnlTechActions.Name = "pnlTechActions";
            pnlTechActions.Size = new Size(846, 70);
            pnlTechActions.TabIndex = 1;
            //
            // lblNewStatus
            //
            lblNewStatus.AutoSize = true;
            lblNewStatus.Location = new Point(20, 24);
            lblNewStatus.Name = "lblNewStatus";
            lblNewStatus.Text = "Set status of selected ticket:";
            //
            // cmbStatus
            //
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Diagnosing", "In Progress", "Awaiting Parts", "Ready for Pickup" });
            cmbStatus.Location = new Point(235, 20);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(180, 25);
            cmbStatus.TabIndex = 0;
            //
            // btnUpdate
            //
            btnUpdate.BackColor = Color.FromArgb(31, 56, 100);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(430, 16);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(130, 34);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update Status";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnRefresh
            //
            btnRefresh.Location = new Point(570, 16);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 34);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            //
            // pnlTechLogin
            //
            pnlTechLogin.Controls.Add(lblTechState);
            pnlTechLogin.Controls.Add(btnTechLogin);
            pnlTechLogin.Controls.Add(txtTechId);
            pnlTechLogin.Controls.Add(lblTechId);
            pnlTechLogin.Dock = DockStyle.Top;
            pnlTechLogin.Name = "pnlTechLogin";
            pnlTechLogin.Size = new Size(846, 60);
            pnlTechLogin.TabIndex = 0;
            //
            // lblTechId
            //
            lblTechId.AutoSize = true;
            lblTechId.Location = new Point(20, 20);
            lblTechId.Name = "lblTechId";
            lblTechId.Text = "Technician ID:";
            //
            // txtTechId
            //
            txtTechId.CharacterCasing = CharacterCasing.Upper;
            txtTechId.Location = new Point(135, 16);
            txtTechId.Name = "txtTechId";
            txtTechId.PlaceholderText = "e.g. TECH101";
            txtTechId.Size = new Size(160, 25);
            txtTechId.TabIndex = 0;
            //
            // btnTechLogin
            //
            btnTechLogin.BackColor = Color.FromArgb(31, 56, 100);
            btnTechLogin.FlatStyle = FlatStyle.Flat;
            btnTechLogin.ForeColor = Color.White;
            btnTechLogin.Location = new Point(310, 13);
            btnTechLogin.Name = "btnTechLogin";
            btnTechLogin.Size = new Size(100, 32);
            btnTechLogin.TabIndex = 1;
            btnTechLogin.Text = "Log In";
            btnTechLogin.UseVisualStyleBackColor = false;
            btnTechLogin.Click += btnTechLogin_Click;
            //
            // lblTechState
            //
            lblTechState.AutoSize = true;
            lblTechState.Location = new Point(425, 20);
            lblTechState.Name = "lblTechState";
            lblTechState.Text = "Not logged in";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 560);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(700, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Computer Repair Management System";
            Load += Form1_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            tabMain.ResumeLayout(false);
            tabCustomer.ResumeLayout(false);
            tabCustomer.PerformLayout();
            grpCustResult.ResumeLayout(false);
            grpCustResult.PerformLayout();
            tabTechnician.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridTickets).EndInit();
            pnlTechActions.ResumeLayout(false);
            pnlTechActions.PerformLayout();
            pnlTechLogin.ResumeLayout(false);
            pnlTechLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private PictureBox picLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private TabControl tabMain;
        private TabPage tabCustomer;
        private Label lblCustTicket;
        private TextBox txtCustTicket;
        private Button btnCustSearch;
        private GroupBox grpCustResult;
        private Label lblCapTicket;
        private Label lblValTicket;
        private Label lblCapCustomer;
        private Label lblValCustomer;
        private Label lblCapDevice;
        private Label lblValDevice;
        private Label lblCapStatus;
        private Label lblValStatus;
        private Label lblCapCost;
        private Label lblValCost;
        private Label lblCustMessage;
        private TabPage tabTechnician;
        private DataGridView gridTickets;
        private Panel pnlTechActions;
        private Label lblNewStatus;
        private ComboBox cmbStatus;
        private Button btnUpdate;
        private Button btnRefresh;
        private Panel pnlTechLogin;
        private Label lblTechId;
        private TextBox txtTechId;
        private Button btnTechLogin;
        private Label lblTechState;
    }
}
