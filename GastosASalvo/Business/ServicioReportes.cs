using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace GastosASalvo.Business
{
    public class ServicioReportes
    {
        private readonly IEnumerable<Gasto> _gastos;
        private int _siguienteId = 1;

        public ServicioReportes(IEnumerable<Gasto> gastos)
        {
            _gastos = gastos
                ?? throw new ArgumentNullException(nameof(gastos));
        }

        public Reporte generarReporte(
            DateTime fechaInicio,
            DateTime fechaFin,
            string[] categorias)
        {
            fechaInicio = fechaInicio.Date;
            fechaFin = fechaFin.Date;

            if (fechaFin < fechaInicio)
            {
                throw new ArgumentException(
                    "La fecha final no puede ser anterior a la fecha inicial.");
            }

            Gasto[] gastosDelPeriodo = _gastos
                .Where(gasto =>
                    gasto.Fecha.Date >= fechaInicio &&
                    gasto.Fecha.Date <= fechaFin)
                .ToArray();

            Categoria[] categoriasSeleccionadas =
                ConvertirCategorias(categorias);

            bool incluirTodas =
                categorias == null ||
                categorias.Length == 0 ||
                categorias.Any(categoria =>
                    NormalizarTexto(categoria) == "TODAS");

            if (!incluirTodas)
            {
                gastosDelPeriodo = gastosDelPeriodo
                    .Where(gasto =>
                        gasto.Categorias.Any(categoria =>
                            categoriasSeleccionadas.Contains(categoria)))
                    .ToArray();
            }

            Gasto[] historial = gastosDelPeriodo
                .OrderBy(gasto => gasto.Fecha)
                .ToArray();

            double total = historial.Sum(gasto => gasto.Cantidad);
            int cantidadDias =
                (fechaFin - fechaInicio).Days + 1;
            double promedioPorDia = total / cantidadDias;

            return new Reporte(
                _siguienteId++,
                fechaInicio,
                fechaFin,
                historial,
                promedioPorDia,
                total);
        }

        private static Categoria[] ConvertirCategorias(
            string[] categorias)
        {
            if (categorias == null)
            {
                return Array.Empty<Categoria>();
            }

            return categorias
                .Select(ConvertirCategoria)
                .Where(categoria => categoria.HasValue)
                .Select(categoria => categoria!.Value)
                .Distinct()
                .ToArray();
        }

        private static Categoria? ConvertirCategoria(
            string nombreCategoria)
        {
            string nombreNormalizado =
                NormalizarTexto(nombreCategoria);

            foreach (Categoria categoria in
                     Enum.GetValues<Categoria>())
            {
                if (NormalizarTexto(categoria.ToString()) ==
                    nombreNormalizado)
                {
                    return categoria;
                }
            }

            return null;
        }

        private static string NormalizarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            string textoDescompuesto = texto
                .Trim()
                .Normalize(NormalizationForm.FormD);

            StringBuilder resultado = new StringBuilder();

            foreach (char caracter in textoDescompuesto)
            {
                UnicodeCategory categoriaUnicode =
                    CharUnicodeInfo.GetUnicodeCategory(caracter);

                if (categoriaUnicode !=
                    UnicodeCategory.NonSpacingMark)
                {
                    resultado.Append(caracter);
                }
            }

            return resultado
                .ToString()
                .Normalize(NormalizationForm.FormC)
                .ToUpperInvariant();
        }
    }
}