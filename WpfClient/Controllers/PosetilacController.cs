using Core.Model;
using Core.Services;

namespace WpfClient.Controllers;

// Preuzeto sa vezbi (MVCExample)
public class PosetilacController
{
    private readonly PosetilacServis _posetilacServis;

    public PosetilacController(PodaciSajma podaci)
    {
        _posetilacServis = new PosetilacServis(podaci);
    }

    public List<Posetilac> DobaviSve()
    {
        return _posetilacServis.DobaviSve();
    }
}