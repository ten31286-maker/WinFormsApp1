using System;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public partial class FormClientEdit : Form
    {
        private readonly ClientRepository _repo = new ClientRepository();
        private int? _clientId;

        public FormClientEdit() : this(null) { }

        public FormClientEdit(int? clientId)
        {
            InitializeComponent();
            _clientId = clientId;
            if (clientId.HasValue) LoadClient(clientId.Value);
        }

        private void LoadClient(int id)
        {
            var c = _repo.GetClientById(id);
            if (c == null) return;
            txtFirst.Text = c.FirstName;
            txtLast.Text = c.LastName;
            txtEmail.Text = c.Email;
            txtPhone.Text = c.Phone;
            txtCity.Text = c.City;
            txtPassport.Text = c.Passport;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_clientId.HasValue)
            {
                _repo.UpdateClient(_clientId.Value, txtFirst.Text, txtLast.Text, txtEmail.Text, txtPhone.Text, txtCity.Text, txtCountry.Text, txtPassport.Text);
            }
            else
            {
                _repo.AddClient(txtFirst.Text, txtLast.Text, txtEmail.Text, txtPhone.Text, txtCity.Text, txtCountry.Text, txtPassport.Text);
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
