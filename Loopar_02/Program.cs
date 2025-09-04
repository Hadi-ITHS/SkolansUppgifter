// Uppgift 10
int x;
int y;
string line = string.Empty;

Console.WriteLine("Enter X:");
x = int.Parse(Console.ReadLine());
Console.WriteLine("Enter Y:");
y = int.Parse(Console.ReadLine());

for (int i = 1; i <= y; i++)
{
    if (i == 1)
    {
        for (int j = 1; j <= x; j++)
        {
            line += "X";
        }
    }
    else if (i == y)
    {
        for (int j = 1; j <= x; j++)
        {
            line += "X";
        }
    }
    else
    {
        for (int j = 1; j <= x; j++)
        {
            if (j == 1)
            {
                line += "X";
            }
            else if (j == x)
            {
                line += "X";
            }
            else
            {
                line += " ";
            }
        }
    }

        Console.WriteLine(line);
        line = string.Empty;
}