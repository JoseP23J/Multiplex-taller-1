
using System;
using System.Collections.Generic;

namespace P_multiplex
{
    internal class Venta
    {
        public long Id { get; set; }
        public DateTime Fecha { get; set; }
        public List<Boleta> Boletas { get; set; }

        public Venta(long id)
        {
            Id = id;
            Fecha = DateTime.Now;
            Boletas = new List<Boleta>();
        }

        public void AgregarBoleta(Boleta boleta)
        {
            if (boleta == null)
                throw new Exception("Boleta inválida");

            Boletas.Add(boleta);
        }
        

        public int CalcularTotal()
        {
            int total = 0;
            foreach (var b in Boletas)
            {
                total += b.Valor;
            }
            return total;
        }
    }
}