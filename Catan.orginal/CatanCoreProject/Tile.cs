using System;
using System.Collections.Generic;
using System.Text;


namespace Catan.Core
{
    public class Tile
    {
        public LandType Type { get; set; }

        public bool HasRobber { get; set; }
        public int DiceNumber { get; set; }

        public Tile(LandType type, int diceNumber, bool hasRobber)
        { 
           
        }

    }
}
