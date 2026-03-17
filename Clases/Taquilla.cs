using P_multiplex;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace P_multiplex
{
    public class Taquilla
    {
        public int Id { get; set; }
        public string NombreTaquillero { get; set; }

        private List<Boleta> boletasVendidas;

        public Taquilla(int id, string nombre)
        {
            if (id <= 0)
                throw new Exception("El ID debe ser mayor que 0");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Nombre inválido");

            Id = id;
            NombreTaquillero = nombre;
            boletasVendidas = new List<Boleta>();
        }

        // CREATE
        public void RegistrarVenta(Boleta b)
        {
            if (b == null)
                throw new Exception("Boleta inválida");

            // Evitar duplicar misma silla en misma función
            if (boletasVendidas.Any(x =>
                x.NumeroSilla == b.NumeroSilla &&
                x.Funcion == b.Funcion))
            {
                throw new Exception("Esa silla ya fue vendida en esta función");
            }

            boletasVendidas.Add(b);
        }

        // READ
        public List<Boleta> ObtenerBoletas()
        {
            return new List<Boleta>(boletasVendidas);
        }

        // UPDATE
        public void ActualizarBoleta(int numeroSilla, int nuevoValor)
        {
            var b = boletasVendidas.FirstOrDefault(x => x.NumeroSilla == numeroSilla);

            if (b == null)
                throw new Exception("Boleta no encontrada");

            if (nuevoValor < 0)
                throw new Exception("Valor inválido");

            b.Valor = nuevoValor;
        }

        // DELETE
        public void EliminarBoleta(int numeroSilla)
        {
            var b = boletasVendidas.FirstOrDefault(x => x.NumeroSilla == numeroSilla);

            if (b == null)
                throw new Exception("Boleta no encontrada");

            boletasVendidas.Remove(b);
        }

        // TOTAL SIN LINQ (por si te falla)
        public int CalcularTotalVentas()
        {
            int total = 0;

            foreach (var b in boletasVendidas)
            {
                total += b.Valor;
            }

            return total;
        }

        public int CantidadBoletasVendidas()
        {
            return boletasVendidas.Count;
        }

        public override string ToString()
        {
            return $"Taquilla {Id} - {NombreTaquillero} | Boletas: {CantidadBoletasVendidas()} | Total: ${CalcularTotalVentas()}";
        }
    }
}