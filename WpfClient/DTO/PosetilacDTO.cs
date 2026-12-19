using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Core.Model;

namespace WpfClient.DTO;

// Preuzeto sa vezbi (CRUDExample, VehicleDTO)
public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
{
    public int Id { get; set; }
    public int AdresaId { get; set; }

    private string _brojClanskeKarte = string.Empty;
    public string BrojClanskeKarte
    {
        get => _brojClanskeKarte;
        set
        {
            if (value == _brojClanskeKarte) return;
            _brojClanskeKarte = value;
            OnPropertyChanged();
        }
    }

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

    private string _kontaktTelefon = string.Empty;
    public string KontaktTelefon
    {
        get => _kontaktTelefon;
        set
        {
            if (value == _kontaktTelefon) return;
            _kontaktTelefon = value;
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

    private int _trenutnaGodinaClanstva;
    public int TrenutnaGodinaClanstva
    {
        get => _trenutnaGodinaClanstva;
        set
        {
            if (value == _trenutnaGodinaClanstva) return;
            _trenutnaGodinaClanstva = value;
            OnPropertyChanged();
        }
    }

    private StatusPosetioca _status;
    public StatusPosetioca Status
    {
        get => _status;
        set
        {
            if (value == _status) return;
            _status = value;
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

    public string Adresa => $"{Ulica} {Broj}, {Grad}, {Drzava}";

    public string Error => string.Empty;

    private readonly Regex _brojKarteRegex = new Regex(@"^SK-\d+-\d{4}$");
    private readonly Regex _telefonRegex = new Regex(@"^\+?[0-9 /-]{6,20}$");
    private readonly Regex _emailRegex = new Regex(@"^[^@\s|]+@[^@\s|]+\.[^@\s|]+$");

    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case nameof(BrojClanskeKarte):
                    if (string.IsNullOrWhiteSpace(BrojClanskeKarte)) return "Obavezno polje.";
                    if (!_brojKarteRegex.IsMatch(BrojClanskeKarte)) return "Format je SK-broj-godina, npr. SK-1-2023.";
                    break;
                case nameof(Ime):
                    return ProveriTekst(Ime);
                case nameof(Prezime):
                    return ProveriTekst(Prezime);
                case nameof(DatumRodjenja):
                    if (DatumRodjenja == null) return "Obavezno polje.";
                    if (DatumRodjenja > DateTime.Today) return "Datum ne može biti u budućnosti.";
                    break;
                case nameof(KontaktTelefon):
                    if (string.IsNullOrWhiteSpace(KontaktTelefon)) return "Obavezno polje.";
                    if (!_telefonRegex.IsMatch(KontaktTelefon)) return "Neispravan broj telefona.";
                    break;
                case nameof(Email):
                    if (string.IsNullOrWhiteSpace(Email)) return "Obavezno polje.";
                    if (!_emailRegex.IsMatch(Email)) return "Neispravan email.";
                    break;
                case nameof(TrenutnaGodinaClanstva):
                    if (TrenutnaGodinaClanstva < 1900 || TrenutnaGodinaClanstva > DateTime.Now.Year)
                        return $"Godina mora biti između 1900 i {DateTime.Now.Year}.";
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
        nameof(BrojClanskeKarte), nameof(Ime), nameof(Prezime), nameof(DatumRodjenja), nameof(KontaktTelefon),
        nameof(Email), nameof(TrenutnaGodinaClanstva), nameof(Ulica), nameof(Broj), nameof(Grad), nameof(Drzava)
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

    public Posetilac ToPosetilac()
    {
        return new Posetilac(Ime, Prezime, DatumRodjenja ?? DateTime.Today, AdresaId, KontaktTelefon, Email,
            BrojClanskeKarte, TrenutnaGodinaClanstva, Status) { Id = Id };
    }

    public Adresa ToAdresa()
    {
        return new Adresa(Ulica, Broj, Grad, Drzava) { Id = AdresaId };
    }

    public PosetilacDTO()
    {
    }

    public PosetilacDTO(Posetilac posetilac)
    {
        Id = posetilac.Id;
        AdresaId = posetilac.AdresaId;
        BrojClanskeKarte = posetilac.BrojClanskeKarte;
        Ime = posetilac.Ime;
        Prezime = posetilac.Prezime;
        DatumRodjenja = posetilac.DatumRodjenja;
        KontaktTelefon = posetilac.KontaktTelefon;
        Email = posetilac.Email;
        TrenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
        Status = posetilac.Status;
        Ulica = posetilac.Adresa?.Ulica ?? string.Empty;
        Broj = posetilac.Adresa?.Broj ?? string.Empty;
        Grad = posetilac.Adresa?.Grad ?? string.Empty;
        Drzava = posetilac.Adresa?.Drzava ?? string.Empty;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}