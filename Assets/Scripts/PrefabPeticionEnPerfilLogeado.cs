using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PrefabPeticionEnPerfilLogeado : MonoBehaviour
{
    [Header("Datos anuncio")]
    public TMP_Text textoFechaEntrada;
    public TMP_Text textoFechaSalida;
    public TMP_Text textoCantidadAnimales;
    public TMP_Text textoPrecioDia;
    public TMP_Text textoDescripcion;
    public Button   botonModificar;
    public Button   botonEliminar;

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

    public void Inicializar(Anuncio anuncio, Action onModificarCallback, Action onEliminarCallback)
    {
        textoFechaEntrada.text     = anuncio.fechaInicio.Replace("/", "-");
        textoFechaSalida.text      = anuncio.fechaFin.Replace("/", "-");
        textoCantidadAnimales.text = anuncio.cantidadAnimales.ToString();
        textoPrecioDia.text        = $"{anuncio.precioPorDia:F2} € / day";
        if (textoDescripcion != null) textoDescripcion.text = anuncio.descripcion;

        AplicarIndicador(imagenPerro,   textoPerro,   anuncio.tiposMascota?.Contains("perro")   ?? false);
        AplicarIndicador(imagenGato,    textoGato,    anuncio.tiposMascota?.Contains("gato")    ?? false);
        AplicarIndicador(imagenAve,     textoAve,     anuncio.tiposMascota?.Contains("aves")    ?? false);
        AplicarIndicador(imagenRohedor, textoRohedor, anuncio.tiposMascota?.Contains("rohedor") ?? false);
        AplicarIndicador(imagenExotico, textoExotico, anuncio.tiposMascota?.Contains("exotico") ?? false);
        AplicarIndicador(imagenOtro,    textoOtro,    anuncio.tiposMascota?.Contains("otro")    ?? false);

        botonModificar.onClick.RemoveAllListeners();
        botonModificar.onClick.AddListener(() => onModificarCallback?.Invoke());

        if (botonEliminar != null)
        {
            botonEliminar.onClick.RemoveAllListeners();
            botonEliminar.onClick.AddListener(() => onEliminarCallback?.Invoke());
        }
    }

    private void AplicarIndicador(Image imagen, TMP_Text texto, bool activo)
    {
        imagen.color = activo ? ColorActivoFondo  : ColorInactivoFondo;
        texto.color  = activo ? (Color)ColorActivoTexto : (Color)ColorInactivoTexto;
    }
}
