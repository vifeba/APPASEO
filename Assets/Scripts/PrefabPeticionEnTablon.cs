using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PrefabPeticionEnTablon : MonoBehaviour
{
    // ── Datos del cuidador ───────────────────────────────────────────────────
    [Header("Datos cuidador")]
    public Image    imagenPerfil;
    public TMP_Text textoNombre;
    public TMP_Text textoPoblacion;
    public TMP_Text textoValoracion;

    // ── Datos del anuncio ────────────────────────────────────────────────────
    [Header("Datos anuncio")]
    public TMP_Text textoPrecio;
    public TMP_Text textoHuecos;
    public TMP_Text textoFechaEntrada;
    public TMP_Text textoFechaSalida;
    public Button   botonPeticion;

    // ── Indicadores de mascota ───────────────────────────────────────────────
    [Header("Indicadores mascota")]
    public Image    imagenPerro;   public TMP_Text textoPerro;
    public Image    imagenGato;    public TMP_Text textoGato;
    public Image    imagenAve;     public TMP_Text textoAve;
    public Image    imagenRohedor; public TMP_Text textoRohedor;
    public Image    imagenExotico; public TMP_Text textoExotico;
    public Image    imagenOtro;    public TMP_Text textoOtro;

    private static readonly Color32 ColorActivoFondo   = new Color32(0xCD, 0xE3, 0xD4, 0xFF);
    private static readonly Color32 ColorActivoTexto   = new Color32(0x06, 0x73, 0x29, 0xFF);
    private static readonly Color32 ColorInactivoFondo = new Color32(0xE7, 0xF1, 0xEA, 0xFF);
    private static readonly Color32 ColorInactivoTexto = new Color32(0xB0, 0xB0, 0xB0, 0xFF);

    public void Inicializar(Anuncio anuncio, Usuario cuidador, Action onClickCallback)
    {
        // Cuidador
        textoNombre.text     = Utilidades.Capitalizar(cuidador.nombre);
        textoPoblacion.text  = Utilidades.Capitalizar(cuidador.poblacion);
        textoValoracion.text = cuidador.ObtenerValoracionMedia().ToString("F1");
        CargarFoto(cuidador.rutaFotoPerfil);

        // Anuncio
        textoPrecio.text       = $"{anuncio.precioPorDia:F2} € / day";
        textoHuecos.text       = $"{anuncio.cantidadAnimales} available slot(s)";
        textoFechaEntrada.text = FormatearFecha(anuncio.fechaInicio);
        textoFechaSalida.text  = FormatearFecha(anuncio.fechaFin);

        // Indicadores
        AplicarIndicador(imagenPerro,   textoPerro,   anuncio.tiposMascota?.Contains("perro")   ?? false);
        AplicarIndicador(imagenGato,    textoGato,    anuncio.tiposMascota?.Contains("gato")    ?? false);
        AplicarIndicador(imagenAve,     textoAve,     anuncio.tiposMascota?.Contains("aves")    ?? false);
        AplicarIndicador(imagenRohedor, textoRohedor, anuncio.tiposMascota?.Contains("rohedor") ?? false);
        AplicarIndicador(imagenExotico, textoExotico, anuncio.tiposMascota?.Contains("exotico") ?? false);
        AplicarIndicador(imagenOtro,    textoOtro,    anuncio.tiposMascota?.Contains("otro")    ?? false);

        botonPeticion.onClick.RemoveAllListeners();
        botonPeticion.onClick.AddListener(() => onClickCallback?.Invoke());
    }

    private void AplicarIndicador(Image imagen, TMP_Text texto, bool activo)
    {
        imagen.color = activo ? ColorActivoFondo  : ColorInactivoFondo;
        texto.color  = activo ? (Color)ColorActivoTexto : (Color)ColorInactivoTexto;
    }

    private void CargarFoto(string ruta)
    {
        if (imagenPerfil == null || string.IsNullOrEmpty(ruta)) return;
        StartCoroutine(ApiManager.Instancia.CargarFotoEnImagen(ruta, imagenPerfil));
    }

    private string FormatearFecha(string fecha)
    {
        if (string.IsNullOrEmpty(fecha)) return "";
        return fecha.Replace("/", "-");
    }
}
