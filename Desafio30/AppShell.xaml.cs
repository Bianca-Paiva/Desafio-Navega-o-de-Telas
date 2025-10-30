using Desafio30.Views;
using Microsoft.Maui.Controls;

namespace Desafio30
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Cadastro1), typeof(Desafio30.Views.Cadastro1));
            Routing.RegisterRoute(nameof(FimCadastro), typeof(Desafio30.Views.FimCadastro));
        }
    }
}
