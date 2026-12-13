using System;
using System.Collections.Generic;

[Serializable]
public class Mascota
{
    public string nombre;
    public string tipo;
    public string descripcion;
    public List<Valoracion> valoraciones = new List<Valoracion>();

    public Mascota() { }

    public Mascota(string nombre, string tipo)
    {
        this.nombre = nombre;
        this.tipo = tipo;
        this.descripcion = "";
        this.valoraciones = new List<Valoracion>();
    }

    /// <summary>Calcula la valoración media a partir de la lista de valoraciones.</summary>
    public float ObtenerValoracionMedia()
    {
        if (valoraciones == null || valoraciones.Count == 0) return 0f;

        float suma = 0f;
        foreach (Valoracion v in valoraciones)
            suma += v.puntuacion;

        return suma / valoraciones.Count;
    }

    /// <summary>Devuelve el número total de opiniones.</summary>
    public int ObtenerNumeroOpiniones()
    {
        return valoraciones != null ? valoraciones.Count : 0;
    }

    /// <summary>Añade una valoración a la mascota.</summary>
    public void AnadirValoracion(Valoracion valoracion)
    {
        valoraciones.Add(valoracion);
    }
}
