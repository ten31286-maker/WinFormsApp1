using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    // A simple modal form for editing/creating a Tour
    public class FormEditTour : Form
    {
        private TextBox txtName;
        private TextBox txtCountry;
        private TextBox txtCity;
        private NumericUpDown numDuration;
        private NumericUpDown numPrice;
        private Button btnOk;
        private Button btnCancel;

        public Tour EditedTour { get; private set; }

        public FormEditTour(Tour tour)
        {
            EditedTour = tour ?? new Tour();
            InitializeComponent();
            LoadTourToControls();
        }

        private void InitializeComponent()
        {
            this.Text = "Редактировать тур";
            this.ClientSize = new Size(420, 260);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var lblName = new Label { Text = "Название", Left = 12, Top = 16, Width = 80 };
            txtName = new TextBox { Left = 100, Top = 12, Width = 300 };

            var lblCountry = new Label { Text = "Страна", Left = 12, Top = 52, Width = 80 };
            txtCountry = new TextBox { Left = 100, Top = 48, Width = 300 };

            var lblCity = new Label { Text = "Город", Left = 12, Top = 88, Width = 80 };
            txtCity = new TextBox { Left = 100, Top = 84, Width = 300 };

            var lblDuration = new Label { Text = "Дни", Left = 12, Top = 124, Width = 80 };
            numDuration = new NumericUpDown { Left = 100, Top = 120, Width = 120, Minimum = 1, Maximum = 365 };

            var lblPrice = new Label { Text = "Цена (₽)", Left = 12, Top = 160, Width = 80 };
            numPrice = new NumericUpDown { Left = 100, Top = 156, Width = 150, Minimum = 0, Maximum = 100000000, DecimalPlaces = 2, Increment = 100 };

            btnOk = new Button { Text = "OK", Left = 220, Top = 200, Width = 80, DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Отмена", Left = 310, Top = 200, Width = 80, DialogResult = DialogResult.Cancel };

            btnOk.Click += BtnOk_Click;

            this.Controls.AddRange(new Control[] { lblName, txtName, lblCountry, txtCountry, lblCity, txtCity, lblDuration, numDuration, lblPrice, numPrice, btnOk, btnCancel });
        }

        private void LoadTourToControls()
        {
            txtName.Text = EditedTour.TourName ?? string.Empty;
            txtCountry.Text = EditedTour.Country ?? string.Empty;
            txtCity.Text = EditedTour.City ?? string.Empty;
            numDuration.Value = EditedTour.Duration > 0 ? EditedTour.Duration : 7;
            numPrice.Value = EditedTour.Price;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название тура", "Валидация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            EditedTour.TourName = txtName.Text.Trim();
            EditedTour.Country = txtCountry.Text.Trim();
            EditedTour.City = txtCity.Text.Trim();
            EditedTour.Duration = (int)numDuration.Value;
            EditedTour.Price = numPrice.Value;

            // DialogResult already set to OK by button
        }
    }
}
