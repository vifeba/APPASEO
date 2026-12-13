using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GestorMenuInicio : MonoBehaviour
{
    // ════════════════════════════════════════════════════════════════════════
    //  REFERENCIAS
    // ════════════════════════════════════════════════════════════════════════

    [Header("Texto usuario logueado")]
    public TMP_Text textoNombreUsuario;
    public Image    imagenPerfilUsuario;

    [Header("Prefabs")]
    public GameObject prefabTarjetaCuidadorHorizontal;
    public GameObject prefabTarjetaCuidadorVertical;

    [Header("Paneles")]
    public Transform  panelCercaDeTi;
    public Transform  panelRecomendados;
    public GameObject textoCercaDeTiVacio;

    // ════════════════════════════════════════════════════════════════════════
    //  UNITY
    // ════════════════════════════════════════════════════════════════════════

    private void Start()
    {
        // Nombre usuario logueado
        if (textoNombreUsuario != null)
            textoNombreUsuario.text = Utilidades.Capitalizar(
                SesionActual.Instancia.usuarioActual.nombre);

        // Foto de perfil en botón superior
        string ruta = SesionActual.Instancia.usuarioActual.rutaFotoPerfil;
        if (imagenPerfilUsuario != null && !string.IsNullOrEmpty(ruta))
            StartCoroutine(ApiManager.Instancia.CargarFotoEnImagen(ruta, imagenPerfilUsuario));

        // Mostrar mensaje vacío por defecto hasta que carguen datos
        if (textoCercaDeTiVacio != null) textoCercaDeTiVacio.SetActive(true);

        StartCoroutine(CargarDatos());
    }

    private IEnumerator CargarDatos()
    {
        List<Usuario> usuarios = null;

        yield return StartCoroutine(ApiManager.Instancia.ListarUsuarios((exito, lista) =>
        {
            if (exito && lista != null) usuarios = lista;
        }));

        if (usuarios == null) yield break;

        string emailActual    = SesionActual.Instancia.usuarioActual.email;
        string poblacionActual = SesionActual.Instancia.usuarioActual.poblacion;

        List<Usuario> cuidadores = usuarios
            .Where(u => u.esCuidador && u.email != emailActual)
            .ToList();

        CargarCercaDeTi(cuidadores, poblacionActual);
        CargarRecomendados(cuidadores);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  CERCA DE TI — 6 prefabs horizontales, misma población
    // ════════════════════════════════════════════════════════════════════════

    private void CargarCercaDeTi(List<Usuario> cuidadores, string poblacion)
    {
        List<Usuario> cercanos = cuidadores
            .Where(u => u.poblacion.ToLower() == poblacion.ToLower())
            .OrderByDescending(u => u.ObtenerValoracionMedia())
            .ThenByDescending(u => u.ObtenerNumeroOpiniones())
            .Take(6)
            .ToList();

        if (cercanos.Count == 0)
        {
            if (textoCercaDeTiVacio != null) textoCercaDeTiVacio.SetActive(true);
            return;
        }

        if (textoCercaDeTiVacio != null) textoCercaDeTiVacio.SetActive(false);

        foreach (Usuario cuidador in cercanos)
        {
            GameObject obj = Instantiate(prefabTarjetaCuidadorHorizontal, panelCercaDeTi);
            PrefabTarjetaCuidadorHorizontal ui = obj.GetComponent<PrefabTarjetaCuidadorHorizontal>();
            ui.Inicializar(cuidador, () => IrAPerfilCuidador(cuidador));
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    //  RECOMENDADOS — 4 prefabs verticales, mejor valorados globalmente
    // ════════════════════════════════════════════════════════════════════════

    private void CargarRecomendados(List<Usuario> cuidadores)
    {
        List<Usuario> recomendados = cuidadores
            .OrderByDescending(u => u.ObtenerValoracionMedia())
            .ThenByDescending(u => u.ObtenerNumeroOpiniones())
            .Take(4)
            .ToList();

        foreach (Usuario cuidador in recomendados)
        {
            GameObject obj = Instantiate(prefabTarjetaCuidadorVertical, panelRecomendados);
            PrefabTarjetaCuidadorVertical ui = obj.GetComponent<PrefabTarjetaCuidadorVertical>();
            ui.Inicializar(cuidador, () => IrAPerfilCuidador(cuidador));
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    //  NAVEGACIÓN AL PERFIL DE CUIDADOR
    // ════════════════════════════════════════════════════════════════════════

    private void IrAPerfilCuidador(Usuario cuidador)
    {
        SesionActual.Instancia.cuidadorSeleccionado = cuidador;
        SesionActual.Instancia.anuncioSeleccionado  = null;
        SceneManager.LoadScene("ScenePantallaTablon");
    }

    // ════════════════════════════════════════════════════════════════════════
    //  BOTÓN IR A PERFIL (con SubpanelAjustes activo)
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonIrAPerfil()
    {
        SesionActual.Instancia.abrirAjustes = true;
        SceneManager.LoadScene("ScenePantallaPerfil");
    }

    // ════════════════════════════════════════════════════════════════════════
    //  BOTONES NAVEGACIÓN
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonInicio()   { SceneManager.LoadScene("ScenePantallaInicio"); }
    public void OnBotonPeticion() { SceneManager.LoadScene("ScenePantallaPeticion"); }
    public void OnBotonTablon()   { SceneManager.LoadScene("ScenePantallaTablon"); }
    public void OnBotonPerfil()   { SceneManager.LoadScene("ScenePantallaPerfil"); }
    public void Salir()           { Application.Quit(); }
}
