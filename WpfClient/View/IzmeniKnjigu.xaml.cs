using System.Windows;
using Core.Model;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.View;

// Preuzeto sa vezbi (ValidationExample, AddVehicle)
public partial class IzmeniKnjigu : Window
{
    public KnjigaDTO Knjiga { get; set; }
    public List<Izdavac> Izdavaci { get; }

    private readonly KnjigaController _knjigaController;

    public IzmeniKnjigu(KnjigaController knjigaController, Knjiga knjiga)
    {
        InitializeComponent();
        _knjigaController = knjigaController;

        Izdavaci = _knjigaController.DobaviIzdavace();
        Knjiga = new KnjigaDTO(knjiga);
        btnPotvrdi.IsEnabled = Knjiga.IsValid;
        Knjiga.PropertyChanged += (s, e) => btnPotvrdi.IsEnabled = Knjiga.IsValid;

        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Knjiga.IsValid) return;

        try
        {
            _knjigaController.Izmeni(Knjiga.ToKnjiga());
            Close();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Odustani_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
