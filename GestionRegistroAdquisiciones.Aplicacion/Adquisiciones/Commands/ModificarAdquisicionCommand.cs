using MediatR;

namespace GestionRegistroAdquisiciones.Aplicacion.Adquisiciones.Commands;

public record ModificarAdquisicionCommand(
    int Id,
    decimal Presupuesto,
    string UnidadAdministrativa,
    string TipoBienServicio,
    int Cantidad,
    decimal ValorUnitario,
    DateTime FechaAdquisicion,
    string Proveedor,
    string Documentacion,
    string UsuarioModificador
) : IRequest;
