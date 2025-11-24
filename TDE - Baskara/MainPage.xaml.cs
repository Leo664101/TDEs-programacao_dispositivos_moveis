namespace MauiApp4;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        // Validação simples
        if (!double.TryParse(aEntry.Text, out double a) ||
            !double.TryParse(bEntry.Text, out double b) ||
            !double.TryParse(cEntry.Text, out double c))
        {
            resultadoLabel.Text = "Digite apenas números válidos!";
            return;
        }

        if (a == 0)
        {
            resultadoLabel.Text = "O valor de A não pode ser 0.";
            return;
        }

        double delta = b * b - 4 * a * c;

        if (delta < 0)
        {
            resultadoLabel.Text = "Sem raízes reais.";
            return;
        }

        double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
        double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

        resultadoLabel.Text = $"x' = {x1}, x'' = {x2}";
    }
}
