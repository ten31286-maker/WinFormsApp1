namespace WinFormsApp1
{
    partial class FormClientEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtFirst;
        private System.Windows.Forms.TextBox txtLast;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.TextBox txtCountry;
        private System.Windows.Forms.TextBox txtPassport;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtFirst = new System.Windows.Forms.TextBox();
            this.txtLast = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.txtCountry = new System.Windows.Forms.TextBox();
            this.txtPassport = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtFirst
            // 
            this.txtFirst.Location = new System.Drawing.Point(12, 12);
            this.txtFirst.PlaceholderText = "Имя";
            this.txtFirst.Size = new System.Drawing.Size(260, 27);
            // 
            // txtLast
            // 
            this.txtLast.Location = new System.Drawing.Point(12, 45);
            this.txtLast.PlaceholderText = "Фамилия";
            this.txtLast.Size = new System.Drawing.Size(260, 27);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(12, 78);
            this.txtEmail.PlaceholderText = "Email";
            this.txtEmail.Size = new System.Drawing.Size(260, 27);
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(12, 111);
            this.txtPhone.PlaceholderText = "Телефон";
            this.txtPhone.Size = new System.Drawing.Size(260, 27);
            // 
            // txtCity
            // 
            this.txtCity.Location = new System.Drawing.Point(12, 144);
            this.txtCity.PlaceholderText = "Город";
            this.txtCity.Size = new System.Drawing.Size(260, 27);
            // 
            // txtCountry
            // 
            this.txtCountry.Location = new System.Drawing.Point(12, 177);
            this.txtCountry.PlaceholderText = "Страна";
            this.txtCountry.Size = new System.Drawing.Size(260, 27);
            // 
            // txtPassport
            // 
            this.txtPassport.Location = new System.Drawing.Point(12, 210);
            this.txtPassport.PlaceholderText = "Паспорт";
            this.txtPassport.Size = new System.Drawing.Size(260, 27);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 250);
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(108, 250);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // FormClientEdit
            // 
            this.ClientSize = new System.Drawing.Size(284, 291);
            this.Controls.Add(this.txtFirst);
            this.Controls.Add(this.txtLast);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtCity);
            this.Controls.Add(this.txtCountry);
            this.Controls.Add(this.txtPassport);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "FormClientEdit";
            this.Text = "Клиент";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
