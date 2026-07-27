
public class Character
{
    public int healthPoints { get; set; }
    public int potions { get; set; }
    public int coins { get; set; }
    public Character(int healthPoints, int potions)
    {
        this.healthPoints = healthPoints;
        this.potions = potions;
        coins = 0;
    }
    
    public void getDamage(int damage)
    {
        healthPoints -= damage;
        Console.WriteLine($"El jugador ha recibido {damage} puntos de dmage");
        
    }

    public void getCoin(int gold)
    {
        coins += gold;
        Console.WriteLine($"El jugador ha obtenido {gold} monedas de oro");
    }
    
    public void heal (int heal)
    {
        if (healthPoints < 50 && potions > 0)
        {
            potions--;
            healthPoints += heal;
            Console.WriteLine($"El jugador se ha curado {heal} puntos de vida");
        }
        else
        {
            Console.WriteLine($"El jugador no se ha curado");
        }

        
    }
}