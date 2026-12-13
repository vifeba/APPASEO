using UnityEngine;

public class CerrarSesion : MonoBehaviour
{
    public void OnBotonCerrarSesion()
    {
        // Borrar sesión guardada en disco
        string rutaSesion = System.IO.Path.Combine(
            Application.persistentDataPath, "sesion", "sesionActiva.json");

        if (System.IO.File.Exists(rutaSesion))
            System.IO.File.Delete(rutaSesion);

        // Cerrar sesión en memoria
        SesionActual.Instancia.CerrarSesion();

        // Volver al login
        UnityEngine.SceneManagement.SceneManager.LoadScene("ScenePantallaLogin");
    }
}
