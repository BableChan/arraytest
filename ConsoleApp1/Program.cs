using Microsoft.VisualBasic;

string[] spelArray = { "Battlefield", "Overwatch", "Minecraft", "Wakfu", "Smash Bros Ultimate" };
var betygLista = new List<int> { };
int angivetBetygInt;

FåBetyg();
PrintaBetyg();
PrintaMedelvärde();
Console.ReadLine();

void FåBetyg()
{
    foreach (var spel in spelArray)
    {
        Console.Clear();
        Console.WriteLine($"vilket betyg ger du {spel}, 1-10");
        string angivetBetyg = Console.ReadLine();


        while (int.TryParse(angivetBetyg, out angivetBetygInt) != true || angivetBetygInt > 10 || angivetBetygInt < 1)
        {
            Console.WriteLine("du svara knostigt, försök igen");
            angivetBetyg = Console.ReadLine();
        }

        betygLista.Add(angivetBetygInt);

    }

}



void PrintaBetyg()
{
    for (int i = 0; i < spelArray.Length; i++)
    {
        Console.WriteLine($"du gav {spelArray.ElementAt(i)} betyget {betygLista.ElementAt(i)}");
    }
}

void PrintaMedelvärde()
{
    float medelbetygAddering = betygLista.Sum();
    float medelbetygResultat = medelbetygAddering / betygLista.Count;

    Console.WriteLine($"medelbetyg: {medelbetygResultat}");
}