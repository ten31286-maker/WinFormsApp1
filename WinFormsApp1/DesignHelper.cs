using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace WinFormsApp1
{
    /// <summary>
    /// Вспомогательный класс для применения единого дизайна ко всем элементам формы
    /// </summary>
    public static class DesignHelper
    {
        private static readonly Color PrimaryColor = Color.FromArgb(0, 120, 215);
        private static readonly Color SuccessColor = Color.FromArgb(40, 167, 69);
        private static readonly Color DangerColor = Color.FromArgb(220, 53, 69);
        private static readonly Color InfoColor = Color.FromArgb(17, 130, 210);
        private static readonly Color WarningColor = Color.FromArgb(255, 193, 7);
        private static readonly Color BackgroundColor = Color.FromArgb(240, 240, 240);
        private static readonly Color TextColor = Color.FromArgb(51, 51, 51);
        private static readonly Color BorderColor = Color.FromArgb(200, 200, 200);

        /// <summary>
        /// Применяет стиль к форме
        /// </summary>
        public static void StyleForm(Form form)
        {
            form.BackColor = BackgroundColor;
            form.ForeColor = TextColor;
            form.Font = new Font("Segoe UI", 10F);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimumSize = new Size(400, 300);
        }

        /// <summary>
        /// Попытаемся включить двойную буферизацию для уменьшения мерцания
        /// </summary>
        private static void EnableDoubleBuffering(Control ctl)
        {
            try
            {
                var prop = ctl.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
                prop?.SetValue(ctl, true, null);
            }
            catch
            {
                // игнорируем, если доступ невозможен
            }
        }

        /// <summary>
        /// Применяет стиль к TextBox
        /// </summary>
        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = Color.White;
            textBox.ForeColor = TextColor;
            textBox.Font = new Font("Segoe UI", 10F);
            textBox.BorderStyle = BorderStyle.Fixed3D;
            textBox.Padding = new Padding(5);
        }

        /// <summary>
        /// Применяет стиль к RichTextBox
        /// </summary>
        public static void StyleRichTextBox(RichTextBox richTextBox)
        {
            richTextBox.BackColor = Color.White;
            richTextBox.ForeColor = TextColor;
            richTextBox.Font = new Font("Segoe UI", 10F);
            richTextBox.BorderStyle = BorderStyle.Fixed3D;
        }

        /// <summary>
        /// Применяет стиль к NumericUpDown
        /// </summary>
        public static void StyleNumericUpDown(NumericUpDown numericUpDown)
        {
            numericUpDown.BackColor = Color.White;
            numericUpDown.ForeColor = TextColor;
            numericUpDown.Font = new Font("Segoe UI", 10F);
            numericUpDown.BorderStyle = BorderStyle.Fixed3D;
        }

        /// <summary>
        /// Применяет стиль к кнопке в зависимости от типа
        /// </summary>
        public static void StyleButton(Button button, ButtonType buttonType)
        {
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.Padding = new Padding(10);
            button.Height = 40;

            Color backColor = buttonType switch
            {
                ButtonType.Primary => PrimaryColor,
                ButtonType.Success => SuccessColor,
                ButtonType.Danger => DangerColor,
                ButtonType.Info => InfoColor,
                ButtonType.Warning => WarningColor,
                _ => PrimaryColor
            };

            button.BackColor = backColor;
            button.ForeColor = Color.White;

            // Добавляем обработчик для эффекта наведения
            button.MouseEnter += (s, e) =>
            {
                if (s is Button btn)
                {
                    btn.BackColor = AdjustBrightness(btn.BackColor, 1.2);
                }
            };

            button.MouseLeave += (s, e) =>
            {
                if (s is Button btn)
                {
                    btn.BackColor = buttonType switch
                    {
                        ButtonType.Primary => PrimaryColor,
                        ButtonType.Success => SuccessColor,
                        ButtonType.Danger => DangerColor,
                        ButtonType.Info => InfoColor,
                        ButtonType.Warning => WarningColor,
                        _ => PrimaryColor
                    };
                }
            };
        }

        /// <summary>
        /// Применяет стиль к GroupBox
        /// </summary>
        public static void StyleGroupBox(GroupBox groupBox)
        {
            groupBox.BackColor = Color.White;
            groupBox.ForeColor = TextColor;
            groupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        /// <summary>
        /// Применяет стиль к DataGridView
        /// </summary>
        public static void StyleDataGridView(DataGridView dataGridView)
        {
            dataGridView.BackgroundColor = Color.White;
            dataGridView.ForeColor = TextColor;
            dataGridView.Font = new Font("Segoe UI", 10F);
            dataGridView.GridColor = BorderColor;
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.RowHeadersDefaultCellStyle.BackColor = BackgroundColor;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridView.ColumnHeadersHeight = 48;
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dataGridView.BorderStyle = BorderStyle.FixedSingle;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.RowTemplate.Height = 36;
            dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView.DefaultCellStyle.SelectionBackColor = AdjustBrightness(PrimaryColor, 0.9);
            dataGridView.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.MultiSelect = false;

            // Уменьшаем мерцание
            EnableDoubleBuffering(dataGridView);
        }

        /// <summary>
        /// Применяет стиль к StatusStrip
        /// </summary>
        public static void StyleStatusStrip(StatusStrip statusStrip)
        {
            statusStrip.BackColor = PrimaryColor;
            statusStrip.ForeColor = Color.White;
            statusStrip.Font = new Font("Segoe UI", 9F);
        }

        /// <summary>
        /// Применяет стиль к Label
        /// </summary>
        public static void StyleLabel(Label label)
        {
            label.BackColor = Color.Transparent;
            label.ForeColor = TextColor;
            label.Font = new Font("Segoe UI", 10F);
        }

        /// <summary>
        /// Применяет стиль к ComboBox
        /// </summary>
        public static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = Color.White;
            comboBox.ForeColor = TextColor;
            comboBox.Font = new Font("Segoe UI", 10F);
            comboBox.FlatStyle = FlatStyle.Flat;
        }

        /// <summary>
        /// Применяет стиль к CheckBox
        /// </summary>
        public static void StyleCheckBox(CheckBox checkBox)
        {
            checkBox.BackColor = Color.Transparent;
            checkBox.ForeColor = TextColor;
            checkBox.Font = new Font("Segoe UI", 10F);
        }

        /// <summary>
        /// Применяет стиль к RadioButton
        /// </summary>
        public static void StyleRadioButton(RadioButton radioButton)
        {
            radioButton.BackColor = Color.Transparent;
            radioButton.ForeColor = TextColor;
            radioButton.Font = new Font("Segoe UI", 10F);
        }

        /// <summary>
        /// Применяет стиль к MenuStrip
        /// </summary>
        public static void StyleMenuStrip(MenuStrip menuStrip)
        {
            menuStrip.BackColor = PrimaryColor;
            menuStrip.ForeColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 10F);
        }

        /// <summary>
        /// Применяет стиль к ToolStrip
        /// </summary>
        public static void StyleToolStrip(ToolStrip toolStrip)
        {
            toolStrip.BackColor = PrimaryColor;
            toolStrip.ForeColor = Color.White;
            toolStrip.Font = new Font("Segoe UI", 10F);
        }

        /// <summary>
        /// Применяет стиль к ListBox
        /// </summary>
        public static void StyleListBox(ListBox listBox)
        {
            listBox.BackColor = Color.White;
            listBox.ForeColor = TextColor;
            listBox.Font = new Font("Segoe UI", 10F);
            listBox.BorderStyle = BorderStyle.Fixed3D;
        }

        /// <summary>
        /// Применяет стиль к TreeView
        /// </summary>
        public static void StyleTreeView(TreeView treeView)
        {
            treeView.BackColor = Color.White;
            treeView.ForeColor = TextColor;
            treeView.Font = new Font("Segoe UI", 10F);
            treeView.BorderStyle = BorderStyle.Fixed3D;
        }

        /// <summary>
        /// Вспомогательный метод для изменения яркости цвета
        /// </summary>
        private static Color AdjustBrightness(Color color, double factor)
        {
            return Color.FromArgb(
                Math.Min(255, (int)(color.R * factor)),
                Math.Min(255, (int)(color.G * factor)),
                Math.Min(255, (int)(color.B * factor))
            );
        }
    }
}
