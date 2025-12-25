using System;

namespace Exam;

public class Student : Person
{
    private string? Program{get; set;}
    private int Year{get; set;}
    private double Fee{get; set;}
    public Student(string name, string address, string program, int year, double fee) : base(name, address)
    {
        Program = program;
        Year = year;
        Fee = fee;
    }
    public string GetProgram()
    {
        return $"{Program}";
    }
    public void SetProgram(string p)
    {
        Program = p;
    }
    public int GetYear()
    {
        return Year;
    }
    public void SetYear(int y)
    {
        Year = y;
    }
    public double GetFee()
    {
        return Fee;
    }
    public void SetFee(double f)
    {
        Fee = f;
    }
    public override string ToString()
    {
        return $"{Program} {Year} {Fee}";
    }
}
