namespace MauiAppTeste1;
using MauiAppTeste1.Views.Dashboards;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();


    }


       protected override Window CreateWindow(IActivationState? activationState)
    {
        // 1. Crie sua página inicial, envolvida em uma NavigationPage 
        //    (para permitir navegação Push/Pop e ter uma barra de título)
        var initialPage = new NavigationPage(new AlunosPage());

        // 2. Crie uma nova Window e atribua sua página a ela
        return new Window(initialPage);
    }
}
