using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GestorLogin : MonoBehaviour
{
    // ════════════════════════════════════════════════════════════════════════
    //  PANELES
    // ════════════════════════════════════════════════════════════════════════

    [Header("Paneles")]
    public GameObject menuLogin;
    public GameObject menuIniciarSesion;
    public GameObject menuRegistrarse1Usuario;
    public GameObject menuRegistrarse3Cuidador;
    public GameObject menuRecuperarContrasena1;
    public GameObject menuRecuperarContrasena2;

    // ════════════════════════════════════════════════════════════════════════
    //  MENU LOGIN
    // ════════════════════════════════════════════════════════════════════════

    [Header("MenuLogin")]
    public TMP_Text textoAuxiliarLogin;
    public Toggle   toggleRecordarLogin;

    // ════════════════════════════════════════════════════════════════════════
    //  MENU INICIAR SESION
    // ════════════════════════════════════════════════════════════════════════

    [Header("MenuIniciarSesion")]
    public TMP_InputField inputEmail;
    public TMP_InputField inputContrasena;
    public TMP_Text       textoError;

    // ════════════════════════════════════════════════════════════════════════
    //  MENU REGISTRARSE 1 - USUARIO
    // ════════════════════════════════════════════════════════════════════════

    [Header("MenuRegistrarse1Usuario")]
    public TMP_InputField inputEmailRegistrarse;
    public TMP_InputField inputContrasenaRegistrarse;
    public TMP_InputField inputNombreRegistrarse;
    public TMP_InputField inputPoblacionRegistrarse;
    public TMP_Text       textoErrorRegistrarse;

    // ════════════════════════════════════════════════════════════════════════
    //  MENU REGISTRARSE 3 - CUIDADOR
    // ════════════════════════════════════════════════════════════════════════

    [Header("MenuRegistrarse3Cuidador")]
    public TMP_InputField inputCuidadorTelefono;
    public TMP_Text       textoRegistrarseCuidador;
    public TMP_Text       textoCuidadorError;

    // Fotos
    public Toggle toggleFotosSi;
    public Toggle toggleFotosNo;
    public Toggle toggleFotosConsultar;

    // Cuidados especiales
    public Toggle toggleCuidadosSi;
    public Toggle toggleCuidadosNo;
    public Toggle toggleCuidadosConsultar;

    // Fumador
    public Toggle toggleFumadorSi;
    public Toggle toggleFumadorNo;
    public Toggle toggleFumadorOcasionalmente;

    // ════════════════════════════════════════════════════════════════════════
    //  MENU RECUPERAR CONTRASEÑA 1
    // ════════════════════════════════════════════════════════════════════════

    [Header("MenuRecuperarContrasena1")]
    public TMP_InputField inputEmailRecuperar;
    public TMP_InputField inputCodigoRecuperar;
    public TMP_Text       textoErrorRecuperar;
    public GameObject     botonEnviarCodigoRecuperacion;
    public GameObject     botonAceptarRecuperar;

    // ════════════════════════════════════════════════════════════════════════
    //  MENU RECUPERAR CONTRASEÑA 2
    // ════════════════════════════════════════════════════════════════════════

    [Header("MenuRecuperarContrasena2")]
    public TMP_InputField inputContrasena1Recuperar;
    public TMP_InputField inputContrasena2Recuperar;
    public TMP_Text       textoErrorRecuperar2;

    // ════════════════════════════════════════════════════════════════════════
    //  DATOS TEMPORALES
    // ════════════════════════════════════════════════════════════════════════

    private Usuario _usuarioEnRegistro;
    private string  _emailRecuperacion;
    private string  _codigoRecuperacion;

    private string RutaSesion => System.IO.Path.Combine(
        Application.persistentDataPath, "sesion", "sesionActiva.json");

    // ════════════════════════════════════════════════════════════════════════
    //  UNITY
    // ════════════════════════════════════════════════════════════════════════

    private void Start()
    {
        MostrarPanel(menuLogin);
        LimpiarTodo();

        if (textoRegistrarseCuidador != null)
            textoRegistrarseCuidador.text = "Do you want to register as a caregiver?";

        ConfigurarColorToggle(toggleRecordarLogin);

        // Toggles MenuRegistrarse3Cuidador
        ConfigurarColorToggle(toggleFotosSi);
        ConfigurarColorToggle(toggleFotosNo);
        ConfigurarColorToggle(toggleFotosConsultar);
        ConfigurarColorToggle(toggleCuidadosSi);
        ConfigurarColorToggle(toggleCuidadosNo);
        ConfigurarColorToggle(toggleCuidadosConsultar);
        ConfigurarColorToggle(toggleFumadorSi);
        ConfigurarColorToggle(toggleFumadorNo);
        ConfigurarColorToggle(toggleFumadorOcasionalmente);

        // Solo comprobar sesión guardada si no hay sesión activa en memoria
        if (SesionActual.Instancia == null || !SesionActual.Instancia.HaySesion)
            ComprobarSesionGuardada();
    }

    // ════════════════════════════════════════════════════════════════════════
    //  SESION PERSISTENTE
    // ════════════════════════════════════════════════════════════════════════

    private void ComprobarSesionGuardada()
    {
        if (!System.IO.File.Exists(RutaSesion)) return;

        string json = System.IO.File.ReadAllText(RutaSesion);
        SesionGuardada sesion = JsonUtility.FromJson<SesionGuardada>(json);

        if (sesion == null || string.IsNullOrEmpty(sesion.email)) return;

        StartCoroutine(ApiManager.Instancia.UsuarioPorEmail(sesion.email, (exito, usuario) =>
        {
            if (!exito || usuario == null) return;
            SesionActual.Instancia.IniciarSesion(usuario);
            SceneManager.LoadScene("ScenePantallaInicio");
        }));
    }

    private void GuardarSesion(string email)
    {
        string carpeta = System.IO.Path.GetDirectoryName(RutaSesion);
        if (!System.IO.Directory.Exists(carpeta))
            System.IO.Directory.CreateDirectory(carpeta);
        string json = JsonUtility.ToJson(new SesionGuardada { email = email });
        System.IO.File.WriteAllText(RutaSesion, json);
    }

    private void BorrarSesion()
    {
        if (System.IO.File.Exists(RutaSesion))
            System.IO.File.Delete(RutaSesion);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  NAVEGACIÓN
    // ════════════════════════════════════════════════════════════════════════

    private void MostrarPanel(GameObject panelObjetivo)
    {
        menuLogin.SetActive(false);
        menuIniciarSesion.SetActive(false);
        menuRegistrarse1Usuario.SetActive(false);
        menuRegistrarse3Cuidador.SetActive(false);
        menuRecuperarContrasena1.SetActive(false);
        menuRecuperarContrasena2.SetActive(false);
        panelObjetivo.SetActive(true);
    }

    /// <summary>Botón cancelar universal — limpia todo y vuelve a MenuLogin</summary>
    public void OnBotonCancelar()
    {
        LimpiarTodo();
        MostrarPanel(menuLogin);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  MENU LOGIN
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonIniciarSesion()
    {
        LimpiarCamposIniciarSesion();
        MostrarPanel(menuIniciarSesion);
    }

    public void OnBotonRegistrarse()
    {
        LimpiarCamposRegistro1();
        MostrarPanel(menuRegistrarse1Usuario);
    }

    public void OnBotonRecuperarContrasena()
    {
        LimpiarCamposRecuperacion();
        MostrarPanel(menuRecuperarContrasena1);
    }

    public void Salir() { Application.Quit(); }

    // ════════════════════════════════════════════════════════════════════════
    //  MENU INICIAR SESION
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonAceptarIniciarSesion()
    {
        string email      = inputEmail.text.Trim().ToLower();
        string contrasena = inputContrasena.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(contrasena))
        {
            textoError.text = "Please fill in all fields";
            return;
        }

        StartCoroutine(ApiManager.Instancia.Login(email, contrasena, (exito, mensaje, usuario) =>
        {
            if (!exito) { textoError.text = mensaje; return; }

            if (toggleRecordarLogin != null && toggleRecordarLogin.isOn)
                GuardarSesion(email);
            else
                BorrarSesion();

            textoError.text = "";
            SesionActual.Instancia.IniciarSesion(usuario);
            SceneManager.LoadScene("ScenePantallaInicio");
        }));
    }

    // ════════════════════════════════════════════════════════════════════════
    //  MENU REGISTRARSE 1
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonAceptarRegistrarse()
    {
        string email      = inputEmailRegistrarse.text.Trim().ToLower();
        string contrasena = inputContrasenaRegistrarse.text.ToLower();
        string nombre     = inputNombreRegistrarse.text.Trim().ToLower();
        string poblacion  = inputPoblacionRegistrarse.text.Trim().ToLower();

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(contrasena) ||
            string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(poblacion))
        {
            textoErrorRegistrarse.text = "There cannot be empty fields";
            return;
        }

        StartCoroutine(ApiManager.Instancia.Registro(email, contrasena, nombre, poblacion,
            (exito, mensaje, usuario) =>
        {
            if (!exito) { textoErrorRegistrarse.text = mensaje; return; }

            _usuarioEnRegistro = usuario;
            LimpiarCamposRegistro1();
            textoRegistrarseCuidador.text = "Do you want to register as a caregiver?";
            MostrarPanel(menuRegistrarse3Cuidador);
        }));
    }

    // ════════════════════════════════════════════════════════════════════════
    //  MENU REGISTRARSE 3 - CUIDADOR
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonSaltarCuidadorRegistrarse()
    {
        _usuarioEnRegistro.esCuidador = false;
        LimpiarCamposCuidador();
        FinalizarRegistroYEntrar();
    }

    public void OnBotonAceptarCuidadorRegistrarse()
    {
        if (string.IsNullOrEmpty(inputCuidadorTelefono.text.Trim()))
        {
            textoCuidadorError.text = "Please fill in all fields";
            return;
        }

        string fotos    = ObtenerValorToggleGroup(toggleFotosSi,    toggleFotosNo,    toggleFotosConsultar);
        string cuidados = ObtenerValorToggleGroup(toggleCuidadosSi, toggleCuidadosNo, toggleCuidadosConsultar);
        string fumador  = ObtenerValorToggleGroup(toggleFumadorSi,  toggleFumadorNo,  toggleFumadorOcasionalmente);

        if (string.IsNullOrEmpty(fotos) || string.IsNullOrEmpty(cuidados) || string.IsNullOrEmpty(fumador))
        {
            textoCuidadorError.text = "Answer all the questions";
            return;
        }

        _usuarioEnRegistro.esCuidador             = true;
        _usuarioEnRegistro.telefono               = inputCuidadorTelefono.text.Trim();
        _usuarioEnRegistro.puedeEnviarFotos       = fotos;
        _usuarioEnRegistro.admiteAnimalesCuidados = cuidados;
        _usuarioEnRegistro.esFumador              = fumador;

        if (textoCuidadorError != null) textoCuidadorError.text = "";
        FinalizarRegistroYEntrar();
    }

    private string ObtenerValorToggleGroup(Toggle toggleSi, Toggle toggleNo, Toggle toggleTercero)
    {
        if (toggleSi.isOn)      return "si";
        if (toggleNo.isOn)      return "no";
        if (toggleTercero.isOn) return "consultar";
        return "";
    }

    // ════════════════════════════════════════════════════════════════════════
    //  MENU RECUPERAR CONTRASEÑA 1
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonEnviarCodigoRecuperacion()
    {
        string email = inputEmailRecuperar.text.Trim().ToLower();

        if (string.IsNullOrEmpty(email))
        {
            textoErrorRecuperar.text = "Enter your email";
            return;
        }

        StartCoroutine(ApiManager.Instancia.UsuarioPorEmail(email, (exito, usuario) =>
        {
            if (!exito || usuario == null)
            {
                textoErrorRecuperar.text = "Email is not registered";
                return;
            }

            _emailRecuperacion  = email;
            _codigoRecuperacion = Random.Range(0, 10000).ToString("D4");

            if (textoAuxiliarLogin != null)
                textoAuxiliarLogin.text = "Code: " + _codigoRecuperacion;

            textoErrorRecuperar.text          = "";
            inputCodigoRecuperar.interactable = true;
            botonEnviarCodigoRecuperacion.SetActive(false);
            botonAceptarRecuperar.SetActive(true);
        }));
    }

    public void OnBotonAceptarRecuperar()
    {
        if (inputCodigoRecuperar.text.Trim() != _codigoRecuperacion)
        {
            textoErrorRecuperar.text = "The code is not correct";
            return;
        }

        textoErrorRecuperar.text       = "";
        textoErrorRecuperar2.text      = "";
        inputContrasena1Recuperar.text = "";
        inputContrasena2Recuperar.text = "";
        MostrarPanel(menuRecuperarContrasena2);
    }

    public void OnBotonCancelarRecuperar()
    {
        LimpiarCamposRecuperacion();
        MostrarPanel(menuLogin);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  MENU RECUPERAR CONTRASEÑA 2
    // ════════════════════════════════════════════════════════════════════════

    public void OnBotonAceptarContrasenaRecuperar()
    {
        string contrasena1 = inputContrasena1Recuperar.text;
        string contrasena2 = inputContrasena2Recuperar.text;

        if (contrasena1 != contrasena2)
        {
            textoErrorRecuperar2.text = "The passwords are not the same";
            return;
        }

        if (string.IsNullOrEmpty(contrasena1))
        {
            textoErrorRecuperar2.text = "The password cannot be empty.";
            return;
        }

        StartCoroutine(ApiManager.Instancia.RecuperarContrasena(_emailRecuperacion, contrasena1,
            (exito, mensaje) =>
        {
            LimpiarCamposRecuperacion();
            MostrarPanel(menuLogin);
        }));
    }

    public void OnBotonCancelarContrasenaRecuperar()
    {
        LimpiarCamposRecuperacion();
        MostrarPanel(menuLogin);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  FINALIZAR REGISTRO
    // ════════════════════════════════════════════════════════════════════════

    private void FinalizarRegistroYEntrar()
    {
        SesionActual.Instancia.IniciarSesion(_usuarioEnRegistro);
        SceneManager.LoadScene("ScenePantallaInicio");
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
    //  LIMPIEZA
    // ════════════════════════════════════════════════════════════════════════

    private void LimpiarTodo()
    {
        LimpiarCamposIniciarSesion();
        LimpiarCamposRegistro1();
        LimpiarCamposRecuperacion();
        LimpiarCamposCuidador();
        _usuarioEnRegistro = null;
    }

    private void LimpiarCamposIniciarSesion()
    {
        inputEmail.text      = "";
        inputContrasena.text = "";
        textoError.text      = "";
    }

    private void LimpiarCamposRegistro1()
    {
        inputEmailRegistrarse.text      = "";
        inputContrasenaRegistrarse.text = "";
        inputNombreRegistrarse.text     = "";
        inputPoblacionRegistrarse.text  = "";
        textoErrorRegistrarse.text      = "";
    }

    private void LimpiarCamposCuidador()
    {
        inputCuidadorTelefono.text = "";
        if (textoCuidadorError != null) textoCuidadorError.text = "";

        toggleFotosSi.isOn            = false;
        toggleFotosNo.isOn            = false;
        toggleFotosConsultar.isOn     = false;
        toggleCuidadosSi.isOn         = false;
        toggleCuidadosNo.isOn         = false;
        toggleCuidadosConsultar.isOn  = false;
        toggleFumadorSi.isOn          = false;
        toggleFumadorNo.isOn          = false;
        toggleFumadorOcasionalmente.isOn = false;
    }

    private void LimpiarCamposRecuperacion()
    {
        inputEmailRecuperar.text          = "";
        inputCodigoRecuperar.text         = "";
        inputCodigoRecuperar.interactable = false;
        textoErrorRecuperar.text          = "";
        _emailRecuperacion                = "";
        _codigoRecuperacion               = "";

        botonEnviarCodigoRecuperacion.SetActive(true);
        botonAceptarRecuperar.SetActive(false);

        if (textoAuxiliarLogin        != null) textoAuxiliarLogin.text        = "";
        if (inputContrasena1Recuperar != null) inputContrasena1Recuperar.text = "";
        if (inputContrasena2Recuperar != null) inputContrasena2Recuperar.text = "";
        if (textoErrorRecuperar2      != null) textoErrorRecuperar2.text      = "";
    }
}

[System.Serializable]
public class SesionGuardada
{
    public string email;
}
