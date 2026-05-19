using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    /// <summary>
    /// Форма для менеджера с ограниченными функциями
    /// </summary>
    public partial class FormManager : Form
    {
        private readonly TourRepository _tourRepository = new TourRepository();
        private readonly RequestRepository _requestRepository = new RequestRepository();
        private List<Tour> allTours = new();

        public FormManager()
        {
            InitializeComponent();

            // Проверить авторизацию
            if (!SessionManager.IsAuthenticated || SessionManager.UserRole != "Manager")
            {
                MessageBox.Show("❌ Доступ только для менеджеров!", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ApplyDesign();
            InitializeDataGridView();
            LoadData();
        }

        private void BtnAddTour_Click(object sender, EventArgs e)
        {
            try
            {
                var newTour = new Tour();
                using var edit = new FormEditTour(newTour);
                if (edit.ShowDialog() == DialogResult.OK)
                {
                    // FormEditTour fills EditedTour inside the passed object
                    bool ok = _tourRepository.AddTour(
                        newTour.TourName,
                        newTour.Country,
                        newTour.City,
                        newTour.Duration,
                        newTour.Price,
                        newTour.Description ?? string.Empty,
                        newTour.IsHot,
                        newTour.DiscountPercent,
                        newTour.AvailablePlaces
                    );

                    if (ok)
                    {
                        LoadTours();
                        MessageBox.Show("Тур добавлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить тур", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при добавлении тура: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteTour_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0) { MessageBox.Show("Выберите тур для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var row = dgvTours.SelectedRows[0];
            int tourId = (int)row.Cells["TourId"].Value;
            string name = row.Cells["TourName"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Удалить тур '{name}'?", "Подтвердите", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (_tourRepository.DeleteTour(tourId)) { LoadTours(); MessageBox.Show("Тур удалён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                else MessageBox.Show("Не удалось удалить тур (возможно есть связанные заявки)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefreshTours_Click(object sender, EventArgs e)
        {
            try
            {
                LoadTours();
                if (dgvTours != null)
                {
                    dgvTours.Refresh();
                }
                MessageBox.Show("Туры обновлены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при обновлении списка туров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ApplyDesign()
        {
            // Основные стили формы
            DesignHelper.StyleForm(this);
            this.Text = $"👔 Личный кабинет менеджера - {SessionManager.Username}";
            this.ClientSize = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Стиль таблиц
            if (dgvTours != null) DesignHelper.StyleDataGridView(dgvTours);
            if (dgvRequests != null) DesignHelper.StyleDataGridView(dgvRequests);

            // Стили кнопок
            if (btnEditTour != null) DesignHelper.StyleButton(btnEditTour, ButtonType.Warning);
            if (btnViewRequests != null) DesignHelper.StyleButton(btnViewRequests, ButtonType.Primary);
            if (btnUpdateStatus != null) DesignHelper.StyleButton(btnUpdateStatus, ButtonType.Info);
            if (btnExit != null) DesignHelper.StyleButton(btnExit, ButtonType.Danger);
        }

        private void InitializeDataGridView()
        {
            // Туры
            if (dgvTours != null)
            {
                dgvTours.AllowUserToAddRows = false;
                dgvTours.ReadOnly = true;
                dgvTours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvTours.AutoGenerateColumns = false;

                dgvTours.Columns.Clear();
                dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "TourId", HeaderText = "ID", DataPropertyName = "TourId", Width = 50, Visible = false });
                dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "TourName", HeaderText = "Название тура", DataPropertyName = "TourName", Width = 200 });
                dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "Country", HeaderText = "Страна", DataPropertyName = "Country", Width = 100 });
                dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "City", HeaderText = "Город", DataPropertyName = "City", Width = 100 });
                dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Цена (₽)", DataPropertyName = "Price", Width = 100 });
                dgvTours.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiscountPercent", HeaderText = "Скидка (%)", DataPropertyName = "DiscountPercent", Width = 80 });
            }

            // Заявки
            if (dgvRequests != null)
            {
                dgvRequests.AllowUserToAddRows = false;
                dgvRequests.ReadOnly = true;
                dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvRequests.AutoGenerateColumns = false;

                dgvRequests.Columns.Clear();
                dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { Name = "RequestId", HeaderText = "ID", DataPropertyName = "RequestId", Width = 50, Visible = false });
                dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { Name = "ClientId", HeaderText = "Клиент ID", DataPropertyName = "ClientId", Width = 70 });
                dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { Name = "TourId", HeaderText = "Тур ID", DataPropertyName = "TourId", Width = 70 });
                dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { Name = "RequestDate", HeaderText = "Дата заявки", DataPropertyName = "RequestDate", Width = 120 });
                dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Статус", DataPropertyName = "Status", Width = 120 });
                dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { Name = "TotalPrice", HeaderText = "Цена (₽)", DataPropertyName = "TotalPrice", Width = 100 });
            }
        }

        private void LoadData()
        {
            LoadTours();
            LoadRequests();
        }

        private void LoadTours()
        {
            try
            {
                allTours = _tourRepository.GetAllTours();
                if (dgvTours != null)
                {
                    dgvTours.DataSource = allTours;
                }
                if (lblToursCount != null)
                    lblToursCount.Text = $"Всего туров: {allTours.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке туров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRequests()
        {
            try
            {
                var requests = _requestRepository.GetAllRequests();
                if (dgvRequests != null)
                {
                    dgvRequests.DataSource = requests;
                }
                if (lblRequestsCount != null)
                    lblRequestsCount.Text = $"Всего заявок: {requests.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке заявок: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditTour_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTours.SelectedRows.Count == 0)
                {
                    MessageBox.Show("⚠️ Выберите тур для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var selectedRow = dgvTours.SelectedRows[0];
                // Попробуем получить объект Tour из DataBoundItem
                Tour? tour = selectedRow.DataBoundItem as Tour;
                if (tour == null)
                {
                    // Попробуем получить ID и загрузить из репозитория
                    if (selectedRow.Cells["TourId"].Value == null)
                    {
                        MessageBox.Show("Не удалось получить выбранный тур", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int tourId = Convert.ToInt32(selectedRow.Cells["TourId"].Value);
                    tour = _tourRepository.GetTourById(tourId);
                    if (tour == null)
                    {
                        MessageBox.Show("Не удалось загрузить данные тура из базы", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Открываем модальное окно редактирования, передаём объект (будет изменён)
                var editTour = new Tour
                {
                    TourId = tour.TourId,
                    TourName = tour.TourName,
                    Country = tour.Country,
                    City = tour.City,
                    Duration = tour.Duration,
                    Price = tour.Price,
                    Description = tour.Description,
                    IsHot = tour.IsHot,
                    DiscountPercent = tour.DiscountPercent,
                    AvailablePlaces = tour.AvailablePlaces
                };

                using var form = new FormEditTour(editTour);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // После закрытия editTour содержит новые значения
                    bool ok = _tourRepository.UpdateTour(
                        editTour.TourId,
                        editTour.TourName,
                        editTour.Country,
                        editTour.City,
                        editTour.Duration,
                        editTour.Price,
                        editTour.Description ?? string.Empty,
                        editTour.IsHot,
                        editTour.DiscountPercent,
                        editTour.AvailablePlaces
                    );

                    if (ok)
                    {
                        LoadTours();
                        MessageBox.Show("Изменения сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить изменения тура", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при редактировании тура: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewRequests_Click(object sender, EventArgs e)
        {
            LoadRequests();
            MessageBox.Show("✅ Заявки обновлены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAddRequest_Click(object sender, EventArgs e)
        {
            // Попробуем открыть RequestsForm для добавления
            using var f = new RequestsForm();
            f.ShowDialog();
            LoadRequests();
        }

        private void BtnDeleteRequest_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0) { MessageBox.Show("Выберите заявку для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var row = dgvRequests.SelectedRows[0];
            int reqId = Convert.ToInt32(row.Cells["RequestId"].Value);
            if (MessageBox.Show($"Удалить заявку #{reqId}?", "Подтвердите", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // нет метода DeleteRequest, используем UpdateRequestStatus -> Отменена
                if (_requestRepository.UpdateRequestStatus(reqId, "Отменена")) { LoadRequests(); MessageBox.Show("Заявка отменена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                else MessageBox.Show("Не удалось удалить/отменить заявку", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefreshRequests_Click(object sender, EventArgs e)
        {
            LoadRequests();
            MessageBox.Show("Заявки обновлены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("⚠️ Выберите заявку для изменения статуса", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRow = dgvRequests.SelectedRows[0];
            int requestId = (int)selectedRow.Cells["RequestId"].Value;
            string currentStatus = selectedRow.Cells["Status"].Value.ToString();

            // Диалог для выбора нового статуса
            var statusOptions = new[] { "Оформляется", "Подтверждена", "Отменена", "Завершена" };
            var form = new FormSelectStatus();
            form.SetOptions(statusOptions, currentStatus);

            if (form.ShowDialog() == DialogResult.OK)
            {
                string newStatus = form.SelectedStatus;
                if (_requestRepository.UpdateRequestStatus(requestId, newStatus))
                {
                    MessageBox.Show($"✅ Статус заявки обновлен на '{newStatus}'", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRequests();
                }
                else
                {
                    MessageBox.Show("❌ Ошибка при обновлении статуса", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
    }

    /// <summary>
    /// Диалог для выбора статуса
    /// </summary>
    public partial class FormSelectStatus : Form
    {
        public string SelectedStatus { get; private set; } = "";
        private ComboBox cmbStatus;

        public FormSelectStatus()
        {
            InitializeComponent();
        }

        public void SetOptions(string[] options, string currentStatus)
        {
            cmbStatus.Items.AddRange(options);
            cmbStatus.SelectedItem = currentStatus;
        }

        private void InitializeComponent()
        {
            this.Text = "Выберите новый статус";
            this.Width = 350;
            this.Height = 150;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var label = new Label { Text = "Выберите статус:", Left = 10, Top = 10, Width = 300 };
            cmbStatus = new ComboBox { Left = 10, Top = 35, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            var btnOk = new Button { Text = "✅ OK", Left = 60, Top = 70, Width = 100, Height = 35, DialogResult = DialogResult.OK };
            var btnCancel = new Button { Text = "❌ Отмена", Left = 180, Top = 70, Width = 100, Height = 35, DialogResult = DialogResult.Cancel };

            this.Controls.Add(label);
            this.Controls.Add(cmbStatus);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            cmbStatus.Focus();
        }

        private void FormSelectStatus_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                SelectedStatus = cmbStatus.SelectedItem?.ToString() ?? "";
                if (string.IsNullOrEmpty(SelectedStatus))
                {
                    e.Cancel = true;
                    MessageBox.Show("Пожалуйста, выберите статус", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
