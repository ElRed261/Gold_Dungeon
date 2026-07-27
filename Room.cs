public class Room
{
  public string name { get; set; }

  public Room(string name)
  {
    this.name = name;
  }

  public void trap()
  {
    Console.Write($"Ha caido en una trampa en la sala \n");
    
  }

  public void fight()
  {
    Console.WriteLine($"Has econtrado un enemigo en la sala");
  }

  public void treasure()
  {
    Console.WriteLine($"Has encontrado un tesoro en la sala");
  }

  public void safePlace()
  {
    Console.WriteLine($"Has encontrado un lugar seguro para descansar");
  }

}