// Uppgift 9
int x;
int y;
string line = string.Empty;

Console.WriteLine("Enter X:");
x = int.Parse(Console.ReadLine());
Console.WriteLine("Enter Y:");
y = int.Parse(Console.ReadLine());

for (int i = 1; i <= y; i++)
{
    if (i % 2 == 0)
    {
        for (int j = 1; j <= x; j++)
        {
            if (j % 2 != 0)
                line += "0";
            else
                line += "X";
        }
    }
    else
    {
        for (int j = 1; j <= x; j++)
        {
            if (j % 2 != 0)
                line += "X";
            else
                line += "0";
        }
    }
    Console.WriteLine(line);
    line = string.Empty;
}