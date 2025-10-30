using Microsoft.Maui.Controls;
using Desafio30.Views;

namespace Desafio30
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void CadastrarClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(Cadastro1));
        }

        
    }
}
