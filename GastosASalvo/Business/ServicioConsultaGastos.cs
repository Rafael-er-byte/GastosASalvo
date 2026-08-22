using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace GastosASalvo.Business
{
    /// <summary>
    /// Realiza consultas del historial de gastos aplicando filtros opcionales.
    /// </summary>
    public class ServicioConsultaGastos
    {
        private readonly IEnumerable<Gasto> _gastos;

        public ServicioConsultaGastos(IEnumerable<Gasto> gastos)
        {
            _gastos = gastos
                ?? throw new ArgumentNullException(nameof(gastos));
        }

        public Gasto[] verGastosPorFiltro(
            DateTime? fechaInicio,
            DateTime? fechaFin,
            string[]? categorias,
            string orden)
        {
            if (fechaInicio.HasValue &&
                fechaFin.HasValue &&
                fechaFin.Value.Date < fechaInicio.Value.Date)
            {
                throw new ArgumentException(
                    "La fecha final no puede ser anterior a la fecha inicial.");
            }

            string ordenNormalizado = (orden ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            if (ordenNormalizado != "ASC" && ordenNormalizado != "DES")
            {
                throw new ArgumentException(
                    "El orden debe ser ASC o DES.",
                    nameof(orden));
            }

            IEnumerable<Gasto> consulta = _gastos;

            if (fechaInicio.HasValue)
            {
                DateTime inicio = fechaInicio.Value.Date;
                consulta = consulta.Where(gasto => gasto.Fecha.Date >= inicio);
            }

            if (fechaFin.HasValue)
            {
                DateTime fin = fechaFin.Value.Date;
                consulta = consulta.Where(gasto => gasto.Fecha.Date <= fin);
            }

            Categoria[] categoriasSeleccionadas =
                ConvertirCategorias(categorias);

            bool incluirTodas =
                categorias == null ||
                categorias.Length == 0 ||
                categorias.Any(categoria =>
                    NormalizarTexto(categoria) == "TODAS");

            if (!incluirTodas)
            {
                consulta = consulta.Where(gasto =>
                    gasto.Categorias.Any(categoria =>
                        categoriasSeleccionadas.Contains(categoria)));
            }

            consulta = ordenNormalizado == "ASC"
                ? consulta.OrderBy(gasto => gasto.Fecha)
                    .ThenBy(gasto => gasto.Id)
                : consulta.OrderByDescending(gasto => gasto.Fecha)
                    .ThenByDescending(gasto => gasto.Id);

            return consulta.ToArray();
        }

        public Categoria[] verCategorias()
        {
            return Enum.GetValues<Categoria>();
        }

        private static Categoria[] ConvertirCategorias(string[]? categorias)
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

        private static Categoria? ConvertirCategoria(string nombreCategoria)
        {
            string nombreNormalizado = NormalizarTexto(nombreCategoria);

            foreach (Categoria categoria in Enum.GetValues<Categoria>())
            {
                if (NormalizarTexto(categoria.ToString()) == nombreNormalizado)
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
                if (CharUnicodeInfo.GetUnicodeCategory(caracter) !=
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
