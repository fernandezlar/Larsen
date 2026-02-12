using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HighCardDuelStarter.Models;
using HighCardDuelStarter.Repositories;
using HighCardDuelStarter.Services;
using Microsoft.Win32;

namespace HighCardDuelStarter.ViewModels;

public partial class MainViewModel : ObservableObject
{
    // NOTE: For the exam, this is "manual DI".
    // You can refactor to constructor injection later.

    private readonly IGameSessionRepository _repository;
    private readonly ICardDealer _dealer;                  
    private GameSession _session;

    public ObservableCollection<TurnResult> History { get; } = new ObservableCollection<TurnResult>(); // sacado de Lab1sem3
    [ObservableProperty]
    private string player1Name = "Player 1";

    [ObservableProperty]
    private string player2Name = "Player 2";

    [ObservableProperty]
    private string player1CurrentCard = "-";

    [ObservableProperty]
    private string player2CurrentCard = "-";

    [ObservableProperty]
    private string lastTurnSummary = "Press Draw Turn to start.";

    [ObservableProperty]
    private int player1Score;

    [ObservableProperty]
    private int player2Score;

    private int turnNumber = 0;

    public MainViewModel()
    {
        _repository = new InMemoryGameSessionRepository();
        _dealer = new RandomCardDealer();
        _session = new GameSession();
    }

    [RelayCommand]
    private void DrawTurn()
    {
        //aqui hubiera puesto el metodo para el boton DrawTurn con varios if que determinara el valor mas alto de cada carta
        //sin embargo, tengo la idea pero no se como comenzar, podria comenzar con dos variables
        //tambien iba a usar la clase TurnResult luego en la lista History agregaria el nuevo resultado
        var card1 = _dealer.DrawCard;
        var card2 = _dealer.DrawCard;
        turnNumber++;

        Player1CurrentCard = card1.ToString();
        Player2CurrentCard = card2.ToString();

        string winner;

        if(card1.Value > card2.Value)
        {
            Player1Score++;
            winner = Player1Name;
        }
        else if (card2.Value > card1.Value)
        {
            Player2Score++;
            winner = Player2Name;
        }
        else
        {
            winner = "Tie";
        }
        //algo asi pero tendria que investigar la manera correcta

    }

    [RelayCommand]
    private void ResetGame()
    {
        Player1Score = 0;
        Player2Score = 0;
        Player1CurrentCard = "-";
        Player2CurrentCard = "-";
        LastTurnSummary = "Press Draw Turn to start.";
        turnNumber = 0;
        History.Clear();
    }

    [RelayCommand]
    private void SaveGame()
    {
        _session.Player1Name = Player1Name;
        _session.Player2Name = Player2Name;
        _session.Player1Score = Player1Score;
        _session.Player2Score = Player2Score;
        _session.TurnNumber = turnNumber;
        _session.Player1CurrentCard = Player1CurrentCard;
        _session.Player2CurrentCard = Player2CurrentCard;
        _session.LastTurnSummary = LastTurnSummary;

        _repository.Save(_session);
    }
}
