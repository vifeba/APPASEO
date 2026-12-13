using System;
using System.Collections.Generic;

[Serializable]
public class Usuario
{
    public string email;
    public string contrasena;
    public string nombre;
    public string poblacion;
    public string descripcion;
    public string rutaFotoPerfil;
    public bool   esCuidador;
    public string telefono;
    public string fechaRegistro;

    // Campos adicionales de cuidador
    public string puedeEnviarFotos;         // "si", "no", "consultar"
    public string admiteAnimalesCuidados;   // "si", "no", "consultar"
    public string esFumador;               // "si", "no", "ocasionalmente"

    public List<Mascota>    mascotas     = new List<Mascota>();
    public List<Valoracion> valoraciones = new List<Valoracion>();

    public Usuario() { }

    public Usuario(string email, string contrasena, string nombre, string poblacion)
    {
        this.email                  = email;
        this.contrasena             = contrasena;
        this.nombre                 = nombre;
        this.poblacion              = poblacion;
        this.descripcion            = "";
        this.rutaFotoPerfil         = "";
        this.esCuidador             = false;
        this.telefono               = "";
        this.fechaRegistro          = DateTime.Now.ToString("dd/MM/yyyy");
        this.puedeEnviarFotos       = "";
        this.admiteAnimalesCuidados = "";
        this.esFumador              = "";
        this.mascotas               = new List<Mascota>();
        this.valoraciones           = new List<Valoracion>();
    }

    public float ObtenerValoracionMedia()
    {
        if (valoraciones == null || valoraciones.Count == 0) return 0f;
        float suma = 0f;
        foreach (Valoracion v in valoraciones)
            suma += v.puntuacion;
        return suma / valoraciones.Count;
    }

    public int ObtenerNumeroOpiniones()
    {
        return valoraciones != null ? valoraciones.Count : 0;
    }

    public void AnadirValoracion(Valoracion valoracion)
    {
        valoraciones.Add(valoracion);
        GestorDatos.GuardarUsuario(this);
    }
}
