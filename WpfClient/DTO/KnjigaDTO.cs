using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Model;

namespace WpfClient.DTO;

// Preuzeto sa vezbi (CRUDExample, VehicleDTO)
public class KnjigaDTO : INotifyPropertyChanged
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
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}