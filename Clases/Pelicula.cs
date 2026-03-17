using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_multiplex

{
    
    

public class Pelicula
    {
        private string _nombre;
        private int _duracion; // en minutos

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("El nombre no puede estar vacío");
                _nombre = value;
            }
        }

        public int Duracion
        {
            get { return _duracion; }
            set
            {
                if (value <= 0)
                    throw new Exception("La duración debe ser mayor que 0");
                _duracion = value;
            }
        }

        public Pelicula(string nombre, int duracion)
        {
            Nombre = nombre;
            Duracion = duracion;
        }

        public override string ToString()
        {
            return $"{Nombre} ({Duracion} min)";
        }
    }
}

