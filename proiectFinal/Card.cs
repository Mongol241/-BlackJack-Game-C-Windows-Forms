using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proiectFinal
{
    internal class Card
    {
        public int cardValue;
        public string cardRank;
        public string cardSuit;

        public Card(int value, string suit , string rank)
        {
            this.cardValue = value;
            this.cardSuit = suit;
            this.cardRank = rank;
        }
    }
}
