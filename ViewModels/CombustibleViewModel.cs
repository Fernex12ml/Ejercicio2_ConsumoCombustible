using System.Globalization;
using System.Windows.Input;
using ModeloConsumoCombustible = global::ConsumoCombustible.Models.ConsumoCombustible;

namespace ConsumoCombustible.ViewModels;

public partial class CombustibleViewModel : BaseViewModel
{
    private string _kilometros = string.Empty;
    private string _litros = string.Empty;
    private string _rendimiento = "--";
    private string _nivel = "--";
    private string _mensaje = string.Empty;
    private bool _hasError;

    public CombustibleViewModel()
    {
        CalcularCommand = new Command(Calcular);
    }

    public string Kilometros
    {
        get => _kilometros;
        set => SetProperty(ref _kilometros, value);
    }

    public string Litros
    {
        get => _litros;
        set => SetProperty(ref _litros, value);
    }

    public string Rendimiento
    {
        get => _rendimiento;
        private set => SetProperty(ref _rendimiento, value);
    }

    public string Nivel
    {
        get => _nivel;
        private set => SetProperty(ref _nivel, value);
    }

    public string Mensaje
    {
        get => _mensaje;
        private set => SetProperty(ref _mensaje, value);
    }

    public bool HasError
    {
        get => _hasError;
        private set => SetProperty(ref _hasError, value);
    }

    public ICommand CalcularCommand { get; }

    private void Calcular()
    {
        // Se limpian primero los resultados para no conservar datos de un cálculo anterior.
        Rendimiento = "--";
        Nivel = "--";
        Mensaje = string.Empty;
        HasError = false;

        if (!TryParseDecimal(Kilometros, out decimal kilometros) ||
            !TryParseDecimal(Litros, out decimal litros))
        {
            MostrarError("Ingresa kilómetros y litros con valores numéricos.");
            return;
        }

        if (kilometros <= 0m || litros <= 0m)
        {
            MostrarError("Los kilómetros y los litros deben ser mayores que cero.");
            return;
        }

        var datos = new ModeloConsumoCombustible
        {
            KilometrosRecorridos = kilometros,
            LitrosConsumidos = litros
        };

        decimal resultado = datos.CalcularRendimiento();

        // El nivel se determina con el rendimiento completo, sin redondear.
        Nivel = resultado < 10m ? "Bajo"
            : resultado < 15m ? "Medio"
            : "Alto";

        Rendimiento = resultado.ToString("F2", CultureInfo.InvariantCulture) + " km/L";
    }

    private static bool TryParseDecimal(string texto, out decimal valor)
    {
        return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out valor)
            || decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
    }

    private void MostrarError(string mensaje)
    {
        Mensaje = mensaje;
        HasError = true;
    }
}
