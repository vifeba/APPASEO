using System;
using System.Collections.Generic;

[Serializable]
public class Anuncio
{
    public string id;                  // identificador único de la petición de acogida
    public string emailCuidador;       // email del cuidador que publica
    public string nombreCuidador;      // nombre del cuidador
    public string poblacion;           // población del cuidador
    public List<string> tiposMascota;        // tipos de mascota que acepta
    public int cantidadAnimales;    // cantidad máxima de animales admitidos
    public float precioPorDia;        // precio por día
    public string descripcion;         // descripción de la petición de acogida
    public string fechaInicio;         // formato "dd/MM/yyyy"
    public string fechaFin;            // formato "dd/MM/yyyy"
    public string fechaPublicacion;    // se asigna automáticamente
    public bool activo;              // true si la petición está activa

    public Anuncio() { }

    public Anuncio(string emailCuidador, string nombreCuidador, string poblacion,
                   List<string> tiposMascota, int cantidadAnimales, float precioPorDia,
                   string descripcion, string fechaInicio, string fechaFin)
    {
        this.id = Guid.NewGuid().ToString();
        this.emailCuidador = emailCuidador;
        this.nombreCuidador = nombreCuidador;
        this.poblacion = poblacion;
        this.tiposMascota = tiposMascota;
        this.cantidadAnimales = cantidadAnimales;
        this.precioPorDia = precioPorDia;
        this.descripcion = descripcion;
        this.fechaInicio = fechaInicio;
        this.fechaFin = fechaFin;
        this.fechaPublicacion = DateTime.Now.ToString("dd/MM/yyyy");
        this.activo = true;
    }
}

