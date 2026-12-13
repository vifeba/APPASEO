using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Gestiona la persistencia de usuarios y anuncios en disco.
/// Estructura de carpetas:
///   Application.persistentDataPath/usuarios/<email_sanitizado>/datosUsuario.json
///   Application.persistentDataPath/anuncios/<id_anuncio>.json
///
/// Es una clase estática, no necesita estar en ningún GameObject.
/// </summary>
public static class GestorDatos
{
    private static string RutaRaiz => Path.Combine(Application.persistentDataPath, "usuarios");
    private static string RutaRaizAnuncios => Path.Combine(Application.persistentDataPath, "anuncios");

    // ── Utilidades de ruta — Usuarios ────────────────────────────────────────

    /// <summary>Convierte el email en nombre de carpeta válido.</summary>
    private static string SanitizarEmail(string email)
    {
        return email.Replace("@", "_at_").Replace(".", "_");
    }

    private static string RutaCarpeta(string email)
    {
        return Path.Combine(RutaRaiz, SanitizarEmail(email));
    }

    private static string RutaArchivo(string email)
    {
        return Path.Combine(RutaCarpeta(email), "datosUsuario.json");
    }

    // ── Guardar usuario ──────────────────────────────────────────────────────

    /// <summary>Guarda (o sobreescribe) los datos de un usuario en disco.</summary>
    public static void GuardarUsuario(Usuario usuario)
    {
        string carpeta = RutaCarpeta(usuario.email);

        if (!Directory.Exists(carpeta))
            Directory.CreateDirectory(carpeta);

        string json = JsonUtility.ToJson(usuario, prettyPrint: true);
        File.WriteAllText(RutaArchivo(usuario.email), json);

        Debug.Log("[GestorDatos] Usuario guardado en: " + RutaArchivo(usuario.email));
    }

    // ── Cargar un usuario ────────────────────────────────────────────────────

    /// <summary>Devuelve el usuario con ese email, o null si no existe.</summary>
    public static Usuario CargarUsuario(string email)
    {
        string ruta = RutaArchivo(email);

        if (!File.Exists(ruta))
            return null;

        string json = File.ReadAllText(ruta);
        return JsonUtility.FromJson<Usuario>(json);
    }

    // ── Cargar todos los usuarios ────────────────────────────────────────────

    /// <summary>Devuelve la lista de todos los usuarios guardados en disco.</summary>
    public static List<Usuario> CargarTodosLosUsuarios()
    {
        List<Usuario> lista = new List<Usuario>();

        if (!Directory.Exists(RutaRaiz))
            return lista;

        string[] carpetas = Directory.GetDirectories(RutaRaiz);

        foreach (string carpeta in carpetas)
        {
            string ruta = Path.Combine(carpeta, "datosUsuario.json");

            if (File.Exists(ruta))
            {
                string json = File.ReadAllText(ruta);
                Usuario usuario = JsonUtility.FromJson<Usuario>(json);

                if (usuario != null)
                    lista.Add(usuario);
            }
        }

        return lista;
    }

    // ── Comprobar email duplicado ────────────────────────────────────────────

    /// <summary>Devuelve true si ya existe un usuario con ese email en disco.</summary>
    public static bool EmailYaRegistrado(string email)
    {
        return File.Exists(RutaArchivo(email));
    }

    // ── Eliminar usuario ─────────────────────────────────────────────────────

    /// <summary>Elimina todos los datos de un usuario del disco.</summary>
    public static void EliminarUsuario(string email)
    {
        string carpeta = RutaCarpeta(email);

        if (Directory.Exists(carpeta))
        {
            Directory.Delete(carpeta, recursive: true);
            Debug.Log("[GestorDatos] Usuario eliminado: " + email);
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    //  ANUNCIOS
    // ════════════════════════════════════════════════════════════════════════

    private static string RutaArchivoAnuncio(string id)
    {
        return Path.Combine(RutaRaizAnuncios, id + ".json");
    }

    // ── Guardar anuncio ──────────────────────────────────────────────────────

    /// <summary>Guarda un anuncio en disco.</summary>
    public static void GuardarAnuncio(Anuncio anuncio)
    {
        if (!Directory.Exists(RutaRaizAnuncios))
            Directory.CreateDirectory(RutaRaizAnuncios);

        string json = JsonUtility.ToJson(anuncio, prettyPrint: true);
        File.WriteAllText(RutaArchivoAnuncio(anuncio.id), json);

        Debug.Log("[GestorDatos] Anuncio guardado: " + anuncio.id);
    }

    // ── Cargar todos los anuncios ────────────────────────────────────────────

    /// <summary>Devuelve todos los anuncios guardados en disco.</summary>
    public static List<Anuncio> CargarTodosLosAnuncios()
    {
        List<Anuncio> lista = new List<Anuncio>();

        if (!Directory.Exists(RutaRaizAnuncios))
            return lista;

        string[] archivos = Directory.GetFiles(RutaRaizAnuncios, "*.json");

        foreach (string archivo in archivos)
        {
            string json = File.ReadAllText(archivo);
            Anuncio anuncio = JsonUtility.FromJson<Anuncio>(json);

            if (anuncio != null)
                lista.Add(anuncio);
        }

        return lista;
    }

    /// <summary>Devuelve solo los anuncios activos.</summary>
    public static List<Anuncio> CargarAnunciosActivos()
    {
        List<Anuncio> todos = CargarTodosLosAnuncios();
        List<Anuncio> activos = new List<Anuncio>();

        foreach (Anuncio a in todos)
            if (a.activo) activos.Add(a);

        return activos;
    }

    /// <summary>Devuelve los anuncios activos de un cuidador concreto.</summary>
    public static List<Anuncio> CargarAnunciosDeCuidador(string emailCuidador)
    {
        List<Anuncio> todos = CargarAnunciosActivos();
        List<Anuncio> resultado = new List<Anuncio>();

        foreach (Anuncio a in todos)
            if (a.emailCuidador == emailCuidador) resultado.Add(a);

        return resultado;
    }

    // ── Eliminar anuncio ─────────────────────────────────────────────────────

    /// <summary>Elimina un anuncio del disco por su id.</summary>
    public static void EliminarAnuncio(string id)
    {
        string ruta = RutaArchivoAnuncio(id);

        if (File.Exists(ruta))
        {
            File.Delete(ruta);
            Debug.Log("[GestorDatos] Anuncio eliminado: " + id);
        }
    }

    /// <summary>Desactiva un anuncio sin eliminarlo del disco.</summary>
    public static void DesactivarAnuncio(string id)
    {
        string ruta = RutaArchivoAnuncio(id);

        if (!File.Exists(ruta)) return;

        string json = File.ReadAllText(ruta);
        Anuncio anuncio = JsonUtility.FromJson<Anuncio>(json);

        if (anuncio != null)
        {
            anuncio.activo = false;
            GuardarAnuncio(anuncio);
            Debug.Log("[GestorDatos] Anuncio desactivado: " + id);
        }
    }
}

