using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace proiectFinal
{
    internal class Player : proiectBlackJack
    {

        public void Hit()
        {
            Card newCard = DrawCard();

            if (newCard != null)
            {
                playerCards.Add(newCard);
            }
        }

        public bool IsBust()
        {
            return getPlayerHandValue() > 21;
        }

        public bool HasBlackjack()
        {
            return getPlayerHandValue() == 21 && playerCards.Count == 2;
        }
    }
}
