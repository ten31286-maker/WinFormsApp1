namespace WinFormsApp1
{
    partial class Form4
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
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassport = new Label();
            txtPassport = new TextBox();
            lblCity = new Label();
            txtCity = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblNotes = new Label();
            rtbNotes = new RichTextBox();
            pnlButtons = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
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
            lblTitle.Size = new Size(537, 59);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "👤 Добавление клиента";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(44, 62, 80);
            lblFullName.Location = new Point(37, 149);
            lblFullName.Margin = new Padding(6, 0, 6, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(81, 37);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "ФИО";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(37, 203);
            txtFullName.Margin = new Padding(6);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(554, 39);
            txtFullName.TabIndex = 0;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(44, 62, 80);
            lblPhone.Location = new Point(669, 149);
            lblPhone.Margin = new Padding(6, 0, 6, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(132, 37);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Телефон";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(669, 203);
            txtPhone.Margin = new Padding(6);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(554, 39);
            txtPhone.TabIndex = 1;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(44, 62, 80);
            lblEmail.Location = new Point(37, 248);
            lblEmail.Margin = new Padding(6, 0, 6, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(87, 37);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(37, 291);
            txtEmail.Margin = new Padding(6);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(554, 39);
            txtEmail.TabIndex = 2;
            // 
            // lblPassport
            // 
            lblPassport.AutoSize = true;
            lblPassport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassport.ForeColor = Color.FromArgb(44, 62, 80);
            lblPassport.Location = new Point(669, 248);
            lblPassport.Margin = new Padding(6, 0, 6, 0);
            lblPassport.Name = "lblPassport";
            lblPassport.Size = new Size(129, 37);
            lblPassport.TabIndex = 4;
            lblPassport.Text = "Паспорт";
            // 
            // txtPassport
            // 
            txtPassport.Location = new Point(669, 291);
            txtPassport.Margin = new Padding(6);
            txtPassport.Name = "txtPassport";
            txtPassport.Size = new Size(554, 39);
            txtPassport.TabIndex = 3;
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCity.ForeColor = Color.FromArgb(44, 62, 80);
            lblCity.Location = new Point(37, 336);
            lblCity.Margin = new Padding(6, 0, 6, 0);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(97, 37);
            lblCity.TabIndex = 5;
            lblCity.Text = "Город";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(37, 379);
            txtCity.Margin = new Padding(6);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(554, 39);
            txtCity.TabIndex = 4;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAddress.ForeColor = Color.FromArgb(44, 62, 80);
            lblAddress.Location = new Point(669, 336);
            lblAddress.Margin = new Padding(6, 0, 6, 0);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(99, 37);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Адрес";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(668, 379);
            txtAddress.Margin = new Padding(6);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(554, 39);
            txtAddress.TabIndex = 5;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNotes.ForeColor = Color.FromArgb(44, 62, 80);
            lblNotes.Location = new Point(37, 500);
            lblNotes.Margin = new Padding(6, 0, 6, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(127, 37);
            lblNotes.TabIndex = 7;
            lblNotes.Text = "Заметки";
            // 
            // rtbNotes
            // 
            rtbNotes.Location = new Point(37, 543);
            rtbNotes.Margin = new Padding(6);
            rtbNotes.Name = "rtbNotes";
            rtbNotes.Size = new Size(1185, 209);
            rtbNotes.TabIndex = 6;
            rtbNotes.Text = "";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Location = new Point(331, 446);
            pnlButtons.Margin = new Padding(6);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(600, 45);
            pnlButtons.TabIndex = 8;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(0, 0);
            btnCancel.Margin = new Padding(6);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(0, 0);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "❌ Отмена";
            btnCancel.Click += BtnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.DialogResult = DialogResult.OK;
            btnSave.Location = new Point(331, 446);
            btnSave.Margin = new Padding(6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(600, 45);
            btnSave.TabIndex = 0;
            btnSave.Text = "💾 Добавить клиента";
            btnSave.Click += BtnSave_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(1263, 1024);
            Controls.Add(btnSave);
            Controls.Add(lblTitle);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblPassport);
            Controls.Add(txtPassport);
            Controls.Add(lblCity);
            Controls.Add(txtCity);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(lblNotes);
            Controls.Add(rtbNotes);
            Controls.Add(pnlButtons);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(6);
            MaximizeBox = false;
            Name = "Form4";
            StartPosition = FormStartPosition.CenterScreen;
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #region Windows Form Designer generated code
        #endregion

        private Label lblTitle;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassport;
        private TextBox txtPassport;
        private Label lblCity;
        private TextBox txtCity;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblNotes;
        private RichTextBox rtbNotes;
        private Panel pnlButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}
