namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double precoAlcool = double.Parse(txtPrecoAlcool.Text);
                double precoGasolina = double.Parse(txtPrecoGasolina.Text);
                double resultado = precoAlcool / precoGasolina;

                string mensagem = "";

                if (resultado >= 0.7)
                {
                    mensagem = "Melhor utilizar Gasolina";
                }
                else
                {
                    mensagem = "Melhor utilizar Álcool";
                }

                DisplayAlert("Resultado", mensagem, "OK");
            }
            catch (Exception ex)
            {
                DisplayAlert("Erro", ex.Message, "OK");
            }
        }
    }
}
