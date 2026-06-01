using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiectFinal
{
    internal class EndGame
    {

        public string showWinner(Player player, Dealer dealer)
        {
            int playerValue = player.getPlayerHandValue();
            int dealerValue = dealer.getDealerHandValue();

            if (player.IsBust())
            {
                return "Ai pierdut! Ai depășit 21.";
            }
            if (dealer.IsBust())
            {
                return "Ai câștigat! Dealer a depășit 21.";
            }
            if (playerValue > dealerValue)
            {
                return "Ai câștigat!";
            }
            if (playerValue < dealerValue)
            {
                return "Ai pierdut!";
            }
            return "Egalitate!";
        }


    }
}