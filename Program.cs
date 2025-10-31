using System.Globalization;
using IMCConsole;

static double LireNombre(string invite)
{
    while (true)
    {
        Console.Write(invite);
        var s = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(s))
        {
            Console.WriteLine("Valeur vide. Réessayez.");
            continue;
        }
        // Autoriser la virgule décimale
        s = s.Replace(',', '.');
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && v > 0)
        {
            return v;
        }
        Console.WriteLine("Entrée invalide. Saisissez un nombre strictement positif.");
    }
}

double poids = LireNombre("Entrez votre poids : ");
double taille = LireNombre("Entrez votre taille : ");

var calc = new IMC(poids, taille);
calc.Calculer();

Console.WriteLine("(IMC = poids (kg) / (taille (m))^2)");
Console.WriteLine();
Console.WriteLine($"IMC: {calc.Imc:F2}");
Console.WriteLine($"Catégorie: {calc.ObtenirCategorie()}");

Console.WriteLine();
Console.WriteLine("Appuyez sur Entrée pour quitter...");
Console.ReadLine();
