using Core.Model;
using Core.Services;

namespace WpfClient.Controllers;

// Preuzeto sa vezbi (MVCExample)
public class AutorController
{
    private readonly AutorServis _autorServis;
    private readonly AdresaServis _adresaServis;

    public AutorController(PodaciSajma podaci)
    {
        _autorServis = new AutorServis(podaci);
        _adresaServis = new AdresaServis(podaci);
    }

    public List<Autor> DobaviSve()
    {
        return _autorServis.DobaviSve();
    }

    public void Dodaj(Autor autor, Adresa adresa)
    {
        autor.AdresaId = _adresaServis.PronadjiIliDodaj(adresa).Id;
        _autorServis.Dodaj(autor);
    }
}