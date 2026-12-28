using Catan.Core;

namespace catan.core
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

        public void AddResource(ResourceType type, int amount)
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


        public void RemoveResource(ResourceType type, int amount)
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

        public int GetResourceAmount(ResourceType type)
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

        public bool HasReesource(ResourceType type, int amount)
        {
            if (amount < 0)
                throw new ArgumentException("Invalid amount of resources(must be larger than 0");

            if (amount <= GetResourceAmount(type))
                return true;
            else
                return false;
        }

        public bool CanSpendResource(Dictionary<ResourceType, int> cost)
        {
            foreach(KeyValuePair<ResourceType, int> item in cost)
            {
                if (!HasReesource(item.Key, item.Value))
                    return false;
            }
            return true;
        }
    }
}
