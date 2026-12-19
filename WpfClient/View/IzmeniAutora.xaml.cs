using System.Windows;
using Core.Model;
using WpfClient.Controllers;
using WpfClient.DTO;

namespace WpfClient.View;

// Preuzeto sa vezbi (ValidationExample, AddVehicle)
public partial class IzmeniAutora : Window
{
    public AutorDTO Autor { get; set; }

    private readonly AutorController _autorController;

    public IzmeniAutora(AutorController autorController, Autor autor)
    {
        InitializeComponent();
        _autorController = autorController;

        Autor = new AutorDTO(autor);
        btnPotvrdi.IsEnabled = Autor.IsValid;
        Autor.PropertyChanged += (s, e) => btnPotvrdi.IsEnabled = Autor.IsValid;

        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Autor.IsValid) return;

        try
        {
            _autorController.Izmeni(Autor.ToAutor(), Autor.ToAdresa());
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