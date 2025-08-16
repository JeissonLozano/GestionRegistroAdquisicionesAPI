using GestionRegistroAdquisiciones.Dominio.Entidades;

namespace GestionRegistroAdquisiciones.Infraestructura.Persistencia;

public static class InicializadorBaseDatos
{
    public static void Seed(ContextoBaseDatos contexto)
    {
        contexto.Database.EnsureCreated();

        if (contexto.Set<Adquisicion>().Any()) return;

        var adquisiciones = new List<Adquisicion>
        {
            new(
                presupuesto: 10000000000,
                unidadAdministrativa: "Dirección de Medicamentos y Tecnologías en Salud",
                tipoBienServicio: "Medicamentos",
                cantidad: 10000,
                valorUnitario: 1000,
                fechaAdquisicion: new DateTime(2023, 7, 20),
                proveedor: "Laboratorios Bayer S.A.",
                documentacion: "Orden de compra No. 2023-07-20-001, factura No. 2023-07-20-001"
            ),
            new(
                presupuesto: 5000000000,
                unidadAdministrativa: "Dirección de Infraestructura y Servicios Generales",
                tipoBienServicio: "Equipos de Computación",
                cantidad: 500,
                valorUnitario: 10000000,
                fechaAdquisicion: new DateTime(2023, 8, 15),
                proveedor: "Tecnología Avanzada S.A.",
                documentacion: "Orden de compra No. 2023-08-15-002, factura No. 2023-08-15-002"
            ),
            new(
                presupuesto: 3000000000,
                unidadAdministrativa: "Dirección de Recursos Humanos",
                tipoBienServicio: "Servicios de Capacitación",
                cantidad: 1,
                valorUnitario: 3000000000,
                fechaAdquisicion: new DateTime(2023, 9, 10),
                proveedor: "Instituto de Formación Profesional",
                documentacion: "Contrato de servicios No. 2023-09-10-003, factura No. 2023-09-10-003"
            ),
            new(
                presupuesto: 2000000000, 
                unidadAdministrativa: "Dirección de Logística y Abastecimiento",
                tipoBienServicio: "Vehículos de Carga",
                cantidad: 5,
                valorUnitario: 400000000,
                fechaAdquisicion: new DateTime(2023, 10, 5),
                proveedor: "Automotores del Norte Ltda.",
                documentacion: "Orden de compra No. 2023-10-05-004, factura No. 2023-10-05-004"
            ),
            new(
                presupuesto: 1500000000,
                unidadAdministrativa: "Dirección de Tecnologías de la Información",
                tipoBienServicio: "Licencias de Software",
                cantidad: 1000,
                valorUnitario: 1500000,
                fechaAdquisicion: new DateTime(2023, 11, 20),
                proveedor: "Microsoft Colombia S.A.S.",
                documentacion: "Contrato de licenciamiento No. 2023-11-20-005, factura No. 2023-11-20-005"
            )
        };

        contexto.Set<Adquisicion>().AddRange(adquisiciones);
        contexto.SaveChanges();

        var historial = new List<HistorialAdquisicion>
        {
            new(adquisiciones[0].Id, "Dr. Carlos Méndez", "Presupuesto", "10000000000", "12000000000"),
            new(adquisiciones[0].Id, "Dr. Carlos Méndez", "Cantidad", "10000", "12000"),
            new(adquisiciones[0].Id, "Dr. Carlos Méndez", "Proveedor", "Laboratorios Bayer S.A.", "Laboratorios Pfizer S.A."),
            
            new(adquisiciones[1].Id, "Ing. Ana Rodríguez", "Valor Unitario", "10000000", "9500000"),
            new(adquisiciones[1].Id, "Ing. Ana Rodríguez", "Cantidad", "500", "550"),
            
            new(adquisiciones[2].Id, "Lic. María González", "Proveedor", "Instituto de Formación Profesional", "Centro de Excelencia Educativa"),
            new(adquisiciones[2].Id, "Lic. María González", "Valor Unitario", "3000000000", "2800000000"),
            
            new(adquisiciones[3].Id, "Ing. Luis Torres", "Tipo de Bien o Servicio", "Vehículos de Carga", "Vehículos de Carga y Pasajeros"),
            new(adquisiciones[3].Id, "Ing. Luis Torres", "Cantidad", "5", "6"),
            
            new(adquisiciones[4].Id, "Ing. Patricia Silva", "Presupuesto", "1500000000", "1800000000"),
            new(adquisiciones[4].Id, "Ing. Patricia Silva", "Cantidad", "1000", "1200")
        };

        contexto.Set<HistorialAdquisicion>().AddRange(historial);
        contexto.SaveChanges();
    }
}
