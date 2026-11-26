namespace ConsumoCombustible.Models;

public class ConsumoCombustible
{
    public decimal KilometrosRecorridos { get; set; }
    public decimal LitrosConsumidos { get; set; }

    public decimal CalcularRendimiento()
    {
        if (LitrosConsumidos <= 0m)
            throw new ArgumentOutOfRangeException(nameof(LitrosConsumidos), "Los litros deben ser mayores que cero.");

        return KilometrosRecorridos / LitrosConsumidos;
    }
}
