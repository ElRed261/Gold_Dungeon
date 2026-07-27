using System.Collections;
using System.Numerics;

Generator world = new Generator();
Character player = new Character(50,3);
Weapon sword = new Weapon("Luz de luna", "Fisico",5);
Weapon club = new Weapon("Garrote improvisado","Fisico",3);
Enemy goblin = new Enemy("Goblin", 50);
Room dungeon = new Room("Habitacion");
int room = 1;
    
Console.WriteLine("########## Gold Dungeon ##########");

while (player.healthPoints > 0 && room < 11)
{
    int choose = world.WorldEvent();
    Console.ReadKey();
    Console.Clear();
    if (choose == 1)
    {
        dungeon.trap();
        player.getDamage(world.Damage());
    }
    else if (choose == 2)
    {
        dungeon.treasure();
        player.getCoin(world.Gold());
        
    }
    else if (choose == 3)
    {
        dungeon.safePlace();
        player.heal(15);
    }
    else if (choose == 4)
    {
        dungeon.fight();
        while (player.healthPoints > 0 && goblin.healthPoints > 0)
        {
            int turn = 1;
            int whoAtk = world.WhoAtk();
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("########## Battle ##########");
            if (whoAtk == 1)
            {
                Console.WriteLine($"Has atacado a un {goblin.name}");
                goblin.getDamage(world.Damage()+sword.baseDamage);
                    
            }
            else if (whoAtk == 2)
            {
                Console.WriteLine($"Has sido atacado por un {goblin.name}");
                player.getDamage(world.Damage()+club.baseDamage);
            }
            Console.WriteLine($"Turno: {turn} \nVida Jugador: {player.healthPoints}  \nVida Enemigo: {goblin.healthPoints}");
            turn++;
        }
        Console.Clear();
        
     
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
