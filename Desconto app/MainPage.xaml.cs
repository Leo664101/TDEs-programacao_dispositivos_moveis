namespace DescontoApp
{
    public partial class MainPage : ContentPage
    {
        String sNome;

        public MainPage()
        {
            InitializeComponent();

            sNome = String.Empty;
        }

        private async void btCalcular_Clicked(object sender, EventArgs e)
        {
            float fValor = Convert.ToSingle(txValor.Text);
            float fDesconto = Convert.ToSingle(txDesconto.Text);
            float fNovoPreco = fValor - (fValor * (fDesconto / 100.0f));

            sNome = await DisplayPromptAsync("Nome", "Digite seu nome: ", "OK");
            await DisplayAlert("Olá " + sNome, "Valor com desconto R$ " + String.Format("{0:f2}", fNovoPreco), "OK", "Cancelar");
            txNovoValor.Text = String.Format("{0:f2}", fNovoPreco);
        }
    }
}
