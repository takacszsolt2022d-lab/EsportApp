using System.ComponentModel;
using System.IO;
using EsportApp;


List<Jatekos> lista = new List<Jatekos>();


foreach (string sor in File.ReadAllLines("jatekosok.txt").Skip(1))
{
    if (string.IsNullOrWhiteSpace(sor)) continue; 

    string[] adatok = sor.Split('|');
    lista.Add(new Jatekos(adatok[0], adatok[1], adatok[2], adatok[3], Convert.ToInt32(adatok[4]), Convert.ToInt32(adatok[5]), Convert.ToBoolean(adatok[6])));
}

Console.WriteLine($"Beolvasott játékosok száma:{lista.Count} fő.");


int aktivMagasPontszamuak = lista
    .Where(j => j.Aktiv && j.Pontszam >= 2500)
    .Count();

Console.WriteLine($"Aktív, legalább 2500 pontos játékosok száma: {aktivMagasPontszamuak}");

var osszejatek = lista.Select(x => x.Jatek).Distinct();


Console.WriteLine($"Versenyben szereplő játékok:  {string.Join(", ",osszejatek)}");



var topharom = lista.OrderByDescending(x => x.Pontszam).Take(3);

Console.WriteLine($"Top 3 ranglista (pontszám szerint):");
foreach(var j in topharom)
{
    Console.WriteLine(j.ToString());
}

int osszesgyozelem = lista.Sum(x => x.Gyozelmek);
Console.WriteLine($"Összes győzelem a bajnokságban:{osszesgyozelem} db");


double atlagpont = lista.Average(x => x.Pontszam);



Console.WriteLine($"Átlagos pontszám: {atlagpont:F1}");