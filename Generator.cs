public class Generator
{
    private Random roll =  new Random();
    

    private int LimitValueRoll(int min, int max)
    {
        return roll.Next(min, max);
    }

    public int WorldEvent()
    {
        return LimitValueRoll(1, 4);
        
    }
    public int Gold ()
    {
        return LimitValueRoll(50, 101);
    }

    public int Damage()
    {
        return LimitValueRoll(20, 41);
        
    }

}