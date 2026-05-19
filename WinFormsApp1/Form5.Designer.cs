namespace WinFormsApp1
{
    partial class Form5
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

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblClient = new Label();
            cmbClient = new ComboBox();
            lblTour = new Label();
            cmbTour = new ComboBox();
            lblTourPrice = new Label();
            txtTourPrice = new TextBox();
            gbServices = new GroupBox();
            chkInsurance = new CheckBox();
            chkTransfer = new CheckBox();
            chkHotel = new CheckBox();
            chkFood = new CheckBox();
            chkGuide = new CheckBox();
            chkVisa = new CheckBox();
            lblServices = new Label();
            pnlSummary = new Panel();
            lblBaseTourLabel = new Label();
            lblBaseTourValue = new Label();
            lblServicesLabel = new Label();
            lblServicesValue = new Label();
            lblTotalLabel = new Label();
            lblTotalValue = new Label();
            pnlButtons = new Panel();
            btnPay = new Button();
            btnCancel = new Button();
            gbServices.SuspendLayout();
            pnlSummary.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "📋 Оформление заявки";

            // lblClient
            lblClient.AutoSize = true;
            lblClient.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblClient.ForeColor = Color.FromArgb(44, 62, 80);
            lblClient.Location = new Point(20, 70);
            lblClient.Text = "Клиент";

            // cmbClient
            cmbClient.Location = new Point(20, 95);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(350, 30);
            cmbClient.TabIndex = 0;

            // lblTour
            lblTour.AutoSize = true;
            lblTour.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTour.ForeColor = Color.FromArgb(44, 62, 80);
            lblTour.Location = new Point(400, 70);
            lblTour.Text = "Тур";

            // cmbTour
            cmbTour.Location = new Point(400, 95);
            cmbTour.Name = "cmbTour";
            cmbTour.Size = new Size(350, 30);
            cmbTour.TabIndex = 1;
            cmbTour.SelectedIndexChanged += CmbTour_SelectedIndexChanged;

            // lblTourPrice
            lblTourPrice.AutoSize = true;
            lblTourPrice.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTourPrice.ForeColor = Color.FromArgb(44, 62, 80);
            lblTourPrice.Location = new Point(20, 140);
            lblTourPrice.Text = "Стоимость тура";

            // txtTourPrice
            txtTourPrice.Location = new Point(20, 165);
            txtTourPrice.Name = "txtTourPrice";
            txtTourPrice.ReadOnly = true;
            txtTourPrice.Size = new Size(350, 30);
            txtTourPrice.TabIndex = 2;

            // lblServices
            lblServices.AutoSize = true;
            lblServices.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblServices.ForeColor = Color.FromArgb(44, 62, 80);
            lblServices.Location = new Point(20, 210);
            lblServices.Text = "Дополнительные услуги";

            // gbServices
            gbServices.BackColor = Color.White;
            gbServices.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbServices.ForeColor = Color.FromArgb(44, 62, 80);
            gbServices.Location = new Point(20, 235);
            gbServices.Name = "gbServices";
            gbServices.Size = new Size(730, 120);
            gbServices.TabIndex = 3;
            gbServices.TabStop = false;
            gbServices.Text = "⭐ Услуги";

            // chkInsurance
            chkInsurance.Location = new Point(20, 35);
            chkInsurance.Name = "chkInsurance";
            chkInsurance.Size = new Size(200, 25);
            chkInsurance.TabIndex = 0;
            chkInsurance.Text = "Страховка (+500₽)";
            chkInsurance.CheckedChanged += Chk_CheckedChanged;

            // chkTransfer
            chkTransfer.Location = new Point(220, 35);
            chkTransfer.Name = "chkTransfer";
            chkTransfer.Size = new Size(200, 25);
            chkTransfer.TabIndex = 1;
            chkTransfer.Text = "Трансфер (+1000₽)";
            chkTransfer.CheckedChanged += Chk_CheckedChanged;

            // chkHotel
            chkHotel.Location = new Point(420, 35);
            chkHotel.Name = "chkHotel";
            chkHotel.Size = new Size(250, 25);
            chkHotel.TabIndex = 2;
            chkHotel.Text = "Повышение класса отеля (+2000₽)";
            chkHotel.CheckedChanged += Chk_CheckedChanged;

            // chkFood
            chkFood.Location = new Point(20, 65);
            chkFood.Name = "chkFood";
            chkFood.Size = new Size(200, 25);
            chkFood.TabIndex = 3;
            chkFood.Text = "Питание (All Inclusive +1500₽)";
            chkFood.CheckedChanged += Chk_CheckedChanged;

            // chkGuide
            chkGuide.Location = new Point(220, 65);
            chkGuide.Name = "chkGuide";
            chkGuide.Size = new Size(200, 25);
            chkGuide.TabIndex = 4;
            chkGuide.Text = "Гид (+800₽)";
            chkGuide.CheckedChanged += Chk_CheckedChanged;

            // chkVisa
            chkVisa.Location = new Point(420, 65);
            chkVisa.Name = "chkVisa";
            chkVisa.Size = new Size(250, 25);
            chkVisa.TabIndex = 5;
            chkVisa.Text = "Помощь с визой (+300₽)";
            chkVisa.CheckedChanged += Chk_CheckedChanged;

            gbServices.Controls.Add(chkInsurance);
            gbServices.Controls.Add(chkTransfer);
            gbServices.Controls.Add(chkHotel);
            gbServices.Controls.Add(chkFood);
            gbServices.Controls.Add(chkGuide);
            gbServices.Controls.Add(chkVisa);

            // pnlSummary
            pnlSummary.BackColor = Color.White;
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlSummary.Controls.Add(lblBaseTourLabel);
            pnlSummary.Controls.Add(lblBaseTourValue);
            pnlSummary.Controls.Add(lblServicesLabel);
            pnlSummary.Controls.Add(lblServicesValue);
            pnlSummary.Controls.Add(lblTotalLabel);
            pnlSummary.Controls.Add(lblTotalValue);
            pnlSummary.Location = new Point(20, 365);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(730, 100);
            pnlSummary.Padding = new Padding(20);

            // lblBaseTourLabel
            lblBaseTourLabel.AutoSize = true;
            lblBaseTourLabel.Font = new Font("Segoe UI", 10);
            lblBaseTourLabel.ForeColor = Color.FromArgb(44, 62, 80);
            lblBaseTourLabel.Location = new Point(20, 10);
            lblBaseTourLabel.Text = "Стоимость тура:";

            // lblBaseTourValue
            lblBaseTourValue.AutoSize = true;
            lblBaseTourValue.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblBaseTourValue.ForeColor = Color.FromArgb(52, 152, 219);
            lblBaseTourValue.Location = new Point(600, 10);
            lblBaseTourValue.Text = "0 ₽";

            // lblServicesLabel
            lblServicesLabel.AutoSize = true;
            lblServicesLabel.Font = new Font("Segoe UI", 10);
            lblServicesLabel.ForeColor = Color.FromArgb(44, 62, 80);
            lblServicesLabel.Location = new Point(20, 35);
            lblServicesLabel.Text = "Услуги:";

            // lblServicesValue
            lblServicesValue.AutoSize = true;
            lblServicesValue.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblServicesValue.ForeColor = Color.FromArgb(243, 156, 18);
            lblServicesValue.Location = new Point(600, 35);
            lblServicesValue.Text = "0 ₽";

            // lblTotalLabel
            lblTotalLabel.AutoSize = true;
            lblTotalLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTotalLabel.ForeColor = Color.FromArgb(44, 62, 80);
            lblTotalLabel.Location = new Point(20, 60);
            lblTotalLabel.Text = "ИТОГО:";

            // lblTotalValue
            lblTotalValue.AutoSize = true;
            lblTotalValue.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.FromArgb(39, 174, 96);
            lblTotalValue.Location = new Point(600, 55);
            lblTotalValue.Text = "0 ₽";

            // pnlButtons
            pnlButtons.Location = new Point(20, 475);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(730, 50);

            // btnPay
            btnPay.Location = new Point(0, 0);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(360, 45);
            btnPay.TabIndex = 0;
            btnPay.Text = "💰 Оплатить";
            btnPay.Click += BtnPay_Click;

            // btnCancel
            btnCancel.Location = new Point(370, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(360, 45);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌ Отмена";
            btnCancel.Click += BtnCancel_Click;

            pnlButtons.Controls.Add(btnPay);
            pnlButtons.Controls.Add(btnCancel);

            // Form5
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(770, 540);
            Controls.Add(lblTitle);
            Controls.Add(lblClient);
            Controls.Add(cmbClient);
            Controls.Add(lblTour);
            Controls.Add(cmbTour);
            Controls.Add(lblTourPrice);
            Controls.Add(txtTourPrice);
            Controls.Add(lblServices);
            Controls.Add(gbServices);
            Controls.Add(pnlSummary);
            Controls.Add(pnlButtons);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form5";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Оформление заявки - Турагентство";
            gbServices.ResumeLayout(false);
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #region Windows Form Designer generated code
        #endregion

        private Label lblTitle;
        private Label lblClient;
        private ComboBox cmbClient;
        private Label lblTour;
        private ComboBox cmbTour;
        private Label lblTourPrice;
        private TextBox txtTourPrice;
        private GroupBox gbServices;
        private CheckBox chkInsurance;
        private CheckBox chkTransfer;
        private CheckBox chkHotel;
        private CheckBox chkFood;
        private CheckBox chkGuide;
        private CheckBox chkVisa;
        private Label lblServices;
        private Panel pnlSummary;
        private Label lblBaseTourLabel;
        private Label lblBaseTourValue;
        private Label lblServicesLabel;
        private Label lblServicesValue;
        private Label lblTotalLabel;
        private Label lblTotalValue;
        private Panel pnlButtons;
        private Button btnPay;
        private Button btnCancel;
    }
}
