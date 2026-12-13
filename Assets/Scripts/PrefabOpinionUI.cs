using UnityEngine;
using TMPro;

public class PrefabOpinionUI : MonoBehaviour
{
    [Header("Referencias UI")]
    public TMP_Text textoNombreValorador;
    public TMP_Text textoValoracion;
    public TMP_Text textoComentario;
    public TMP_Text textoFecha;

    public void Inicializar(Valoracion valoracion)
    {
        textoNombreValorador.text = Utilidades.Capitalizar(valoracion.nombreValorador);
        textoValoracion.text = valoracion.puntuacion.ToString();
        textoComentario.text = valoracion.descripcion;
        textoFecha.text = valoracion.fecha;
    }
}
