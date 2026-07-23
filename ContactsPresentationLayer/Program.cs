using _01.ContactsPresentationLayer;
using _02.ContactsServiceLayer.Services;
using _03.ContactsRepositoryLayer.Repositories;
using _04.ContactsEFCoreLayer.Data;

static class Program
{

    public static ContactService? ContactService;
    public static CountryService? CountryService;


    [STAThread]
    static void Main()
    {


        var context = DbContextFactory.Create();


        var contactRepository =
            new ContactRepository(context);


        var countryRepository =
            new CountryRepository(context);



        ContactService =
            new ContactService(contactRepository);



        CountryService =
            new CountryService(countryRepository);



        ApplicationConfiguration.Initialize();


        Application.Run(new frmListContacts());

    }

}