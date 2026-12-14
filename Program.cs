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
Console.WriteLine("3. Aggregációs statisztikák:");
int osszSuly = ajandekok.Sum(a => a.SulyGramm);
double atlagKoltseg = ajandekok.Average(a => a.GyartasiKoltsegEur);
int maxSuly = ajandekok.Max(a => a.SulyGramm);
int minSuly = ajandekok.Min(a => a.SulyGramm);

Console.WriteLine($"Ajándékok összsúlya: {osszSuly} g");
Console.WriteLine($"Átlagos gyártási költség: {atlagKoltseg:F1} EUR");
Console.WriteLine($"Legnagyobb súly: {maxSuly} g");
Console.WriteLine($"Legkisebb súly: {minSuly} g");
Console.WriteLine();

Console.WriteLine("4. Elemkeresés és szélsőértékek:");
Ajandek legdragabb = ajandekok.OrderByDescending(a => a.GyartasiKoltsegEur).First();
Console.WriteLine($"Legdrágább ajándék: {legdragabb.Kod} - {legdragabb.AjandekNev} ({legdragabb.GyartasiKoltsegEur} EUR)");

Ajandek legkonnyebb = ajandekok.OrderBy(a => a.SulyGramm).First();
Console.WriteLine($"Legkönnyebb ajándék: {legkonnyebb.Kod} - {legkonnyebb.AjandekNev} ({legkonnyebb.SulyGramm} g)");

Ajandek? aj105 = ajandekok.FirstOrDefault(a => a.Kod == "AJ-105");
if (aj105 != null)
{
    Console.WriteLine($"AJ-105 kódú ajándék: {aj105.AjandekNev} ({aj105.Kategoria} - {aj105.Muhely})");
}

Ajandek? elsoBecsomagolatlanElektronika = ajandekok.FirstOrDefault(a => a.Kategoria == "Elektronika" && !a.Becsomagolva);
if (elsoBecsomagolatlanElektronika != null)
{
    Console.WriteLine($"Első becsomagolatlan elektronikai ajándék: {elsoBecsomagolatlanElektronika.Kod} - {elsoBecsomagolatlanElektronika.AjandekNev}");
}
Console.WriteLine();

Console.WriteLine("5. Logikai vizsgálatok:");
bool van2000Feletti = ajandekok.Any(a => a.SulyGramm > 2000);
Console.WriteLine($"Van 2000 gramm feletti ajándék: {(van2000Feletti ? "Igen" : "Nem")}");

bool mindLegalabb10Eur = ajandekok.All(a => a.GyartasiKoltsegEur >= 10);
Console.WriteLine($"Minden ajándék költsége legalább 10 EUR: {(mindLegalabb10Eur ? "Igen" : "Nem")}");

List<string> muhelyek = ajandekok.Select(a => a.Muhely).Distinct().ToList();
bool szerepelJegpalota = muhelyek.Contains("Jegpalota-muhely");
Console.WriteLine($"Szerepel a Jegpalota-muhely: {(szerepelJegpalota ? "Szerepel" : "Nem szerepel")}");
Console.WriteLine();


Console.WriteLine("6. Műhelyenkénti összesítés:");
var muhelyCsoportok = ajandekok.GroupBy(a => a.Muhely);

foreach (var csoport in muhelyCsoportok)
{
    Console.WriteLine($"- {csoport.Key}: {csoport.Count()} db ajándék | Összköltség: {csoport.Sum(a => a.GyartasiKoltsegEur)} EUR");
}
Console.WriteLine();

var szanraKeszSorok = ajandekok
    .Where(a => a.Becsomagolva)
    .OrderBy(a => a.AjandekNev)
    .Select(a => $"{a.Kod};{a.AjandekNev};{a.Kategoria};{a.SulyGramm};{a.GyartasiKoltsegEur}");

File.WriteAllLines("szanra_kesz_ajandekok.txt", szanraKeszSorok);
Console.WriteLine("A szanra_kesz_ajandekok.txt fájl sikeresen elkészült.");
