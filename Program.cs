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


