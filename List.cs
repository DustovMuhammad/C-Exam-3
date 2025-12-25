using System.ComponentModel.DataAnnotations;

List<int> ints = new List<int>(){1,0,5,-4,5,10,-80,24,0,-4,100,24,45,6,-1};
ints.Sort();
foreach (var item in ints)
{
    int a = 0;
    if (item >= 0)
    a = item;
    System.Console.Write(a + " ");
}