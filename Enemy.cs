public class Enemy
{
    public string   name { get; set; }
    public int    healthPoints { get; set; }

    public Enemy(string name, int healthPoints)
    {
        this.name = name;
        this.healthPoints = healthPoints;
    }
    
    public void getDamage(int damage)
    {
        healthPoints -= damage;
        Console.WriteLine($"El Enemigo ha recibido {damage} puntos de dmage");
        
    }

}