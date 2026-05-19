using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public partial class FormClients : Form
    {
        private readonly ClientRepository _clientRepo = new ClientRepository();

        public FormClients()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            var list = _clientRepo.GetAllClients() ?? new System.Collections.Generic.List<Client>();
            dgvClients.DataSource = list.Select(c => new { c.ClientId, c.FirstName, c.LastName, c.Email, c.Phone, c.City }).ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var f = new FormClientEdit();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadClients();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["ClientId"].Value);
            using var f = new FormClientEdit(id);
            if (f.ShowDialog() == DialogResult.OK) LoadClients();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["ClientId"].Value);
            if (MessageBox.Show("Удалить клиента?", "Подтвердите", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _clientRepo.DeleteClient(id);
                LoadClients();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Close current dialog to return to main menu
            this.Close();
        }
    }
}
