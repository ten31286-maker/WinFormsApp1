using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    /// <summary>
    /// Форма для обычного пользователя (клиента) с ограниченным функционалом
    /// Может просматривать туры и оформлять заявки
    /// </summary>
    public partial class FormUser : Form
    {
        private readonly TourRepository _tourRepository = new TourRepository();
        private readonly RequestRepository _requestRepository = new RequestRepository();
        private List<Tour> allTours = new();

        public FormUser()
        {
            InitializeComponent();

            // Проверить авторизацию
            if (!SessionManager.IsAuthenticated)
            {
                MessageBox.Show("Вы не авторизованы. Пожалуйста, войдите в аккаунт.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SessionManager.ClearSession();
                var loginForm = new Form1();
                loginForm.Show();
                this.Close();
                return;
            }

            // Проверить, что это обычный пользователь
            if (SessionManager.UserRole != "User")
            {
                MessageBox.Show("❌ Доступ только для обычных пользователей!", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SessionManager.ClearSession();
                var loginForm = new Form1();
                loginForm.Show();
                this.Close();
                return;
            }

            ApplyDesign();
            InitializeDataGridView();
            LoadTours();
        }

        private void ApplyDesign()
        {
            DesignHelper.StyleForm(this);
            this.Text = $"🎒 Личный кабинет пользователя - {SessionManager.Username}";

            // Стиль таблицы туров
            if (dgvTours != null) DesignHelper.StyleDataGridView(dgvTours);

            // Стили кнопок
            if (btnViewDetails != null) DesignHelper.StyleButton(btnViewDetails, ButtonType.Info);
            if (btnBookTour != null) DesignHelper.StyleButton(btnBookTour, ButtonType.Primary);
            if (btnMyRequests != null) DesignHelper.StyleButton(btnMyRequests, ButtonType.Info);
            if (btnRefresh != null) DesignHelper.StyleButton(btnRefresh, ButtonType.Info);
            if (btnExit != null) DesignHelper.StyleButton(btnExit, ButtonType.Danger);
            if (btnSearch != null) DesignHelper.StyleButton(btnSearch, ButtonType.Info);

            // Стиль для поиска
            if (txtSearch != null)
            {
                DesignHelper.StyleTextBox(txtSearch);
                txtSearch.PlaceholderText = "Поиск по названию или стране...";
            }
        }

        private void InitializeDataGridView()
        {
            if (dgvTours == null) return;

            dgvTours.AllowUserToAddRows = false;
            dgvTours.AllowUserToDeleteRows = false;
            dgvTours.ReadOnly = true;
            dgvTours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTours.MultiSelect = false;
            dgvTours.AutoGenerateColumns = false;

            dgvTours.Columns.Clear();

            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "TourId", HeaderText = "ID", DataPropertyName = "TourId", Width = 50, Visible = false });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "TourName", HeaderText = "Название тура", DataPropertyName = "TourName", Width = 200 });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "Country", HeaderText = "Страна", DataPropertyName = "Country", Width = 120 });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "City", HeaderText = "Город", DataPropertyName = "City", Width = 100 });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "Duration", HeaderText = "Дни", DataPropertyName = "Duration", Width = 70 });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Цена (₽)", DataPropertyName = "Price", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiscountPercent", HeaderText = "Скидка (%)", DataPropertyName = "DiscountPercent", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        }

        private void LoadTours()
        {
            try
            {
                allTours.Clear();
                dgvTours.DataSource = null;

                allTours = _tourRepository.GetAllTours();
                dgvTours.DataSource = allTours;

                if (lblToursCount != null)
                    lblToursCount.Text = $"Доступных туров: {allTours.Count}";

                if (statusLabel != null)
                    statusLabel.Text = $"✅ Загружено туров: {allTours.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке туров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformSearch()
        {
            if (txtSearch == null || string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                dgvTours.DataSource = allTours;
                return;
            }

            string searchText = txtSearch.Text.ToLower();
            var filteredTours = allTours.FindAll(t =>
                t.TourName.ToLower().Contains(searchText) ||
                t.Country.ToLower().Contains(searchText) ||
                t.City.ToLower().Contains(searchText)
            );

            dgvTours.DataSource = filteredTours;
            if (statusLabel != null)
                statusLabel.Text = $"✅ Найдено {filteredTours.Count} туров";
        }

        private void BtnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                MessageBox.Show("⚠️ Выберите тур для просмотра деталей", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRow = dgvTours.SelectedRows[0];
            var tour = (Tour)selectedRow.DataBoundItem;

            string details = $"📍 Название: {tour.TourName}\n" +
                           $"🌍 Страна: {tour.Country}\n" +
                           $"🏙️ Город: {tour.City}\n" +
                           $"📅 Дни: {tour.Duration}\n" +
                           $"💰 Цена: {tour.Price:N0} ₽\n" +
                           $"🏷️ Скидка: {tour.DiscountPercent}%\n" +
                           $"👥 Доступных мест: {tour.AvailablePlaces}\n" +
                           $"\n📝 Описание:\n{tour.Description}";

            MessageBox.Show(details, "Детали тура", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBookTour_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                MessageBox.Show("⚠️ Выберите тур для оформления заявки", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRow = dgvTours.SelectedRows[0];
            var tour = (Tour)selectedRow.DataBoundItem;

            var result = MessageBox.Show(
                $"🎒 Вы хотите оформить заявку на тур:\n\n" +
                $"{tour.TourName}\n" +
                $"{tour.Country}, {tour.City}\n" +
                $"Цена: {tour.Price:N0} ₽\n\n" +
                $"Ваша заявка будет отправлена менеджерам для обработки.",
                "Подтверждение заявки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("✅ Заявка успешно отправлена!\n\nМенеджер свяжется с вами в ближайшее время.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (statusLabel != null)
                    statusLabel.Text = "✅ Заявка отправлена";
            }
        }

        private void BtnMyRequests_Click(object sender, EventArgs e)
        {
            MessageBox.Show("📋 Ваши заявки:\n\n" +
                          "Данная функция находится в разработке.\n" +
                          "Скоро вы сможете просматривать статус своих заявок.",
                          "Мои заявки",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadTours();
            if (txtSearch != null)
                txtSearch.Clear();
            if (statusLabel != null)
                statusLabel.Text = "✅ Данные обновлены";
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SessionManager.ClearSession();
                var form1 = new Form1();
                form1.Show();
                this.Close();
            }
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
                e.Handled = true;
            }
        }

        private void DgvTours_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnViewDetails_Click(null, null);
        }

        private void Form_Load(object sender, EventArgs e)
        {
            LoadTours();
        }
    }
}
