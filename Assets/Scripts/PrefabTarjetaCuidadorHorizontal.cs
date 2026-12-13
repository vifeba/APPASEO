using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PrefabTarjetaCuidadorHorizontal : MonoBehaviour
{
    [Header("Referencias UI")]
    public Image    imagenPerfil;
    public TMP_Text textoNombre;
    public TMP_Text textoPoblacion;
    public TMP_Text textoValoracion;
    public Button   botonTarjeta;

    public void Inicializar(Usuario cuidador, Action onClickCallback)
    {
        textoNombre.text     = Utilidades.Capitalizar(cuidador.nombre);
        textoPoblacion.text  = Utilidades.Capitalizar(cuidador.poblacion);
        textoValoracion.text = cuidador.ObtenerValoracionMedia().ToString("F1");

        CargarFoto(cuidador.rutaFotoPerfil);

        botonTarjeta.onClick.RemoveAllListeners();
        botonTarjeta.onClick.AddListener(() => onClickCallback?.Invoke());
    }

    private void CargarFoto(string ruta)
    {
        if (imagenPerfil == null || string.IsNullOrEmpty(ruta)) return;
        StartCoroutine(ApiManager.Instancia.CargarFotoEnImagen(ruta, imagenPerfil));
    }
}
