namespace WinFormsApp1
{
    public partial class Form5 : Form
    {
        private decimal tourPrice = 0;
        private Dictionary<CheckBox, decimal> servicesPrices = new();

        public Form5()
        {
            InitializeComponent();
            ApplyDesign();
            InitializeServices();
        }

        private void ApplyDesign()
        {
            // Основные стили формы
            DesignHelper.StyleForm(this);

            // Стиль ComboBox
            DesignHelper.StyleComboBox(cmbClient);
            DesignHelper.StyleComboBox(cmbTour);

            // Стиль TextBox
            DesignHelper.StyleTextBox(txtTourPrice);

            // Стиль GroupBox
            DesignHelper.StyleGroupBox(gbServices);

            // Стиль кнопок
            DesignHelper.StyleButton(btnPay, ButtonType.Success);
            DesignHelper.StyleButton(btnCancel, ButtonType.Danger);
            btnPay.Size = new Size(360, 45);
            btnCancel.Size = new Size(360, 45);

            // Стиль панели с суммой
            pnlSummary.BackColor = Color.White;
        }

        private void InitializeServices()
        {
            servicesPrices[chkInsurance] = 500;
            servicesPrices[chkTransfer] = 1000;
            servicesPrices[chkHotel] = 2000;
            servicesPrices[chkFood] = 1500;
            servicesPrices[chkGuide] = 800;
            servicesPrices[chkVisa] = 300;

            // Загрузить примеры данных
            cmbClient.Items.AddRange(new[] { "Иван Петров", "Мария Сидорова", "Петр Иванов" });
            cmbTour.Items.AddRange(new[] { "Тур в Турцию (50000₽)", "Тур в Египет (60000₽)", "Тур в ОАЭ (55000₽)" });
        }

        private void CmbTour_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTour.SelectedIndex >= 0)
            {
                var selected = cmbTour.SelectedItem.ToString();
                if (selected.Contains("50000"))
                    tourPrice = 50000;
                else if (selected.Contains("60000"))
                    tourPrice = 60000;
                else if (selected.Contains("55000"))
                    tourPrice = 55000;

                txtTourPrice.Text = tourPrice.ToString();
                UpdateSummary();
            }
        }

        private void Chk_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            decimal servicesTotal = 0;

            foreach (var service in servicesPrices)
            {
                if (service.Key.Checked)
                    servicesTotal += service.Value;
            }

            decimal total = tourPrice + servicesTotal;

            lblBaseTourValue.Text = $"{tourPrice} ₽";
            lblServicesValue.Text = $"{servicesTotal} ₽";
            lblTotalValue.Text = $"{total} ₽";
        }

        private void BtnPay_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedIndex < 0)
            {
                MessageBox.Show("Пожалуйста, выберите клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbTour.SelectedIndex < 0)
            {
                MessageBox.Show("Пожалуйста, выберите тур", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = tourPrice;
            foreach (var service in servicesPrices)
            {
                if (service.Key.Checked)
                    total += service.Value;
            }

            MessageBox.Show($"Заявка создана. К оплате: {total} ₽", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
