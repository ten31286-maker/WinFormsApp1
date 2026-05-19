namespace WinFormsApp1
{
    partial class FormManager
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTours;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.Button btnAddTour;
        private System.Windows.Forms.Button btnEditTour;
        private System.Windows.Forms.Button btnDeleteTour;
        private System.Windows.Forms.Button btnRefreshTours;
        private System.Windows.Forms.Button btnViewRequests;
        private System.Windows.Forms.Button btnAddRequest;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnDeleteRequest;
        private System.Windows.Forms.Button btnRefreshRequests;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblToursCount;
        private System.Windows.Forms.Label lblRequestsCount;
        private System.Windows.Forms.GroupBox gbTours;
        private System.Windows.Forms.GroupBox gbRequests;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // Основная панель
            pnlHeader = new System.Windows.Forms.Panel();
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Height = 50;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);

            lblTitle = new System.Windows.Forms.Label();
            lblTitle.Text = "👔 Личный кабинет менеджера";
            lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTitle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            pnlHeader.Controls.Add(lblTitle);

            // GroupBox для туров
            gbTours = new System.Windows.Forms.GroupBox();
            gbTours.Text = "📋 Управление турами";
            gbTours.Left = 10;
            gbTours.Top = 60;
            gbTours.Width = 580;
            gbTours.Height = 300;

            dgvTours = new System.Windows.Forms.DataGridView();
            dgvTours.Left = 5;
            dgvTours.Top = 25;
            dgvTours.Width = 570;
            dgvTours.Height = 240;
            dgvTours.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            btnAddTour = new System.Windows.Forms.Button();
            btnAddTour.Text = "➕ Добавить тур";
            btnAddTour.Left = 5;
            btnAddTour.Top = 265;
            btnAddTour.Width = 130;
            btnAddTour.Height = 30;
            btnAddTour.Click += BtnAddTour_Click;
            btnAddTour.BackColor = System.Drawing.Color.FromArgb(76, 175, 80); // #4CAF50
            btnAddTour.ForeColor = System.Drawing.Color.White;

            btnEditTour = new System.Windows.Forms.Button();
            btnEditTour.Text = "✏️ Редактировать";
            btnEditTour.Left = 145;
            btnEditTour.Top = 265;
            btnEditTour.Width = 130;
            btnEditTour.Height = 30;
            btnEditTour.Click += BtnEditTour_Click;
            btnEditTour.BackColor = System.Drawing.Color.FromArgb(255, 193, 7); // #FFC107
            btnEditTour.ForeColor = System.Drawing.Color.Black;

            btnDeleteTour = new System.Windows.Forms.Button();
            btnDeleteTour.Text = "🗑️ Удалить";
            btnDeleteTour.Left = 285;
            btnDeleteTour.Top = 265;
            btnDeleteTour.Width = 130;
            btnDeleteTour.Height = 30;
            btnDeleteTour.Click += BtnDeleteTour_Click;
            btnDeleteTour.BackColor = System.Drawing.Color.FromArgb(244, 67, 54); // #F44336
            btnDeleteTour.ForeColor = System.Drawing.Color.White;

            btnRefreshTours = new System.Windows.Forms.Button();
            btnRefreshTours.Text = "🔄 Обновить";
            btnRefreshTours.Left = 425;
            btnRefreshTours.Top = 265;
            btnRefreshTours.Width = 150;
            btnRefreshTours.Height = 30;
            btnRefreshTours.Click += BtnRefreshTours_Click;
            btnRefreshTours.BackColor = System.Drawing.Color.FromArgb(33, 150, 243); // #2196F3
            btnRefreshTours.ForeColor = System.Drawing.Color.White;

            lblToursCount = new System.Windows.Forms.Label();
            lblToursCount.Text = "Всего туров: 0";
            lblToursCount.Left = 290;
            lblToursCount.Top = 270;
            lblToursCount.Width = 280;

            gbTours.Controls.Add(dgvTours);
            gbTours.Controls.Add(btnAddTour);
            gbTours.Controls.Add(btnEditTour);
            gbTours.Controls.Add(btnDeleteTour);
            gbTours.Controls.Add(btnRefreshTours);
            gbTours.Controls.Add(lblToursCount);

            // GroupBox для заявок
            gbRequests = new System.Windows.Forms.GroupBox();
            gbRequests.Text = "📝 Управление заявками";
            gbRequests.Left = 600;
            gbRequests.Top = 60;
            gbRequests.Width = 580;
            gbRequests.Height = 300;

            dgvRequests = new System.Windows.Forms.DataGridView();
            dgvRequests.Left = 5;
            dgvRequests.Top = 25;
            dgvRequests.Width = 570;
            dgvRequests.Height = 240;
            dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            btnAddRequest = new System.Windows.Forms.Button();
            btnAddRequest.Text = "➕ Новая заявка";
            btnAddRequest.Left = 5;
            btnAddRequest.Top = 265;
            btnAddRequest.Width = 130;
            btnAddRequest.Height = 30;
            btnAddRequest.Click += BtnAddRequest_Click;

            btnUpdateStatus = new System.Windows.Forms.Button();
            btnUpdateStatus.Text = "✏️ Изменить статус";
            btnUpdateStatus.Left = 145;
            btnUpdateStatus.Top = 265;
            btnUpdateStatus.Width = 130;
            btnUpdateStatus.Height = 30;
            btnUpdateStatus.Click += BtnUpdateStatus_Click;

            btnDeleteRequest = new System.Windows.Forms.Button();
            btnDeleteRequest.Text = "🗑️ Удалить";
            btnDeleteRequest.Left = 285;
            btnDeleteRequest.Top = 265;
            btnDeleteRequest.Width = 130;
            btnDeleteRequest.Height = 30;
            btnDeleteRequest.Click += BtnDeleteRequest_Click;

            btnRefreshRequests = new System.Windows.Forms.Button();
            btnRefreshRequests.Text = "🔄 Обновить";
            btnRefreshRequests.Left = 425;
            btnRefreshRequests.Top = 265;
            btnRefreshRequests.Width = 150;
            btnRefreshRequests.Height = 30;
            btnRefreshRequests.Click += BtnRefreshRequests_Click;

            lblRequestsCount = new System.Windows.Forms.Label();
            lblRequestsCount.Text = "Всего заявок: 0";
            lblRequestsCount.Left = 290;
            lblRequestsCount.Top = 270;
            lblRequestsCount.Width = 280;

            gbRequests.Controls.Add(dgvRequests);
            gbRequests.Controls.Add(btnAddRequest);
            gbRequests.Controls.Add(btnUpdateStatus);
            gbRequests.Controls.Add(btnDeleteRequest);
            gbRequests.Controls.Add(btnRefreshRequests);
            gbRequests.Controls.Add(lblRequestsCount);

            // Кнопки внизу
            btnViewRequests = new System.Windows.Forms.Button();
            btnViewRequests.Text = "🔄 Обновить заявки";
            btnViewRequests.Left = 10;
            btnViewRequests.Top = 370;
            btnViewRequests.Width = 140;
            btnViewRequests.Height = 35;
            btnViewRequests.Click += BtnViewRequests_Click;

            btnExit = new System.Windows.Forms.Button();
            btnExit.Text = "🚪 Выход";
            btnExit.Left = 1040;
            btnExit.Top = 370;
            btnExit.Width = 140;
            btnExit.Height = 35;
            btnExit.Click += BtnExit_Click;

            // Основная форма
            this.Controls.Add(pnlHeader);
            this.Controls.Add(gbTours);
            this.Controls.Add(gbRequests);
            this.Controls.Add(btnViewRequests);
            this.Controls.Add(btnExit);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Name = "FormManager";
            this.Text = "Личный кабинет менеджера";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        }
    }
}
