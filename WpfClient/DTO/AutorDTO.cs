using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Core.Model;

namespace WpfClient.DTO;

// Preuzeto sa vezbi (CRUDExample, VehicleDTO)
public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
{
    public int Id { get; set; }
    public int AdresaId { get; set; }

    private string _ime = string.Empty;
    public string Ime
    {
        get => _ime;
        set
        {
            if (value == _ime) return;
            _ime = value;
            OnPropertyChanged();
        }
    }

    private string _prezime = string.Empty;
    public string Prezime
    {
        get => _prezime;
        set
        {
            if (value == _prezime) return;
            _prezime = value;
            OnPropertyChanged();
        }
    }

    private DateTime? _datumRodjenja;
    public DateTime? DatumRodjenja
    {
        get => _datumRodjenja;
        set
        {
            if (value == _datumRodjenja) return;
            _datumRodjenja = value;
            OnPropertyChanged();
        }
    }
    private string _telefon = string.Empty;
    public string Telefon
    {
        get => _telefon;
        set
        {
            if (value == _telefon) return;
            _telefon = value;
            OnPropertyChanged();
        }
    }

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set
        {
            if (value == _email) return;
            _email = value;
            OnPropertyChanged();
        }
    }

    private string _brojLicneKarte = string.Empty;
    public string BrojLicneKarte
    {
        get => _brojLicneKarte;
        set
        {
            if (value == _brojLicneKarte) return;
            _brojLicneKarte = value;
            OnPropertyChanged();
        }
    }

    private int _godineIskustva;
    public int GodineIskustva
    {
        get => _godineIskustva;
        set
        {
            if (value == _godineIskustva) return;
            _godineIskustva = value;
            OnPropertyChanged();
        }
    }

    private string _ulica = string.Empty;
    public string Ulica
    {
        get => _ulica;
        set
        {
            if (value == _ulica) return;
            _ulica = value;
            OnPropertyChanged();
        }
    }

    private string _broj = string.Empty;
    public string Broj
    {
        get => _broj;
        set
        {
            if (value == _broj) return;
            _broj = value;
            OnPropertyChanged();
        }
    }

    private string _grad = string.Empty;
    public string Grad
    {
        get => _grad;
        set
        {
            if (value == _grad) return;
            _grad = value;
            OnPropertyChanged();
        }
    }

    private string _drzava = string.Empty;
    public string Drzava
    {
        get => _drzava;
        set
        {
            if (value == _drzava) return;
            _drzava = value;
            OnPropertyChanged();
        }
    }

    public string Error => string.Empty;

    private readonly Regex _telefonRegex = new Regex(@"^\+?[0-9 /-]{6,20}$");
    private readonly Regex _emailRegex = new Regex(@"^[^@\s|]+@[^@\s|]+\.[^@\s|]+$");
    private readonly Regex _licnaKartaRegex = new Regex(@"^[A-Za-z0-9]{6,12}$");

    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case nameof(Ime):
                    return ProveriTekst(Ime);
                case nameof(Prezime):
                    return ProveriTekst(Prezime);
                case nameof(DatumRodjenja):
                    if (DatumRodjenja == null) return "Obavezno polje.";
                    if (DatumRodjenja > DateTime.Today) return "Datum ne može biti u budućnosti.";
                    break;
                case nameof(Telefon):
                    if (string.IsNullOrWhiteSpace(Telefon)) return "Obavezno polje.";
                    if (!_telefonRegex.IsMatch(Telefon)) return "Neispravan broj telefona.";
                    break;
                case nameof(Email):
                    if (string.IsNullOrWhiteSpace(Email)) return "Obavezno polje.";
                    if (!_emailRegex.IsMatch(Email)) return "Neispravan email.";
                    break;
                case nameof(BrojLicneKarte):
                    if (string.IsNullOrWhiteSpace(BrojLicneKarte)) return "Obavezno polje.";
                    if (!_licnaKartaRegex.IsMatch(BrojLicneKarte)) return "Od 6 do 12 slova ili cifara.";
                    break;
                case nameof(GodineIskustva):
                    if (GodineIskustva < 0 || GodineIskustva > 80) return "Godine iskustva moraju biti od 0 do 80.";
                    break;
                case nameof(Ulica):
                    return ProveriTekst(Ulica);
                case nameof(Broj):
                    return ProveriTekst(Broj);
                case nameof(Grad):
                    return ProveriTekst(Grad);
                case nameof(Drzava):
                    return ProveriTekst(Drzava);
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
        nameof(Ime), nameof(Prezime), nameof(DatumRodjenja), nameof(Telefon), nameof(Email), nameof(BrojLicneKarte),
        nameof(GodineIskustva), nameof(Ulica), nameof(Broj), nameof(Grad), nameof(Drzava)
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

    public Autor ToAutor()
    {
        return new Autor(Ime, Prezime, DatumRodjenja ?? DateTime.Today, AdresaId, Telefon, Email, BrojLicneKarte,
            GodineIskustva)
        { Id = Id };
    }

    public Adresa ToAdresa()
    {
        return new Adresa(Ulica, Broj, Grad, Drzava) { Id = AdresaId };
    }

    public AutorDTO()
    {
    }

    public AutorDTO(Autor autor)
    {
        Id = autor.Id;
        AdresaId = autor.AdresaId;
        Ime = autor.Ime;
        Prezime = autor.Prezime;
        DatumRodjenja = autor.DatumRodjenja;
        Telefon = autor.Telefon;
        Email = autor.Email;
        BrojLicneKarte = autor.BrojLicneKarte;
        GodineIskustva = autor.GodineIskustva;
        Ulica = autor.Adresa?.Ulica ?? string.Empty;
        Broj = autor.Adresa?.Broj ?? string.Empty;
        Grad = autor.Adresa?.Grad ?? string.Empty;
        Drzava = autor.Adresa?.Drzava ?? string.Empty;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}