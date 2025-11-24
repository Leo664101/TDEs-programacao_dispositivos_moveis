namespace MauiApp4;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        // Validação de entradas
        if (!double.TryParse(axEntry.Text, out double ax) ||
            !double.TryParse(ayEntry.Text, out double ay) ||
            !double.TryParse(azEntry.Text, out double az) ||
            !double.TryParse(bxEntry.Text, out double bx) ||
            !double.TryParse(byEntry.Text, out double by) ||
            !double.TryParse(bzEntry.Text, out double bz))
        {
            resultadoLabel.Text = "Digite apenas números válidos!";
            return;
        }

        // Fórmula da distância 3D
        double distancia = Math.Sqrt(
            Math.Pow(bx - ax, 2) +
            Math.Pow(by - ay, 2) +
            Math.Pow(bz - az, 2)
        );

        resultadoLabel.Text = $"Distância = {distancia}";
    }
}
