using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        private readonly TourRepository _tourRepository = new TourRepository();
        private List<Tour> allTours = new();
        // added repositories and state used across the form
        private readonly ClientRepository _clientRepository = new ClientRepository();
        private readonly RequestRepository _requestRepository = new RequestRepository();
        private List<Client> allClients = new List<Client>();

        private enum ActiveTable { Tours, Clients, Requests }
        private ActiveTable currentActiveTable = ActiveTable.Tours;

        public Form2()
        {
            InitializeComponent();

            // Проверить авторизацию
            if (!SessionManager.IsAuthenticated)
            {
                MessageBox.Show("Вы не авторизованы. Пожалуйста, войдите в аккаунт.", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Вернуть на форму входа
                var loginForm = new Form1();
                loginForm.Show();
                this.Close();
                return;
            }


            // Проверить, что это администратор
            if (SessionManager.UserRole != "Admin")
            {
                MessageBox.Show("❌ Доступ только для администраторов!", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Вернуть на форму входа
                SessionManager.ClearSession();
                var loginForm = new Form1();
                loginForm.Show();
                this.Close();
                return;
            }

            ApplyDesign();
            InitializeDataGridView();
            // Инициализируем данные
            LoadTours();
        }

        private void ApplyDesign()
        {
            // Основные стили формы
            DesignHelper.StyleForm(this);
            this.Text = "🏝️ Турагентство - Главная";
            this.ClientSize = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Стиль DataGridView
            DesignHelper.StyleDataGridView(dgvTours);

            // Стили кнопок
            DesignHelper.StyleButton(btnAddTour, ButtonType.Success);
            DesignHelper.StyleButton(btnEditTour, ButtonType.Warning);
            DesignHelper.StyleButton(btnDeleteTour, ButtonType.Danger);
            DesignHelper.StyleButton(btnRefresh, ButtonType.Info);
            DesignHelper.StyleButton(btnHome, ButtonType.Primary);
        }

        private void InitializeDataGridView()
        {
            dgvTours.AllowUserToAddRows = false;
            dgvTours.AllowUserToDeleteRows = false;
            dgvTours.ReadOnly = true;
            dgvTours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTours.MultiSelect = false;
            dgvTours.AutoGenerateColumns = false;

            // Очистить существующие столбцы
            dgvTours.Columns.Clear();

            // Добавить столбцы
            dgvTours.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                Name = "TourId",
                HeaderText = "ID",
                DataPropertyName = "TourId",
                Width = 60,
                Visible = true
            });

            dgvTours.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                Name = "TourName",
                HeaderText = "Название тура",
                DataPropertyName = "TourName",
                Width = 250
            });

            dgvTours.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                Name = "Country",
                HeaderText = "Страна",
                DataPropertyName = "Country",
                Width = 120
            });

            dgvTours.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                Name = "City",
                HeaderText = "Город",
                DataPropertyName = "City",
                Width = 120
            });

            dgvTours.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                Name = "Duration",
                HeaderText = "Дни",
                DataPropertyName = "Duration",
                Width = 70
            });

            dgvTours.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                Name = "Price",
                HeaderText = "Цена (₽)",
                DataPropertyName = "Price",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" }
            });

            // Visual improvements
            dgvTours.EnableHeadersVisualStyles = false;
            dgvTours.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 120, 180);
            dgvTours.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTours.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvTours.RowTemplate.Height = 34;
            dgvTours.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // RowEnter для отслеживания активной таблицы
            dgvTours.RowEnter -= DgvTours_RowEnter;
            dgvTours.RowEnter += DgvTours_RowEnter;
        }

        private void DgvTours_RowEnter(object? sender, DataGridViewCellEventArgs e)
        {
            currentActiveTable = ActiveTable.Tours;
        }

        private void BtnAddTour_Click(object sender, EventArgs e)
        {
            // Добавление тура через поля ввода
            try
            {
                string name = txtTourName.Text.Trim();
                string country = txtCountry.Text.Trim();
                string city = txtCity.Text.Trim();
                int duration = (int)numDuration.Value;
                decimal price = numPrice.Value;

                if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Введите название тура"); return; }

                if (_tourRepository.AddTour(name, country, city, duration, price, "", false, 0, 10))
                {
                    LoadTours();
                    MessageBox.Show("Тур добавлен");
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void BtnEditTour_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0) { MessageBox.Show("Выберите тур для изменения"); return; }
            var row = dgvTours.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["TourId"].Value);
            var tour = allTours.FirstOrDefault(t => t.TourId == id);
            if (tour == null) { MessageBox.Show("Тур не найден"); return; }

            using (var editForm = new FormEditTour(tour))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        bool ok = _tourRepository.UpdateTour(tour.TourId, tour.TourName, tour.Country, tour.City, tour.Duration, tour.Price, tour.Description, tour.IsHot, tour.DiscountPercent, tour.AvailablePlaces);
                        if (ok)
                        {
                            LoadTours();
                            MessageBox.Show("Тур обновлён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Не удалось обновить тур в базе", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnDeleteTour_Click(object sender, EventArgs e)
        {
            switch (currentActiveTable)
            {
                case ActiveTable.Tours:
                    if (dgvTours.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("Выберите тур для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    var selectedRow = dgvTours.SelectedRows[0];
                    int tourId = Convert.ToInt32(selectedRow.Cells["TourId"].Value);
                    string tourName = selectedRow.Cells["TourName"].Value?.ToString() ?? "";
                    if (MessageBox.Show($"Вы уверены, что хотите удалить тур '{tourName}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        bool deleted = _tourRepository.DeleteTour(tourId);
                        if (deleted)
                        {
                            MessageBox.Show("✅ Тур успешно удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadTours();
                            statusLabel.Text = "✅ Тур удален";
                        }
                    }
                    break;
                case ActiveTable.Clients:
                    if (dgvClients.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("Выберите клиента для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    var selClient = dgvClients.SelectedRows[0];
                    int clientId = Convert.ToInt32(selClient.Cells["ClientId"].Value);
                    if (MessageBox.Show($"Вы уверены, что хотите удалить клиента?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (_clientRepository.DeleteClient(clientId))
                        {
                            MessageBox.Show("Клиент удалён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadClients();
                        }
                    }
                    break;
                case ActiveTable.Requests:
                    if (dgvRequests.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("Выберите заявку для отмены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    var selReq = dgvRequests.SelectedRows[0];
                    int reqId = Convert.ToInt32(selReq.Cells["ReqId"].Value);
                    if (MessageBox.Show($"Отменить заявку #{reqId}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (_requestRepository.UpdateRequestStatus(reqId, "Отменена"))
                        {
                            MessageBox.Show("Заявка отменена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadRequests();
                        }
                    }
                    break;
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            // Универсальный поиск
            switch (currentActiveTable)
            {
                case ActiveTable.Tours:
                    PerformSearch();
                    break;
                case ActiveTable.Clients:
                    if (txtSearch == null || string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        dgvClients.DataSource = allClients.Select(c => new { c.ClientId, FullName = c.ToString(), c.Email, c.Phone, c.City }).ToList();
                        return;
                    }
                    var s = txtSearch.Text.ToLower();
                    var filtered = allClients.Where(c => c.ToString().ToLower().Contains(s) || (c.Email ?? "").ToLower().Contains(s)).Select(c => new { c.ClientId, FullName = c.ToString(), c.Email, c.Phone, c.City }).ToList();
                    dgvClients.DataSource = filtered;
                    statusLabel.Text = $"Найдено клиентов: {filtered.Count}";
                    break;
                case ActiveTable.Requests:
                    // поиск по клиенту/статусу
                    if (txtSearch == null || string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        LoadRequests();
                        return;
                    }
                    var q = txtSearch.Text.ToLower();
                    var reqs = _requestRepository.GetAllRequests() ?? new List<Request>();
                    var clients = _clientRepository.GetAllClients() ?? new List<Client>();
                    var tours = _tourRepository.GetAllTours() ?? new List<Tour>();
                    var disp = reqs.Select(r => new
                    {
                        RequestId = r.RequestId,
                        ClientName = clients.FirstOrDefault(c => c.ClientId == r.ClientId)?.ToString() ?? "",
                        TourName = tours.FirstOrDefault(t => t.TourId == r.TourId)?.TourName ?? "",
                        Date = r.RequestDate.ToString("yyyy-MM-dd"),
                        Status = r.Status,
                        Amount = r.TotalPrice
                    }).Where(x => x.ClientName.ToLower().Contains(q) || x.TourName.ToLower().Contains(q) || x.Status.ToLower().Contains(q)).ToList();
                    dgvRequests.DataSource = disp;
                    statusLabel.Text = $"Найдено заявок: {disp.Count}";
                    break;
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadTours();
            if (txtSearch != null)
                txtSearch.Clear();
            statusLabel.Text = "Данные обновлены";
        }

        private void BtnAddClient_Click(object sender, EventArgs e)
        {
            var form4 = new Form4();
            form4.ShowDialog();
            statusLabel.Text = "Клиент добавлен";
            LoadClients();
            LoadRequests();
        }

        private void BtnBooking_Click(object sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите тур для оформления заявки", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRow = dgvTours.SelectedRows[0];
            int tourId = (int)selectedRow.Cells["TourId"].Value;
            string tourName = selectedRow.Cells["TourName"].Value.ToString();

            var form5 = new Form5();
            form5.ShowDialog();
            statusLabel.Text = $"Заявка оформлена для '{tourName}'";
            LoadRequests();
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            try
            {
                var form6 = new Form6();
                form6.ShowDialog();
                statusLabel.Text = "Открыта форма отчетов";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при открытии отчетов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToursToExcel()
        {
            try
            {
                var toursToExport = allTours ?? _tourRepository.GetAllTours();

                if (toursToExport == null || toursToExport.Count == 0)
                {
                    MessageBox.Show("Нет туров для экспорта", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel 97-2003 (*.xls)|*.xls|CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                    sfd.FileName = "tours_export.csv";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    var ext = Path.GetExtension(sfd.FileName)?.ToLowerInvariant();

                    if (ext == ".xls")
                    {
                        // Write simple HTML table that Excel can open
                        using var sw = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true));
                        sw.WriteLine("<html><head><meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\"></head><body>");
                        sw.WriteLine("<table border=\"1\"><tr><th>ID</th><th>Название</th><th>Страна</th><th>Город</th><th>Дни</th><th>Цена</th><th>Описание</th><th>Горячий</th><th>Скидка</th><th>Мест</th></tr>");

                        foreach (var t in toursToExport)
                        {
                            string name = System.Net.WebUtility.HtmlEncode(t.TourName ?? "");
                            string country = System.Net.WebUtility.HtmlEncode(t.Country ?? "");
                            string city = System.Net.WebUtility.HtmlEncode(t.City ?? "");
                            string desc = System.Net.WebUtility.HtmlEncode((t.Description ?? "").Replace("\r", " ").Replace("\n", " "));
                            sw.WriteLine($"<tr><td>{t.TourId}</td><td>{name}</td><td>{country}</td><td>{city}</td><td>{t.Duration}</td><td>{t.Price}</td><td>{desc}</td><td>{t.IsHot}</td><td>{t.DiscountPercent}</td><td>{t.AvailablePlaces}</td></tr>");
                        }

                        sw.WriteLine("</table></body></html>");
                    }
                    else
                    {
                        using var sw = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true));
                        sw.WriteLine("TourId;TourName;Country;City;Duration;Price;Description;IsHot;DiscountPercent;AvailablePlaces");
                        foreach (var t in toursToExport)
                        {
                            string name = (t.TourName ?? "").Replace(";", ",");
                            string country = (t.Country ?? "").Replace(";", ",");
                            string city = (t.City ?? "").Replace(";", ",");
                            string desc = (t.Description ?? "").Replace(";", ",").Replace("\r", " ").Replace("\n", " ");
                            sw.WriteLine($"{t.TourId};{name};{country};{city};{t.Duration};{t.Price};{desc};{t.IsHot};{t.DiscountPercent};{t.AvailablePlaces}");
                        }
                    }
                }

                MessageBox.Show("✅ Экспорт завершён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при экспорте: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Очистить сессию
                SessionManager.ClearSession();

                // Вернуться на форму входа
                var form1 = new Form1();
                form1.Show();
                this.Close();
            }
        }

        private void LoadTours()
        {
            try
            {
                allTours = _tourRepository.GetAllTours() ?? new List<Tour>();
                dgvTours.DataSource = null;

                if (allTours.Count == 0)
                {
                    statusLabel.Text = "Туров не найдено";
                    dgvTours.Visible = true;
                    dgvTours.DataSource = allTours;
                    return;
                }

                dgvTours.Visible = true;
                dgvTours.DataSource = allTours;
                statusLabel.Text = $"✅ Загружено туров: {allTours.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке туров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "❌ Ошибка загрузки туров";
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
            statusLabel.Text = $"✅ Найдено {filteredTours.Count} туров";
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadTours();
            statusLabel.Text = "Форма загружена";
        }

        private void DgvTours_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnBooking_Click(null, null);
        }

        private void DgvClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            // открыть форму редактирования клиента (если есть)
            MessageBox.Show("Открыть карточку клиента (реализация базовая)");
        }

        private void DgvRequests_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            // открыть форму редактирования заявки
            MessageBox.Show("Открыть заявку (реализация базовая)");
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
                e.Handled = true;
            }
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                var s = txtSearch?.Text?.Trim().ToLower() ?? string.Empty;
                if (string.IsNullOrEmpty(s))
                {
                    // сброс фильтра
                    dgvTours.DataSource = allTours;
                    statusLabel.Text = $"✅ Загружено туров: {allTours.Count}";
                    return;
                }

                // фильтрация в памяти: название ИЛИ страна ИЛИ город
                var filtered = allTours.Where(t =>
                    (t.TourName ?? "").ToLower().Contains(s) ||
                    (t.Country ?? "").ToLower().Contains(s) ||
                    (t.City ?? "").ToLower().Contains(s)
                ).ToList();

                dgvTours.DataSource = filtered;
                statusLabel.Text = $"🔎 Найдено туров: {filtered.Count}";
            }
            catch (Exception ex)
            {
                // не критично
                statusLabel.Text = "Ошибка поиска";
            }
        }

        private void LoadClients()
        {
            try
            {
                allClients = _clientRepository.GetAllClients() ?? new List<Client>();

                if (dgvClients != null)
                {
                    dgvClients.DataSource = null;
                    dgvClients.Columns.Clear();

                    dgvClients.AllowUserToAddRows = false;
                    dgvClients.AllowUserToDeleteRows = false;
                    dgvClients.ReadOnly = true;
                    dgvClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvClients.MultiSelect = false;
                    dgvClients.AutoGenerateColumns = false;

                    dgvClients.Columns.Add(new DataGridViewTextBoxColumn { Name = "ClientId", HeaderText = "ID", DataPropertyName = "ClientId", Visible = false });
                    dgvClients.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", HeaderText = "Клиент", DataPropertyName = "FullName", Width = 220 });
                    dgvClients.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "Email", DataPropertyName = "Email", Width = 200 });
                    dgvClients.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "Телефон", DataPropertyName = "Phone", Width = 140 });
                    dgvClients.Columns.Add(new DataGridViewTextBoxColumn { Name = "City", HeaderText = "Город", DataPropertyName = "City", Width = 120 });

                    var clientDisplay = allClients.Select(c => new
                    {
                        ClientId = c.ClientId,
                        FullName = c.ToString(),
                        Email = c.Email ?? string.Empty,
                        Phone = c.Phone ?? string.Empty,
                        City = c.City ?? string.Empty
                    }).ToList();

                    dgvClients.DataSource = clientDisplay;

                    // Обработчик активации строки
                    dgvClients.RowEnter -= DgvClients_RowEnter;
                    dgvClients.RowEnter += DgvClients_RowEnter;

                    DesignHelper.StyleDataGridView(dgvClients);
                }

                statusLabel.Text += $" | Клиентов: {allClients.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке клиентов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvClients_RowEnter(object? sender, DataGridViewCellEventArgs e)
        {
            currentActiveTable = ActiveTable.Clients;
        }

        private void LoadRequests()
        {
            try
            {
                var requests = _requestRepository.GetAllRequests() ?? new List<Request>();

                if (dgvRequests != null)
                {
                    dgvRequests.DataSource = null;
                    var display = requests.Select(r => new
                    {
                        RequestId = r.RequestId,
                        ClientName = allClients.FirstOrDefault(c => c.ClientId == r.ClientId)?.ToString() ?? string.Empty,
                        TourName = allTours.FirstOrDefault(t => t.TourId == r.TourId)?.TourName ?? string.Empty,
                        Date = r.RequestDate == DateTime.MinValue ? string.Empty : r.RequestDate.ToString("yyyy-MM-dd"),
                        Status = r.Status ?? string.Empty,
                        Amount = r.TotalPrice
                    }).ToList();

                    dgvRequests.DataSource = display;
                    DesignHelper.StyleDataGridView(dgvRequests);
                    // RowEnter уже установлен в инициализации
                }

                statusLabel.Text += $" | Заявок: {requests.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при загрузке заявок: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeedTestData()
        {
            try
            {
                // Туры
                var existingTours = _tourRepository.GetAllTours() ?? new List<Tour>();
                var neededTours = Math.Max(0, 15 - existingTours.Count);
                var countries = new[] { "Турция", "Египет", "Таиланд", "Италия", "Франция", "Испания", "Греция", "ОАЭ", "Япония", "Мальдивы", "Доминикана", "Куба", "Вьетнам", "Шри-Ланка", "Кипр" };
                for (int i = 0; i < neededTours; i++)
                {
                    var idx = (existingTours.Count + i) % countries.Length;
                    _tourRepository.AddTour($"Тур {existingTours.Count + i + 1} - {countries[idx]}", countries[idx], "Город", 7 + (i % 5), 50000 + i * 1000, "Описание тестового тура", false, 0, 10);
                }

                // Клиенты
                var existingClients = _client_repository_safe();
                var neededClients = Math.Max(0, 15 - existingClients.Count);
                var sampleNames = new[]
                {
                    ("Алексей","Иванов"),("Елена","Козлова"),("Павел","Морозов"),("Мария","Петрова"),("Дмитрий","Сидоров"),
                    ("Ольга","Никитина"),("Сергей","Кузнецов"),("Ирина","Смирнова"),("Виктор","Попов"),("Наталья","Васильева"),
                    ("Игорь","Михайлов"),("Анна","Крылова"),("Юрий","Лебедев"),("Кристина","Орлова"),("Роман","Соколов")
                };
                for (int i = 0; i < neededClients; i++)
                {
                    var name = sampleNames[(existingClients.Count + i) % sampleNames.Length];
                    var first = name.Item1;
                    var last = name.Item2;
                    var email = $"{first.ToLower()}.{last.ToLower()}@example.com";
                    var phone = $"+7{900000000 + existingClients.Count + i}";
                    _clientRepository.AddClient(first, last, email, phone, "Москва", "Россия", "");
                }

                // Обновить списки
                allTours = _tourRepository.GetAllTours() ?? new List<Tour>();
                allClients = _clientRepository.GetAllClients() ?? new List<Client>();

                // Заявки
                var existingReqs = _request_repository_safe();
                var neededReqs = Math.Max(0, 15 - existingReqs.Count);
                var statuses = new[] { "Оплачена", "Оформляется", "Отменена", "Подтверждена" };
                var rnd = new Random();
                for (int i = 0; i < neededReqs; i++)
                {
                    if (allClients.Count == 0 || allTours.Count == 0) break;
                    var client = allClients[i % allClients.Count];
                    var tour = allTours[i % allTours.Count];
                    var req = new Request
                    {
                        ClientId = client.ClientId,
                        TourId = tour.TourId,
                        EmployeeId = null,
                        Status = statuses[rnd.Next(statuses.Length)],
                        Notes = "Тестовая заявка"
                    };
                    _requestRepository.AddRequest(req);
                }
            }
            catch
            {
                // не критично: игнорируем ошибки сидирования
            }
        }

        private List<Client> _client_repository_safe()
        {
            try { return _clientRepository.GetAllClients() ?? new List<Client>(); } catch { return new List<Client>(); }
        }

        private List<Request> _request_repository_safe()
        {
            try { return _requestRepository.GetAllRequests() ?? new List<Request>(); } catch { return new List<Request>(); }
        }
    }
}
