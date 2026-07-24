using System.Collections;

Generator world = new Generator();
Character player = new Character(50,3);
int room = 1;

Console.WriteLine("########## Gold Dungeon ##########");

while (player.healthPoints > 0 && room < 11)
{
    int choose = world.WorldEvent();
    Console.ReadKey();
    Console.Clear();
    if (choose == 1)
    {
        Console.WriteLine($"Has caido en una trampa");
        player.getDamage();
    }
    else if (choose == 2)
    {
        Console.WriteLine($"Has visto algo brillante");
        player.getCoin();
        
    }
    else if (choose == 3)
    {
        Console.WriteLine($"Este lugar parece seguro");
        player.heal(15);
    }

    Console.WriteLine($"Habitacion: {room} \nVida: {player.healthPoints} \nOro: {player.coins} \nPosiones: {player.potions}");
    room++;
    Console.ReadKey();
}

if (player.healthPoints <= 0)
{   Console.Clear();
    Console.WriteLine($"Has muerto en la habitacion {room}, haz perdido un botin de {player.coins} monedas de oro");
}
else
{
    Console.Clear();
    Console.WriteLine($"Felicidades, haz superado la Dungeon y has conseguido un botin de {player.coins} monedas de oro");
}