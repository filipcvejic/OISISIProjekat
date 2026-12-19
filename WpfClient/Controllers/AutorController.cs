using Core.Model;
using Core.Services;

namespace WpfClient.Controllers;

// Preuzeto sa vezbi (MVCExample)
public class AutorController
{
    private readonly AutorServis _autorServis;

    public AutorController(PodaciSajma podaci)
    {
        _autorServis = new AutorServis(podaci);
    }

    public List<Autor> DobaviSve()
    {
        return _autorServis.DobaviSve();
    }
}