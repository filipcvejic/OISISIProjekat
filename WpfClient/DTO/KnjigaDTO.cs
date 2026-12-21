using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Core.Model;

namespace WpfClient.DTO;

// Preuzeto sa vezbi (CRUDExample, VehicleDTO)
public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
{
    public int Id { get; set; }

    private string _isbn = string.Empty;
    public string Isbn
    {
        get => _isbn;
        set
        {
            if (value == _isbn) return;
            _isbn = value;
            OnPropertyChanged();
        }
    }

    private string _naziv = string.Empty;
    public string Naziv
    {
        get => _naziv;
        set
        {
            if (value == _naziv) return;
            _naziv = value;
            OnPropertyChanged();
        }
    }

    private string _zanr = string.Empty;
    public string Zanr
    {
        get => _zanr;
        set
        {
            if (value == _zanr) return;
            _zanr = value;
            OnPropertyChanged();
        }
    }

    private int _godinaIzdanja;
    public int GodinaIzdanja
    {
        get => _godinaIzdanja;
        set
        {
            if (value == _godinaIzdanja) return;
            _godinaIzdanja = value;
            OnPropertyChanged();
        }
    }

    private decimal _cena;
    public decimal Cena
    {
        get => _cena;
        set
        {
            if (value == _cena) return;
            _cena = value;
            OnPropertyChanged();
        }
    }
    private int _brojStrana;
    public int BrojStrana
    {
        get => _brojStrana;
        set
        {
            if (value == _brojStrana) return;
            _brojStrana = value;
            OnPropertyChanged();
        }
    }

    private int? _izdavacId;
    public int? IzdavacId
    {
        get => _izdavacId;
        set
        {
            if (value == _izdavacId) return;
            _izdavacId = value;
            OnPropertyChanged();
        }
    }

    private int? _autorId;
    public int? AutorId
    {
        get => _autorId;
        set
        {
            if (value == _autorId) return;
            _autorId = value;
            OnPropertyChanged();
        }
    }

    public string Error => string.Empty;

    private readonly Regex _isbnRegex = new Regex(@"^(\d{9}[\dX]|\d{13})$");

    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case nameof(Isbn):
                    if (string.IsNullOrWhiteSpace(Isbn)) return "Obavezno polje.";
                    if (!_isbnRegex.IsMatch(Isbn.Replace("-", ""))) return "ISBN mora imati tačno 10 ili 13 cifara.";
                    break;
                case nameof(Naziv):
                    return ProveriTekst(Naziv);
                case nameof(Zanr):
                    return ProveriTekst(Zanr);
                case nameof(GodinaIzdanja):
                    if (GodinaIzdanja < 1450 || GodinaIzdanja > DateTime.Now.Year)
                        return $"Godina mora biti između 1450 i {DateTime.Now.Year}.";
                    break;
                case nameof(Cena):
                    if (Cena <= 0) return "Cena mora biti veća od 0.";
                    break;
                case nameof(BrojStrana):
                    if (BrojStrana <= 0) return "Broj strana mora biti veći od 0.";
                    break;
                case nameof(AutorId):
                    if (AutorId == null) return "Izaberite autora.";
                    break;
            }

            return string.Empty;
        }
    }

    private static string ProveriTekst(string vrednost)
    {
        if (string.IsNullOrWhiteSpace(vrednost)) return "Obavezno polje.";
        if (vrednost.Contains('|')) return "Znak '|' nije dozvoljen.";
        return string.Empty;
    }

    private readonly string[] _validiranaSvojstva =
    {
        nameof(Isbn), nameof(Naziv), nameof(Zanr), nameof(GodinaIzdanja), nameof(Cena), nameof(BrojStrana),
        nameof(AutorId)
    };

    public bool IsValid
    {
        get
        {
            foreach (string svojstvo in _validiranaSvojstva)
            {
                if (this[svojstvo] != string.Empty) return false;
            }

            return true;
        }
    }

    public Knjiga ToKnjiga()
    {
        return new Knjiga(Isbn, Naziv, Zanr, GodinaIzdanja, Cena, BrojStrana, IzdavacId) { Id = Id };
    }

    public KnjigaDTO()
    {
    }

    public KnjigaDTO(Knjiga knjiga)
    {
        Id = knjiga.Id;
        Isbn = knjiga.Isbn;
        Naziv = knjiga.Naziv;
        Zanr = knjiga.Zanr;
        GodinaIzdanja = knjiga.GodinaIzdanja;
        Cena = knjiga.Cena;
        BrojStrana = knjiga.BrojStrana;
        IzdavacId = knjiga.IzdavacId;
        AutorId = knjiga.Autori.FirstOrDefault()?.Id;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}