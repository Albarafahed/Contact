using Microsoft.Extensions.DependencyInjection;

namespace ContactsSystem.Presentation.WinForms.Navigation;

public class FormNavigator : IFormNavigator
{
    private readonly IServiceScopeFactory _scopeFactory;

    public FormNavigator(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public void ShowDialog<TForm>(params object[] parameters)
        where TForm : Form
    {
        using IServiceScope scope =
            _scopeFactory.CreateScope();

        TForm form =
            ActivatorUtilities.CreateInstance<TForm>(
                scope.ServiceProvider,
                parameters);

        form.ShowDialog();
    }

    public void Show<TForm>(params object[] parameters)
        where TForm : Form
    {
        IServiceScope scope =
            _scopeFactory.CreateScope();

        TForm form =
            ActivatorUtilities.CreateInstance<TForm>(
                scope.ServiceProvider,
                parameters);

        form.FormClosed += (_, _) =>
        {
            scope.Dispose();
        };

        form.Show();
    }
}