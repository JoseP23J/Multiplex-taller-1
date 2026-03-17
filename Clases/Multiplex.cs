using System;
using System.Collections.Generic;

namespace P_multiplex
{
   

    namespace P_multiplex
    {
        public class Multiplex
        {
            public string Nombre { get; set; }
            public List<Sala> Salas { get; set; }

            public Multiplex(string nombre)
            {
                Nombre = nombre;
                Salas = new List<Sala>();
            }

            // CREATE
            public void AgregarSala(Sala sala)
            {
                if (sala == null)
                    throw new Exception("Sala inválida");

                Salas.Add(sala);
            }

            // READ
            public List<Sala> ObtenerSalas()
            {
                return Salas;
            }

            // UPDATE
            public void ActualizarSala(int numero, int nuevaCapacidad)
            {
                var sala = Salas.FirstOrDefault(s => s.Numero == numero);

                if (sala == null)
                    throw new Exception("Sala no encontrada");

                sala.Capacidad = nuevaCapacidad;
            }

            // DELETE
            public void EliminarSala(int numero)
            {
                var sala = Salas.FirstOrDefault(s => s.Numero == numero);

                if (sala == null)
                    throw new Exception("Sala no encontrada");

                Salas.Remove(sala);
            }
        }
    }
 }