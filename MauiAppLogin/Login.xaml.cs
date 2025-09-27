using System.Threading.Tasks;

namespace MauiAppLogin;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
		try
		{
			List<DadosUsuario> lista_usuario = new List<DadosUsuario>()
			{
					new DadosUsuario()
					{
						Usuario = "Antro",
						Senha = "Orgia"
					},
					new DadosUsuario()
					{
						Usuario = "tantan",
						Senha = "depredando"
					}
			};

			DadosUsuario dados_digitados = new DadosUsuario()
			{

				Usuario = txt_Usuario.Text,
				Senha = txt_senha.Text

			};

			if (lista_usuario.Any(i => (dados_digitados.Usuario == i.Usuario &&
			dados_digitados.Senha == i.Senha)))
			{
				await SecureStorage.Default.SetAsync(
					"usuario_logado", dados_digitados.Usuario);

				App.Current.MainPage = new Protegida();
			}
			else
			{
				throw new Exception("Usuario ou senha incorreto!");
			}

		}
		catch (Exception ex)
		{
			await DisplayAlert("ops", ex.Message, "fechar");
		}

    }
}