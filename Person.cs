using System;

namespace Exam;

public class Person
{
    private string? Name{get; set;}
    private string? Address{get; set;}
    public Person(string name, string address)
    {
        Name = name;
        Address = address;
    }
    public string GetName()
    {
        return $"{Name}";
    }
    public string GetAddress()
    {
        return $"{Address}";
    }
    public void SetAddress(string a)
    {
        Address = a;
    }
    public override string ToString()
    {
        return $"{Name} +  {Address}";
    }
}