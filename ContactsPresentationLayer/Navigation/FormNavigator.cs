using Microsoft.Extensions.DependencyInjection;

namespace ContactsSystem.Presentation.WinForms.Navigation;

public class FormNavigator : IFormNavigator
{
    private readonly IServiceProvider _serviceProvider;

    public FormNavigator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public TForm Create<TForm>(params object[] parameters)
        where TForm : Form
    {
        return ActivatorUtilities.CreateInstance<TForm>(
            _serviceProvider,
            parameters);
    }

    public void ShowDialog<TForm>(params object[] parameters)
        where TForm : Form
    {
        using TForm form = Create<TForm>(parameters);

        form.ShowDialog();
    }

    public void Show<TForm>(params object[] parameters)
        where TForm : Form
    {
        TForm form = Create<TForm>(parameters);

        form.Show();
    }
}