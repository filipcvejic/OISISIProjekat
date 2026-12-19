using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Model;

namespace WpfClient.DTO;

// Preuzeto sa vezbi (CRUDExample, VehicleDTO)
public class AutorDTO : INotifyPropertyChanged
{
    public int Id { get; set; }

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
    public AutorDTO()
    {
    }

    public AutorDTO(Autor autor)
    {
        Id = autor.Id;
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