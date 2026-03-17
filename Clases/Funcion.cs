

using P_multiplex;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace P_multiplex
{
    public class Funcion
    {
        public Pelicula Pelicula { get; set; }
        public Sala Sala { get; set; }
        public DateTime Fecha { get; set; }

        private List<Boleta> boletas;

        public Funcion(Pelicula pelicula, Sala sala, DateTime fecha)
        {
            if (pelicula == null)
                throw new Exception("Película inválida");

            if (sala == null)
                throw new Exception("Sala inválida");

            Pelicula = pelicula;
            Sala = sala;
            Fecha = fecha;
            boletas = new List<Boleta>();
        }

        // CREATE
        public Boleta VenderBoleta(int numeroSilla, int valor)
        {
            // Validar rango de silla
            if (numeroSilla <= 0 || numeroSilla > Sala.Capacidad)
                throw new Exception("Número de silla inválido");

            // Validar valor
            if (valor < 0)
                throw new Exception("Valor inválido");

            // Validar si la sala está llena
            if (boletas.Count >= Sala.Capacidad)
                throw new Exception("Sala llena");

            // Validar si la silla ya está ocupada
            foreach (var b in boletas)
            {
                if (b.NumeroSilla == numeroSilla)
                    throw new Exception("La silla ya está ocupada");
            }

            Boleta nueva = new Boleta(numeroSilla, valor, this);
            boletas.Add(nueva);

            return nueva;
        }

        // READ
        public List<Boleta> ObtenerBoletas()
        {
            return new List<Boleta>(boletas);
        }

        public int BoletasVendidas()
        {
            return boletas.Count;
        }

        public bool SillaDisponible(int numeroSilla)
        {
            foreach (var b in boletas)
            {
                if (b.NumeroSilla == numeroSilla)
                    return false;
            }
            return true;
        }

        // UPDATE
        public void ActualizarBoleta(int numeroSilla, int nuevoValor)
        {
            if (nuevoValor < 0)
                throw new Exception("Valor inválido");

            Boleta encontrada = null;

            foreach (var b in boletas)
            {
                if (b.NumeroSilla == numeroSilla)
                {
                    encontrada = b;
                    break;
                }
            }

            if (encontrada == null)
                throw new Exception("Boleta no encontrada");

            encontrada.Valor = nuevoValor;
        }

        // DELETE
        public void EliminarBoleta(int numeroSilla)
        {
            Boleta encontrada = null;

            foreach (var b in boletas)
            {
                if (b.NumeroSilla == numeroSilla)
                {
                    encontrada = b;
                    break;
                }
            }

            if (encontrada == null)
                throw new Exception("Boleta no encontrada");

            boletas.Remove(encontrada);
        }

        public override string ToString()
        {
            return $"{Pelicula.Nombre} | Sala {Sala.Numero} | {Fecha} | Vendidas: {BoletasVendidas()}";
        }
    }
}