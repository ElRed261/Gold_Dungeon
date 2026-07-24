Personaje player = new Personaje(3,50);
GeneradorEventos world = new GeneradorEventos();
int exploredRoom = 0;

while (player.healthPoint > 0 && exploredRoom < 10)
{
    Console.ReadKey();
    Console.Clear();
    int envent = world.GetEvent();

    if (envent == 1)
    {
        int damage = world.DamageCalculated();
        player.Damage(damage);
    }
    else if (envent == 2)
    {
        int gold = world.GoldCalculated();
        player.earnGold(gold);
    }
    else if (envent == 3)
    {
        player.PotionUse();
    }
    exploredRoom++;
    
    Console.WriteLine($"Vida: {player.healthPoint} \nDinero: {player.moneda}  \nPociones: {player.potion}");
}

if (player.healthPoint == 0)
{
    Console.WriteLine($"Has muerto, has perdido {player.moneda} de monedas de oro");
}
else
{
    Console.WriteLine($"Felicidades, has superado la Dungeon, has obtenido un botin de {player.moneda} monedas de oro");
}