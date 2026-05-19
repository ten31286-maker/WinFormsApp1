namespace WinFormsApp1
{
    partial class Form3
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
            pnlLeft = new Panel();
            lblTourName = new Label();
            txtTourName = new TextBox();
            lblCountry = new Label();
            txtCountry = new TextBox();
            lblCity = new Label();
            txtCity = new TextBox();
            lblDuration = new Label();
            numDuration = new NumericUpDown();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            lblDescription = new Label();
            rtbDescription = new RichTextBox();
            pnlRight = new Panel();
            gbPreview = new GroupBox();
            lblPreviewTitle = new Label();
            lblPreviewCountry = new Label();
            lblPreviewCity = new Label();
            lblPreviewDuration = new Label();
            lblPreviewPrice = new Label();
            pnlButtons = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            pnlRight.SuspendLayout();
            gbPreview.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(37, 43);
            lblTitle.Margin = new Padding(6, 0, 6, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(619, 59);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🏝️ Добавление нового тура";
            // 
            // pnlLeft
            // 
            pnlLeft.AutoScroll = true;
            pnlLeft.BackColor = Color.FromArgb(245, 245, 245);
            pnlLeft.Controls.Add(lblTitle);
            pnlLeft.Controls.Add(lblTourName);
            pnlLeft.Controls.Add(txtTourName);
            pnlLeft.Controls.Add(lblCountry);
            pnlLeft.Controls.Add(txtCountry);
            pnlLeft.Controls.Add(lblCity);
            pnlLeft.Controls.Add(txtCity);
            pnlLeft.Controls.Add(lblDuration);
            pnlLeft.Controls.Add(numDuration);
            pnlLeft.Controls.Add(lblPrice);
            pnlLeft.Controls.Add(numPrice);
            pnlLeft.Controls.Add(lblDescription);
            pnlLeft.Controls.Add(rtbDescription);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(6, 6, 6, 6);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(37, 43, 37, 43);
            pnlLeft.Size = new Size(836, 1067);
            pnlLeft.TabIndex = 1;
            // 
            // lblTourName
            // 
            lblTourName.AutoSize = true;
            lblTourName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTourName.ForeColor = Color.FromArgb(44, 62, 80);
            lblTourName.Location = new Point(37, 171);
            lblTourName.Margin = new Padding(6, 0, 6, 0);
            lblTourName.Name = "lblTourName";
            lblTourName.Size = new Size(212, 37);
            lblTourName.TabIndex = 1;
            lblTourName.Text = "Название тура";
            // 
            // txtTourName
            // 
            txtTourName.Location = new Point(37, 224);
            txtTourName.Margin = new Padding(6, 6, 6, 6);
            txtTourName.Name = "txtTourName";
            txtTourName.Size = new Size(739, 39);
            txtTourName.TabIndex = 1;
            txtTourName.TextChanged += Txt_TextChanged;
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCountry.ForeColor = Color.FromArgb(44, 62, 80);
            lblCountry.Location = new Point(37, 309);
            lblCountry.Margin = new Padding(6, 0, 6, 0);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(110, 37);
            lblCountry.TabIndex = 2;
            lblCountry.Text = "Страна";
            // 
            // txtCountry
            // 
            txtCountry.Location = new Point(37, 363);
            txtCountry.Margin = new Padding(6, 6, 6, 6);
            txtCountry.Name = "txtCountry";
            txtCountry.Size = new Size(739, 39);
            txtCountry.TabIndex = 2;
            txtCountry.TextChanged += Txt_TextChanged;
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCity.ForeColor = Color.FromArgb(44, 62, 80);
            lblCity.Location = new Point(37, 448);
            lblCity.Margin = new Padding(6, 0, 6, 0);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(97, 37);
            lblCity.TabIndex = 3;
            lblCity.Text = "Город";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(37, 501);
            txtCity.Margin = new Padding(6, 6, 6, 6);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(739, 39);
            txtCity.TabIndex = 3;
            txtCity.TextChanged += Txt_TextChanged;
            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDuration.ForeColor = Color.FromArgb(44, 62, 80);
            lblDuration.Location = new Point(37, 587);
            lblDuration.Margin = new Padding(6, 0, 6, 0);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(372, 37);
            lblDuration.TabIndex = 4;
            lblDuration.Text = "Продолжительность (дни)";
            // 
            // numDuration
            // 
            numDuration.Location = new Point(37, 640);
            numDuration.Margin = new Padding(6, 6, 6, 6);
            numDuration.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDuration.Name = "numDuration";
            numDuration.Size = new Size(743, 39);
            numDuration.TabIndex = 4;
            numDuration.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numDuration.ValueChanged += Num_ValueChanged;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(44, 62, 80);
            lblPrice.Location = new Point(37, 725);
            lblPrice.Margin = new Padding(6, 0, 6, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(129, 37);
            lblPrice.TabIndex = 5;
            lblPrice.Text = "Цена (₽)";
            // 
            // numPrice
            // 
            numPrice.Location = new Point(37, 779);
            numPrice.Margin = new Padding(6, 6, 6, 6);
            numPrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numPrice.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(743, 39);
            numPrice.TabIndex = 5;
            numPrice.Value = new decimal(new int[] { 100, 0, 0, 0 });
            numPrice.ValueChanged += Num_ValueChanged;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(44, 62, 80);
            lblDescription.Location = new Point(37, 864);
            lblDescription.Margin = new Padding(6, 0, 6, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(148, 37);
            lblDescription.TabIndex = 6;
            lblDescription.Text = "Описание";
            // 
            // rtbDescription
            // 
            rtbDescription.Location = new Point(37, 917);
            rtbDescription.Margin = new Padding(6, 6, 6, 6);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(739, 166);
            rtbDescription.TabIndex = 6;
            rtbDescription.Text = "";
            rtbDescription.TextChanged += Txt_TextChanged;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(245, 245, 245);
            pnlRight.Controls.Add(gbPreview);
            pnlRight.Controls.Add(pnlButtons);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(836, 0);
            pnlRight.Margin = new Padding(6, 6, 6, 6);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(37, 43, 37, 43);
            pnlRight.Size = new Size(594, 1067);
            pnlRight.TabIndex = 0;
            // 
            // gbPreview
            // 
            gbPreview.BackColor = Color.White;
            gbPreview.Controls.Add(lblPreviewTitle);
            gbPreview.Controls.Add(lblPreviewCountry);
            gbPreview.Controls.Add(lblPreviewCity);
            gbPreview.Controls.Add(lblPreviewDuration);
            gbPreview.Controls.Add(lblPreviewPrice);
            gbPreview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gbPreview.ForeColor = Color.FromArgb(44, 62, 80);
            gbPreview.Location = new Point(37, 64);
            gbPreview.Margin = new Padding(6, 6, 6, 6);
            gbPreview.Name = "gbPreview";
            gbPreview.Padding = new Padding(6, 6, 6, 6);
            gbPreview.Size = new Size(520, 597);
            gbPreview.TabIndex = 0;
            gbPreview.TabStop = false;
            gbPreview.Text = "⭐ Предпросмотр";
            // 
            // lblPreviewTitle
            // 
            lblPreviewTitle.AutoSize = true;
            lblPreviewTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPreviewTitle.ForeColor = Color.FromArgb(52, 152, 219);
            lblPreviewTitle.Location = new Point(19, 64);
            lblPreviewTitle.Margin = new Padding(6, 0, 6, 0);
            lblPreviewTitle.Name = "lblPreviewTitle";
            lblPreviewTitle.Size = new Size(185, 41);
            lblPreviewTitle.TabIndex = 0;
            lblPreviewTitle.Text = "Название: -";
            lblPreviewTitle.Click += lblPreviewTitle_Click;
            // 
            // lblPreviewCountry
            // 
            lblPreviewCountry.AutoSize = true;
            lblPreviewCountry.Location = new Point(19, 149);
            lblPreviewCountry.Margin = new Padding(6, 0, 6, 0);
            lblPreviewCountry.Name = "lblPreviewCountry";
            lblPreviewCountry.Size = new Size(135, 37);
            lblPreviewCountry.TabIndex = 1;
            lblPreviewCountry.Text = "Страна: -";
            // 
            // lblPreviewCity
            // 
            lblPreviewCity.AutoSize = true;
            lblPreviewCity.Location = new Point(19, 213);
            lblPreviewCity.Margin = new Padding(6, 0, 6, 0);
            lblPreviewCity.Name = "lblPreviewCity";
            lblPreviewCity.Size = new Size(122, 37);
            lblPreviewCity.TabIndex = 2;
            lblPreviewCity.Text = "Город: -";
            // 
            // lblPreviewDuration
            // 
            lblPreviewDuration.AutoSize = true;
            lblPreviewDuration.Location = new Point(19, 277);
            lblPreviewDuration.Margin = new Padding(6, 0, 6, 0);
            lblPreviewDuration.Name = "lblPreviewDuration";
            lblPreviewDuration.Size = new Size(112, 37);
            lblPreviewDuration.TabIndex = 3;
            lblPreviewDuration.Text = "Дней: -";
            // 
            // lblPreviewPrice
            // 
            lblPreviewPrice.AutoSize = true;
            lblPreviewPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPreviewPrice.ForeColor = Color.FromArgb(39, 174, 96);
            lblPreviewPrice.Location = new Point(19, 363);
            lblPreviewPrice.Margin = new Padding(6, 0, 6, 0);
            lblPreviewPrice.Name = "lblPreviewPrice";
            lblPreviewPrice.Size = new Size(131, 45);
            lblPreviewPrice.TabIndex = 4;
            lblPreviewPrice.Text = "Цена: -";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Location = new Point(37, 704);
            pnlButtons.Margin = new Padding(6, 6, 6, 6);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(520, 320);
            pnlButtons.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(0, 0);
            btnSave.Margin = new Padding(6, 6, 6, 6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(520, 85);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 Сохранить";
            btnSave.Click += BtnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(0, 107);
            btnCancel.Margin = new Padding(6, 6, 6, 6);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(520, 85);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌ Отмена";
            btnCancel.Click += BtnCancel_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(1430, 1067);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(6, 6, 6, 6);
            MaximizeBox = false;
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Добавление тура - Турагентство";
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            pnlRight.ResumeLayout(false);
            gbPreview.ResumeLayout(false);
            gbPreview.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #region Windows Form Designer generated code
        #endregion

        private Label lblTitle;
        private Panel pnlLeft;
        private Label lblTourName;
        private TextBox txtTourName;
        private Label lblCountry;
        private TextBox txtCountry;
        private Label lblCity;
        private TextBox txtCity;
        private Label lblDuration;
        private NumericUpDown numDuration;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Label lblDescription;
        private RichTextBox rtbDescription;
        private Panel pnlRight;
        private GroupBox gbPreview;
        private Label lblPreviewTitle;
        private Label lblPreviewCountry;
        private Label lblPreviewCity;
        private Label lblPreviewDuration;
        private Label lblPreviewPrice;
        private Panel pnlButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}
