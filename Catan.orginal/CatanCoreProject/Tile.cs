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
            if (!Enum.IsDefined(typeof(LandType), type))
                throw new ArgumentException("Invalid Land Type!");
            if (type == LandType.Desert)
            {
                if (diceNumber == 0)
                {
                    Type = type;
                    DiceNumber = diceNumber;
                    return;
                }
                else
                    throw new ArgumentException("Desert must have dicenumber 0");
            }
            if (diceNumber > 12 || diceNumber == 7 || diceNumber < 2)
                throw new ArgumentException("All land's dicenumber must be between 2 and 12 (except for 7) and only desert have 0");
            
            Type = type;
            DiceNumber = diceNumber;
            HasRobber = hasRobber;
        }

    }
}
