using eHurtadoS6.Modelos;
using eHurtadoS6.Modelos;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace eHurtadoS6.Views;

public partial class vEstudiantes : ContentPage
{
    // Variales Globales
    private const string URL = "http://192.168.64.2/ws_estudiante/post.php";
    private readonly HttpClient cliente = new HttpClient();
    private ObservableCollection<Estudiantes> _estud;

    public async void Get()
    {
        var content = await cliente.GetStringAsync(URL);
        List<Estudiantes> objEstudiantes = JsonConvert.DeserializeObject<List<Estudiantes>>(content);
        _estud = new ObservableCollection<Estudiantes>(objEstudiantes);

        ListaEstudiantes.ItemsSource = _estud;
    }

    public vEstudiantes()
    {
        InitializeComponent();
        Get();
    }
}