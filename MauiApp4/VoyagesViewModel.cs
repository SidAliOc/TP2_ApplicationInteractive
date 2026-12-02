using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using GestionVoyages.Modeles;
namespace GestionVoyages.ViewModels;

public class VoyagesViewModel : BaseViewModel
{
    private readonly IVoyageService _service;
    private string _destination = string.Empty;
    private decimal _prix;
    private int _nombrePlaces;
    private string _message = string.Empty;
    private bool _estOccupe;
    public VoyagesViewModel(IVoyageService service)
    {
        _service = service;
        Voyages = new ObservableCollection<Voyage>();
        ChargerCommand = new CommandeAsynchrone(ChargerAsync);
        AjouterCommand = new CommandeAsynchrone(AjouterAsync);
        EnregistrerCommand = new CommandeAsynchrone(EnregistrerAsync);
    }
    public ObservableCollection<Voyage> Voyages { get; }
    public ICommand ChargerCommand { get; }
    public ICommand AjouterCommand { get; }
    public ICommand EnregistrerCommand { get; }
    public string Destination
    {
        get => _destination;
        set => ModifierPropriete(ref _destination, value);
    }
    public decimal Prix
    {
        get => _prix;
        set => ModifierPropriete(ref _prix, value);
    }
    public int NombrePlaces
    {
        get => _nombrePlaces;
        set => ModifierPropriete(ref _nombrePlaces, value);
    }
    public string Message
    {
        get => _message;
        set => ModifierPropriete(ref _message, value);
    }
    public bool EstOccupe
    {
        get => _estOccupe;
        set => ModifierPropriete(ref _estOccupe, value);
    }
    public decimal ValeurTotale =>
    Voyages.Sum(voyage => voyage.RevenuPotentiel);
    private async Task ChargerAsync()
    {
        try
        {
            EstOccupe = true;
            Message = "Chargement en cours...";
            List<Voyage> voyages = await _service.ChargerAsync();
            Voyages.Clear();
            foreach (Voyage voyage in voyages)
            {
                ObserverVoyage(voyage);
                Voyages.Add(voyage);
            }
            OnPropertyChanged(nameof(ValeurTotale));
            Message = $" {Voyages.Count} voyages chargés.";
        }
        catch (Exception exception)
        {
            Message = $"Erreur : {exception.Message} ";
        }
        finally
        {
            EstOccupe = false;
        }
    }
    private async Task AjouterAsync()
    {
        if (string.IsNullOrWhiteSpace(Destination))
        {
            Message = "La destination est obligatoire.";
            return;
        }
        if (Prix < 0 || NombrePlaces < 0)
        {
            Message = "Le prix et le nombre de places doivent être positifs.";
            return;
        }
        Voyage voyage = new()
        {
            Id = ObtenirProchainId(),
            Destination = Destination,
            Prix = Prix,
            NombrePlaces = NombrePlaces
        };
        ObserverVoyage(voyage);
        Voyages.Add(voyage);
        await _service.EnregistrerAsync(Voyages);
        OnPropertyChanged(nameof(ValeurTotale));
        Destination = string.Empty;
        Prix = 0;
        NombrePlaces = 0;
        Message = "Voyage ajouté et enregistré.";
    }
    private async Task EnregistrerAsync()
    {
        try
        {
            EstOccupe = true;
            await _service.EnregistrerAsync(Voyages);
            Message = "Les voyages ont été enregistrés.";
        }
        catch (Exception exception)
        {
            Message = $"Erreur : {exception.Message} ";
        }
        finally
        {
            EstOccupe = false;
        }
    }
    private int ObtenirProchainId()
    {
        return Voyages.Count == 0
        ? 1
        : Voyages.Max(voyage => voyage.Id) + 1;
    }
    private void ObserverVoyage(Voyage voyage)
    {
        voyage.PropertyChanged += Voyage_PropertyChanged;
    }
    private void Voyage_PropertyChanged(
    object? sender,
    PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(Voyage.Prix)
        or nameof(Voyage.NombrePlaces)
        or nameof(Voyage.RevenuPotentiel))
        {

        OnPropertyChanged ( nameof ( ValeurTotale ) ) ;
 }
 }
}
