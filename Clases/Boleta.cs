using P_multiplex;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace P_multiplex
{
    internal class Boleta
    {
        private int _numeroSilla;
        private int _valor;

        public int NumeroSilla
        {
            get { return _numeroSilla; }
            set
            {
                if (value <= 0)
                    throw new Exception("El número de silla debe ser mayor que 0");
                _numeroSilla = value;
            }
        }

        public int Valor
        {
            get { return _valor; }
            set
            {
                if (value < 0)
                    throw new Exception("El valor no puede ser negativo");
                _valor = value;
            }
        }

        public Funcion Funcion { get; set; }

        public Boleta(int numeroSilla, int valor, Funcion funcion)
        {
            NumeroSilla = numeroSilla;
            Valor = valor;
            Funcion = funcion;
        }

        public override string ToString()
        {
            return $"Silla: {NumeroSilla} | Película: {Funcion.Pelicula.Nombre} | Valor: ${Valor}";
        }
    }

}