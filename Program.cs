using System;

public class Hero
{
    public virtual void UseUltimate()
    {
        Console.WriteLine("The hero uses an ability, but the effect is unknown.");
    }
}

public class Tidehunter : Hero
{
    public override void UseUltimate()
    {
        Console.WriteLine("Tidehunter casts Ravage! Tentacles erupt from the ground, stunning all nearby enemies.");
    }
}

public abstract class DotaItem
{
    public void Buy()
    {
        Console.WriteLine("Item successfully purchased. Gold has been deducted.");
    }

    public abstract void Activate();
}

public class BlinkDagger : DotaItem
{
    public override void Activate()
    {
        Console.WriteLine("Blink Dagger activated! The hero teleported 1200 units forward.");
    }
}

class Program
{
    static void Main()
    {
        Hero genericHero = new Hero();
        genericHero.UseUltimate();

        Hero tide = new Tidehunter();
        tide.UseUltimate();

        BlinkDagger blink = new BlinkDagger();
        blink.Buy();
        blink.Activate();
    }
}