using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public class ClientsForm : Form
    {
        private DataGridView dgv;
        private TextBox txtFullName, txtEmail, txtPhone, txtCity;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnHome;
        private readonly ClientRepository _repo = new ClientRepository();
        private List<Client> allClients = new();

        public ClientsForm()
        {
            InitializeComponent();
            ApplyDesign();
            LoadClients();
        }

        private void InitializeComponent()
        {
            this.Text = "Клиенты";
            this.ClientSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView { Left = 10, Top = 10, Width = 560, Height = 520, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            var lblName = new Label { Text = "ФИО", Left = 580, Top = 10, Width = 300 };
            txtFullName = new TextBox { Left = 580, Top = 35, Width = 300 };
            var lblEmail = new Label { Text = "Email", Left = 580, Top = 70, Width = 300 };
            txtEmail = new TextBox { Left = 580, Top = 95, Width = 300 };
            var lblPhone = new Label { Text = "Телефон", Left = 580, Top = 130, Width = 300 };
            txtPhone = new TextBox { Left = 580, Top = 155, Width = 300 };
            var lblCity = new Label { Text = "Город", Left = 580, Top = 190, Width = 300 };
            txtCity = new TextBox { Left = 580, Top = 215, Width = 300 };

            btnAdd = new Button { Text = "➕ Добавить", Left = 580, Top = 260, Width = 300 };
            btnEdit = new Button { Text = "✏️ Изменить", Left = 580, Top = 300, Width = 300 };
            btnDelete = new Button { Text = "🗑️ Удалить", Left = 580, Top = 340, Width = 300 };
            btnRefresh = new Button { Text = "🔄 Обновить", Left = 580, Top = 380, Width = 140 };
            btnHome = new Button { Text = "🏠 На главную", Left = 740, Top = 380, Width = 140 };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadClients();
            btnHome.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { dgv, lblName, txtFullName, lblEmail, txtEmail, lblPhone, txtPhone, lblCity, txtCity, btnAdd, btnEdit, btnDelete, btnRefresh, btnHome });
        }

        private void ApplyDesign()
        {
            DesignHelper.StyleForm(this);
            DesignHelper.StyleDataGridView(dgv);
            DesignHelper.StyleButton(btnAdd, ButtonType.Success);
            DesignHelper.StyleButton(btnEdit, ButtonType.Warning);
            DesignHelper.StyleButton(btnDelete, ButtonType.Danger);
            DesignHelper.StyleButton(btnRefresh, ButtonType.Info);
            DesignHelper.StyleButton(btnHome, ButtonType.Primary);
        }

        private void LoadClients()
        {
            allClients = _repo.GetAllClients() ?? new List<Client>();
            dgv.DataSource = allClients.Select(c => new { c.ClientId, FullName = c.ToString(), c.Email, c.Phone, c.City }).ToList();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            var parts = (txtFullName.Text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) { MessageBox.Show("Введите ФИО (имя и фамилия)"); return; }
            var first = parts[0]; var last = parts.Length > 1 ? parts[1] : "";
            if (_repo.AddClient(first, last, txtEmail.Text.Trim(), txtPhone.Text.Trim(), txtCity.Text.Trim(), "", ""))
            {
                LoadClients();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Выберите клиента"); return; }
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ClientId"].Value);
            var parts = (txtFullName.Text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) { MessageBox.Show("Введите ФИО (имя и фамилия)"); return; }
            var first = parts[0]; var last = parts.Length > 1 ? parts[1] : "";
            if (_repo.UpdateClient(id, first, last, txtEmail.Text.Trim(), txtPhone.Text.Trim(), txtCity.Text.Trim(), "", ""))
            {
                LoadClients();
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Выберите клиента"); return; }
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["ClientId"].Value);
            if (MessageBox.Show("Удалить клиента?", "Подтвердите", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (_repo.DeleteClient(id)) LoadClients();
            }
        }
    }
}
