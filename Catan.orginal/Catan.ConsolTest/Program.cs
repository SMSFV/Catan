using Catan.Core;
using System.Collections.Specialized;
using System.Runtime.InteropServices;

Game game = new Game(3);
Player pl1 = new Player("ali");

pl1.AddResource(Catan.Core.Enum.Wood, 5);
pl1.RemoveResource(Catan.Core.Enum.Wood, 1);



