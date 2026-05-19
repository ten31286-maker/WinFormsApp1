using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public class ToursForm : Form
    {
        private DataGridView dgv;
        private TextBox txtName, txtCountry, txtCity;
        private NumericUpDown numDuration, numPrice;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnHome;
        private readonly TourRepository _repo = new TourRepository();
        private List<Tour> allTours = new();

        public ToursForm()
        {
            InitializeComponent();
            ApplyDesign();
            LoadTours();
        }

        private void InitializeComponent()
        {
            this.Text = "Туры";
            this.ClientSize = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            // Data grid - occupies upper area
            dgv = new DataGridView
            {
                Left = 10,
                Top = 10,
                Width = 780,
                Height = 360,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            // Input fields for tour data (Название, Страна, Город, Дни, Цена)
            var lblName = new Label { Text = "Название", Left = 10, Top = 380, Width = 80 };
            txtName = new TextBox { Left = 95, Top = 376, Width = 220 };
            var lblCountry = new Label { Text = "Страна", Left = 330, Top = 380, Width = 60 };
            txtCountry = new TextBox { Left = 395, Top = 376, Width = 150 };
            var lblCity = new Label { Text = "Город", Left = 555, Top = 380, Width = 60 };
            txtCity = new TextBox { Left = 620, Top = 376, Width = 170 };

            var lblDuration = new Label { Text = "Дни", Left = 10, Top = 410, Width = 80 };
            numDuration = new NumericUpDown { Left = 95, Top = 406, Width = 100, Minimum = 1, Maximum = 365, Value = 7 };
            var lblPrice = new Label { Text = "Цена", Left = 210, Top = 410, Width = 50 };
            numPrice = new NumericUpDown { Left = 265, Top = 406, Width = 130, Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Increment = 100 };

            // Buttons - a single horizontal row at the bottom
            int btnTop = 460;
            int btnWidth = 140;
            int spacing = 10;
            int startLeft = 10;

            btnAdd = new Button { Text = "➕ Добавить", Left = startLeft, Top = btnTop, Width = btnWidth };
            btnEdit = new Button { Text = "✏️ Изменить", Left = startLeft + (btnWidth + spacing) * 1, Top = btnTop, Width = btnWidth };
            btnDelete = new Button { Text = "🗑️ Удалить", Left = startLeft + (btnWidth + spacing) * 2, Top = btnTop, Width = btnWidth };
            btnRefresh = new Button { Text = "🔄 Обновить", Left = startLeft + (btnWidth + spacing) * 3, Top = btnTop, Width = btnWidth };
            btnHome = new Button { Text = "🏠 На главную", Left = startLeft + (btnWidth + spacing) * 4, Top = btnTop, Width = btnWidth };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnHome.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { dgv, lblName, txtName, lblCountry, txtCountry, lblCity, txtCity, lblDuration, numDuration, lblPrice, numPrice, btnAdd, btnEdit, btnDelete, btnRefresh, btnHome });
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

        private void LoadTours()
        {
            allTours = _repo.GetAllTours() ?? new List<Tour>();
            dgv.DataSource = allTours.Select(t => new { t.TourId, t.TourName, t.Country, t.City, t.Duration, t.Price }).ToList();

            // set column headers to Russian friendly names if DataSource auto-generated columns
            if (dgv.Columns.Count > 0)
            {
                if (dgv.Columns.Contains("TourId")) dgv.Columns["TourId"].HeaderText = "ID";
                if (dgv.Columns.Contains("TourName")) dgv.Columns["TourName"].HeaderText = "Название";
                if (dgv.Columns.Contains("Country")) dgv.Columns["Country"].HeaderText = "Страна";
                if (dgv.Columns.Contains("City")) dgv.Columns["City"].HeaderText = "Город";
                if (dgv.Columns.Contains("Duration")) dgv.Columns["Duration"].HeaderText = "Дни";
                if (dgv.Columns.Contains("Price")) dgv.Columns["Price"].HeaderText = "Цена";
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введите название"); return; }
            bool ok = _repo.AddTour(txtName.Text.Trim(), txtCountry.Text.Trim(), txtCity.Text.Trim(), (int)numDuration.Value, numPrice.Value, "");
            if (ok) { LoadTours(); MessageBox.Show("Тур добавлен"); }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Выберите тур"); return; }
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["TourId"].Value);
            var tour = allTours.FirstOrDefault(t => t.TourId == id);
            if (tour == null) return;
            bool ok = _repo.UpdateTour(id, txtName.Text.Trim().Length==0?tour.TourName:txtName.Text.Trim(), txtCountry.Text.Trim().Length==0?tour.Country:txtCountry.Text.Trim(), txtCity.Text.Trim().Length==0?tour.City:txtCity.Text.Trim(), (int)numDuration.Value, numPrice.Value==0?tour.Price:numPrice.Value, tour.Description, tour.IsHot, tour.DiscountPercent, tour.AvailablePlaces);
            if (ok) { LoadTours(); MessageBox.Show("Тур обновлён"); }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Выберите тур"); return; }
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["TourId"].Value);
            if (MessageBox.Show("Удалить тур?", "Подтвердите", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (_repo.DeleteTour(id)) { LoadTours(); MessageBox.Show("Тур удалён"); }
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e) => LoadTours();
    }
}
