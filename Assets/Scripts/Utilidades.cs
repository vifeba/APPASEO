/// <summary>
/// Métodos de utilidad reutilizables en toda la aplicación.
/// </summary>
public static class Utilidades
{
    /// <summary>
    /// Convierte la primera letra de cada palabra a mayúscula.
    /// Ejemplo: "san vicente del raspeig" ? "San Vicente Del Raspeig"
    /// </summary>
    public static string Capitalizar(string texto)
    {
        if (string.IsNullOrEmpty(texto)) return texto;

        string[] palabras = texto.Split(' ');
        for (int i = 0; i < palabras.Length; i++)
        {
            if (palabras[i].Length == 0) continue;
            palabras[i] = char.ToUpper(palabras[i][0]) + palabras[i].Substring(1);
        }
        return string.Join(" ", palabras);
    }
}
