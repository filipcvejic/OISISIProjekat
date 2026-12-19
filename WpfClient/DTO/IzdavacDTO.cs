using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Model;

namespace WpfClient.DTO;

// Preuzeto sa vezbi (CRUDExample, VehicleDTO)
public class IzdavacDTO : INotifyPropertyChanged
{
    public int Id { get; set; }

    private string _sifra = string.Empty;
    public string Sifra
    {
        get => _sifra;
        set
        {
            if (value == _sifra) return;
            _sifra = value;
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

    private string _sef = string.Empty;
    public string Sef
    {
        get => _sef;
        set
        {
            if (value == _sef) return;
            _sef = value;
            OnPropertyChanged();
        }
    }

    public IzdavacDTO()
    {
    }

    public IzdavacDTO(Izdavac izdavac)
    {
        Id = izdavac.Id;
        Sifra = izdavac.Sifra;
        Naziv = izdavac.Naziv;
        Sef = izdavac.Sef == null ? string.Empty : $"{izdavac.Sef.Ime} {izdavac.Sef.Prezime}";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}