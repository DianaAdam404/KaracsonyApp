using KaracsonyApp;

List<Ajandek> ajandekok = new List<Ajandek>();

foreach (string sor in File.ReadAllLines("ajandekok.txt").Skip(1))
{
    if (string.IsNullOrWhiteSpace(sor)) continue;

    string[] adatok = sor.Split('|');
    Ajandek ujAjandek = new Ajandek(
        adatok[0],
        adatok[1],
        adatok[2],
        adatok[3],
        int.Parse(adatok[4]),
        int.Parse(adatok[5]),
        bool.Parse(adatok[6])
    );
    ajandekok.Add(ujAjandek);
}

Console.WriteLine($"Beolvasott ajándékok száma: {ajandekok.Count} db");
Console.WriteLine();

Console.WriteLine("1. Szűrés és egyedi értékek:");
int becsomagoltKonnyuDb = ajandekok.Count(a => a.Becsomagolva && a.SulyGramm <= 1000);
Console.WriteLine($"Becsomagolt, legfeljebb 1000 grammos ajándékok: {becsomagoltKonnyuDb} db");

var kategoriak = ajandekok.Select(a => a.Kategoria).Distinct();
Console.WriteLine($"Előforduló kategóriák: {string.Join(", ", kategoriak)}");
Console.WriteLine();

Console.WriteLine("2. Top 3 legértékesebb karácsonyi ajándék:");
var top3 = ajandekok
    .OrderByDescending(a => a.GyartasiKoltsegEur)
    .Take(3);

foreach (var ajandek in top3)
{
    Console.WriteLine(ajandek.ToString());
}
Console.WriteLine();