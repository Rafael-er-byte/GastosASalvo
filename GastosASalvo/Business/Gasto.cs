using System;
using System.Linq;

namespace GastosASalvo.Business
{
    public enum Categoria
    {
        Alimentacion,
        Transporte,
        Vivienda,
        Servicios,
        Salud,
        Entretenimiento,
        Educacion,
        Ropa,
        Compras,
        Viajes,
        Tecnologia,
        Otros
    }

    public class Gasto
    {
        #region Propiedades

        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public double Cantidad { get; set; }
        public string? Descripcion { get; set; }
        public Categoria[] Categorias { get; set; }

        #endregion

        #region Constructor

        public Gasto(int id, DateTime fecha, double cantidad, string? descripcion, Categoria[] categorias)
        {
            if (cantidad < 0)
            {
                throw new ArgumentException("La cantidad no puede ser negativa.");
            }

            Id = id;
            Fecha = fecha;
            Cantidad = cantidad;
            Descripcion = descripcion;
            Categorias = categorias ?? Array.Empty<Categoria>();
        }

        #endregion

        #region Métodos de Categorías

        public void AgregarCategoria(Categoria categoria)
        {
            if (Categorias.Contains(categoria))
            {
                return;
            }

            Categorias = Categorias.Append(categoria).ToArray();
        }

        public void EliminarCategoria(Categoria categoria)
        {
            Categorias = Categorias.Where(c => c != categoria).ToArray();
        }

        public bool TieneCategoria(Categoria categoria)
        {
            return Categorias.Contains(categoria);
        }

        #endregion

        #region Métodos de Consulta

        public double ObtenerCantidad()
        {
            return Cantidad;
        }

        public bool EsDeFecha(DateTime fecha)
        {
            return Fecha.Date == fecha.Date;
        }

        #endregion

        #region Sobrescritura de Métodos

        public override string ToString()
        {
            return $"{Fecha:dd/MM/yyyy} - ${Cantidad:F2} - {Descripcion}";
        }

        #endregion
    }
}