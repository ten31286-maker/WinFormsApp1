using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public class RequestsForm : Form
    {
        private DataGridView dgv;
        private ComboBox cbClient, cbTour, cbStatus;
        private DateTimePicker dtpDate;
        private TextBox txtSum;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnHome;

        private readonly RequestRepository _repo = new RequestRepository();
        private readonly ClientRepository _clientRepo = new ClientRepository();
        private readonly TourRepository _tourRepo = new TourRepository();

        private List<Client> allClients = new();
        private List<Tour> allTours = new();

        public RequestsForm()
        {
            InitializeComponent();
            ApplyDesign();
            LoadLookups();
            LoadRequests();
        }

        private void InitializeComponent()
        {
            this.Text = "Заявки";
            this.ClientSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView { Left = 10, Top = 10, Width = 560, Height = 520, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            var lblClient = new Label { Text = "Клиент", Left = 580, Top = 10, Width = 300 };
            cbClient = new ComboBox { Left = 580, Top = 35, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblTour = new Label { Text = "Тур", Left = 580, Top = 70, Width = 300 };
            cbTour = new ComboBox { Left = 580, Top = 95, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            var lblDate = new Label { Text = "Дата", Left = 580, Top = 130, Width = 300 };
            dtpDate = new DateTimePicker { Left = 580, Top = 155, Width = 300, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd" };
            var lblStatus = new Label { Text = "Статус", Left = 580, Top = 190, Width = 300 };
            cbStatus = new ComboBox { Left = 580, Top = 215, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cbStatus.Items.AddRange(new object[] { "Новая", "Подтверждена", "Оплачена", "Отменена" });
            var lblSum = new Label { Text = "Сумма", Left = 580, Top = 250, Width = 300 };
            txtSum = new TextBox { Left = 580, Top = 275, Width = 300 };

            btnAdd = new Button { Text = "➕ Добавить", Left = 580, Top = 320, Width = 300 };
            btnEdit = new Button { Text = "✏️ Изменить", Left = 580, Top = 360, Width = 300 };
            btnDelete = new Button { Text = "🗑️ Удалить", Left = 580, Top = 400, Width = 300 };
            btnRefresh = new Button { Text = "🔄 Обновить", Left = 580, Top = 440, Width = 140 };
            btnHome = new Button { Text = "🏠 На главную", Left = 740, Top = 440, Width = 140 };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadRequests();
            btnHome.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { dgv, lblClient, cbClient, lblTour, cbTour, lblDate, dtpDate, lblStatus, cbStatus, lblSum, txtSum, btnAdd, btnEdit, btnDelete, btnRefresh, btnHome });
        }

        private void ApplyDesign()
        {
            DesignHelper.StyleForm(this);
            DesignHelper.StyleDataGridView(dgv);
            DesignHelper.StyleButton(btnAdd, ButtonType.Success);
            DesignHelper.StyleButton(btnEdit, ButtonType.Warning);
            DesignHelper.StyleButton(btnDelete, ButtonType.Danger);
            DesignHelper.StyleButton(btnRefresh, ButtonType.Info);
            DesignHelper.StyleButton(btnHome, ButtonType.Primary);
        }

        private void LoadLookups()
        {
            allClients = _clientRepo.GetAllClients() ?? new List<Client>();
            cbClient.Items.Clear();
            foreach (var c in allClients) cbClient.Items.Add(new ComboBoxItem(c.ClientId, c.ToString()));

            allTours = _tourRepo.GetAllTours() ?? new List<Tour>();
            cbTour.Items.Clear();
            foreach (var t in allTours) cbTour.Items.Add(new ComboBoxItem(t.TourId, t.TourName));

            if (cbClient.Items.Count > 0) cbClient.SelectedIndex = 0;
            if (cbTour.Items.Count > 0) cbTour.SelectedIndex = 0;
            if (cbStatus.Items.Count > 0) cbStatus.SelectedIndex = 0;
        }

        private void LoadRequests()
        {
            var list = _repo.GetAllRequests() ?? new List<Request>();
            dgv.DataSource = list.Select(r => new {
                r.RequestId,
                Client = allClients.FirstOrDefault(c => c.ClientId == r.ClientId)?.ToString() ?? r.ClientId.ToString(),
                Tour = allTours.FirstOrDefault(t => t.TourId == r.TourId)?.TourName ?? r.TourId.ToString(),
                Date = r.RequestDate.ToString("yyyy-MM-dd"),
                r.Status,
                Amount = r.TotalPrice
            }).ToList();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (cbClient.SelectedItem is not ComboBoxItem ci || cbTour.SelectedItem is not ComboBoxItem ti)
            {
                MessageBox.Show("Выберите клиента и тур");
                return;
            }

            var req = new Request
            {
                ClientId = ci.Id,
                TourId = ti.Id,
                // always set RequestDate to now when creating a new request to avoid NULLs
                RequestDate = DateTime.Now,
                Status = cbStatus.SelectedItem?.ToString() ?? "Новая",
                TotalPrice = decimal.TryParse(txtSum.Text, out var d) ? d : 0m,
                Notes = ""
            };

            if (_repo.AddRequest(req))
            {
                LoadRequests();
                MessageBox.Show("Заявка добавлена");
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Выберите заявку"); return; }
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["RequestId"].Value);
            if (cbClient.SelectedItem is not ComboBoxItem ci || cbTour.SelectedItem is not ComboBoxItem ti) return;

            var req = new Request
            {
                RequestId = id,
                ClientId = ci.Id,
                TourId = ti.Id,
                RequestDate = dtpDate.Value,
                Status = cbStatus.SelectedItem?.ToString() ?? "Новая",
                TotalPrice = decimal.TryParse(txtSum.Text, out var d) ? d : 0m
            };

            if (_repo.UpdateRequest(req)) { LoadRequests(); MessageBox.Show("Заявка обновлена"); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Выберите заявку"); return; }
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["RequestId"].Value);
            if (MessageBox.Show("Удалить заявку?", "Подтвердите", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (_repo.UpdateRequestStatus(id, "Отменена")) { LoadRequests(); MessageBox.Show("Заявка отменена"); }
            }
        }

        private class ComboBoxItem
        {
            public int Id { get; }
            public string Text { get; }
            public ComboBoxItem(int id, string text) { Id = id; Text = text; }
            public override string ToString() => Text;
        }
    }
}
