using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    public class Persona
    {

        private string _nombre;
        private long _numeroId;
        private long _telefono;

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value))
            {
                    throw new Exception("El nombre no puede ser nulo, vacío ni solo espacios.");
                }
                _nombre = value;
            }
        }

        public long NumeroId
        {
            get { return _numeroId; }
            set
            {
                if (value <= 0)
                {
                    throw new Exception("El número de identificación debe ser mayor que 0.");
                }
                _numeroId = value;
            }
        }

        public long Telefono
        {
            get { return _telefono; }
            set
            {
                if (value <= 0)
                {
                    throw new Exception("El número de teléfono debe ser mayor que 0.");
                }
                _telefono = value;
            }
        }
        public Persona() { }

        public Persona(string nombre, long numeroId, long telefono)
        {
            Nombre = nombre;
            NumeroId = numeroId;
            Telefono = telefono;
        }
        public override string ToString()
        {
            return $"Persona: {Nombre} - ID: {NumeroId} - Tel: {Telefono}";
        }
    }
