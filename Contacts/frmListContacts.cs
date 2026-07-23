

using _02.ContactsServiceLayer.Services;

namespace _01.ContactsPresentationLayer
{
    public partial class frmListContacts : Form
    {
        private readonly ContactService _contactService;
        private readonly CountryService _countryService;
        public frmListContacts(ContactService contactService, CountryService countryService)
        {
            InitializeComponent();
            _contactService = contactService;
            _countryService = countryService;
        }

        private void _RefreshContactsList()
        {
            dgvAllContacts.DataSource = _contactService?.GetAllContacts();
        }

       

        private void dgvAllContacts_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
          //  MessageBox.Show(dgvAllContacts.CurrentRow.Cells[0].Value.ToString());
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            frmAddEditContact frm = new frmAddEditContact(_countryService,_contactService,(int) dgvAllContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            
            _RefreshContactsList();


        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvAllContacts.CurrentRow == null) return;

            var contactId = (int)dgvAllContacts.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are you sure you want to delete contact [" + contactId + "]", "Confirm Delete", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                if (_contactService?.DeleteContact(contactId) == true)
                {
                    MessageBox.Show($"Contact Deleted Successfully. {contactId}");
                    _RefreshContactsList();
                }
                else
                {
                    MessageBox.Show("Contact is not deleted.");
                }
            }
        }


        private void frmListContacts_Load(object sender, EventArgs e)
        {

            _RefreshContactsList();


        }

        private void btnAddNewContact_Click(object sender, EventArgs e)
        {
            frmAddEditContact frm = new frmAddEditContact(_countryService, _contactService, -1);
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void dgvAllContacts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

        }

        private void dgvAllContacts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dgvAllContacts.CurrentRow.Cells[0].Value.ToString();
            textBox2.Text = dgvAllContacts.CurrentRow.Cells[1].Value.ToString();
            textBox3.Text = dgvAllContacts.CurrentRow.Cells[2].Value.ToString();

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
