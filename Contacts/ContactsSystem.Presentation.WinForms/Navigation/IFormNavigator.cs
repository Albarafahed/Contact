using System.Windows.Forms;

namespace ContactsSystem.Presentation.WinForms.Navigation;

public interface IFormNavigator
{
    void ShowDialog<TForm>(params object[] parameters)
        where TForm : Form;

    void Show<TForm>(params object[] parameters)
        where TForm : Form;
}