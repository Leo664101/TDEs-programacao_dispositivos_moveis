using System.Text.RegularExpressions; // Importe para usar Expressões Regulares

namespace MathGame;

public partial class MainPage : ContentPage
{
    // Variáveis de Estado do Jogo
    private int _score;
    private int _currentQuestionNumber;
    private const int TotalQuestions = 10;
    private int _correctAnswer;
    private readonly List<string> _selectedOperations = new();
    private readonly Random _random = new();

    // Timer
    private IDispatcherTimer? _timer;
    private int _timeLeft;

    public MainPage()
    {
        InitializeComponent();
        InitializeGame();
    }

    private void InitializeGame()
    {
        // Popula o seletor de dificuldade
        DifficultyPicker.ItemsSource = new List<string>
        {
            "Fácil (1-10)",
            "Médio (1-50)",
            "Difícil (1-100)"
        };
        DifficultyPicker.SelectedIndex = 0; // Padrão é Fácil

        // Configura o timer
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTimerTick;
    }

    // --- NOVO MÉTODO PARA VALIDAÇÃO DE ENTRADA ---
    private void OnAnswerTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = sender as Entry;
        if (entry == null || string.IsNullOrEmpty(entry.Text))
            return;

        // Usa Regex para manter apenas os números. O traço é permitido no início para números negativos.
        string sanitizedText = Regex.Replace(entry.Text, "[^0-9-]", "");

        // Garante que o traço só exista no primeiro caractere
        if (sanitizedText.LastIndexOf('-') > 0)
        {
            sanitizedText = sanitizedText.Remove(sanitizedText.LastIndexOf('-'), 1);
        }

        if (entry.Text != sanitizedText)
        {
            entry.Text = sanitizedText;
        }
    }

    private void OnStartGameClicked(object sender, EventArgs e)
    {
        _selectedOperations.Clear();
        if (AdditionCheckBox.IsChecked) _selectedOperations.Add("+");
        if (SubtractionCheckBox.IsChecked) _selectedOperations.Add("-");
        if (MultiplicationCheckBox.IsChecked) _selectedOperations.Add("x");
        if (DivisionCheckBox.IsChecked) _selectedOperations.Add("/");

        if (_selectedOperations.Any())
        {
            StartGame();
        }
        else
        {
            DisplayAlert("Atenção", "Você precisa selecionar pelo menos uma operação matemática para começar.", "OK");
        }
    }

    private void StartGame()
    {
        InitialSetupLayout.IsVisible = false;
        GameLayout.IsVisible = true;
        FeedbackLabel.IsVisible = false;

        _score = 0;
        _currentQuestionNumber = 0;
        ScoreLabel.Text = _score.ToString();

        NextQuestion();
    }

    private void NextQuestion()
    {
        if (_currentQuestionNumber >= TotalQuestions)
        {
            EndGame();
            return;
        }
        _currentQuestionNumber++;
        QuestionCountLabel.Text = $"{_currentQuestionNumber}/{TotalQuestions}";

        AnswerEntry.Text = string.Empty;
        FeedbackLabel.IsVisible = false;
        ConfirmButton.IsEnabled = true;

        GenerateQuestion();
        StartTimer();
    }

    private void GenerateQuestion()
    {
        var difficulty = DifficultyPicker.SelectedIndex;
        var (min, max) = difficulty switch
        {
            1 => (1, 50),  // Médio
            2 => (1, 100), // Difícil
            _ => (1, 10)   // Fácil
        };

        var operation = _selectedOperations[_random.Next(_selectedOperations.Count)];
        int num1 = _random.Next(min, max + 1);
        int num2 = _random.Next(min, max + 1);

        switch (operation)
        {
            case "+":
                _correctAnswer = num1 + num2;
                break;
            case "-":
                if (num1 < num2) (num1, num2) = (num2, num1);
                _correctAnswer = num1 - num2;
                break;
            case "x":
                _correctAnswer = num1 * num2;
                break;
            case "/":
                num2 = _random.Next(1, 11);
                _correctAnswer = _random.Next(1, 11);
                num1 = num2 * _correctAnswer;
                break;
        }
        QuestionLabel.Text = $"{num1} {operation} {num2} = ?";
    }

    private void StartTimer()
    {
        _timeLeft = 30;
        TimerLabel.Text = $"{_timeLeft}s";
        TimerLabel.TextColor = Colors.Green;
        _timer?.Start();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _timeLeft--;
        TimerLabel.Text = $"{_timeLeft}s";

        if (_timeLeft > 20)
        {
            TimerLabel.TextColor = Colors.Green; // 30-21 segundos
        }
        else if (_timeLeft > 10)
        {
            TimerLabel.TextColor = Color.Parse("#FFEB3B"); // 20-11 segundos (Amarelo)
        }
        else
        {
            TimerLabel.TextColor = Colors.Red; // 10-0 segundos
        }

        if (_timeLeft <= 0)
        {
            _timer?.Stop();
            ShowFeedback(false);
        }
    }

    private void OnConfirmClicked(object sender, EventArgs e)
    {
        if (int.TryParse(AnswerEntry.Text, out int userAnswer))
        {
            CheckAnswer(userAnswer);
        }
        else
        {
            CheckAnswer(null);
        }
    }

    private void CheckAnswer(int? userAnswer)
    {
        _timer?.Stop();
        ConfirmButton.IsEnabled = false;
        bool isCorrect = userAnswer.HasValue && userAnswer.Value == _correctAnswer;
        ShowFeedback(isCorrect);
    }

    private async void ShowFeedback(bool isCorrect)
    {
        FeedbackLabel.IsVisible = true;
        if (isCorrect)
        {
            var pointsGained = CalculatePoints();
            _score += pointsGained;
            ScoreLabel.Text = _score.ToString();
            FeedbackLabel.Text = $"Correto! +{pointsGained} pontos";
            FeedbackLabel.BackgroundColor = Color.Parse("#4CAF50");
        }
        else
        {
            FeedbackLabel.Text = $"Errado! A resposta era {_correctAnswer}";
            FeedbackLabel.BackgroundColor = Color.Parse("#F44336");
        }

        await Task.Delay(2000);
        NextQuestion();
    }

    private int CalculatePoints()
    {
        var difficulty = DifficultyPicker.SelectedIndex;
        var basePoints = difficulty switch
        {
            1 => 15,
            2 => 20,
            _ => 10
        };
        var speedBonus = _timeLeft / 2;
        return basePoints + speedBonus;
    }

    private async void EndGame()
    {
        var performance = _score switch
        {
            >= 250 => "Excelente!",
            >= 150 => "Muito Bom!",
            _ => "Continue Praticando!"
        };

        await DisplayAlert("Fim de Jogo!", $"Sua pontuação final foi: {_score}\nPerformance: {performance}", "Jogar Novamente");

        GameLayout.IsVisible = false;
        InitialSetupLayout.IsVisible = true;
        QuestionCountLabel.Text = "0/10";
        TimerLabel.Text = "30s";
        TimerLabel.TextColor = Colors.Green; // Cor volta para verde no reset
        ScoreLabel.Text = "0";
    }
}