using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            ApplyDesign();
            InitializeReports();
        }

        private void ApplyDesign()
        {
            // Основные стили формы
            DesignHelper.StyleForm(this);

            // Стиль GroupBox
            DesignHelper.StyleGroupBox(gbPopularTours);

            // Стиль кнопок
            DesignHelper.StyleButton(btnExport, ButtonType.Info);
            DesignHelper.StyleButton(btnRefresh, ButtonType.Info);
            DesignHelper.StyleButton(btnClose, ButtonType.Danger);
            btnExport.Size = new Size(240, 40);
            btnRefresh.Size = new Size(240, 40);
            btnClose.Size = new Size(240, 40);

            // Стиль панелей
            pnlChart.BackColor = Color.White;
            gbPopularTours.BackColor = Color.White;
        }

        private void InitializeReports()
        {
            // Создаем прогресс-бары для популярных направлений
            var destinations = new[]
            {
                ("Турция", 85),
                ("Египет", 72),
                ("ОАЭ", 65),
                ("Греция", 58),
                ("Таиланд", 45)
            };

            int yPosition = 10;
            foreach (var (name, percentage) in destinations)
            {
                // Label с названием
                var lblName = new Label
                {
                    Text = $"{name}:",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.FromArgb(44, 62, 80),
                    Location = new Point(10, yPosition),
                    Size = new Size(100, 20)
                };
                pnlProgressBars.Controls.Add(lblName);

                // Panel для прогресс-бара
                var pnlBar = new Panel
                {
                    BackColor = Color.FromArgb(189, 195, 199),
                    Location = new Point(110, yPosition),
                    Size = new Size(400, 20),
                    BorderStyle = BorderStyle.FixedSingle
                };
                pnlProgressBars.Controls.Add(pnlBar);

                // Заполненный прогресс
                var pnlFill = new Panel
                {
                    BackColor = Color.FromArgb(52, 152, 219),
                    Location = new Point(0, 0),
                    Size = new Size((int)(400 * percentage / 100), 20)
                };
                pnlBar.Controls.Add(pnlFill);

                // Процент
                var lblPercent = new Label
                {
                    Text = $"{percentage}%",
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(350, yPosition),
                    Size = new Size(50, 20)
                };
                pnlProgressBars.Controls.Add(lblPercent);

                yPosition += 30;
            }
        }

        private void PnlChart_Paint(object sender, PaintEventArgs e)
        {
            // Рисуем график продаж
            var g = e.Graphics;
            g.Clear(Color.White);

            // Данные для графика
            int[] sales = { 150000, 200000, 175000, 250000, 220000, 300000, 280000, 320000, 350000, 400000, 380000, 450000 };
            string[] months = { "Янв", "Фев", "Мар", "Апр", "Май", "Июн", "Июл", "Авг", "Сен", "Окт", "Ноя", "Дек" };

            int width = pnlChart.Width - 40;
            int height = pnlChart.Height - 80;
            int margin = 30;
            int yStart = pnlChart.Height - 30;

            // Рисуем оси
            using (var pen = new Pen(Color.FromArgb(189, 195, 199), 2))
            {
                // Ось X
                g.DrawLine(pen, margin, yStart, margin + width, yStart);
                // Ось Y
                g.DrawLine(pen, margin, yStart, margin, margin);
            }

            // Максимальное значение
            int maxValue = 450000;
            float scaleX = (float)width / sales.Length;
            float scaleY = (float)height / maxValue;

            // Рисуем столбцы
            using (var brush = new SolidBrush(Color.FromArgb(52, 152, 219)))
            {
                for (int i = 0; i < sales.Length; i++)
                {
                    float x = margin + i * scaleX;
                    float barHeight = sales[i] * scaleY;
                    float y = yStart - barHeight;

                    g.FillRectangle(brush, x + 5, y, scaleX - 10, barHeight);

                    // Подпись месяца
                    using (var font = new Font("Segoe UI", 8))
                    {
                        g.DrawString(months[i], font, Brushes.DarkGray, x + 5, yStart + 5);
                    }
                }
            }

            // Легенда
            using (var font = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(44, 62, 80)))
            {
                g.DrawString("Продажи по месяцам (₽)", font, brush, margin, margin - 20);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            // Предоставляем пользователю диалог для экспорта
            using var sfd = new SaveFileDialog();
            sfd.Filter = "Excel 97-2003 (*.xls)|*.xls|CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            sfd.FileName = "reports_export.xls";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                System.IO.File.WriteAllText(sfd.FileName, "Отчёт экспортирован. Добавьте логику экспорта.", System.Text.Encoding.UTF8);
                MessageBox.Show("Экспорт завершён (заглушка)", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            pnlChart.Invalidate();
            MessageBox.Show("Отчеты обновлены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
