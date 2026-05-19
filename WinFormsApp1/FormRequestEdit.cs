using System;
using System.Windows.Forms;
using WinFormsApp1.DAL;

namespace WinFormsApp1
{
    public partial class FormRequestEdit : Form
    {
        private readonly RequestRepository _repo = new RequestRepository();
        private int? _requestId;

        public FormRequestEdit() : this(null) { }

        public FormRequestEdit(int? requestId)
        {
            InitializeComponent();
            _requestId = requestId;
            if (requestId.HasValue) LoadRequest(requestId.Value);
        }

        private void LoadRequest(int id)
        {
            // minimal load logic omitted for brevity
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // minimal save: not fully implemented, placeholder
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
