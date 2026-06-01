using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace proiectFinal
{
    internal class proiectBlackJack
    {
        protected Deck deck;
        protected List<Card> playerCards = new List<Card>();
        protected List<Card> dealerCards = new List<Card>();

        public proiectBlackJack()
        {
            deck = new Deck();
            deck.Shuffle();
        }

        public void DealInitialCards()
        {
            playerCards.Clear();
            dealerCards.Clear();

            playerCards.Add(deck.DrawCard());
            playerCards.Add(deck.DrawCard());

            dealerCards.Add(deck.DrawCard());
            dealerCards.Add(deck.DrawCard());
        }

        public Card DrawCard()
        {
            return deck.DrawCard();
        }

        public int calculateHandValue(List<Card> hand)
        {
            int value = 0;
            int aceCount = 0;

            foreach (Card card in hand)
            {
                value += card.cardValue;
                if (card.cardRank == "As")
                {
                    aceCount++;
                }
            }

            while (value > 21 && aceCount > 0)
            {
                value -= 10;
                aceCount--;
            }

            return value;
        }

        public int getPlayerHandValue()
        {
            return calculateHandValue(playerCards);
        }
        public int getDealerHandValue()
        {
            return calculateHandValue(dealerCards);
        }
    }
}
