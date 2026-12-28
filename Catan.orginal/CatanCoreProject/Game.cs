using System;
namespace catan.core
{
    public class Game   
    {
        public Player[] Players { get; private set; }
        private int playerCounter = 0;  //shows how many players we have in a game
        private int currentPlayerIndex = -1; //show the index of the player who's turn is
        public Player CurrentPlayer;    //show who's players turn is 

        public Game(int count)
        {
            if (count == 3 || count == 4)
            {
                Players = new Player[count];
            }
            else
                throw new ArgumentException("Player number invalid");
        }
    
        public void AddPlayer(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("String is invalid");

            else if (playerCounter < Players.Length)
            {
                Player newPlayer = new Player(name);
                Players[playerCounter] = newPlayer;
                playerCounter++;
            }
            else
                throw new InvalidOperationException("maximum player number reached");
        }
    
        public void NextTurn()
        {
            if (playerCounter <= 0)
                throw new InvalidOperationException("Wrong numbers of users");
            currentPlayerIndex++;
            currentPlayerIndex %= playerCounter;
            CurrentPlayer = Players[currentPlayerIndex];
        }
    
    
    }
}
