using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            ApplyDesign();
        }

        private void ApplyDesign()
        {
            // Основные стили формы
            DesignHelper.StyleForm(this);

            // Стиль TextBox
            var textBoxes = new[] { txtFullName, txtPhone, txtEmail, txtPassport, txtCity, txtAddress };
            foreach (var tb in textBoxes)
            {
                DesignHelper.StyleTextBox(tb);
            }

            // Стиль RichTextBox
            DesignHelper.StyleRichTextBox(rtbNotes);

            // Стиль кнопок
            DesignHelper.StyleButton(btnSave, ButtonType.Success);
            DesignHelper.StyleButton(btnCancel, ButtonType.Danger);
            btnSave.Size = new Size(310, 40);
            btnCancel.Size = new Size(310, 40);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                // Попробуем сохранить через репозиторий
                var repo = new DAL.ClientRepository();
                // Разбиваем ФИО на имя и фамилию простым способом
                var names = txtFullName.Text.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                string firstName = names.Length > 0 ? names[0] : txtFullName.Text.Trim();
                string lastName = names.Length > 1 ? names[1] : "";

                bool ok = repo.AddClient(firstName, lastName, txtEmail.Text.Trim(), txtPhone.Text.Trim(), txtCity.Text.Trim(), "", txtPassport.Text.Trim());
                if (ok)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Пожалуйста, введите ФИО", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Пожалуйста, введите телефон", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Пожалуйста, введите email", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
