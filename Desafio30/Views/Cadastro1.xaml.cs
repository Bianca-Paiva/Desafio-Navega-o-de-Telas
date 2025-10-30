namespace Desafio30.Views;

public partial class Cadastro1 : ContentPage
{
	public Cadastro1()
	{
		InitializeComponent();
	}

    private async void CadastrarClicked(object sender, EventArgs e)
    {
        // 1. Obter dados dos campos
        string nome = NomeEntry.Text;
        string email = EmailEntry.Text;
        string senha = SenhaEntry.Text;

        // 2. VALIDAÇÃO: Verifica se algum campo está vazio
        if (string.IsNullOrWhiteSpace(nome) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrEmpty(senha))
        {
            // Exibe o alerta de erro (3 argumentos!)
            await DisplayAlert("Ops!", "Preencha todos os campos", "OK");
            return;
        }

        await Shell.Current.GoToAsync(nameof(FimCadastro));
    }

    private async void CancelarClicked(object sender, EventArgs e)
	{

		await Shell.Current.GoToAsync("..");
    }
}