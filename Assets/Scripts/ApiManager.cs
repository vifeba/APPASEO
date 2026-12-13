using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using static System.Net.WebRequestMethods;

/// <summary>
/// Centraliza todas las peticiones HTTP al servidor Node.js de APPASEO.
/// 
/// INSTRUCCIONES:
///   1. Crea un GameObject vacío llamado "ApiManager" en ScenePantallaLogin
///   2. Arrástrале este script
///   3. Añade DontDestroyOnLoad para que persista entre escenas
/// </summary>
public class ApiManager : MonoBehaviour
{
    public static ApiManager Instancia { get; private set; }

    private const string URL_BASE = "https://appaseobackend-production.up.railway.app";

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  USUARIOS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>POST /login — valida credenciales</summary>
    public IEnumerator Login(string email, string contrasena, Action<bool, string, Usuario> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("email",      email);
        form.AddField("contrasena", contrasena);

        using UnityWebRequest request = UnityWebRequest.Post(URL_BASE + "/login", form);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            RespuestaLogin respuesta = JsonUtility.FromJson<RespuestaLogin>(request.downloadHandler.text);
            callback(false, respuesta?.mensaje ?? "Error de conexión.", null);
            yield break;
        }

        RespuestaLogin resp = JsonUtility.FromJson<RespuestaLogin>(request.downloadHandler.text);
        callback(resp.exito, resp.mensaje, resp.usuario);
    }

    /// <summary>POST /registro — registra un usuario nuevo</summary>
    public IEnumerator Registro(string email, string contrasena, string nombre, string poblacion,
                                Action<bool, string, Usuario> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("email",      email);
        form.AddField("contrasena", contrasena);
        form.AddField("nombre",     nombre);
        form.AddField("poblacion",  poblacion);

        using UnityWebRequest request = UnityWebRequest.Post(URL_BASE + "/registro", form);
        yield return request.SendWebRequest();

        RespuestaLogin resp = JsonUtility.FromJson<RespuestaLogin>(request.downloadHandler.text);
        callback(resp.exito, resp.mensaje, resp.usuario);
    }

    /// <summary>POST /recuperarContrasena — actualiza la contraseña</summary>
    public IEnumerator RecuperarContrasena(string email, string nuevaContrasena, Action<bool, string> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("email",           email);
        form.AddField("nuevaContrasena", nuevaContrasena);

        using UnityWebRequest request = UnityWebRequest.Post(URL_BASE + "/recuperarContrasena", form);
        yield return request.SendWebRequest();

        RespuestaSimple resp = JsonUtility.FromJson<RespuestaSimple>(request.downloadHandler.text);
        callback(resp.exito, resp.mensaje);
    }

    /// <summary>GET /listarUsuarios — devuelve todos los usuarios</summary>
    public IEnumerator ListarUsuarios(Action<bool, List<Usuario>> callback)
    {
        using UnityWebRequest request = UnityWebRequest.Get(URL_BASE + "/listarUsuarios");
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            callback(false, null);
            yield break;
        }

        RespuestaUsuarios resp = JsonUtility.FromJson<RespuestaUsuarios>(request.downloadHandler.text);
        callback(resp.exito, resp.usuarios);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  ANUNCIOS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>POST /publicarAnuncio — publica un anuncio nuevo</summary>
    public IEnumerator PublicarAnuncio(Anuncio anuncio, Action<bool, string> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("emailCuidador",  anuncio.emailCuidador);
        form.AddField("nombreCuidador", anuncio.nombreCuidador);
        form.AddField("poblacion",      anuncio.poblacion);
        form.AddField("precioPorDia",   anuncio.precioPorDia.ToString());
        form.AddField("cantidadAnimales", anuncio.cantidadAnimales.ToString());
        form.AddField("descripcion",    anuncio.descripcion);
        form.AddField("fechaInicio",    anuncio.fechaInicio);
        form.AddField("fechaFin",       anuncio.fechaFin);

        // Añadir tipos de mascota uno a uno
        foreach (string tipo in anuncio.tiposMascota)
            form.AddField("tiposMascota", tipo);

        using UnityWebRequest request = UnityWebRequest.Post(URL_BASE + "/publicarAnuncio", form);
        yield return request.SendWebRequest();

        RespuestaSimple resp = JsonUtility.FromJson<RespuestaSimple>(request.downloadHandler.text);
        callback(resp.exito, resp.mensaje);
    }

    /// <summary>GET /listarAnuncios — devuelve todos los anuncios activos</summary>
    public IEnumerator ListarAnuncios(Action<bool, List<Anuncio>> callback)
    {
        using UnityWebRequest request = UnityWebRequest.Get(URL_BASE + "/listarAnuncios");
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            callback(false, null);
            yield break;
        }

        RespuestaAnuncios resp = JsonUtility.FromJson<RespuestaAnuncios>(request.downloadHandler.text);
        callback(resp.exito, resp.anuncios);
    }

    /// <summary>DELETE /eliminarAnuncio/:id — elimina un anuncio por id</summary>
    public IEnumerator EliminarAnuncio(string id, Action<bool, string> callback)
    {
        using UnityWebRequest request = UnityWebRequest.Delete(URL_BASE + "/eliminarAnuncio/" + id);
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            callback(false, "Error de red.");
            yield break;
        }

        RespuestaSimple resp = JsonUtility.FromJson<RespuestaSimple>(request.downloadHandler.text);
        callback(resp.exito, resp.mensaje);
    }

    /// <summary>POST /actualizarUsuario — actualiza esCuidador y campos de cuidador</summary>
    public IEnumerator ActualizarUsuario(string email, bool esCuidador,
                                         Action<bool, string, Usuario> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("email",      email);
        form.AddField("esCuidador", esCuidador.ToString().ToLower());

        using UnityWebRequest request = UnityWebRequest.Post(URL_BASE + "/actualizarUsuario", form);
        yield return request.SendWebRequest();

        RespuestaLogin resp = JsonUtility.FromJson<RespuestaLogin>(request.downloadHandler.text);
        callback(resp.exito, resp.mensaje, resp.usuario);
    }

    /// <summary>POST /actualizarUsuario — actualiza un campo específico del usuario</summary>
    public IEnumerator ActualizarCampo(string email, string campo, string valor,
                                       Action<bool, string, Usuario> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("email", email);
        form.AddField(campo,   valor);

        using UnityWebRequest request = UnityWebRequest.Post(URL_BASE + "/actualizarUsuario", form);
        yield return request.SendWebRequest();

        RespuestaLogin resp = JsonUtility.FromJson<RespuestaLogin>(request.downloadHandler.text);
        callback(resp.exito, resp.mensaje, resp.usuario);
    }

    /// <summary>POST /actualizarUsuario — actualiza múltiples campos de cuidador</summary>
    public IEnumerator ActualizarDatosCuidador(string email, bool esCuidador, string telefono,
                                               string fotos, string cuidados, string fumador,
                                               Action<bool, string, Usuario> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("email",                  email);
        form.AddField("esCuidador",             esCuidador.ToString().ToLower());
        form.AddField("telefono",               telefono);
        form.AddField("puedeEnviarFotos",       fotos);
        form.AddField("admiteAnimalesCuidados", cuidados);
        form.AddField("esFumador",              fumador);

        using UnityWebRequest request = UnityWebRequest.Post(URL_BASE + "/actualizarUsuario", form);
        yield return request.SendWebRequest();

        RespuestaLogin resp = JsonUtility.FromJson<RespuestaLogin>(request.downloadHandler.text);
        callback(resp.exito, resp.mensaje, resp.usuario);
    }

    /// <summary>GET /usuarioPorEmail/:email — recupera usuario por email sin contraseña</summary>
    public IEnumerator UsuarioPorEmail(string email, Action<bool, Usuario> callback)
    {
        using UnityWebRequest request = UnityWebRequest.Get(URL_BASE + "/usuarioPorEmail/" + email);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            callback(false, null);
            yield break;
        }

        RespuestaLogin resp = JsonUtility.FromJson<RespuestaLogin>(request.downloadHandler.text);
        callback(resp.exito, resp.usuario);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  FOTOS DE PERFIL
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Descarga la foto de perfil del servidor y la asigna a la Image indicada.
    /// En WebGL no hay sistema de archivos, así que las fotos deben pedirse por HTTP.
    /// Acepta rutas del servidor ("/fotos/x.png") y rutas locales antiguas
    /// ("C:/AppaseoBackend/fotos/x.png"): de ambas se queda con el nombre del archivo.
    /// </summary>
    public IEnumerator CargarFotoEnImagen(string ruta, Image destino)
    {
        if (destino == null || string.IsNullOrEmpty(ruta)) yield break;

        string url;
        if (ruta.StartsWith("http://") || ruta.StartsWith("https://"))
        {
            url = ruta;
        }
        else
        {
            string archivo = ruta.Replace('\\', '/');
            int    barra   = archivo.LastIndexOf('/');
            if (barra >= 0) archivo = archivo.Substring(barra + 1);
            if (string.IsNullOrEmpty(archivo)) yield break;
            url = URL_BASE + "/fotos/" + archivo;
        }

        using UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success) yield break;
        if (destino == null) yield break;   // el objeto puede haberse destruido durante la descarga

        Texture2D textura = DownloadHandlerTexture.GetContent(request);
        destino.sprite = Sprite.Create(textura,
            new Rect(0, 0, textura.width, textura.height), new Vector2(0.5f, 0.5f));
    }

    // ════════════════════════════════════════════════════════════════════════
    //  VALORACIONES
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>POST /addValoracion — añade una valoración a un cuidador</summary>
    public IEnumerator AddValoracion(string emailCuidador, string emailValorador,
                                     int puntuacion, string descripcion,
                                     Action<bool, string> callback)
    {
        string nombreValorador = SesionActual.Instancia.usuarioActual.nombre;

        WWWForm form = new WWWForm();
        form.AddField("emailCuidador",  emailCuidador);
        form.AddField("emailValorador", emailValorador);
        form.AddField("nombreValorador", nombreValorador);
        form.AddField("puntuacion",     puntuacion.ToString());
        form.AddField("descripcion",    descripcion);

        using UnityWebRequest request = UnityWebRequest.Post(URL_BASE + "/addValoracion", form);
        yield return request.SendWebRequest();

        RespuestaSimple resp = JsonUtility.FromJson<RespuestaSimple>(request.downloadHandler.text);
        callback(resp.exito, resp.mensaje);
    }
}

// ════════════════════════════════════════════════════════════════════════════
//  CLASES DE RESPUESTA JSON
// ════════════════════════════════════════════════════════════════════════════

[Serializable]
public class RespuestaSimple
{
    public bool   exito;
    public string mensaje;
}

[Serializable]
public class RespuestaLogin
{
    public bool    exito;
    public string  mensaje;
    public Usuario usuario;
}

[Serializable]
public class RespuestaUsuarios
{
    public bool         exito;
    public List<Usuario> usuarios;
}

[Serializable]
public class RespuestaAnuncios
{
    public bool          exito;
    public List<Anuncio> anuncios;
}
