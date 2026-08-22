using System;
using System.Linq;

namespace GastosASalvo.Business
{
    public class Reporte
    {
        public int Id { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public Gasto[] Historial { get; set; }
        public double PromedioPorDia { get; set; }
        public double Total { get; set; }

        public Reporte(
            int id,
            DateTime fechaInicio,
            DateTime fechaFin,
            Gasto[] historial,
            double promedioPorDia,
            double total)
        {
            if (fechaFin.Date < fechaInicio.Date)
            {
                throw new ArgumentException(
                    "La fecha final no puede ser anterior a la fecha inicial.");
            }

            Id = id;
            FechaInicio = fechaInicio.Date;
            FechaFin = fechaFin.Date;
            Historial = (historial ?? Array.Empty<Gasto>())
                .OrderBy(gasto => gasto.Fecha)
                .ToArray();
            PromedioPorDia = promedioPorDia;
            Total = total;
        }
    }
}