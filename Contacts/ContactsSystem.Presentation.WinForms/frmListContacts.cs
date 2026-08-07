#pragma warning disable IDE1006
using ContactsSystem.Presentation.WinForms.Navigation;
using ContactsSystem.Services.Services;
using Microsoft.Extensions.DependencyInjection;
namespace ContactsSystem.Presentation.WinForms
{
    public partial class frmListContacts : Form
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IFormNavigator _navigator;

        public frmListContacts(
      IServiceScopeFactory scopeFactory,
      IFormNavigator navigator)
        {
            InitializeComponent();

            _scopeFactory = scopeFactory;
            _navigator = navigator;
        }

        private async Task RefreshContactsListAsync()
        {
            using IServiceScope scope =
                _scopeFactory.CreateScope();

            var contactService =
                scope.ServiceProvider
                    .GetRequiredService<ContactService>();

            dgvAllContacts.DataSource =
                await contactService.GetAllContactsAsync();
        }

        private async void frmListContacts_Load(object sender, EventArgs e)
        {
            await RefreshContactsListAsync();
        }

        private async void btnAddNewContact_Click(object sender, EventArgs e)
        {
            _navigator.ShowDialog<frmAddEditContact>(-1);

            await RefreshContactsListAsync();
        }

        private async void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvAllContacts.CurrentRow == null)
                return;

            int contactId =
                (int)dgvAllContacts.CurrentRow.Cells[0].Value;

            _navigator.ShowDialog<frmAddEditContact>(contactId);

            await RefreshContactsListAsync();
        }

        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvAllContacts.CurrentRow == null)
                return;

            int contactId =
                (int)dgvAllContacts.CurrentRow.Cells[0].Value;

            if (MessageBox.Show(
                $"Are you sure you want to delete contact [{contactId}]?",
                "Confirm Delete",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) != DialogResult.OK)
            {
                return;
            }

            bool deleted;

            using (IServiceScope scope =
                   _scopeFactory.CreateScope())
            {
                var contactService =
                    scope.ServiceProvider
                        .GetRequiredService<ContactService>();

                deleted =
                    await contactService
                        .DeleteContactAsync(contactId);
            }

            if (deleted)
            {
                MessageBox.Show("Contact deleted successfully.");

                await RefreshContactsListAsync();
            }
            else
            {
                MessageBox.Show("Contact was not deleted.");
            }
        }

        private void dgvAllContacts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvAllContacts.CurrentRow == null)
                return;

            textBox1.Text =
                dgvAllContacts.CurrentRow.Cells[0].Value?.ToString();

            textBox2.Text =
                dgvAllContacts.CurrentRow.Cells[1].Value?.ToString();

            textBox3.Text =
                dgvAllContacts.CurrentRow.Cells[2].Value?.ToString();
        }

    }
}