using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiectFinal
{
    internal class Dealer : proiectBlackJack 
    {
        public void dealerTurn()
        {
            while (calculateHandValue(dealerCards) < 17)
            {
                dealerCards.Add(DrawCard());
            }
        }

        public bool IsBust()
        {
            return getDealerHandValue() > 21;
        }

        public bool HasBlackjack()
        {
            return getDealerHandValue() == 21 && dealerCards.Count == 2;
        }
    }
}
