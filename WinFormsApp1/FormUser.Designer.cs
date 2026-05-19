namespace WinFormsApp1
{
    partial class FormUser
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTours;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnBookTour;
        private System.Windows.Forms.Button btnMyRequests;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblToursCount;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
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

            // Заголовок
            pnlHeader = new System.Windows.Forms.Panel();
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Height = 50;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);

            lblTitle = new System.Windows.Forms.Label();
            lblTitle.Text = "🎒 Личный кабинет пользователя";
            lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTitle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            pnlHeader.Controls.Add(lblTitle);

            // Поле поиска
            txtSearch = new System.Windows.Forms.TextBox();
            txtSearch.Left = 10;
            txtSearch.Top = 60;
            txtSearch.Width = 300;
            txtSearch.Height = 30;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10);
            txtSearch.KeyDown += TxtSearch_KeyDown;

            // Кнопка поиска
            btnSearch = new System.Windows.Forms.Button();
            btnSearch.Text = "🔍 Поиск";
            btnSearch.Left = 320;
            btnSearch.Top = 60;
            btnSearch.Width = 80;
            btnSearch.Height = 30;

            // Информация о турах
            lblToursCount = new System.Windows.Forms.Label();
            lblToursCount.Text = "Доступных туров: 0";
            lblToursCount.Left = 410;
            lblToursCount.Top = 65;
            lblToursCount.Width = 300;
            lblToursCount.Font = new System.Drawing.Font("Segoe UI", 9);

            // Таблица туров
            dgvTours = new System.Windows.Forms.DataGridView();
            dgvTours.Left = 10;
            dgvTours.Top = 100;
            dgvTours.Width = 960;
            dgvTours.Height = 400;
            dgvTours.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvTours.CellDoubleClick += DgvTours_CellDoubleClick;

            // Кнопки действий
            btnViewDetails = new System.Windows.Forms.Button();
            btnViewDetails.Text = "ℹ️ Подробнее";
            btnViewDetails.Left = 10;
            btnViewDetails.Top = 510;
            btnViewDetails.Width = 120;
            btnViewDetails.Height = 35;
            btnViewDetails.Click += BtnViewDetails_Click;

            btnBookTour = new System.Windows.Forms.Button();
            btnBookTour.Text = "✏️ Заказать тур";
            btnBookTour.Left = 140;
            btnBookTour.Top = 510;
            btnBookTour.Width = 120;
            btnBookTour.Height = 35;
            btnBookTour.Click += BtnBookTour_Click;

            btnMyRequests = new System.Windows.Forms.Button();
            btnMyRequests.Text = "📋 Мои заявки";
            btnMyRequests.Left = 270;
            btnMyRequests.Top = 510;
            btnMyRequests.Width = 120;
            btnMyRequests.Height = 35;
            btnMyRequests.Click += BtnMyRequests_Click;

            btnRefresh = new System.Windows.Forms.Button();
            btnRefresh.Text = "🔄 Обновить";
            btnRefresh.Left = 400;
            btnRefresh.Top = 510;
            btnRefresh.Width = 120;
            btnRefresh.Height = 35;
            btnRefresh.Click += BtnRefresh_Click;

            btnExit = new System.Windows.Forms.Button();
            btnExit.Text = "❌ Выход";
            btnExit.Left = 850;
            btnExit.Top = 510;
            btnExit.Width = 120;
            btnExit.Height = 35;
            btnExit.Click += BtnExit_Click;

            // Статус строка
            statusLabel = new System.Windows.Forms.Label();
            statusLabel.Text = "✅ Готово";
            statusLabel.Left = 10;
            statusLabel.Top = 555;
            statusLabel.Width = 960;
            statusLabel.Height = 20;
            statusLabel.Font = new System.Drawing.Font("Segoe UI", 9);

            // Форма
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 580);
            this.Name = "FormUser";
            this.Text = "🎒 Кабинет пользователя";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Добавить контролы на форму
            this.Controls.Add(pnlHeader);
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
            this.Controls.Add(lblToursCount);
            this.Controls.Add(dgvTours);
            this.Controls.Add(btnViewDetails);
            this.Controls.Add(btnBookTour);
            this.Controls.Add(btnMyRequests);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnExit);
            this.Controls.Add(statusLabel);
        }
    }
}
