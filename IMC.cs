namespace IMCConsole;

public class IMC
{
    // Attributs (visibilités demandées)
    public double PoidsKg { get; set; }      // public
    public double TailleM { get; set; }      // public
    public double Imc { get; private set; }  // public (setter privé)

    protected string? Categorie { get; private set; } // protected

    private DateTime _dateCalcul; // private (exemple d’attribut interne)

    public IMC(double poidsKg, double tailleM)
    {
        PoidsKg = poidsKg;
        TailleM = tailleM;
    }

    // Méthode publique: calcule et mémorise IMC + catégorie
    public void Calculer()
    {
        Imc = PoidsKg / (TailleM * TailleM);
        _dateCalcul = DateTime.UtcNow;
        Categorie = Classifier(Imc);
    }

    // Méthode publique: expose la catégorie (tout en gardant l’attribut protégé)
    public string ObtenirCategorie()
    {
        return Categorie ?? Classifier(Imc);
    }

    // Méthode privée: détermine la catégorie à partir de l’IMC
    private string Classifier(double imc)
    {
        if (imc < 18.5) return "Maigreur";
        if (imc < 25.0) return "Normal";
        if (imc < 30.0) return "Surpoids";
        if (imc < 40.0) return "Obésité modérée";
        return "Obésité severe";
    }
}