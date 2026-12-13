using UnityEngine;

public class SesionActual : MonoBehaviour
{
    public static SesionActual Instancia { get; private set; }

    public Usuario usuarioActual        { get; private set; }
    public Usuario cuidadorSeleccionado { get; set; }
    public Anuncio anuncioSeleccionado  { get; set; }
    public bool    abrirAjustes         { get; set; }

    public bool HaySesion => usuarioActual != null;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    public void IniciarSesion(Usuario usuario)
    {
        usuarioActual = usuario;
        Debug.Log("[CurrentSession] Session started: " + usuario.email);
    }

    public void RefrescarUsuarioActual()
    {
        if (usuarioActual == null) return;
        Usuario actualizado = GestorDatos.CargarUsuario(usuarioActual.email);
        if (actualizado != null) usuarioActual = actualizado;
    }

    public void CerrarSesion()
    {
        Debug.Log("[CurrentSession] Session closed: " + usuarioActual?.email);
        usuarioActual        = null;
        cuidadorSeleccionado = null;
        anuncioSeleccionado  = null;
        abrirAjustes         = false;
    }
}
