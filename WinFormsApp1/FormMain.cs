using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public class FormMain : Form
    {
        private Button btnTours;
        private Button btnClients;
        private Button btnRequests;
        private Button btnReports;
        private Button btnExit;

        public FormMain()
        {
            InitializeComponent();
            ApplyDesign();
        }

        private void InitializeComponent()
        {
            this.Text = "Турагентство - Главная";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(480, 260);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            btnTours = new Button { Text = "✈️ Туры", Width = 200, Height = 40, Left = 140, Top = 20 };
            btnClients = new Button { Text = "👥 Клиенты", Width = 200, Height = 40, Left = 140, Top = 70 };
            btnRequests = new Button { Text = "📋 Заявки", Width = 200, Height = 40, Left = 140, Top = 120 };
            btnReports = new Button { Text = "📊 Отчет", Width = 95, Height = 35, Left = 140, Top = 180 };
            btnExit = new Button { Text = "❌ Выход", Width = 95, Height = 35, Left = 245, Top = 180 };

            btnTours.Click += BtnTours_Click;
            btnClients.Click += BtnClients_Click;
            btnRequests.Click += BtnRequests_Click;
            btnReports.Click += BtnReports_Click;
            btnExit.Click += BtnExit_Click;

            this.Controls.Add(btnTours);
            this.Controls.Add(btnClients);
            this.Controls.Add(btnRequests);
            this.Controls.Add(btnReports);
            this.Controls.Add(btnExit);
        }

        private void ApplyDesign()
        {
            DesignHelper.StyleForm(this);
            DesignHelper.StyleButton(btnTours, ButtonType.Primary);
            DesignHelper.StyleButton(btnClients, ButtonType.Primary);
            DesignHelper.StyleButton(btnRequests, ButtonType.Primary);
            DesignHelper.StyleButton(btnReports, ButtonType.Primary);
            DesignHelper.StyleButton(btnExit, ButtonType.Danger);
        }

        private void BtnTours_Click(object? sender, EventArgs e)
        {
            try
            {
                Navigation.ToTours();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии туров: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClients_Click(object? sender, EventArgs e)
        {
            try
            {
                Navigation.ToClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии клиентов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRequests_Click(object? sender, EventArgs e)
        {
            try
            {
                Navigation.ToRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии заявок: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReports_Click(object? sender, EventArgs e)
        {
            try
            {
                Navigation.ToReports();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии отчётов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SessionManager.ClearSession();
                var login = new Form1();
                login.Show();
                this.Close();
            }
        }
    }
}
