using Core.Model;
using Core.Services;

namespace WpfClient.Controllers;

// Preuzeto sa vezbi (MVCExample)
public class PosetilacController
{
    private readonly PosetilacServis _posetilacServis;
    private readonly AdresaServis _adresaServis;

    public PosetilacController(PodaciSajma podaci)
    {
        _posetilacServis = new PosetilacServis(podaci);
        _adresaServis = new AdresaServis(podaci);
    }

    public List<Posetilac> DobaviSve()
    {
        return _posetilacServis.DobaviSve();
    }

    public Posetilac? PronadjiPoId(int id)
    {
        return _posetilacServis.PronadjiPoId(id);
    }

    public void Dodaj(Posetilac posetilac, Adresa adresa)
    {
        posetilac.AdresaId = _adresaServis.PronadjiIliDodaj(adresa).Id;
        _posetilacServis.Dodaj(posetilac);
    }

    public void Izmeni(Posetilac posetilac, Adresa adresa)
    {
        posetilac.AdresaId = _adresaServis.PronadjiIliDodaj(adresa).Id;
        _posetilacServis.Izmeni(posetilac);
    }

    public void Obrisi(int id)
    {
        _posetilacServis.Obrisi(id);
    }
}