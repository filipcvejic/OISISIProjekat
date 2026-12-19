using Core.Model;
using Core.Services;

namespace WpfClient.Controllers;

// Preuzeto sa vezbi (MVCExample)
public class KnjigaController
{
    private readonly KnjigaServis _knjigaServis;
    private readonly AutorServis _autorServis;
    private readonly IzdavacServis _izdavacServis;

    public KnjigaController(PodaciSajma podaci)
    {
        _knjigaServis = new KnjigaServis(podaci);
        _autorServis = new AutorServis(podaci);
        _izdavacServis = new IzdavacServis(podaci);
    }

    public List<Knjiga> DobaviSve()
    {
        return _knjigaServis.DobaviSve();
    }

    public Knjiga? PronadjiPoId(int id)
    {
        return _knjigaServis.PronadjiPoId(id);
    }

    public List<Autor> DobaviAutore()
    {
        return _autorServis.DobaviSve();
    }

    public List<Izdavac> DobaviIzdavace()
    {
        return _izdavacServis.DobaviSve();
    }

    public void Dodaj(Knjiga knjiga, int autorId)
    {
        _knjigaServis.Dodaj(knjiga, new List<int> { autorId });
    }

    public void Izmeni(Knjiga knjiga)
    {
        _knjigaServis.Izmeni(knjiga);
    }

    public void Obrisi(int id)
    {
        _knjigaServis.Obrisi(id);
    }
}