using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
        private readonly TourRepository _tourRepository = new TourRepository();

        public Form3()
        {
            InitializeComponent();
            ApplyDesign();
        }

        private void ApplyDesign()
        {
            // Основные стили формы
            DesignHelper.StyleForm(this);

            // Стиль TextBox
            DesignHelper.StyleTextBox(txtTourName);
            DesignHelper.StyleTextBox(txtCountry);
            DesignHelper.StyleTextBox(txtCity);

            // Стиль NumericUpDown
            DesignHelper.StyleNumericUpDown(numDuration);
            DesignHelper.StyleNumericUpDown(numPrice);

            // Стиль RichTextBox
            DesignHelper.StyleRichTextBox(rtbDescription);

            // Стиль GroupBox
            DesignHelper.StyleGroupBox(gbPreview);

            // Стиль кнопок
            DesignHelper.StyleButton(btnSave, ButtonType.Success);
            DesignHelper.StyleButton(btnCancel, ButtonType.Danger);
            btnSave.Size = new Size(280, 40);
            btnCancel.Size = new Size(280, 40);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                try
                {
                    bool success = _tourRepository.AddTour(
                        tourName: txtTourName.Text.Trim(),
                        country: txtCountry.Text.Trim(),
                        city: txtCity.Text.Trim(),
                        duration: (int)numDuration.Value,
                        price: numPrice.Value,
                        description: rtbDescription.Text.Trim(),
                        isHot: false,
                        discountPercent: 0,
                        availablePlaces: 10
                    );

                    if (success)
                    {
                        MessageBox.Show("✅ Тур успешно добавлен в базу данных!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("❌ Ошибка при сохранении тура", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Txt_TextChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void Num_ValueChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            lblPreviewTitle.Text = $"Название: {(string.IsNullOrEmpty(txtTourName.Text) ? "-" : txtTourName.Text)}";
            lblPreviewCountry.Text = $"Страна: {(string.IsNullOrEmpty(txtCountry.Text) ? "-" : txtCountry.Text)}";
            lblPreviewCity.Text = $"Город: {(string.IsNullOrEmpty(txtCity.Text) ? "-" : txtCity.Text)}";
            lblPreviewDuration.Text = $"Дней: {numDuration.Value}";
            lblPreviewPrice.Text = $"Цена: {numPrice.Value} ₽";
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtTourName.Text))
            {
                MessageBox.Show("Пожалуйста, введите название тура", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCountry.Text))
            {
                MessageBox.Show("Пожалуйста, введите страну", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCity.Text))
            {
                MessageBox.Show("Пожалуйста, введите город", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void lblPreviewTitle_Click(object sender, EventArgs e)
         {

        }
    }
}
