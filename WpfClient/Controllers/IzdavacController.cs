using Core.Model;
using Core.Services;

namespace WpfClient.Controllers;

// Preuzeto sa vezbi (MVCExample)
public class IzdavacController
{
    private readonly IzdavacServis _izdavacServis;

    public IzdavacController(PodaciSajma podaci)
    {
        _izdavacServis = new IzdavacServis(podaci);
    }

    public List<Izdavac> DobaviSve()
    {
        return _izdavacServis.DobaviSve();
    }
}