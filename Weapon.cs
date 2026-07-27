public class Weapon
{
    public string name { get; set; }
    public string type { get; set; }
    public int baseDamage { get; set; }
    
    public Weapon (string name, string type, int baseDamage)
    {
        this.name = name;
        this.type = type;
        this.baseDamage = baseDamage;
    }
    
    public int Hit()
    {
        return baseDamage;
    }
}