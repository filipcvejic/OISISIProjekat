using Core.Model;
using Core.Services;

namespace WpfClient.Controllers;

// Preuzeto sa vezbi (MVCExample)
public class KnjigaController
{
    private readonly KnjigaServis _knjigaServis;

    public KnjigaController(PodaciSajma podaci)
    {
        _knjigaServis = new KnjigaServis(podaci);
    }

    public List<Knjiga> DobaviSve()
    {
        return _knjigaServis.DobaviSve();
    }
}