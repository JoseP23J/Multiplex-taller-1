using System;
using System.Collections.Generic;
namespace P_multiplex;

    public class Sala
{
    private int _numero;
    private int _capacidad;

    public int Numero
    {
        get { return _numero; }
        set
        {
            if (value <= 0)
                throw new Exception("El número de sala debe ser mayor que 0");
            _numero = value;
        }
    }

    public int Capacidad
    {
        get { return _capacidad; }
        set
        {
            if (value <= 0)
                throw new Exception("La capacidad debe ser mayor que 0");
            _capacidad = value;
        }
    }

    public Sala(int numero, int capacidad)
    {
        Numero = numero;
        Capacidad = capacidad;
    }

    public override string ToString()
    {
        return $"Sala {Numero} - Capacidad: {Capacidad}";
    }
}