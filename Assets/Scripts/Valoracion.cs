using System;

[Serializable]
public class Valoracion
{
    public string emailValorador;
    public string nombreValorador;
    public int puntuacion;
    public string descripcion;
    public string fecha;

    public Valoracion() { }

    public Valoracion(string emailValorador, string nombreValorador, int puntuacion, string descripcion)
    {
        this.emailValorador = emailValorador;
        this.nombreValorador = nombreValorador;
        this.puntuacion = puntuacion;
        this.descripcion = descripcion;
        this.fecha = DateTime.Now.ToString("dd/MM/yyyy");
    }
}
