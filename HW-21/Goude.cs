using System;

namespace HW_21;

public class Goude
{
public int Value {get; set;}
    public Goude()
    {
    }
    public Goude(int value = 0)
    {
        Value = value;
    }
    public void Enhance()
    {
        if(Value < 6)
        {
            Value++;
        }
        else
        {
            Console.WriteLine("I can't");
        }
    }
    public void Decrease()
    {
        if(Value > 0)
        {
            Value --;
        }
    }
    public bool Full()
    {
        if(Value == 5)
        {
            return true;
        }
        return false;
    }
}
