namespace WinFormsApp1
{
    partial class FormRequestEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(12, 12);
            this.txtNotes.Multiline = true;
            this.txtNotes.Size = new System.Drawing.Size(360, 120);
            // 
            // cbStatus
            // 
            this.cbStatus.Location = new System.Drawing.Point(12, 138);
            this.cbStatus.Size = new System.Drawing.Size(200, 27);
            this.cbStatus.Items.AddRange(new object[] { "Оформляется", "Подтверждена", "Отменена", "Завершена" });
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 180);
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(108, 180);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // 
            // FormRequestEdit
            // 
            this.ClientSize = new System.Drawing.Size(384, 221);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Name = "FormRequestEdit";
            this.Text = "Заявка";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
