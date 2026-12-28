namespace MantencionCamiones.Models;

public static class EstadosCamion
{
    public const string Disponible = "Disponible";
    public const string EnViaje = "EnViaje";
    public const string Malo = "Malo";
    public const string EnReparacion = "EnReparación";

    public static readonly string[] Todos =
    [
        Disponible,
        EnViaje,
        Malo,
        EnReparacion
    ];

    public static bool EsValido(string? estado) =>
        estado is not null && Todos.Contains(estado);
}

public static class EstadosViaje
{
    public const string Iniciado = "Iniciado";
    public const string Terminado = "Terminado";

    public static bool EsValido(string? estado) =>
        estado is Iniciado or Terminado;
}
