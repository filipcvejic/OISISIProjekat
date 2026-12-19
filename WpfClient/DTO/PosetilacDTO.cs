using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Model;

namespace WpfClient.DTO;

// Preuzeto sa vezbi (CRUDExample, VehicleDTO)
public class PosetilacDTO : INotifyPropertyChanged
{
    public int Id { get; set; }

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

    public PosetilacDTO()
    {
    }

    public PosetilacDTO(Posetilac posetilac)
    {
        Id = posetilac.Id;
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