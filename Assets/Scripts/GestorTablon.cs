using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GestorTablon : MonoBehaviour
{
    // ════════════════════════════════════════════════════════════════════════
    //  PANELES PRINCIPALES
    // ════════════════════════════════════════════════════════════════════════

    [Header("Paneles principales")]
    public GameObject panelScrollPeticiones;
    public GameObject panelPerfilCuidador;

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL SCROLL PETICIONES
    // ════════════════════════════════════════════════════════════════════════

    [Header("PanelScrollPeticiones")]
    public Transform      contenedorPeticiones;
    public GameObject     prefabPeticionEnTablon;
    public GameObject     subpanelFiltroBusqueda;

    [Header("Filtros")]
    public TMP_Dropdown   dropdownOrden;
    public TMP_Dropdown   dropdownDesdeDia;
    public TMP_Dropdown   dropdownDesdeMes;
    public TMP_Dropdown   dropdownHastaDia;
    public TMP_Dropdown   dropdownHastaMes;
    public Toggle         togglePerro;
    public Toggle         toggleGato;
    public Toggle         toggleAve;
    public Toggle         toggleRohedor;
    public Toggle         toggleExotico;
    public Toggle         toggleOtro;

    // ════════════════════════════════════════════════════════════════════════
    //  PANEL PERFIL CUIDADOR
    // ════════════════════════════════════════════════════════════════════════

    [Header("SubPanelDatosPersonales")]
    public Image     imagenPerfilCuidador;
    public TMP_Text  textoNombreCuidador;
    public TMP_Text  textoPoblacionCuidador;
    public TMP_Text  textoValoracionCuidador;
    public TMP_Text  textoNumOpinionesCuidador;
    public TMP_Text  textoDescripcionCuidador;

    [Header("Botones subpanel — textos para bold")]
    public TMP_Text  textoBtnPeticiones;
    public TMP_Text  textoBtnOpiniones;
    public TMP_Text  textoBtnContactar;
    public TMP_Text  textoBtnValorar;

    [Header("Subpaneles")]
    public GameObject subpanelPeticiones;
    public GameObject subpanelOpiniones;
    public GameObject subpanelContactar;
    public GameObject subpanelValorar;

    [Header("SubpanelPeticiones")]
    public Transform  contenedorPeticionesPerfil;
    public GameObject prefabPeticionEnPerfilCuidador;

    [Header("SubpanelOpiniones")]
    public Transform  contenedorOpiniones;
    public GameObject prefabOpinion;

    [Header("SubpanelContactar")]
    public TMP_Text   textoFechaRegistro;
    public TMP_Text   textoTelefono;
    public TMP_Text   textoFumador;
    public TMP_Text   textoEnviarFotos;
    public TMP_Text   textoAnimalesCuidados;

    [Header("SubpanelValorar")]
    public Toggle     toggleEstrella1;
    public Toggle     toggleEstrella2;
    public Toggle     toggleEstrella3;
    public Toggle     toggleEstrella4;
    public Toggle     toggleEstrella5;
    public TMP_InputField inputComentario;
    public Toggle     toggleAceptarResponsabilidad;
    public TMP_Text   textoErrorValorar;

    // ════════════════════════════════════════════════════════════════════════
    //  DATOS
    // ════════════════════════════════════════════════════════════════════════

    private List<Anuncio>  _todosLosAnuncios = new List<Anuncio>();
    private List<Usuario>  _todosLosUsuarios = new List<Usuario>();
    private Usuario        _cuidadorActual;
    private int            _estrellaSeleccionada = 0;

    private readonly int[] _diasPorMes = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    // ════════════════════════════════════════════════════════════════════════
    //  UNITY
    // ════════════════════════════════════════════════════════════════════════

    private void Start()
    {
        panelScrollPeticiones.SetActive(true);
        panelPerfilCuidador.SetActive(false);
        if (subpanelFiltroBusqueda != null) subpanelFiltroBusqueda.SetActive(false);

        InicializarDropdownsFecha();
        ConfigurarEstrellas();

        StartCoroutine(CargarDatos());
    }

    // ════════════════════════════════════════════════════════════════════════
    //  DROPDOWNS FECHA
    // ════════════════════════════════════════════════════════════════════════

    private void InicializarDropdownsFecha()
    {
        List<string> meses = new List<string> { "Month" };
        for (int i = 1; i <= 12; i++) meses.Add(i.ToString());

        dropdownDesdeMes.ClearOptions(); dropdownDesdeMes.AddOptions(meses);
        dropdownHastaMes.ClearOptions(); dropdownHastaMes.AddOptions(meses);

        ActualizarDias(dropdownDesdeMes, dropdownDesdeDia);
        ActualizarDias(dropdownHastaMes, dropdownHastaDia);

        dropdownDesdeMes.onValueChanged.AddListener(_ => ActualizarDias(dropdownDesdeMes, dropdownDesdeDia));
        dropdownHastaMes.onValueChanged.AddListener(_ => ActualizarDias(dropdownHastaMes, dropdownHastaDia));

        // Refrescar automáticamente al cambiar orden o fechas
        dropdownOrden.onValueChanged.AddListener(_ => AplicarFiltros());
        dropdownDesdeDia.onValueChanged.AddListener(_ => AplicarFiltros());
        dropdownDesdeMes.onValueChanged.AddListener(_ => AplicarFiltros());
        dropdownHastaDia.onValueChanged.AddListener(_ => AplicarFiltros());
        dropdownHastaMes.onValueChanged.AddListener(_ => AplicarFiltros());

        ConfigurarColorToggle(togglePerro);
        ConfigurarColorToggle(toggleGato);
        ConfigurarColorToggle(toggleAve);
        ConfigurarColorToggle(toggleRohedor);
        ConfigurarColorToggle(toggleExotico);
        ConfigurarColorToggle(toggleOtro);
    }

    private void ActualizarDias(TMP_Dropdown dropdownMes, TMP_Dropdown dropdownDia)
    {
        int mesIndex = dropdownMes.value;
        dropdownDia.ClearOptions();
        List<string> opciones = new List<string> { "Day" };
        if (mesIndex > 0)
        {
            int maxDias = _diasPorMes[mesIndex - 1];
            for (int i = 1; i <= maxDias; i++) opciones.Add(i.ToString("D2"));
        }
        dropdownDia.AddOptions(opciones);
        dropdownDia.value = 0;
        dropdownDia.RefreshShownValue();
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

    private IEnumerator CargarDatos()
    {
        yield return StartCoroutine(ApiManager.Instancia.ListarAnuncios((exito, anuncios) =>
        {
            if (exito && anuncios != null) _todosLosAnuncios = anuncios;
        }));

        yield return StartCoroutine(ApiManager.Instancia.ListarUsuarios((exito, usuarios) =>
        {
            if (exito && usuarios != null) _todosLosUsuarios = usuarios;
        }));

        if (SesionActual.Instancia.cuidadorSeleccionado != null)
        {
            Usuario cuidador = SesionActual.Instancia.cuidadorSeleccionado;
            Anuncio anuncio  = SesionActual.Instancia.anuncioSeleccionado;
            SesionActual.Instancia.cuidadorSeleccionado = null;
            SesionActual.Instancia.anuncioSeleccionado  = null;
            AbrirPerfilCuidador(cuidador);
        }
        else
        {
            AplicarFiltros();
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    //  FILTRO BUSQUEDA
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonMostrarFiltros()
    {
        if (subpanelFiltroBusqueda != null)
            subpanelFiltroBusqueda.SetActive(!subpanelFiltroBusqueda.activeSelf);
    }

    public void OnBotonCancelarFiltros()
    {
        if (subpanelFiltroBusqueda != null)
            subpanelFiltroBusqueda.SetActive(false);
    }

    public void OnBotonAplicarCambios()
    {
        if (subpanelFiltroBusqueda != null)
            subpanelFiltroBusqueda.SetActive(false);
        AplicarFiltros();
    }

    // ════════════════════════════════════════════════════════════════════════
    //  APLICAR FILTROS
    // ════════════════════════════════════════════════════════════════════════

    private void AplicarFiltros()
    {
        foreach (Transform hijo in contenedorPeticiones) Destroy(hijo.gameObject);

        List<Anuncio> filtrados = _todosLosAnuncios
            .Where(a => a.activo)
            .ToList();

        // Filtro tipo animal
        List<string> tiposSeleccionados = new List<string>();
        if (togglePerro.isOn)   tiposSeleccionados.Add("perro");
        if (toggleGato.isOn)    tiposSeleccionados.Add("gato");
        if (toggleAve.isOn)     tiposSeleccionados.Add("aves");
        if (toggleRohedor.isOn) tiposSeleccionados.Add("rohedor");
        if (toggleExotico.isOn) tiposSeleccionados.Add("exotico");
        if (toggleOtro.isOn)    tiposSeleccionados.Add("otro");

        if (tiposSeleccionados.Count > 0)
            filtrados = filtrados.Where(a =>
                a.tiposMascota != null &&
                a.tiposMascota.Any(t => tiposSeleccionados.Contains(t.ToLower()))
            ).ToList();

        // Filtro fecha desde
        if (dropdownDesdeMes.value > 0 && dropdownDesdeDia.value > 0)
        {
            string diaStr = dropdownDesdeDia.options[dropdownDesdeDia.value].text.PadLeft(2, '0');
            string mesStr = dropdownDesdeMes.options[dropdownDesdeMes.value].text.PadLeft(2, '0');
            if (DateTime.TryParseExact(diaStr + "/" + mesStr + "/2026", "dd/MM/yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime fechaDesde))
            {
                filtrados = filtrados.Where(a =>
                {
                    DateTime inicio, fin;
                    return DateTime.TryParseExact(a.fechaInicio, "dd/MM/yyyy", null,
                               System.Globalization.DateTimeStyles.None, out inicio) &&
                           DateTime.TryParseExact(a.fechaFin, "dd/MM/yyyy", null,
                               System.Globalization.DateTimeStyles.None, out fin) &&
                           inicio <= fechaDesde && fechaDesde <= fin;
                }).ToList();
            }
        }

        // Filtro fecha hasta
        if (dropdownHastaMes.value > 0 && dropdownHastaDia.value > 0)
        {
            string diaStr = dropdownHastaDia.options[dropdownHastaDia.value].text.PadLeft(2, '0');
            string mesStr = dropdownHastaMes.options[dropdownHastaMes.value].text.PadLeft(2, '0');
            if (DateTime.TryParseExact(diaStr + "/" + mesStr + "/2026", "dd/MM/yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime fechaHasta))
            {
                filtrados = filtrados.Where(a =>
                {
                    DateTime inicio, fin;
                    return DateTime.TryParseExact(a.fechaInicio, "dd/MM/yyyy", null,
                               System.Globalization.DateTimeStyles.None, out inicio) &&
                           DateTime.TryParseExact(a.fechaFin, "dd/MM/yyyy", null,
                               System.Globalization.DateTimeStyles.None, out fin) &&
                           inicio <= fechaHasta && fechaHasta <= fin;
                }).ToList();
            }
        }

        // Ordenar
        string poblacionUsuario = SesionActual.Instancia.usuarioActual.poblacion;
        switch (dropdownOrden.value)
        {
            case 0: filtrados = filtrados.OrderByDescending(a => ObtenerUsuario(a.emailCuidador)?.ObtenerValoracionMedia() ?? 0).ToList(); break;
            case 1: filtrados = filtrados.OrderByDescending(a => ObtenerUsuario(a.emailCuidador)?.ObtenerNumeroOpiniones() ?? 0).ToList(); break;
            case 2: filtrados = filtrados.OrderBy(a => a.precioPorDia).ToList(); break;
            case 3: filtrados = filtrados.OrderByDescending(a => a.precioPorDia).ToList(); break;
            case 4: filtrados = filtrados.Where(a => a.poblacion.ToLower() == poblacionUsuario.ToLower()).ToList(); break;
        }

        foreach (Anuncio anuncio in filtrados)
        {
            Usuario cuidador = ObtenerUsuario(anuncio.emailCuidador);
            if (cuidador == null) continue;
            GameObject obj = Instantiate(prefabPeticionEnTablon, contenedorPeticiones);
            PrefabPeticionEnTablon ui = obj.GetComponent<PrefabPeticionEnTablon>();
            ui.Inicializar(anuncio, cuidador, () => AbrirPerfilCuidador(cuidador));
        }
    }

    private Usuario ObtenerUsuario(string email) =>
        _todosLosUsuarios.FirstOrDefault(u => u.email == email);

    // ════════════════════════════════════════════════════════════════════════
    //  PERFIL CUIDADOR
    // ════════════════════════════════════════════════════════════════════════

    public void AbrirPerfilCuidador(Usuario cuidador)
    {
        _cuidadorActual = cuidador;

        panelScrollPeticiones.SetActive(false);
        panelPerfilCuidador.SetActive(true);

        textoNombreCuidador.text    = Utilidades.Capitalizar(cuidador.nombre);
        textoPoblacionCuidador.text = Utilidades.Capitalizar(cuidador.poblacion);
        textoValoracionCuidador.text = cuidador.ObtenerValoracionMedia().ToString("F1");
        if (textoNumOpinionesCuidador != null)
        {
            int num = cuidador.ObtenerNumeroOpiniones();
            textoNumOpinionesCuidador.text = num == 1 ? "1 review" : $"{num} reviews";
        }
        if (textoDescripcionCuidador != null)
            textoDescripcionCuidador.text = cuidador.descripcion;

        CargarFoto(cuidador.rutaFotoPerfil, imagenPerfilCuidador);
        MostrarSubpanel(subpanelPeticiones);
        CargarPeticionesDeCuidador();
        CargarOpinionesDeCluidador();
        CargarContactar();
        ResetearValorar();
    }

    // ── Navegación subpaneles con bold ───────────────────────────────────────

    private void MostrarSubpanel(GameObject subpanel)
    {
        subpanelPeticiones.SetActive(false);
        subpanelOpiniones.SetActive(false);
        subpanelContactar.SetActive(false);
        subpanelValorar.SetActive(false);
        subpanel.SetActive(true);
        ActualizarBold(subpanel);
    }

    private void ActualizarBold(GameObject subpanelActivo)
    {
        SetBold(textoBtnPeticiones, subpanelActivo == subpanelPeticiones);
        SetBold(textoBtnOpiniones,  subpanelActivo == subpanelOpiniones);
        SetBold(textoBtnContactar,  subpanelActivo == subpanelContactar);
        SetBold(textoBtnValorar,    subpanelActivo == subpanelValorar);
    }

    private void SetBold(TMP_Text texto, bool bold)
    {
        if (texto == null) return;
        texto.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
    }

    public void OnBotonSubpanelPeticiones() => MostrarSubpanel(subpanelPeticiones);
    public void OnBotonSubpanelOpiniones()  => MostrarSubpanel(subpanelOpiniones);
    public void OnBotonSubpanelContactar()  => MostrarSubpanel(subpanelContactar);
    public void OnBotonSubpanelValorar()    => MostrarSubpanel(subpanelValorar);

    // ── SubpanelPeticiones ───────────────────────────────────────────────────

    private void CargarPeticionesDeCuidador()
    {
        foreach (Transform hijo in contenedorPeticionesPerfil) Destroy(hijo.gameObject);

        List<Anuncio> peticiones = _todosLosAnuncios
            .Where(a => a.emailCuidador == _cuidadorActual.email && a.activo)
            .ToList();

        foreach (Anuncio a in peticiones)
        {
            GameObject obj = Instantiate(prefabPeticionEnPerfilCuidador, contenedorPeticionesPerfil);
            PrefabPeticionEnPerfilCuidador ui = obj.GetComponent<PrefabPeticionEnPerfilCuidador>();
            ui.Inicializar(a, () => MostrarSubpanel(subpanelContactar));
        }
    }

    // ── SubpanelOpiniones ────────────────────────────────────────────────────

    private void CargarOpinionesDeCluidador()
    {
        foreach (Transform hijo in contenedorOpiniones) Destroy(hijo.gameObject);
        if (_cuidadorActual.valoraciones == null) return;
        foreach (Valoracion v in _cuidadorActual.valoraciones)
        {
            GameObject obj = Instantiate(prefabOpinion, contenedorOpiniones);
            PrefabOpinionUI ui = obj.GetComponent<PrefabOpinionUI>();
            ui.Inicializar(v);
        }
    }

    // ── SubpanelContactar ────────────────────────────────────────────────────

    private void CargarContactar()
    {
        textoFechaRegistro.text = _cuidadorActual.fechaRegistro;
        textoTelefono.text      = _cuidadorActual.telefono;

        if (textoFumador != null)
            textoFumador.text = ObtenerTextoFumador(_cuidadorActual.esFumador);
        if (textoEnviarFotos != null)
            textoEnviarFotos.text = ObtenerTextoFotos(_cuidadorActual.puedeEnviarFotos);
        if (textoAnimalesCuidados != null)
            textoAnimalesCuidados.text = ObtenerTextoCuidados(_cuidadorActual.admiteAnimalesCuidados);
    }

    private string ObtenerTextoFumador(string valor)
    {
        if (string.IsNullOrEmpty(valor)) return "";
        switch (valor.ToLower().Trim())
        {
            case "si":             return "Smoker.";
            case "no":             return "Non-smoker.";
            case "consultar":      return "Occasionally smoker.";
            default:               return "";
        }
    }

    private string ObtenerTextoFotos(string valor)
    {
        if (string.IsNullOrEmpty(valor)) return "";
        switch (valor.ToLower().Trim())
        {
            case "si":        return "Can send photos during the fostering period.";
            case "no":        return "Canno send photos during the fostering period.";
            case "consultar": return "Ask first about sending photos during the adoption process.";
            default:          return "";
        }
    }

    private string ObtenerTextoCuidados(string valor)
    {
        if (string.IsNullOrEmpty(valor)) return "";
        switch (valor.ToLower().Trim())
        {
            case "si":        return "Can take pets with special needs.";
            case "no":        return "Cannot take pets with special needs.";
            case "consultar": return "Ask first about taking pets with special needs.";
            default:          return "";
        }
    }

    // ── SubpanelValorar ──────────────────────────────────────────────────────

    private void ConfigurarEstrellas()
    {
        ConfigurarEstrella(toggleEstrella1, 1);
        ConfigurarEstrella(toggleEstrella2, 2);
        ConfigurarEstrella(toggleEstrella3, 3);
        ConfigurarEstrella(toggleEstrella4, 4);
        ConfigurarEstrella(toggleEstrella5, 5);
    }

    private void ConfigurarEstrella(Toggle toggle, int numero)
    {
        // Añadir un EventTrigger para detectar el click independientemente del estado
        UnityEngine.EventSystems.EventTrigger trigger =
            toggle.gameObject.GetComponent<UnityEngine.EventSystems.EventTrigger>()
            ?? toggle.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();

        var entry = new UnityEngine.EventSystems.EventTrigger.Entry
        {
            eventID = UnityEngine.EventSystems.EventTriggerType.PointerClick
        };
        entry.callback.AddListener(_ => SeleccionarEstrella(numero));
        trigger.triggers.Add(entry);
    }

    private void SeleccionarEstrella(int numero)
    {
        _estrellaSeleccionada = numero;
        toggleEstrella1.SetIsOnWithoutNotify(numero >= 1);
        toggleEstrella2.SetIsOnWithoutNotify(numero >= 2);
        toggleEstrella3.SetIsOnWithoutNotify(numero >= 3);
        toggleEstrella4.SetIsOnWithoutNotify(numero >= 4);
        toggleEstrella5.SetIsOnWithoutNotify(numero >= 5);
    }

    private void ResetearValorar()
    {
        _estrellaSeleccionada = 0;
        if (inputComentario              != null) inputComentario.text              = "";
        if (toggleAceptarResponsabilidad != null) toggleAceptarResponsabilidad.isOn = false;
        if (textoErrorValorar            != null) textoErrorValorar.text            = "";
        SeleccionarEstrella(0);
    }

    public void OnBotonSubirOpinion()
    {
        if (textoErrorValorar != null) textoErrorValorar.text = "";

        if (_estrellaSeleccionada == 0)
        {
            if (textoErrorValorar != null) textoErrorValorar.text = "Select at least one star";
            return;
        }

        if (!toggleAceptarResponsabilidad.isOn)
        {
            if (textoErrorValorar != null) textoErrorValorar.text = "You must accept responsibility for your assessment";
            return;
        }

        string emailValorador  = SesionActual.Instancia.usuarioActual.email;
        string nombreValorador = SesionActual.Instancia.usuarioActual.nombre;

        StartCoroutine(ApiManager.Instancia.AddValoracion(
            _cuidadorActual.email, emailValorador, _estrellaSeleccionada,
            inputComentario.text.Trim().ToLower(),
            (exito, mensaje) =>
        {
            if (!exito) { if (textoErrorValorar != null) textoErrorValorar.text = "Error uploading the review"; return; }

            Valoracion nueva = new Valoracion(emailValorador, nombreValorador,
                _estrellaSeleccionada, inputComentario.text.Trim().ToLower());
            _cuidadorActual.valoraciones.Add(nueva);
            if (textoValoracionCuidador != null)
                textoValoracionCuidador.text = _cuidadorActual.ObtenerValoracionMedia().ToString("F1");

            ResetearValorar();
            CargarOpinionesDeCluidador();
            MostrarSubpanel(subpanelOpiniones);
        }));
    }

    // ── Utilidades ───────────────────────────────────────────────────────────

    private void CargarFoto(string ruta, Image imagen)
    {
        if (imagen == null || string.IsNullOrEmpty(ruta)) return;
        StartCoroutine(ApiManager.Instancia.CargarFotoEnImagen(ruta, imagen));
    }

    // ════════════════════════════════════════════════════════════════════════
    //  BOTONES NAVEGACIÓN
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonTablon()
    {
        if (panelPerfilCuidador.activeSelf)
        {
            panelPerfilCuidador.SetActive(false);
            panelScrollPeticiones.SetActive(true);
            AplicarFiltros();
        }
        else
        {
            SceneManager.LoadScene("ScenePantallaTablon");
        }
    }

    public void OnBotonInicio()   { SceneManager.LoadScene("ScenePantallaInicio"); }
    public void OnBotonPeticion() { SceneManager.LoadScene("ScenePantallaPeticion"); }
    public void OnBotonPerfil()   { SceneManager.LoadScene("ScenePantallaPerfil"); }
    public void Salir()           { Application.Quit(); }
}
