using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PrefabPeticionEnPerfilCuidador : MonoBehaviour
{
    // ── Precio y huecos ──────────────────────────────────────────────────────
    [Header("Datos principales")]
    public TMP_Text textoPrecio;
    public TMP_Text textoHuecos;
    public TMP_Text textoFechaEntrada;
    public TMP_Text textoFechaSalida;
    public TMP_Text textoDescripcion;
    public Button   botonContactar;

    // ── Indicadores de mascota ───────────────────────────────────────────────
    [Header("Indicadores mascota")]
    public Image    imagenPerro;   public TMP_Text textoPerro;
    public Image    imagenGato;    public TMP_Text textoGato;
    public Image    imagenAve;     public TMP_Text textoAve;
    public Image    imagenRohedor; public TMP_Text textoRohedor;
    public Image    imagenExotico; public TMP_Text textoExotico;
    public Image    imagenOtro;    public TMP_Text textoOtro;

    // Colores
    private static readonly Color32 ColorActivoFondo  = new Color32(0xCD, 0xE3, 0xD4, 0xFF);
    private static readonly Color32 ColorActivoTexto  = new Color32(0x06, 0x73, 0x29, 0xFF);
    private static readonly Color32 ColorInactivoFondo = new Color32(0xE7, 0xF1, 0xEA, 0xFF);
    private static readonly Color32 ColorInactivoTexto = new Color32(0xB0, 0xB0, 0xB0, 0xFF);

    public void Inicializar(Anuncio anuncio, Action onContactarCallback)
    {
        textoPrecio.text       = $"{anuncio.precioPorDia:F2} € / day";
        textoHuecos.text       = $"{anuncio.cantidadAnimales} available slot(s)";
        textoFechaEntrada.text = FormatearFecha(anuncio.fechaInicio);
        textoFechaSalida.text  = FormatearFecha(anuncio.fechaFin);
        textoDescripcion.text  = anuncio.descripcion;

        // Indicadores
        bool tienePerro   = anuncio.tiposMascota != null && anuncio.tiposMascota.Contains("perro");
        bool tieneGato    = anuncio.tiposMascota != null && anuncio.tiposMascota.Contains("gato");
        bool tieneAve     = anuncio.tiposMascota != null && anuncio.tiposMascota.Contains("aves");
        bool tieneRohedor = anuncio.tiposMascota != null && anuncio.tiposMascota.Contains("rohedor");
        bool tieneExotico = anuncio.tiposMascota != null && anuncio.tiposMascota.Contains("exotico");
        bool tieneOtro    = anuncio.tiposMascota != null && anuncio.tiposMascota.Contains("otro");

        AplicarIndicador(imagenPerro,   textoPerro,   tienePerro);
        AplicarIndicador(imagenGato,    textoGato,    tieneGato);
        AplicarIndicador(imagenAve,     textoAve,     tieneAve);
        AplicarIndicador(imagenRohedor, textoRohedor, tieneRohedor);
        AplicarIndicador(imagenExotico, textoExotico, tieneExotico);
        AplicarIndicador(imagenOtro,    textoOtro,    tieneOtro);

        botonContactar.onClick.RemoveAllListeners();
        botonContactar.onClick.AddListener(() => onContactarCallback?.Invoke());
    }

    private void AplicarIndicador(Image imagen, TMP_Text texto, bool activo)
    {
        imagen.color = activo ? ColorActivoFondo  : ColorInactivoFondo;
        texto.color  = activo ? (Color)ColorActivoTexto : (Color)ColorInactivoTexto;
    }

    private string FormatearFecha(string fecha)
    {
        // Convierte "dd/MM/yyyy" a "DD-MM-AAAA"
        if (string.IsNullOrEmpty(fecha)) return "";
        return fecha.Replace("/", "-");
    }
}
