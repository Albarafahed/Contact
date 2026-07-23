using _02.ContactsServiceLayer.Services;
using System.Net.NetworkInformation;
using ContactsSystem.Contracts.Contact;
namespace ContactsSystem.Presentation.WinForms
{
    public partial class frmAddEditContact : Form
    {
        private readonly ContactService _contactService;
        private readonly CountryService _countryService;
        public enum enMode { AddNew = 0, Update = 1 };

        private enMode _Mode;

        private int _ContactID;

        private ContactDT? _Contact;


        public frmAddEditContact(CountryService countryService, ContactService contactService, int ContactID)
        {
            InitializeComponent();

            _countryService = countryService;
            _contactService = contactService;
            _ContactID = ContactID;


            if (_ContactID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

        }




        private void _FillCountriesInComboBox()
        {

            cbCountry.DataSource =
                 _countryService.GetAllCountries();


            cbCountry.DisplayMember = "CountryName";

            cbCountry.ValueMember = "CountryId";

        }




        private void _LoadData()
        {

            _FillCountriesInComboBox();


            cbCountry.SelectedValue = 0;



            // Add New

            if (_Mode == enMode.AddNew)
            {

                lblMode.Text = "Add New Contact";


                _Contact = new ContactDT();


                return;

            }



            // Update


            _Contact =
                _contactService.GetContactById(_ContactID);



            if (_Contact == null)
            {

                MessageBox.Show(
                    "This form will be closed because no Contact with ID = "
                    + _ContactID);


                this.Close();

                return;

            }




            lblMode.Text =
                "Edit Contact ID = " + _ContactID;


            lblContactID.Text =
                _ContactID.ToString();



            txtFirstName.Text =
                _Contact.FirstName;


            txtLastName.Text =
                _Contact.LastName;


            txtEmail.Text =
                _Contact.Email;


            txtPhone.Text =
                _Contact.Phone;


            txtAddress.Text =
                _Contact.Address;


            dtpDateOfBirth.Value =
                _Contact.DateOfBirth;



            if (!string.IsNullOrEmpty(_Contact.ImagePath))
            {

                pictureBox1.Load(_Contact.ImagePath);

            }



            llRemoveImage.Visible =
                !string.IsNullOrEmpty(_Contact.ImagePath);



            cbCountry.SelectedValue =
                _Contact.CountryId;


        }





        private void frmContact_Load(object sender, EventArgs e)
        {

            _LoadData();

        }






        private void btnSave_Click(object sender, EventArgs e)
        {

            if (_Contact == null)
            {
                MessageBox.Show("Contact is not loaded.");
                return;
            }

            if (cbCountry.SelectedValue == null)
            {
                MessageBox.Show("Please select a country.");
                return;
            }

            _Contact.FirstName =
                txtFirstName.Text;


            _Contact.LastName =
                txtLastName.Text;


            _Contact.Email =
                txtEmail.Text;


            _Contact.Phone =
                txtPhone.Text;


            _Contact.Address =
                txtAddress.Text;



            _Contact.DateOfBirth =
                dtpDateOfBirth.Value;



            _Contact.CountryId =
                (int)cbCountry.SelectedValue;




            if (pictureBox1.ImageLocation != null)

                _Contact.ImagePath =
                    pictureBox1.ImageLocation;

            else

                _Contact.ImagePath = "";





            if (_contactService.Save(_Contact) == true)
            {

                MessageBox.Show(
                    "Data Saved Successfully.");

            }
            else
            {

                MessageBox.Show(
                    "Error: Data Is not Saved Successfully.");

            }





            _Mode = enMode.Update;


            _ContactID = _Contact.ContactId;


            lblMode.Text =
                "Edit Contact ID = " + _Contact.ContactId;


            lblContactID.Text =
                _Contact.ContactId.ToString();


        }







        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();

        }







        private void llOpenFileDialog_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            openFileDialog1.Filter =
                "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";


            openFileDialog1.FilterIndex = 1;


            openFileDialog1.RestoreDirectory = true;



            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {

                pictureBox1.Load(openFileDialog1.FileName);

            }


        }







        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            pictureBox1.ImageLocation = null;

            llRemoveImage.Visible = false;

        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}