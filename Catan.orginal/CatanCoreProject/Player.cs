using Catan.Core;
using System.Text;

namespace Catan.Core
{
    public class Player
    {
        public string Name { get; private set; }
        public int Points { get; private set; }
        public int City_Parts { get; private set; }
        public int Village_Parts { get; private set; }
        public int Cities { get; private set; }
        public int Village { get; private set; }
        public int Wood { get; private set; }
        public int Ore { get; private set; }
        public int Brick { get; private set; }
        public int Wool { get; private set; }
        public int Wheat { get; private set; }
        public int Road_Parts { get; private set; }
        public int Roads { get; private set; }

        public Player(string name)
        {
            Name = name;
            Points = 0; City_Parts = 4; Village_Parts = 5; Cities = 0;
            Wool = 0; Wheat = 0; Ore = 0; Brick = 0; Wood = 0;
            Roads = 0; Road_Parts = 15;
        }

        public void AddPoint(int amount)
        {
            if (amount > 0)
                Points += amount;
            return;
        }

        public void AddPoint()
        {
            Points++;
        }

        public void AddResource(ResourceType type, int amount)  //increasses the amount of resources type a player have
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid amount of resource(must be larger than 0)");
            switch (type)
            {
                case ResourceType.Wool:
                    Wool += amount; break;
                case ResourceType.Wood:
                    Wood += amount; break;
                case ResourceType.Ore:
                    Ore += amount; break;
                case ResourceType.Brick:
                    Brick += amount; break;
                case ResourceType.Wheat:
                    Wheat += amount; break;
                default:
                    throw new ArgumentException("Invalid resource type");
            }

        }


        public void RemoveResource(ResourceType type, int amount) //Decrease the number of resources type that a player has
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid amount of resource(must be larger than 0)");
            switch (type)
            {
                case ResourceType.Wool:
                    if (Wool < amount)
                        throw new InvalidOperationException("Not enough Wool");
                    Wool -= amount; break;

                case ResourceType.Wood:
                    if (Wood < amount)
                        throw new InvalidOperationException("Not enough Wood");
                    Wood -= amount; break;

                case ResourceType.Ore:
                    if (Ore < amount)
                        throw new InvalidOperationException("Not enough Ore");
                    Ore -= amount; break;

                case ResourceType.Brick:
                    if (Brick < amount)
                        throw new InvalidOperationException("Not enough Brick");
                    Brick -= amount; break;

                case ResourceType.Wheat:
                    if (Wheat < amount)
                        throw new InvalidOperationException("Not enough Wheat");
                    Wheat -= amount; break;

                default:
                    throw new ArgumentException("Invalid resource type");
            }

        }

        public int GetResourceAmount(ResourceType type) //Shows how many of ResourceType a player have
        {
            switch (type)
            {
                case ResourceType.Wool:
                    return Wool;
                case ResourceType.Wood:
                    return Wood;
                case ResourceType.Wheat:
                    return Wheat;
                case ResourceType.Brick:
                    return Brick;
                case ResourceType.Ore:
                    return Ore;
                default: throw new ArgumentException("Invalid Resource Type");
            }

        }

        public bool HasResource(ResourceType type, int amount)  //check whether a player has this amount of resources type or not
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid amount of resources(must be larger than 0");

            if (amount <= GetResourceAmount(type))
                return true;
            else
                return false;
        }

        public bool TrySpendResource(Dictionary<ResourceType, int> cost)    // first check and then spend a amount of resources a player has to built things
        {
            if (cost == null) throw new ArgumentNullException("Invalid argument (Null)");
            
            foreach (KeyValuePair<ResourceType, int> item in cost)
            {
                if (!HasResource(item.Key, item.Value))
                    return false;
            }
            foreach (KeyValuePair<ResourceType, int> item in cost)
            {
                RemoveResource(item.Key, item.Value);
            }
            return true;
        }

        public bool HasBuildingPart(BuildingPartType type, int amount)  //checks if players has a number of a building part type
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid amount of building type(must be larger than 0");

            switch (type)
            {
                case BuildingPartType.Road:
                    if (Road_Parts >= amount)
                        return true;
                    break;

                case BuildingPartType.Village:
                    if (Village_Parts >= amount)
                        return true;
                    break;

                case BuildingPartType.City:
                    if (City_Parts >= amount)
                        return true;
                    break;

                default:
                    throw new ArgumentException("Invalid Building type(Road , Village , City");
            }

            return false;
        }

        public void RemoveBuildingParts (BuildingPartType type, int amount) //decrease the amount of building part type a player has
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid amount of Building type(must be larger than 0");

            if (!HasBuildingPart(type, amount))
                throw new InvalidOperationException("Not enough building part");

            switch (type)
            {
                case BuildingPartType.Road:
                    Road_Parts -= amount;
                    break;

                case BuildingPartType.Village:
                    Village_Parts -= amount;
                    break;

                case BuildingPartType.City:
                    City_Parts -= amount;
                    break;

                default:
                    throw new ArgumentException("Invalid Building type(Road , Village , City");
            }
        }
        
        public void AddBuildingParts(BuildingPartType type, int amount) //increase the amount of building part type a player has
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid amount of Building type(must be larger than 0");

            switch (type)
            {
                case BuildingPartType.Road:
                    if (Road_Parts >= 15)
                        throw new InvalidOperationException("Player reached the max amount of building part type (15)");
                    
                    Road_Parts += amount;
                    break;

                case BuildingPartType.Village:
                    if (Road_Parts >= 5)
                        throw new InvalidOperationException("Player reached the max amount of building part type (5)");
                    
                    Village_Parts += amount;
                    break;

                case BuildingPartType.City:
                    if (Road_Parts >= 4)
                        throw new InvalidOperationException("Player reached the max amount of building part type (4)");
                    
                    City_Parts += amount;
                    break;

                default:
                    throw new ArgumentException("Invalid Building type(Road , Village , City");
            }
        }

        public bool TrySpendBuildingParts(Dictionary<BuildingPartType , int > cost)
        {   
            if (cost == null) throw new ArgumentNullException("Invalid argument (Null)");
            
            foreach(KeyValuePair<BuildingPartType, int> item in cost)
            {
                if (!HasBuildingPart(item.Key, item.Value))
                    return false;
            }
            foreach(KeyValuePair<BuildingPartType , int> item in cost)
            {
                RemoveBuildingParts(item.Key, item.Value);
            }
            return true;
        }
    
    
    
    
    
    
    
    
    
    
    }
}
