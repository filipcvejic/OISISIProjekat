using Core.Observer;
using Core.Services;

namespace WpfClient.Controllers;

// Preuzeto sa vezbi (MVCExample)
public class GlavniController
{
    private readonly PodaciSajma _podaci;

    public GlavniController(PodaciSajma podaci)
    {
        _podaci = podaci;
    }

    public void Subscribe(IObserver observer)
    {
        _podaci.PodaciSubject.Subscribe(observer);
    }
    
    public void Sacuvaj()
    {
        _podaci.Sacuvaj();
    }
}