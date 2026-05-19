namespace WinFormsApp1
{
    partial class Form2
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
            lblTitle = new Label();
            dgvTours = new DataGridView();
            // input controls
            txtTourName = new TextBox();
            txtCountry = new TextBox();
            txtCity = new TextBox();
            numDuration = new NumericUpDown();
            numPrice = new NumericUpDown();
            btnAddTour = new Button();
            btnEditTour = new Button();
            btnDeleteTour = new Button();
            btnRefresh = new Button();
            btnHome = new Button();
            // missing controls - instantiate
            pnlTopMenu = new Panel();
            pnlSearchPanel = new Panel();
            pnlStats = new Panel();
            pnlStat1 = new Panel();
            pnlStat2 = new Panel();
            pnlStat3 = new Panel();
            pnlStat4 = new Panel();
            lblStat1Title = new Label();
            lblStat1Value = new Label();
            lblStat2Title = new Label();
            lblStat2Value = new Label();
            lblStat3Title = new Label();
            lblStat3Value = new Label();
            lblStat4Title = new Label();
            lblStat4Value = new Label();
            txtSearch = new TextBox();
            dgvRequests = new DataGridView();
            dgvClients = new DataGridView();
            pnlBottom = new Panel();
            btnReports = new Button();
            btnExit = new Button();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            pnlTopMenu.SuspendLayout();
            pnlSearchPanel.SuspendLayout();
            pnlStats.SuspendLayout();
            pnlStat1.SuspendLayout();
            pnlStat2.SuspendLayout();
            pnlStat3.SuspendLayout();
            pnlStat4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            pnlBottom.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // Set up simplified layout: tours grid, inputs and bottom buttons
            dgvTours.Left = 10;
            dgvTours.Top = 10;
            dgvTours.Width = 760;
            dgvTours.Height = 480;
            dgvTours.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // inputs
            txtTourName.Left = 780; txtTourName.Top = 10; txtTourName.Width = 380; txtTourName.PlaceholderText = "Название";
            txtCountry.Left = 780; txtCountry.Top = 50; txtCountry.Width = 180; txtCountry.PlaceholderText = "Страна";
            txtCity.Left = 980; txtCity.Top = 50; txtCity.Width = 180; txtCity.PlaceholderText = "Город";
            numDuration.Left = 780; numDuration.Top = 90; numDuration.Width = 180; numDuration.Minimum = 1; numDuration.Maximum = 365; numDuration.Value = 7;
            numPrice.Left = 980; numPrice.Top = 90; numPrice.Width = 180; numPrice.Minimum = 0; numPrice.Maximum = 10000000;

            btnAddTour.Left = 10; btnAddTour.Top = 500; btnAddTour.Width = 140; btnAddTour.Text = "➕ Добавить"; btnAddTour.Click += BtnAddTour_Click;
            btnEditTour.Left = 160; btnEditTour.Top = 500; btnEditTour.Width = 140; btnEditTour.Text = "✏️ Изменить"; btnEditTour.Click += BtnEditTour_Click;
            btnDeleteTour.Left = 310; btnDeleteTour.Top = 500; btnDeleteTour.Width = 140; btnDeleteTour.Text = "🗑️ Удалить"; btnDeleteTour.Click += BtnDeleteTour_Click;
            btnRefresh.Left = 460; btnRefresh.Top = 500; btnRefresh.Width = 140; btnRefresh.Text = "🔄 Обновить"; btnRefresh.Click += BtnRefresh_Click;
            btnHome.Left = 610; btnHome.Top = 500; btnHome.Width = 160; btnHome.Text = "🏠 На главную"; btnHome.Click += (s,e) => { this.Close(); };
            // 
            // pnlSearchPanel
            // 
            pnlSearchPanel.BackColor = Color.FromArgb(245, 245, 245);
            pnlSearchPanel.Controls.Add(txtSearch);
            pnlSearchPanel.Dock = DockStyle.Top;
            pnlSearchPanel.Location = new Point(0, 180);
            pnlSearchPanel.Margin = new Padding(6);
            pnlSearchPanel.Name = "pnlSearchPanel";
            pnlSearchPanel.Padding = new Padding(20, 10, 20, 10);
            pnlSearchPanel.Size = new Size(1200, 80);
            pnlSearchPanel.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(20, 10);
            txtSearch.Margin = new Padding(6);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(1160, 60);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            txtSearch.KeyDown += TxtSearch_KeyDown;
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.FromArgb(245, 245, 245);
            pnlStats.Controls.Add(pnlStat1);
            pnlStats.Controls.Add(pnlStat2);
            pnlStats.Controls.Add(pnlStat3);
            pnlStats.Controls.Add(pnlStat4);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 0);
            pnlStats.Margin = new Padding(6);
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new Padding(20, 12, 20, 12);
            pnlStats.Size = new Size(1200, 180);
            pnlStats.TabIndex = 1;
            // 
            // pnlStat1
            // 
            pnlStat1.BackColor = Color.White;
            pnlStat1.Controls.Add(lblStat1Title);
            pnlStat1.Controls.Add(lblStat1Value);
            pnlStat1.Location = new Point(37, 21);
            pnlStat1.Margin = new Padding(6);
            pnlStat1.Name = "pnlStat1";
            pnlStat1.Size = new Size(334, 213);
            pnlStat1.TabIndex = 0;
            // 
            // lblStat1Title
            // 
            lblStat1Title.AutoSize = true;
            lblStat1Title.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStat1Title.ForeColor = Color.FromArgb(44, 62, 80);
            lblStat1Title.Location = new Point(19, 21);
            lblStat1Title.Margin = new Padding(6, 0, 6, 0);
            lblStat1Title.Name = "lblStat1Title";
            lblStat1Title.Size = new Size(195, 32);
            lblStat1Title.TabIndex = 0;
            lblStat1Title.Text = "🏝️ Всего туров";
            // 
            // lblStat1Value
            // 
            lblStat1Value.AutoSize = true;
            lblStat1Value.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblStat1Value.ForeColor = Color.FromArgb(52, 152, 219);
            lblStat1Value.Location = new Point(19, 75);
            lblStat1Value.Margin = new Padding(6, 0, 6, 0);
            lblStat1Value.Name = "lblStat1Value";
            lblStat1Value.Size = new Size(50, 59);
            lblStat1Value.TabIndex = 1;
            lblStat1Value.Text = "0";
            // 
            // pnlStat2
            // 
            pnlStat2.BackColor = Color.White;
            pnlStat2.Controls.Add(lblStat2Title);
            pnlStat2.Controls.Add(lblStat2Value);
            pnlStat2.Location = new Point(390, 21);
            pnlStat2.Margin = new Padding(6);
            pnlStat2.Name = "pnlStat2";
            pnlStat2.Size = new Size(334, 213);
            pnlStat2.TabIndex = 1;
            // 
            // lblStat2Title
            // 
            lblStat2Title.AutoSize = true;
            lblStat2Title.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStat2Title.ForeColor = Color.FromArgb(44, 62, 80);
            lblStat2Title.Location = new Point(19, 21);
            lblStat2Title.Margin = new Padding(6, 0, 6, 0);
            lblStat2Title.Name = "lblStat2Title";
            lblStat2Title.Size = new Size(124, 32);
            lblStat2Title.TabIndex = 0;
            lblStat2Title.Text = "🌍 Стран";
            // 
            // lblStat2Value
            // 
            lblStat2Value.AutoSize = true;
            lblStat2Value.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblStat2Value.ForeColor = Color.FromArgb(231, 76, 60);
            lblStat2Value.Location = new Point(19, 75);
            lblStat2Value.Margin = new Padding(6, 0, 6, 0);
            lblStat2Value.Name = "lblStat2Value";
            lblStat2Value.Size = new Size(50, 59);
            lblStat2Value.TabIndex = 1;
            lblStat2Value.Text = "0";
            // 
            // pnlStat3
            // 
            pnlStat3.BackColor = Color.White;
            pnlStat3.Controls.Add(lblStat3Title);
            pnlStat3.Controls.Add(lblStat3Value);
            pnlStat3.Location = new Point(743, 21);
            pnlStat3.Margin = new Padding(6);
            pnlStat3.Name = "pnlStat3";
            pnlStat3.Size = new Size(334, 213);
            pnlStat3.TabIndex = 2;
            // 
            // lblStat3Title
            // 
            lblStat3Title.AutoSize = true;
            lblStat3Title.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStat3Title.ForeColor = Color.FromArgb(44, 62, 80);
            lblStat3Title.Location = new Point(19, 21);
            lblStat3Title.Margin = new Padding(6, 0, 6, 0);
            lblStat3Title.Name = "lblStat3Title";
            lblStat3Title.Size = new Size(199, 32);
            lblStat3Title.TabIndex = 0;
            lblStat3Title.Text = "📅 Сумма дней";
            // 
            // lblStat3Value
            // 
            lblStat3Value.AutoSize = true;
            lblStat3Value.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblStat3Value.ForeColor = Color.FromArgb(39, 174, 96);
            lblStat3Value.Location = new Point(19, 75);
            lblStat3Value.Margin = new Padding(6, 0, 6, 0);
            lblStat3Value.Name = "lblStat3Value";
            lblStat3Value.Size = new Size(50, 59);
            lblStat3Value.TabIndex = 1;
            lblStat3Value.Text = "0";
            // 
            // pnlStat4
            // 
            pnlStat4.BackColor = Color.White;
            pnlStat4.Controls.Add(lblStat4Title);
            pnlStat4.Controls.Add(lblStat4Value);
            pnlStat4.Location = new Point(1096, 21);
            pnlStat4.Margin = new Padding(6);
            pnlStat4.Name = "pnlStat4";
            pnlStat4.Size = new Size(334, 213);
            pnlStat4.TabIndex = 3;
            // 
            // lblStat4Title
            // 
            lblStat4Title.AutoSize = true;
            lblStat4Title.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStat4Title.ForeColor = Color.FromArgb(44, 62, 80);
            lblStat4Title.Location = new Point(19, 21);
            lblStat4Title.Margin = new Padding(6, 0, 6, 0);
            lblStat4Title.Name = "lblStat4Title";
            lblStat4Title.Size = new Size(185, 32);
            lblStat4Title.TabIndex = 0;
            lblStat4Title.Text = "💰 Сумма цен";
            // 
            // lblStat4Value
            // 
            lblStat4Value.AutoSize = true;
            lblStat4Value.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblStat4Value.ForeColor = Color.FromArgb(26, 188, 156);
            lblStat4Value.Location = new Point(19, 75);
            lblStat4Value.Margin = new Padding(6, 0, 6, 0);
            lblStat4Value.Name = "lblStat4Value";
            lblStat4Value.Size = new Size(88, 59);
            lblStat4Value.TabIndex = 1;
            lblStat4Value.Text = "0 ₽";
            // 
            // dgvTours
            // 
            dgvTours.AllowUserToAddRows = false;
            dgvTours.AllowUserToDeleteRows = false;
            dgvTours.BackgroundColor = Color.FromArgb(245, 245, 245);
            dgvTours.ColumnHeadersHeight = 46;
            dgvTours.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvTours.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvTours.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTours.RowHeadersVisible = false;
            dgvTours.Dock = DockStyle.Left;
            dgvTours.GridColor = Color.FromArgb(189, 195, 199);
            dgvTours.Location = new Point(0, 260);
            dgvTours.Margin = new Padding(6);
            dgvTours.Name = "dgvTours";
            dgvTours.ReadOnly = true;
            dgvTours.RowHeadersWidth = 50;
            dgvTours.Size = new Size(760, 640);
            dgvTours.TabIndex = 0;
            dgvTours.CellDoubleClick += DgvTours_CellDoubleClick;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.BackgroundColor = Color.FromArgb(255, 255, 255);
            dgvRequests.ColumnHeadersHeight = 42;
            dgvRequests.Dock = DockStyle.Bottom;
            dgvRequests.GridColor = Color.FromArgb(189, 195, 199);
            dgvRequests.Location = new Point(0, 700);
            dgvRequests.Margin = new Padding(6);
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersWidth = 50;
            dgvRequests.Size = new Size(1200, 200);
            dgvRequests.TabIndex = 2;
            // 
            // dgvClients
            // 
            dgvClients.AllowUserToAddRows = false;
            dgvClients.AllowUserToDeleteRows = false;
            dgvClients.BackgroundColor = Color.FromArgb(255, 255, 255);
            dgvClients.ColumnHeadersHeight = 42;
            dgvClients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvClients.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClients.RowHeadersVisible = false;
            dgvClients.Dock = DockStyle.Right;
            dgvClients.GridColor = Color.FromArgb(189, 195, 199);
            dgvClients.Location = new Point(760, 260);
            dgvClients.Margin = new Padding(6);
            dgvClients.Name = "dgvClients";
            dgvClients.ReadOnly = true;
            dgvClients.RowHeadersWidth = 50;
            dgvClients.Size = new Size(440, 640);
            dgvClients.TabIndex = 1;
            dgvClients.CellDoubleClick += DgvClients_CellDoubleClick;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.White;
            pnlBottom.Controls.Add(btnReports);
            pnlBottom.Controls.Add(btnExit);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 900 - 60);
            pnlBottom.Margin = new Padding(6);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(20, 12, 20, 12);
            pnlBottom.Size = new Size(1200, 60);
            pnlBottom.TabIndex = 4;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(880, 10);
            btnReports.Margin = new Padding(6);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(100, 40);
            btnReports.TabIndex = 0;
            btnReports.Text = "📊 Отчеты";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += BtnReports_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(1000, 10);
            btnExit.Margin = new Padding(6);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 40);
            btnExit.TabIndex = 1;
            btnExit.Text = "❌ Выход";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += BtnExit_Click;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(32, 32);
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip.Dock = DockStyle.Bottom;
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(2, 0, 26, 0);
            statusStrip.Size = new Size(1200, 22);
            statusStrip.TabIndex = 5;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(90, 32);
            statusLabel.Text = "Готово";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(1200, 900);
            Controls.Add(pnlTopMenu);
            Controls.Add(pnlSearchPanel);
            Controls.Add(pnlStats);
            // порядок важных контролов: dgvTours слева, dgvClients справа, dgvRequests снизу
            Controls.Add(pnlBottom);
            Controls.Add(statusStrip);
            Margin = new Padding(6);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Load += Form2_Load;
            pnlTopMenu.ResumeLayout(false);
            pnlTopMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTours).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();

            this.Controls.Add(dgvTours);
            this.Controls.Add(txtTourName);
            this.Controls.Add(txtCountry);
            this.Controls.Add(txtCity);
            this.Controls.Add(numDuration);
            this.Controls.Add(numPrice);
            this.Controls.Add(btnAddTour);
            this.Controls.Add(btnEditTour);
            this.Controls.Add(btnDeleteTour);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnHome);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private DataGridView dgvTours;
        private TextBox txtTourName;
        private TextBox txtCountry;
        private TextBox txtCity;
        private NumericUpDown numDuration;
        private NumericUpDown numPrice;
        private Panel pnlTopMenu;
        private Panel pnlSearchPanel;
        private Panel pnlStats;
        private Panel pnlStat1;
        private Panel pnlStat2;
        private Panel pnlStat3;
        private Panel pnlStat4;
        private Label lblStat1Title;
        private Label lblStat1Value;
        private Label lblStat2Title;
        private Label lblStat2Value;
        private Label lblStat3Title;
        private Label lblStat3Value;
        private Label lblStat4Title;
        private Label lblStat4Value;
        private TextBox txtSearch;
        private DataGridView dgvRequests;
        private DataGridView dgvClients;
        private Panel pnlBottom;
        private Button btnReports;
        private Button btnExit;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Button btnAddTour;
        private Button btnEditTour;
        private Button btnDeleteTour;
        private Button btnRefresh;
        private Button btnHome;
    }
}
