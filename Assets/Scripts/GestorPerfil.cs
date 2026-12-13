using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.IO;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class GestorPerfil : MonoBehaviour
{
    // ════════════════════════════════════════════════════════════════════════
    //  PANELES PRINCIPALES
    // ════════════════════════════════════════════════════════════════════════

    [Header("Paneles principales")]
    public GameObject panelPerfil;
    public GameObject panelModificarPeticion;
    public GameObject panelHazteCuidadorDesdePerfil;
    public GameObject panelModificaciones;
    public GameObject panelSubirFotoPerfil;

    // ════════════════════════════════════════════════════════════════════════
    //  SUBPANELES DE PANELPERFIL
    // ════════════════════════════════════════════════════════════════════════

    [Header("Subpaneles")]
    public GameObject subpanelDatosPersonales;
    public GameObject subpanelHazteCuidador;
    public GameObject subpanelAjustes;
    public GameObject subpanelInformacionContacto;
    public GameObject subpanelOpiniones;
    public GameObject subpanelPeticiones;

    // ════════════════════════════════════════════════════════════════════════
    //  SUBPANEL DATOS PERSONALES
    // ════════════════════════════════════════════════════════════════════════

    [Header("SubpanelDatosPersonales")]
    public Image    imagenPerfilUsuario;
    public TMP_Text textoNombreUsuario;
    public TMP_Text textoPoblacionUsuario;
    public TMP_Text textoValoracionUsuario;
    public TMP_Text textoNumOpinionesUsuario;

    [Header("Textos botones subpanel (para bold)")]
    public TMP_Text textoBtnPeticiones;
    public TMP_Text textoBtnOpiniones;
    public TMP_Text textoBtnContacto;
    public TMP_Text textoBtnAjustes;

    // ════════════════════════════════════════════════════════════════════════
    //  SUBPANEL INFORMACION CONTACTO
    // ════════════════════════════════════════════════════════════════════════

    [Header("SubpanelInformacionContacto")]
    public TMP_Text textoTelefonoContacto;
    public TMP_Text textoFechaRegistroContacto;
    public TMP_Text textoFumadorContacto;
    public TMP_Text textoFotosContacto;
    public TMP_Text textoCuidadosContacto;
    public TMP_Text textoDescripcionContacto;

    // ════════════════════════════════════════════════════════════════════════
    //  SUBPANEL OPINIONES
    // ════════════════════════════════════════════════════════════════════════

    [Header("SubpanelOpiniones")]
    public Transform  contenedorOpiniones;
    public GameObject prefabOpinion;

    // ════════════════════════════════════════════════════════════════════════
    //  SUBPANEL PETICIONES
    // ════════════════════════════════════════════════════════════════════════

    [Header("SubpanelPeticiones")]
    public Transform  contenedorPeticiones;
    public GameObject prefabPeticionEnPerfilLogeado;

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL MODIFICACIONES
    // ════════════════════════════════════════════════════════════════════════

    [Header("PanelModificaciones")]
    public TMP_Text       textoIndicadorModificacion;
    public TMP_InputField inputModificacion;

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL SUBIR FOTO
    // ════════════════════════════════════════════════════════════════════════

    [Header("PanelSubirFotoPerfil")]
    public Image imagenFotoActual;
    public Sprite spritePlaceholder;

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL HAZTE CUIDADOR DESDE PERFIL
    // ════════════════════════════════════════════════════════════════════════

    [Header("PanelHazteCuidadorDesdePerfil")]
    public TMP_InputField inputTelefonoPerfil;
    public TMP_Text       textoErrorCuidadorPerfil;
    public Toggle         toggleFotosSiPerfil;
    public Toggle         toggleFotosNoPerfil;
    public Toggle         toggleFotosConsultarPerfil;
    public Toggle         toggleCuidadosSiPerfil;
    public Toggle         toggleCuidadosNoPerfil;
    public Toggle         toggleCuidadosConsultarPerfil;
    public Toggle         toggleFumadorSiPerfil;
    public Toggle         toggleFumadorNoPerfil;
    public Toggle         toggleFumadorOcasionalmentePerfil;

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL MODIFICAR PETICION
    // ════════════════════════════════════════════════════════════════════════

    [Header("PanelModificarPeticion")]
    public TMP_Dropdown dropdownDesdeDia;
    public TMP_Dropdown dropdownDesdeMes;
    public TMP_Dropdown dropdownHastaDia;
    public TMP_Dropdown dropdownHastaMes;
    public Toggle       togglePerro;
    public Toggle       toggleGato;
    public Toggle       toggleAve;
    public Toggle       toggleRohedor;
    public Toggle       toggleExotico;
    public Toggle       toggleOtro;
    public TMP_InputField inputPrecioDia;
    public TMP_InputField inputCantidadAnimales;
    public TMP_InputField inputDescripcionPeticion;
    public TMP_Text       textoErrorPeticion;

    // ════════════════════════════════════════════════════════════════════════
    //  DATOS INTERNOS
    // ════════════════════════════════════════════════════════════════════════

    private string  _campoModificacion;
    private Anuncio _anuncioEnEdicion;
    private bool    _esNuevaPeticion;
    private List<Anuncio> _peticionesUsuario = new List<Anuncio>();

    private readonly int[] _diasPorMes = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    private string RutaSesion => Path.Combine(
        Application.persistentDataPath, "sesion", "sesionActiva.json");

    // ════════════════════════════════════════════════════════════════════════
    //  UNITY
    // ════════════════════════════════════════════════════════════════════════

    private void Start()
    {
        MostrarSoloPanelPrincipal(panelPerfil);
        CargarDatosUsuario();
        InicializarDropdownsFecha();

        // Configurar colores toggles PanelHazteCuidadorDesdePerfil
        ConfigurarColorToggle(toggleFotosSiPerfil);
        ConfigurarColorToggle(toggleFotosNoPerfil);
        ConfigurarColorToggle(toggleFotosConsultarPerfil);
        ConfigurarColorToggle(toggleCuidadosSiPerfil);
        ConfigurarColorToggle(toggleCuidadosNoPerfil);
        ConfigurarColorToggle(toggleCuidadosConsultarPerfil);
        ConfigurarColorToggle(toggleFumadorSiPerfil);
        ConfigurarColorToggle(toggleFumadorNoPerfil);
        ConfigurarColorToggle(toggleFumadorOcasionalmentePerfil);

        // Configurar colores toggles PanelModificarPeticion
        ConfigurarColorToggle(togglePerro);
        ConfigurarColorToggle(toggleGato);
        ConfigurarColorToggle(toggleAve);
        ConfigurarColorToggle(toggleRohedor);
        ConfigurarColorToggle(toggleExotico);
        ConfigurarColorToggle(toggleOtro);

        StartCoroutine(IniciarEscena());
    }

    private IEnumerator IniciarEscena()
    {
        // Esperar datos del servidor antes de mostrar subpaneles
        yield return StartCoroutine(CargarPeticionesDelServidor());

        if (SesionActual.Instancia.abrirAjustes)
        {
            SesionActual.Instancia.abrirAjustes = false;
            MostrarSubpanel(subpanelAjustes);
        }
        else
        {
            MostrarSubpanelSegunCuidador();
        }
    }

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
    //  CARGAR DATOS
    // ════════════════════════════════════════════════════════════════════════

    private void CargarDatosUsuario()
    {
        Usuario u = SesionActual.Instancia.usuarioActual;

        textoNombreUsuario.text     = Utilidades.Capitalizar(u.nombre);
        textoPoblacionUsuario.text  = Utilidades.Capitalizar(u.poblacion);
        textoValoracionUsuario.text = u.ObtenerValoracionMedia().ToString("F1");
        textoNumOpinionesUsuario.text = $"{u.ObtenerNumeroOpiniones()} reviews";

        CargarFoto(u.rutaFotoPerfil, imagenPerfilUsuario);
    }

    private IEnumerator CargarPeticionesDelServidor()
    {
        yield return StartCoroutine(ApiManager.Instancia.ListarAnuncios((exito, anuncios) =>
        {
            if (!exito || anuncios == null) return;
            string email = SesionActual.Instancia.usuarioActual.email;
            _peticionesUsuario = anuncios.FindAll(a => a.emailCuidador == email && a.activo);
        }));
    }

    // ════════════════════════════════════════════════════════════════════════
    //  NAVEGACIÓN PANELES PRINCIPALES
    // ════════════════════════════════════════════════════════════════════════

    private void MostrarSoloPanelPrincipal(GameObject panel)
    {
        panelPerfil.SetActive(false);
        panelModificarPeticion.SetActive(false);
        panelHazteCuidadorDesdePerfil.SetActive(false);
        panelModificaciones.SetActive(false);
        panelSubirFotoPerfil.SetActive(false);
        panel.SetActive(true);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  NAVEGACIÓN SUBPANELES
    // ════════════════════════════════════════════════════════════════════════

    private void MostrarSubpanel(GameObject subpanel)
    {
        MostrarSoloPanelPrincipal(panelPerfil);
        subpanelDatosPersonales.SetActive(true);
        subpanelHazteCuidador.SetActive(false);
        subpanelAjustes.SetActive(false);
        subpanelInformacionContacto.SetActive(false);
        subpanelOpiniones.SetActive(false);
        subpanelPeticiones.SetActive(false);
        subpanel.SetActive(true);
        ActualizarBold(subpanel);

        // Cargar contenido según subpanel
        if (subpanel == subpanelOpiniones)         CargarOpiniones();
        if (subpanel == subpanelPeticiones)        CargarPeticionesUI();
        if (subpanel == subpanelInformacionContacto) CargarInfoContacto();
    }

    private void MostrarSubpanelSegunCuidador()
    {
        // Por defecto muestra peticiones si es cuidador, hazte cuidador si no
        if (SesionActual.Instancia.usuarioActual.esCuidador)
            MostrarSubpanel(subpanelPeticiones);
        else
            MostrarSubpanel(subpanelHazteCuidador);
    }

    private void ActualizarBold(GameObject subpanelActivo)
    {
        SetBold(textoBtnPeticiones, subpanelActivo == subpanelPeticiones || subpanelActivo == subpanelHazteCuidador);
        SetBold(textoBtnOpiniones,  subpanelActivo == subpanelOpiniones);
        SetBold(textoBtnContacto,   subpanelActivo == subpanelInformacionContacto);
        SetBold(textoBtnAjustes,    subpanelActivo == subpanelAjustes);
    }

    private void SetBold(TMP_Text texto, bool bold)
    {
        if (texto == null) return;
        texto.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
    }

    // Botones subpanel
    public void OnBotonSubpanelPeticiones()  => MostrarSubpanel(
        SesionActual.Instancia.usuarioActual.esCuidador ? subpanelPeticiones : subpanelHazteCuidador);
    public void OnBotonSubpanelOpiniones()   => MostrarSubpanel(subpanelOpiniones);
    public void OnBotonSubpanelInfoContacto() => MostrarSubpanel(subpanelInformacionContacto);
    public void OnBotonSubpanelAjustes()     => MostrarSubpanel(subpanelAjustes);

    // ════════════════════════════════════════════════════════════════════════
    //  SUBPANEL OPINIONES
    // ════════════════════════════════════════════════════════════════════════

    private void CargarOpiniones()
    {
        foreach (Transform hijo in contenedorOpiniones) Destroy(hijo.gameObject);
        Usuario u = SesionActual.Instancia.usuarioActual;
        if (u.valoraciones == null) return;
        foreach (Valoracion v in u.valoraciones)
        {
            GameObject obj = Instantiate(prefabOpinion, contenedorOpiniones);
            PrefabOpinionUI ui = obj.GetComponent<PrefabOpinionUI>();
            ui.Inicializar(v);
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    //  SUBPANEL PETICIONES
    // ════════════════════════════════════════════════════════════════════════

    private void CargarPeticionesUI()
    {
        foreach (Transform hijo in contenedorPeticiones) Destroy(hijo.gameObject);
        foreach (Anuncio a in _peticionesUsuario)
        {
            GameObject obj = Instantiate(prefabPeticionEnPerfilLogeado, contenedorPeticiones);
            PrefabPeticionEnPerfilLogeado ui = obj.GetComponent<PrefabPeticionEnPerfilLogeado>();
            Anuncio capturado = a;
            ui.Inicializar(a,
                () => AbrirModificarPeticion(capturado),
                () => EliminarPeticion(capturado));
        }
    }

    private void EliminarPeticion(Anuncio anuncio)
    {
        StartCoroutine(ApiManager.Instancia.EliminarAnuncio(anuncio.id, (exito, _) =>
        {
            if (!exito) return;
            StartCoroutine(RecargarYMostrarPeticiones());
        }));
    }

    public void OnBotonNuevaPeticion()
    {
        _anuncioEnEdicion = null;
        _esNuevaPeticion  = true;
        LimpiarFormularioPeticion();
        MostrarSoloPanelPrincipal(panelModificarPeticion);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  SUBPANEL INFORMACION CONTACTO
    // ════════════════════════════════════════════════════════════════════════

    private void CargarInfoContacto()
    {
        Usuario u = SesionActual.Instancia.usuarioActual;
        if (textoTelefonoContacto     != null) textoTelefonoContacto.text     = u.telefono;
        if (textoFechaRegistroContacto != null) textoFechaRegistroContacto.text = u.fechaRegistro;
        if (textoDescripcionContacto  != null) textoDescripcionContacto.text  = u.descripcion;

        if (textoFumadorContacto != null)
            textoFumadorContacto.text = ObtenerTextoFumador(u.esFumador);
        if (textoFotosContacto != null)
            textoFotosContacto.text = ObtenerTextoFotos(u.puedeEnviarFotos);
        if (textoCuidadosContacto != null)
            textoCuidadosContacto.text = ObtenerTextoCuidados(u.admiteAnimalesCuidados);
    }

    private string ObtenerTextoFumador(string v)
    {
        if (string.IsNullOrEmpty(v)) return "";
        switch (v.ToLower().Trim())
        {
            case "si":             return "Smoker.";
            case "no":             return "Non-smoker.";
            case "consultar":      return "Occasional smoker.";
            default:               return "";
        }
    }

    private string ObtenerTextoFotos(string v)
    {
        if (string.IsNullOrEmpty(v)) return "";
        switch (v.ToLower().Trim())
        {
            case "si":        return "Can send photos during the fostering period.";
            case "no":        return "Cannot send photos during the fostering period.";
            case "consultar": return "Ask first about sending photos during the adoption process.";
            default:          return "";
        }
    }

    private string ObtenerTextoCuidados(string v)
    {
        if (string.IsNullOrEmpty(v)) return "";
        switch (v.ToLower().Trim())
        {
            case "si":        return "Can take pets with special needs.";
            case "no":        return "Cannot take pets with special needs.";
            case "consultar": return "Ask first about taking pets with special needs.";
            default:          return "";
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    //  SUBPANEL HAZTE CUIDADOR
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonIrAHazteCuidador()
    {
        MostrarSoloPanelPrincipal(panelHazteCuidadorDesdePerfil);
    }

    public void OnBotonVolverDesdeCuidador()
    {
        MostrarSubpanel(subpanelHazteCuidador);
    }

    public void OnBotonAceptarHazteCuidadorPerfil()
    {
        if (string.IsNullOrEmpty(inputTelefonoPerfil.text.Trim()))
        {
            if (textoErrorCuidadorPerfil != null) textoErrorCuidadorPerfil.text = "Answer all the questions";
            return;
        }

        string fotos    = ObtenerValorToggle(toggleFotosSiPerfil,    toggleFotosNoPerfil,    toggleFotosConsultarPerfil);
        string cuidados = ObtenerValorToggle(toggleCuidadosSiPerfil, toggleCuidadosNoPerfil, toggleCuidadosConsultarPerfil);
        string fumador  = ObtenerValorToggle(toggleFumadorSiPerfil,  toggleFumadorNoPerfil,  toggleFumadorOcasionalmentePerfil);

        if (string.IsNullOrEmpty(fotos) || string.IsNullOrEmpty(cuidados) || string.IsNullOrEmpty(fumador))
        {
            if (textoErrorCuidadorPerfil != null) textoErrorCuidadorPerfil.text = "Answer all the questions";
            return;
        }

        Usuario usuario = SesionActual.Instancia.usuarioActual;

        StartCoroutine(ApiManager.Instancia.ActualizarDatosCuidador(
            usuario.email, true,
            inputTelefonoPerfil.text.Trim(),
            fotos, cuidados, fumador,
            (exito, mensaje, usuarioActualizado) =>
        {
            if (!exito) return;

            usuario.esCuidador             = true;
            usuario.telefono               = inputTelefonoPerfil.text.Trim();
            usuario.puedeEnviarFotos       = fotos;
            usuario.admiteAnimalesCuidados = cuidados;
            usuario.esFumador              = fumador;

            SesionActual.Instancia.IniciarSesion(usuarioActualizado ?? usuario);
            if (textoErrorCuidadorPerfil != null) textoErrorCuidadorPerfil.text = "";
            MostrarSubpanel(subpanelPeticiones);
        }));
    }

    private string ObtenerValorToggle(Toggle si, Toggle no, Toggle tercero)
    {
        if (si.isOn)      return "si";
        if (no.isOn)      return "no";
        if (tercero.isOn) return "consultar";
        return "";
    }

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL MODIFICACIONES
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonModificarNombre()      => AbrirModificacion("nombre");
    public void OnBotonModificarPoblacion()   => AbrirModificacion("poblacion");
    public void OnBotonModificarDescripcion() => AbrirModificacion("descripcion");
    public void OnBotonModificarEmail()       => AbrirModificacion("email");
    public void OnBotonModificarContrasena()  => AbrirModificacion("contrasena");

    private void AbrirModificacion(string campo)
    {
        _campoModificacion           = campo;
        inputModificacion.text       = "";
        textoIndicadorModificacion.text = "Select new " + campo;
        MostrarSoloPanelPrincipal(panelModificaciones);
    }

    public void OnBotonVolverDesdeModificacion()
    {
        MostrarSubpanel(subpanelAjustes);
    }

    public void OnBotonAceptarModificacion()
    {
        string valor = inputModificacion.text.Trim().ToLower();

        // La descripción puede estar vacía, el resto de campos no
        if (_campoModificacion != "descripcion" && string.IsNullOrEmpty(valor)) return;

        Usuario usuario = SesionActual.Instancia.usuarioActual;

        StartCoroutine(ApiManager.Instancia.ActualizarCampo(
            usuario.email, _campoModificacion, valor,
            (exito, mensaje, usuarioActualizado) =>
        {
            if (!exito) return;

            // Actualizar también en memoria
            switch (_campoModificacion)
            {
                case "nombre":      usuario.nombre      = valor; break;
                case "poblacion":   usuario.poblacion   = valor; break;
                case "descripcion": usuario.descripcion = valor; break;
                case "email":       usuario.email       = valor; break;
                case "contrasena":  usuario.contrasena  = valor; break;
            }

            SesionActual.Instancia.IniciarSesion(usuarioActualizado ?? usuario);
            CargarDatosUsuario();
            MostrarSubpanel(subpanelAjustes);
        }));
    }

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL MODIFICAR PETICION
    // ════════════════════════════════════════════════════════════════════════

    private void InicializarDropdownsFecha()
    {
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
    }

    private void ActualizarDias(TMP_Dropdown mes, TMP_Dropdown dia)
    {
        int mesIndex = mes.value;
        int maxDias  = _diasPorMes[mesIndex];
        dia.ClearOptions();
        List<string> opciones = new List<string>();
        for (int i = 1; i <= maxDias; i++) opciones.Add(i.ToString("D2"));
        dia.AddOptions(opciones);
        dia.value = 0;
        dia.RefreshShownValue();
    }

    private void LimpiarFormularioPeticion()
    {
        dropdownDesdeDia.value = 0; dropdownDesdeMes.value = 0;
        dropdownHastaDia.value = 0; dropdownHastaMes.value = 0;
        togglePerro.isOn = toggleGato.isOn = toggleAve.isOn    = false;
        toggleRohedor.isOn = toggleExotico.isOn = toggleOtro.isOn = false;
        inputPrecioDia.text = "";
        inputCantidadAnimales.text = "";
        inputDescripcionPeticion.text = "";
        if (textoErrorPeticion != null) textoErrorPeticion.text = "";
    }

    private void AbrirModificarPeticion(Anuncio anuncio)
    {
        _anuncioEnEdicion = anuncio;
        _esNuevaPeticion  = false;
        LimpiarFormularioPeticion();
        MostrarSoloPanelPrincipal(panelModificarPeticion);
    }

    public void OnBotonVolverDesdePeticion()
    {
        MostrarSubpanel(subpanelPeticiones);
    }

    public void OnBotonGuardarPeticion()
    {
        if (textoErrorPeticion != null) textoErrorPeticion.text = "";

        List<string> tipos = new List<string>();
        if (togglePerro.isOn)   tipos.Add("perro");
        if (toggleGato.isOn)    tipos.Add("gato");
        if (toggleAve.isOn)     tipos.Add("aves");
        if (toggleRohedor.isOn) tipos.Add("rohedor");
        if (toggleExotico.isOn) tipos.Add("exotico");
        if (toggleOtro.isOn)    tipos.Add("otro");

        bool tienePrecio    = float.TryParse(inputPrecioDia.text.Replace(",", "."),
                                System.Globalization.NumberStyles.Float,
                                System.Globalization.CultureInfo.InvariantCulture, out float precio);
        bool tieneCantidad  = int.TryParse(inputCantidadAnimales.text, out int cantidad) && cantidad > 0;
        bool tieneToggle    = tipos.Count > 0;

        if (!tienePrecio || !tieneCantidad || !tieneToggle)
        {
            if (textoErrorPeticion != null) textoErrorPeticion.text = "Oops, missing information. Please check the form";
            return;
        }

        string fechaInicio = (dropdownDesdeDia.value + 1).ToString("D2") + "/" +
                             (dropdownDesdeMes.value + 1).ToString("D2") + "/2026";
        string fechaFin    = (dropdownHastaDia.value + 1).ToString("D2") + "/" +
                             (dropdownHastaMes.value + 1).ToString("D2") + "/2026";

        Usuario usuario = SesionActual.Instancia.usuarioActual;

        if (!_esNuevaPeticion && _anuncioEnEdicion != null)
        {
            // Desactivar el anuncio anterior y crear uno nuevo con los datos actualizados
            StartCoroutine(ApiManager.Instancia.EliminarAnuncio(_anuncioEnEdicion.id, (exito, _) =>
            {
                if (!exito) return;
                PublicarNuevaPeticion(usuario, tipos, cantidad, precio,
                    inputDescripcionPeticion.text.Trim().ToLower(), fechaInicio, fechaFin);
            }));
        }
        else
        {
            PublicarNuevaPeticion(usuario, tipos, cantidad, precio,
                inputDescripcionPeticion.text.Trim().ToLower(), fechaInicio, fechaFin);
        }
    }

    private void PublicarNuevaPeticion(Usuario usuario, List<string> tipos, int cantidad,
        float precio, string descripcion, string fechaInicio, string fechaFin)
    {
        Anuncio nuevo = new Anuncio(
            usuario.email, usuario.nombre, usuario.poblacion,
            tipos, cantidad, precio, descripcion, fechaInicio, fechaFin);

        StartCoroutine(ApiManager.Instancia.PublicarAnuncio(nuevo, (exito, _) =>
        {
            if (!exito) return;
            StartCoroutine(RecargarYMostrarPeticiones());
        }));
    }

    private IEnumerator RecargarYMostrarPeticiones()
    {
        yield return StartCoroutine(CargarPeticionesDelServidor());
        MostrarSubpanel(subpanelPeticiones);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL SUBIR FOTO
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonModificarFoto()
    {
        CargarFoto(SesionActual.Instancia.usuarioActual.rutaFotoPerfil, imagenFotoActual);
        MostrarSoloPanelPrincipal(panelSubirFotoPerfil);
    }

    public void OnBotonVolverDesdeSubirFoto()
    {
        MostrarSubpanel(subpanelAjustes);
    }

    public void OnBotonElegirFotoNueva()
    {
        #if UNITY_EDITOR
        string path = UnityEditor.EditorUtility.OpenFilePanel("Select picture", "", "png,jpg,jpeg");
        if (string.IsNullOrEmpty(path)) return;

        byte[]    bytes   = File.ReadAllBytes(path);
        Texture2D tex     = new Texture2D(2, 2);
        tex.LoadImage(bytes);
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));

        if (imagenFotoActual    != null) imagenFotoActual.sprite    = sprite;
        if (imagenPerfilUsuario != null) imagenPerfilUsuario.sprite = sprite;

        // Guardar ruta temporal — se copiará al servidor al pulsar Guardar
        SesionActual.Instancia.usuarioActual.rutaFotoPerfil = path;
        #endif
    }

    public void OnBotonEliminarFoto()
    {
        SesionActual.Instancia.usuarioActual.rutaFotoPerfil = "";
        if (imagenFotoActual != null && spritePlaceholder != null)
            imagenFotoActual.sprite = spritePlaceholder;
        if (imagenPerfilUsuario != null && spritePlaceholder != null)
            imagenPerfilUsuario.sprite = spritePlaceholder;
    }

    public void OnBotonGuardarFotoYSalir()
    {
        Usuario usuario      = SesionActual.Instancia.usuarioActual;
        string  rutaOriginal = usuario.rutaFotoPerfil;
        string  rutaFinal    = rutaOriginal;

        // Copiar foto a carpeta del servidor con nombre del email
        if (!string.IsNullOrEmpty(rutaOriginal) && File.Exists(rutaOriginal))
        {
            string extension  = Path.GetExtension(rutaOriginal); // .jpg, .png, etc.
            string carpetaFotos = Path.Combine(
                Application.dataPath, "..", "..", "AppaseoBackend", "fotos");

            if (!Directory.Exists(carpetaFotos))
                Directory.CreateDirectory(carpetaFotos);

            string nombreArchivo = usuario.email.Replace("@", "_at_") + extension;
            rutaFinal = Path.GetFullPath(Path.Combine(carpetaFotos, nombreArchivo));

            // Solo copiar si la ruta origen es diferente a la destino
            if (!rutaOriginal.Equals(rutaFinal, System.StringComparison.OrdinalIgnoreCase))
                File.Copy(rutaOriginal, rutaFinal, overwrite: true);

            usuario.rutaFotoPerfil = rutaFinal;
        }

        StartCoroutine(ApiManager.Instancia.ActualizarCampo(
            usuario.email, "rutaFotoPerfil", rutaFinal,
            (exito, _, usuarioActualizado) =>
        {
            if (exito) SesionActual.Instancia.IniciarSesion(usuarioActualizado ?? usuario);
            CargarDatosUsuario();
            MostrarSubpanel(subpanelAjustes);
        }));
    }

    // ════════════════════════════════════════════════════════════════════════
    //  AJUSTES — CERRAR SESIÓN
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonCerrarSesion()
    {
        // Borrar sesión guardada en disco
        if (File.Exists(RutaSesion)) File.Delete(RutaSesion);

        // Cerrar sesión en memoria
        SesionActual.Instancia.CerrarSesion();

        // Destruir el singleton para que no interfiera al volver al login
        // GestorLogin.Start() creará uno nuevo si es necesario
        SceneManager.LoadScene("ScenePantallaLogin");
    }

    // ════════════════════════════════════════════════════════════════════════
    //  UTILIDADES
    // ════════════════════════════════════════════════════════════════════════

    private void CargarFoto(string ruta, Image imagen)
    {
        if (imagen == null) return;
        if (string.IsNullOrEmpty(ruta))
        {
            if (spritePlaceholder != null) imagen.sprite = spritePlaceholder;
            return;
        }
        StartCoroutine(ApiManager.Instancia.CargarFotoEnImagen(ruta, imagen));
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
