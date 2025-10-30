using System.Globalization;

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

double imc = poids / (taille * taille);

string categorie = imc switch
{
    < 18.5 => "Maigreur",
    < 25.0 => "Normal",
    < 30.0 => "Surpoids",
    < 40.0 => "Obésité modérée",
    _ => "Obésité severe"
};
Console.WriteLine("(IMC = poids (kg) / (taille (m))^2)");
Console.WriteLine();
Console.WriteLine($"IMC: {imc:F2}");
Console.WriteLine($"Catégorie: {categorie}");

Console.WriteLine();
Console.WriteLine("Appuyez sur Entrée pour quitter...");
Console.ReadLine();
