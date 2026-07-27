public class Generator
{
    private Random _roll =  new Random();
    

    private int LimitValueRoll(int min, int max)
    {
        return _roll.Next(min, max);
    }

    public int WorldEvent()
    {
        return LimitValueRoll(1, 5);
        
    }
    public int Gold ()
    {
        return LimitValueRoll(50, 101);
    }

    public int Damage()
    {
        return LimitValueRoll(20, 41);
        
    }

    public int WhoAtk()
    {
        return LimitValueRoll(1,3);
    }

}