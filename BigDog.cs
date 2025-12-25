using System;

namespace Exam;

public class BigDog : Dog
{
    public BigDog(string name) : base(name){}
    public override void Greets()
    {
        System.Console.WriteLine("WooooW");
    }
    public override void Greets(Dog dog)
    {
        System.Console.WriteLine("WoooooooW");
    }
    public virtual void Greets(BigDog bigDog)
    {
        System.Console.WriteLine("WoooooooooooW");
    }
}
