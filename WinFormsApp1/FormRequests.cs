using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public partial class FormRequests : Form
    {
        private readonly RequestRepository _repo = new RequestRepository();

        public FormRequests()
        {
            InitializeComponent();
            LoadRequests();
        }

        private void LoadRequests()
        {
            var list = _repo.GetAllRequests() ?? new System.Collections.Generic.List<Request>();
            dgvRequests.DataSource = list.Select(r => new { r.RequestId, r.RequestDate, r.ClientId, r.TourId, r.Status, r.TotalPrice }).ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var f = new FormRequestEdit();
            if (f.ShowDialog() == DialogResult.OK) LoadRequests();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvRequests.SelectedRows[0].Cells["RequestId"].Value);
            using var f = new FormRequestEdit(id);
            if (f.ShowDialog() == DialogResult.OK) LoadRequests();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRequests.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvRequests.SelectedRows[0].Cells["RequestId"].Value);
            if (MessageBox.Show("Отменить заявку?", "Подтвердите", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _repo.UpdateRequestStatus(id, "Отменена");
                LoadRequests();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
