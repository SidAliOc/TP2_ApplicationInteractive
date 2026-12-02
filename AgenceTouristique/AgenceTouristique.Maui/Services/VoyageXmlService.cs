
using System.Globalization;
using System.Xml.Linq;
using GestionVoyages.Modeles;

namespace GestionVoyages.Maui.Services;

public class VoyageXmlService : IVoyageService
{
    private const string NomFichier = "voyages.xml";
    private readonly string _cheminFichier;

    public VoyageXmlService()
    {
        _cheminFichier = Path.Combine(
            FileSystem.AppDataDirectory,
            NomFichier);
    }

    public async Task<List<Voyage>> ChargerAsync()
    {
        await CopierFichierInitialAsync();

        XDocument document = XDocument.Load(_cheminFichier);

        return document.Descendants("voyage")
            .Select(element => new Voyage
            {
                Id = (int?)element.Attribute("id") ?? 0,
                Destination = (string?)element.Element("destination") ?? string.Empty,
                Prix = LireDecimal((string?)element.Element("prix")),
                NombrePlaces = (int?)element.Element("nombrePlaces") ?? 0
            })
            .ToList();
    }

    public async Task EnregistrerAsync(
        IEnumerable<Voyage> voyages)
    {
        XDocument document = new(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("voyages",
                voyages.Select(voyage =>
                    new XElement("voyage",
                        new XAttribute("id", voyage.Id),
                        new XElement("destination", voyage.Destination),
                        new XElement("prix",
                            voyage.Prix.ToString(
                                CultureInfo.InvariantCulture)),
                        new XElement("nombrePlaces", voyage.NombrePlaces)
                    )
                )
            )
        );

        await using FileStream flux = File.Create(_cheminFichier);

        await document.SaveAsync(
            flux,
            SaveOptions.None,
            CancellationToken.None);
    }

    private async Task CopierFichierInitialAsync()
    {
        if (File.Exists(_cheminFichier)) return;

        await using Stream source =
            await FileSystem.OpenAppPackageFileAsync(NomFichier);

        await using FileStream destination =
            File.Create(_cheminFichier);

        await source.CopyToAsync(destination);
    }

    private static decimal LireDecimal(string? valeur)
    {
        return decimal.TryParse(
            valeur,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out decimal resultat)
            ? resultat
            : 0;
    }
}
