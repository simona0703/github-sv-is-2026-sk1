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
    Console.Write("pro opakování programu stiskněte klávesu a. Následně podvrďte klávesou enter.");
    again = Console.ReadLine() ?? "";
}



