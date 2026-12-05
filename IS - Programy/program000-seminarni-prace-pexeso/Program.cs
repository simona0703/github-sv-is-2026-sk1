string again = "a";
while(again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("******************************");
    Console.WriteLine("*********Simona Veselá********");
    Console.WriteLine("******************************");
    Console.WriteLine("********seminární práce*******");
    Console.WriteLine("******************************");
    Console.WriteLine("************Pexeso************");
    Console.WriteLine("******************************");
    Console.WriteLine();
    Console.WriteLine("Vítej ve hře pexeso!");
    Console.WriteLine("Zamýchala jsem ti karty tak, ať to nemáš moc jednoduché :D.");
    Console.WriteLine("Přeji hodně štěstí!! PS: počítá se ti čas, tak ať to stihneš!!");
    Console.WriteLine();


string[] cards =
{
    "A", "B", "C", "D",
    "E", "F", "G", "H",
    "A", "B", "C", "D",
    "E", "F", "G", "H"
};

bool[] otocene = new bool[16];

Console.WriteLine("****************PEXESO*******************");
Console.WriteLine();

for (int line = 0; line < 4; line++)
{
    for (int column = 0; column < 4; column++)
    {
        Console.Write("+-------+  ");
    }

    Console.WriteLine();

    for (int column = 0; column < 4; column++)
    {
        int index = line * 4 + column;

        if (otocene[index])
        {
            Console.Write("|   " + cards[index] + "   |  ");
        }
        else
        {
            Console.Write("|   ?   |  ");
        }
    }

    Console.WriteLine();

    for (int column = 0; column < 4; column++)
    {
        Console.Write("+-------+  ");
    }

    Console.WriteLine();
    Console.WriteLine();
}

    Console.Write("pro opakování programu stiskněte klávesu a. Následně podvrďte klávesou enter.");
    again = Console.ReadLine() ?? "";
}



