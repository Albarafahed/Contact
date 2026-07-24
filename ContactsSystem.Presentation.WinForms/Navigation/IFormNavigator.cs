using System.Windows.Forms;

namespace ContactsSystem.Presentation.WinForms.Navigation;

public interface IFormNavigator
{
    TForm Create<TForm>(params object[] parameters)
        where TForm : Form;

    void ShowDialog<TForm>(params object[] parameters)
        where TForm : Form;

    void Show<TForm>(params object[] parameters)
        where TForm : Form;
}