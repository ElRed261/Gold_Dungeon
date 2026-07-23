Random generador  = new Random();
int playerLife = 50;
int gold = 0;
int potion = 3;
int exploredRoom = 0;

while ( playerLife > 0 && exploredRoom < 10)
{
    int randomEvent = generador.Next(1, 4);
    Console.ReadKey();
    Console.Clear();
    
    if (randomEvent == 1)
    {
        playerLife = playerLife - generador.Next(10,21);
        Console.WriteLine($"El jugador a recibido daño, ahora tiene {playerLife} de vida");
    }
    
    else if (randomEvent == 2)
    {
        int newGold = generador.Next(50,101);
        gold = gold + newGold;
        Console.WriteLine($"El jugador ha encontrado {newGold} monedas de oro");
    }
    else if (randomEvent == 3)
    {
        if (potion > 0 && playerLife < 50)
        {
            potion--;
            playerLife = playerLife + 15;
            Console.WriteLine($"El jugador ha encontrado un lugar de descanso, ha usado una posion y se ha curado 15 puntos de vida, Ahora posee {playerLife} puntos de vida");
        }
        else
        {
            Console.WriteLine($"El jugador ha encontrado un  lugar seguro para descansar.");
        }
    }
    exploredRoom++;
    
    Console.WriteLine($"Las estadísticas son: \n {exploredRoom} \n {playerLife}  de vida \n {gold}  de oro \n {potion}  pociones");
}

if (playerLife <= 0)
{
    Console.WriteLine($"Has muerto en la Dungeon, has perdido un botin de {gold} monedas de oro");
}
else
{
    Console.WriteLine($"Felicidades, has logrado salir de la Dungeon con un botin de  {gold} monedas de oro");
}
