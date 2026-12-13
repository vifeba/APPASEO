using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GestorPeticion : MonoBehaviour
{
    // ════════════════════════════════════════════════════════════════════════
    //  PANELES
    // ════════════════════════════════════════════════════════════════════════

    [Header("Paneles")]
    public GameObject panelHazteCuidador;
    public GameObject panelHazteCuidador2;
    public GameObject panelPeticion;
    public GameObject panelConfirmacion;

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL HAZTE CUIDADOR 2
    // ════════════════════════════════════════════════════════════════════════

    [Header("PanelHazteCuidador2")]
    public TMP_InputField inputTelefonoPeticion;
    public TMP_Text       textoErrorCuidadorPeticion;

    public Toggle toggleFotosSiPeticion;
    public Toggle toggleFotosNoPeticion;
    public Toggle toggleFotosConsultarPeticion;

    public Toggle toggleCuidadosSiPeticion;
    public Toggle toggleCuidadosNoPeticion;
    public Toggle toggleCuidadosConsultarPeticion;

    public Toggle toggleFumadorSiPeticion;
    public Toggle toggleFumadorNoPeticion;
    public Toggle toggleFumadorOcasionalmentePeticion;

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL PETICION
    // ════════════════════════════════════════════════════════════════════════

    [Header("Fechas")]
    public TMP_Dropdown dropdownDesdeDia;
    public TMP_Dropdown dropdownDesdeMes;
    public TMP_Dropdown dropdownHastaDia;
    public TMP_Dropdown dropdownHastaMes;

    [Header("Toggles tipo mascota")]
    public Toggle togglePerro;
    public Toggle toggleGato;
    public Toggle togglePajaro;
    public Toggle toggleRohedor;
    public Toggle toggleExotico;
    public Toggle toggleOtro;

    [Header("Otros campos")]
    public TMP_InputField inputPrecioDia;
    public TMP_InputField inputCantidadAnimales;
    public TMP_InputField inputDescripcion;
    public TMP_Text       textoError;

    // ════════════════════════════════════════════════════════════════════════
    //  DIAS POR MES
    // ════════════════════════════════════════════════════════════════════════

    private readonly int[] _diasPorMes = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    // ════════════════════════════════════════════════════════════════════════
    //  UNITY
    // ════════════════════════════════════════════════════════════════════════

    private void Start()
    {
        panelHazteCuidador.SetActive(false);
        panelHazteCuidador2.SetActive(false);
        panelPeticion.SetActive(false);
        panelConfirmacion.SetActive(false);

        // Inicializar meses
        List<string> meses = new List<string>
        {
            "January", "Fehbruary", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
        };
        dropdownDesdeMes.ClearOptions(); dropdownDesdeMes.AddOptions(meses);
        dropdownHastaMes.ClearOptions(); dropdownHastaMes.AddOptions(meses);

        ActualizarDias(dropdownDesdeMes, dropdownDesdeDia);
        ActualizarDias(dropdownHastaMes, dropdownHastaDia);

        dropdownDesdeMes.onValueChanged.AddListener(_ => ActualizarDias(dropdownDesdeMes, dropdownDesdeDia));
        dropdownHastaMes.onValueChanged.AddListener(_ => ActualizarDias(dropdownHastaMes, dropdownHastaDia));

        // Colores toggles mascota
        ConfigurarColorToggle(togglePerro);
        ConfigurarColorToggle(toggleGato);
        ConfigurarColorToggle(togglePajaro);
        ConfigurarColorToggle(toggleRohedor);
        ConfigurarColorToggle(toggleExotico);
        ConfigurarColorToggle(toggleOtro);

        // Toggles PanelHazteCuidador2
        ConfigurarColorToggle(toggleFotosSiPeticion);
        ConfigurarColorToggle(toggleFotosNoPeticion);
        ConfigurarColorToggle(toggleFotosConsultarPeticion);
        ConfigurarColorToggle(toggleCuidadosSiPeticion);
        ConfigurarColorToggle(toggleCuidadosNoPeticion);
        ConfigurarColorToggle(toggleCuidadosConsultarPeticion);
        ConfigurarColorToggle(toggleFumadorSiPeticion);
        ConfigurarColorToggle(toggleFumadorNoPeticion);
        ConfigurarColorToggle(toggleFumadorOcasionalmentePeticion);

        // Comprobar si el usuario es cuidador
        if (SesionActual.Instancia.usuarioActual.esCuidador)
            panelPeticion.SetActive(true);
        else
            panelHazteCuidador.SetActive(true);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  ACTUALIZAR DIAS
    // ════════════════════════════════════════════════════════════════════════

    private void ActualizarDias(TMP_Dropdown dropdownMes, TMP_Dropdown dropdownDia)
    {
        int mesIndex  = dropdownMes.value;
        int maxDias   = _diasPorMes[mesIndex];
        int diaActual = dropdownDia.value + 1;

        dropdownDia.ClearOptions();
        List<string> opciones = new List<string>();
        for (int i = 1; i <= maxDias; i++) opciones.Add(i.ToString("D2"));
        dropdownDia.AddOptions(opciones);
        dropdownDia.value = Mathf.Clamp(diaActual - 1, 0, maxDias - 1);
        dropdownDia.RefreshShownValue();
    }

    // ════════════════════════════════════════════════════════════════════════
    //  TOGGLE COLOR
    // ════════════════════════════════════════════════════════════════════════

    private void ConfigurarColorToggle(Toggle toggle)
    {
        ActualizarColorToggle(toggle);
        toggle.onValueChanged.AddListener(_ => ActualizarColorToggle(toggle));
    }

    private void ActualizarColorToggle(Toggle toggle)
    {
        Image background = null;
        foreach (Image img in toggle.GetComponentsInChildren<Image>())
        {
            if (img.gameObject.name == "Background") { background = img; break; }
        }

        TMP_Text label = null;
        foreach (TMP_Text t in toggle.GetComponentsInChildren<TMP_Text>())
        {
            label = t; break;
        }

        Color32 fondoActivo   = new Color32(0x34, 0x8F, 0x51, 0xFF);
        Color32 textoActivo   = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        Color32 fondoInactivo = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        Color32 textoInactivo = new Color32(0x34, 0x8F, 0x51, 0xFF);

        if (background != null)
            background.color = toggle.isOn ? fondoActivo : fondoInactivo;
        if (label != null)
            label.color = toggle.isOn ? (Color)textoActivo : (Color)textoInactivo;
    }

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL HAZTE CUIDADOR
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonHazteCuidador()
    {
        panelHazteCuidador.SetActive(false);
        panelHazteCuidador2.SetActive(true);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL HAZTE CUIDADOR 2
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonAceptarHazteCuidador()
    {
        if (string.IsNullOrEmpty(inputTelefonoPeticion.text.Trim()))
        {
            if (textoErrorCuidadorPeticion != null)
                textoErrorCuidadorPeticion.text = "Asnwer all the questions";
            return;
        }

        string fotos    = ObtenerValorToggleGroup(toggleFotosSiPeticion,    toggleFotosNoPeticion,    toggleFotosConsultarPeticion);
        string cuidados = ObtenerValorToggleGroup(toggleCuidadosSiPeticion, toggleCuidadosNoPeticion, toggleCuidadosConsultarPeticion);
        string fumador  = ObtenerValorToggleGroup(toggleFumadorSiPeticion,  toggleFumadorNoPeticion,  toggleFumadorOcasionalmentePeticion);

        if (string.IsNullOrEmpty(fotos) || string.IsNullOrEmpty(cuidados) || string.IsNullOrEmpty(fumador))
        {
            if (textoErrorCuidadorPeticion != null)
                textoErrorCuidadorPeticion.text = "Asnwer all the questions";
            return;
        }

        Usuario usuario = SesionActual.Instancia.usuarioActual;

        StartCoroutine(ApiManager.Instancia.ActualizarDatosCuidador(
            usuario.email, true,
            inputTelefonoPeticion.text.Trim(),
            fotos, cuidados, fumador,
            (exito, mensaje, usuarioActualizado) =>
        {
            if (!exito) return;

            usuario.esCuidador             = true;
            usuario.telefono               = inputTelefonoPeticion.text.Trim();
            usuario.puedeEnviarFotos       = fotos;
            usuario.admiteAnimalesCuidados = cuidados;
            usuario.esFumador              = fumador;

            SesionActual.Instancia.IniciarSesion(usuarioActualizado ?? usuario);

            panelHazteCuidador2.SetActive(false);
            panelPeticion.SetActive(true);
        }));
    }

    private string ObtenerValorToggleGroup(Toggle si, Toggle no, Toggle tercero)
    {
        if (si.isOn)      return "si";
        if (no.isOn)      return "no";
        if (tercero.isOn) return "consultar";
        return "";
    }

    // ════════════════════════════════════════════════════════════════════════
    //  BOTON SUBIR PETICION
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonSubirPeticion()
    {
        textoError.text = "";

        List<string> tiposMascota = new List<string>();
        if (togglePerro.isOn)   tiposMascota.Add("Perro");
        if (toggleGato.isOn)    tiposMascota.Add("Gato");
        if (togglePajaro.isOn)  tiposMascota.Add("Aves");
        if (toggleRohedor.isOn) tiposMascota.Add("Rohedor");
        if (toggleExotico.isOn) tiposMascota.Add("Exotico");
        if (toggleOtro.isOn)    tiposMascota.Add("Otro");

        bool fechaDesdeValida = dropdownDesdeDia.value >= 0 && dropdownDesdeMes.value >= 0;
        bool fechaHastaValida = dropdownHastaDia.value >= 0 && dropdownHastaMes.value >= 0;
        bool tieneToggle      = tiposMascota.Count > 0;
        bool tienePrecio      = float.TryParse(inputPrecioDia.text.Replace(",", "."),
                                    System.Globalization.NumberStyles.Float,
                                    System.Globalization.CultureInfo.InvariantCulture,
                                    out float precio);
        bool tieneCantidad    = int.TryParse(inputCantidadAnimales.text, out int cantidadAnimales)
                                    && cantidadAnimales > 0;

        if (!fechaDesdeValida || !fechaHastaValida || !tieneToggle || !tienePrecio || !tieneCantidad)
        {
            textoError.text = "Oops, missing information. Please check the form";
            return;
        }

        string fechaInicio = (dropdownDesdeDia.value + 1).ToString("D2") + "/" +
                             (dropdownDesdeMes.value + 1).ToString("D2") + "/2026";
        string fechaFin    = (dropdownHastaDia.value + 1).ToString("D2") + "/" +
                             (dropdownHastaMes.value + 1).ToString("D2") + "/2026";

        System.DateTime desde = System.DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", null);
        System.DateTime hasta = System.DateTime.ParseExact(fechaFin,    "dd/MM/yyyy", null);

        if (hasta < desde)
        {
            textoError.text = "Oops, missing information. Please check the form";
            return;
        }

        Usuario usuario = SesionActual.Instancia.usuarioActual;

        Anuncio anuncio = new Anuncio(
            usuario.email,
            usuario.nombre.ToLower(),
            usuario.poblacion.ToLower(),
            tiposMascota.ConvertAll(t => t.ToLower()),
            cantidadAnimales,
            precio,
            inputDescripcion.text.Trim().ToLower(),
            fechaInicio,
            fechaFin
        );

        StartCoroutine(ApiManager.Instancia.PublicarAnuncio(anuncio, (exito, mensaje) =>
        {
            if (!exito)
            {
                textoError.text = "Error posting the request. Please try again";
                return;
            }
            panelPeticion.SetActive(false);
            panelConfirmacion.SetActive(true);
        }));
    }

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL CONFIRMACION
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonContinuar()
    {
        SceneManager.LoadScene("ScenePantallaPeticion");
    }

    // ════════════════════════════════════════════════════════════════════════
    //  BOTONES NAVEGACION
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonInicio()   { SceneManager.LoadScene("ScenePantallaInicio"); }
    public void OnBotonPeticion() { SceneManager.LoadScene("ScenePantallaPeticion"); }
    public void OnBotonTablon()   { SceneManager.LoadScene("ScenePantallaTablon"); }
    public void OnBotonPerfil()   { SceneManager.LoadScene("ScenePantallaPerfil"); }
    public void Salir()           { Application.Quit(); }
}
