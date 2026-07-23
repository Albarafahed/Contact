

namespace _01.ContactsPresentationLayer
{
    public partial class frmListContacts : Form
    {
        public frmListContacts()
        {
            InitializeComponent();
        }

        private void _RefreshContactsList()
        {
            dgvAllContacts.DataSource = Program.ContactService?.GetAllContacts();
        }

       

        private void dgvAllContacts_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
          //  MessageBox.Show(dgvAllContacts.CurrentRow.Cells[0].Value.ToString());
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            frmAddEditContact frm = new frmAddEditContact((int) dgvAllContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            
            _RefreshContactsList();


        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
          if(  MessageBox.Show("Are you sure you want to delete contact [" + dgvAllContacts.CurrentRow.Cells[0] + "]","Confirm Delete",MessageBoxButtons.OKCancel)==DialogResult.OK)

            {

                //Perform Delele and refresh
               if( Program.ContactService?.DeleteContact((int)dgvAllContacts.CurrentRow.Cells[0].Value) == true)
                {
                    MessageBox.Show($"Contact Deleted Successfully.{dgvAllContacts.CurrentRow.Cells[0].Value}");
                    _RefreshContactsList();
                    
                } 

               else
                    MessageBox.Show("Contact is not deleted.");

            }
          

        }
       

        private void frmListContacts_Load(object sender, EventArgs e)
        {

            _RefreshContactsList();


        }

        private void btnAddNewContact_Click(object sender, EventArgs e)
        {
            frmAddEditContact frm = new frmAddEditContact(-1);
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
