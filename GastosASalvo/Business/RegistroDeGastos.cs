using System;
using System.Linq;

namespace GastosASalvo.Business
{
    public class RegistroDeGastos
    {
        /// <summary>
        /// Registra un nuevo gasto en la base de datos en memoria.
        /// </summary>
        public Gasto Registrar(
            DateTime fecha,
            double cantidad,
            string? descripcion,
            Categoria[] categorias)
        {
            // Validar cantidad
            if (cantidad < 0)
            {
                throw new ArgumentException(
                    "La cantidad no puede ser negativa.");
            }

            // Si no se proporcionan categorías,
            // se utiliza un arreglo vacío.
            categorias ??= Array.Empty<Categoria>();

            // Generar automáticamente el siguiente ID.
            int siguienteId = BaseDatosMemoria.Gastos.Any()
                ? BaseDatosMemoria.Gastos.Max(g => g.Id) + 1
                : 1;

            // Crear el nuevo gasto utilizando
            // la clase Gasto existente del proyecto.
            Gasto nuevoGasto = new Gasto(
                siguienteId,
                fecha,
                cantidad,
                descripcion,
                categorias);

            // Guardar el gasto en la base de datos en memoria.
            BaseDatosMemoria.AgregarGasto(nuevoGasto);

            return nuevoGasto;
        }

        /// <summary>
        /// Registra un gasto utilizando una sola categoría.
        /// </summary>
        public Gasto Registrar(
            DateTime fecha,
            double cantidad,
            string? descripcion,
            Categoria categoria)
        {
            return Registrar(
                fecha,
                cantidad,
                descripcion,
                new[] { categoria });
        }

        /// <summary>
        /// Obtiene todas las categorías disponibles.
        /// </summary>
        public Categoria[] ObtenerCategorias()
        {
            return Enum.GetValues<Categoria>();
        }
    }
}