using System;
using Microsoft.Maui.Controls;

namespace MauiApp4
{
    public partial class MainPage : ContentPage
    {
        // Gabarito
        private readonly Dictionary<string, string> respostasCorretas = new()
        {
            {"Q1", "C#"},
            {"Q2", "Extensible Application Markup Language"},
            {"Q3", "Windows, Android, iOS e MacOS"},
            {"Q4", "Microsoft"},
            {"Q5", "C#"}
        };

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnVerificarClicked(object sender, EventArgs e)
        {
            int acertos = 0;
            int total = respostasCorretas.Count;

            // Resetar cores antes de corrigir
            foreach (var view in PerguntasLayout.Children)
            {
                if (view is RadioButton rb)
                    rb.TextColor = Colors.Black;
            }

            // Corrigir questões
            foreach (var questao in respostasCorretas)
            {
                string respostaCerta = questao.Value;
                string respostaSelecionada = GetRespostaSelecionada(questao.Key);

                // Pinta a resposta correta de verde
                foreach (var view in PerguntasLayout.Children)
                {
                    if (view is RadioButton rb && rb.GroupName == questao.Key)
                    {
                        if (rb.Value?.ToString() == respostaCerta)
                            rb.TextColor = Colors.Green;

                        if (rb.IsChecked && rb.Value?.ToString() != respostaCerta)
                            rb.TextColor = Colors.Red;
                    }
                }

                if (respostaSelecionada == respostaCerta)
                    acertos++;
            }

            int erros = total - acertos;
            double porcentagem = (double)acertos / total * 100;

            string mensagem;
            if (porcentagem >= 90)
                mensagem = "Excelente! Você domina .NET MAUI!";
            else if (porcentagem >= 70)
                mensagem = "Muito bom! Continue estudando!";
            else if (porcentagem >= 50)
                mensagem = "Bom trabalho! Há espaço para melhorar.";
            else
                mensagem = "Continue estudando e pratique mais!";

            ResultadoLabel.Text =
                $"Acertos: {acertos}\nErros: {erros}\n" +
                $"Porcentagem: {porcentagem:F2}%\n\n{mensagem}";
        }

        private string GetRespostaSelecionada(string groupName)
        {
            foreach (var view in PerguntasLayout.Children)
            {
                if (view is RadioButton rb && rb.GroupName == groupName && rb.IsChecked)
                    return rb.Value?.ToString();
            }
            return "";
        }

        private void OnReiniciarClicked(object sender, EventArgs e)
        {
            // Desmarca e reseta todas as respostas
            foreach (var view in PerguntasLayout.Children)
            {
                if (view is RadioButton rb)
                {
                    rb.IsChecked = false;
                    rb.TextColor = Colors.Black;
                }
            }

            // Limpa o resultado
            ResultadoLabel.Text = string.Empty;
        }

    }
}
