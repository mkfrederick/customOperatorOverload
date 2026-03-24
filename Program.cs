namespace customOperatorOverload
{
    internal class Program
    {
        public enum Rank
        {
            ACE = 1,
            TWO = 2,
            THREE = 3,
            FOUR = 4,
            FIVE = 5,
            SIX = 6,
            SEVEN = 7,
            EIGHT = 8,
            NINE = 9,
            TEN = 10,
            JACK = 11,
            QUEEN = 12,
            KING = 13
        }
        public enum Suit
        {
            SPADES = 1,
            HEARTS = 2,
            CLUBS = 3,
            DIAMONDS = 4
        }
        public class Card
        {
            Rank rank;
            Suit suit;
            public Card() //default ace of spades
            {
                rank = (Rank)1;
                suit = (Suit)1;
            }
            public Card(int r, int s)
            {
                rank = (Rank)r;
                suit = (Suit)s;
            }
            public Rank GetRank()
            {
                return rank;
            }
            public Suit GetSuit()
            {
                return suit;
            }
            public void SetRank(Rank r)
            {
                rank = r;
            }
            public string GetRankString()
            {
                return rank.ToString();
            }
            public string GetSuitString()
            {
                return suit.ToString();
            }
            public string GetFullCard()
            {
                return this.GetRankString() + " of " + this.GetSuitString();
            }
            //increase card rank by 1
            public static Card operator ++(Card c)
            {
                if (c.GetRank() == (Rank)13) //cannot increase
                {
                    return c;
                }
                c.SetRank((Rank)(c.GetRank() + 1));
                return c;
            }
            //check if equal
            public static bool operator ==(Card l, Card r)
            {
                if (l.GetRank() == r.GetRank() && l.GetSuit() == r.GetSuit())
                {
                    return true;
                }
                return false;
            }
            //check if not equal
            public static bool operator !=(Card l, Card r)
            {
                return !(l == r);
            }
            //add card ranks (keeps suit of l card)
            public static Card operator +(Card l, Card r)
            {
                Card c = new Card(1, (int)l.GetSuit());
                int i = (int)l.GetRank() + (int)r.GetRank();
                if (i > 13) //max: King
                {
                    c.SetRank((Rank)13);
                }
                else
                {
                    c.SetRank((Rank)i);
                }
                return c;
            }
        }


        static void Main(string[] args)
        {
            Card c0 = new Card(); //A of s --> 2 of s
            Card c1 = new Card(13, 4); // K of d
            Card c2 = new Card(2, 1); //2 of s
            Card c3 = new Card(5, 1); //5 of s
            Card c4 = c2 + c3; //2 of s + 5 of s = 7 of s
            Card c5 = c0 + c1; //A of s + K of d = K of s

            //testing ++
            string s0i = c0.GetFullCard();
            c0++;
            Console.WriteLine(s0i + "++ --> " + c0.GetFullCard());

            string s1i = c1.GetFullCard();
            c1++;
            Console.WriteLine(s1i + "++ --> " + c1.GetFullCard());

            //testing ==/!=
            if (c2 == c0)
            {
                Console.WriteLine(c2.GetFullCard() + " == " + c0.GetFullCard() + " pass");
            }
            else
            {
                Console.WriteLine("fail");
            }
            if (c1 != c0)
            {
                Console.WriteLine(c1.GetFullCard() + " != " + c0.GetFullCard() + " pass");
            }
            else
            {
                Console.WriteLine("fail");
            }

            //testing +
            Console.WriteLine("Note: For LeftCard + RightCard = NewCard, the NewCard keeps the LeftCard's suit");
            Console.WriteLine(c2.GetFullCard() + " + " + c3.GetFullCard() + " = " + c4.GetFullCard());
            Console.WriteLine(c0.GetFullCard() + " + " + c1.GetFullCard() + " = " + c5.GetFullCard());
        }
    }
}
