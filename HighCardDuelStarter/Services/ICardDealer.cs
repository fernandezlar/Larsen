using HighCardDuelStarter.Models;

namespace HighCardDuelStarter.Services;

public interface ICardDealer
{
    object DealCard();
    Card DrawCard();
}
