using System.Globalization;

namespace Vitral.App;

internal static class Textos
{
    private static readonly Dictionary<string, (string Es, string En, string De)> Todos = new(StringComparer.Ordinal)
    {
        ["abrir"] = ("Abrir Vitral", "Open Vitral", "Vitral öffnen"),
        ["salir"] = ("Salir", "Quit", "Beenden"),
        ["reiniciarVersion"] = ("Reiniciar con la versión {0}", "Restart with version {0}", "Mit Version {0} neu starten"),
        ["nuevaVersion.titulo"] = ("Hay una versión nueva de Vitral", "A new version of Vitral is ready", "Eine neue Version von Vitral ist da"),
        ["nuevaVersion.texto"] = ("La {0} ya está descargada. Se instala la próxima vez que abras Vitral, o ya mismo desde Ajustes.", "Version {0} is downloaded. It installs the next time Vitral starts, or right away from Settings.", "Version {0} ist heruntergeladen. Sie wird beim nächsten Start von Vitral installiert, oder sofort über die Einstellungen."),
        ["ocupada.titulo"] = ("La pantalla está ocupada", "The screen is busy", "Das Display ist belegt"),
        ["ocupada.texto"] = ("Otro programa la tiene abierta, casi siempre TRCC. Ciérralo desde su ícono de la bandeja.", "Another program has it open, usually TRCC. Close it from its tray icon.", "Ein anderes Programm nutzt es, meistens TRCC. Beende es über sein Tray-Symbol."),
        ["cpu.titulo"] = ("Falta la temperatura de la CPU", "CPU temperature is missing", "CPU-Temperatur fehlt"),
        ["cpu.texto"] = ("Windows solo la deja leer con permisos. Haz clic aquí para activarla.", "Windows only allows it with permission. Click here to enable it.", "Windows erlaubt das Auslesen nur mit Berechtigung. Klicke hier, um sie zu aktivieren."),
        ["cpu.listo"] = ("Vitral ya lee la temperatura de la CPU.", "Vitral can now read the CPU temperature.", "Vitral liest jetzt die CPU-Temperatur."),
        ["listo"] = ("Listo", "Done", "Fertig"),
        ["estado.conectada"] = ("Conectada", "Connected", "Verbunden"),
        ["estado.noConectada"] = ("No encuentro la pantalla", "Screen not found", "Display nicht gefunden"),
        ["estado.ocupada"] = ("Otro programa tiene la pantalla", "Another program has the screen", "Ein anderes Programm nutzt das Display"),
        ["estado.noSoportada"] = ("{0}: todavía no es compatible", "{0}: not supported yet", "{0}: noch nicht unterstützt"),
        ["estado.buscando"] = ("Buscando la pantalla…", "Looking for the screen…", "Suche Display…"),
        ["estado.error"] = ("La pantalla no responde", "The screen is not responding", "Das Display antwortet nicht"),
        ["lector.error"] = ("No se pudo {0} el lector de la CPU: {1}", "Could not {0} the CPU reader: {1}", "Der CPU-Sensordienst konnte nicht {0} werden: {1}"),
        ["lector.instalar"] = ("instalar", "install", "installiert"),
        ["lector.quitar"] = ("quitar", "remove", "entfernt"),
        ["temas.error"] = ("Vitral no pudo leer sus temas: {0}", "Vitral could not read its themes: {0}", "Vitral konnte seine Themes nicht lesen: {0}"),
        ["error.medio"] = ("Ese archivo no sirve como fondo: {0}", "That file can't be used as a background: {0}", "Diese Datei taugt nicht als Hintergrund: {0}"),
        ["error.tema"] = ("Ese tema está dañado: {0}", "That theme is damaged: {0}", "Dieses Theme ist beschädigt: {0}"),
        ["error.disco"] = ("No se pudo guardar en el disco: {0}", "Could not save to disk: {0}", "Speichern auf der Festplatte fehlgeschlagen: {0}"),
        ["error.otro"] = ("Algo salió mal: {0}", "Something went wrong: {0}", "Etwas ist schiefgelaufen: {0}"),
        ["temaNuevo"] = ("Tema nuevo", "New theme", "Neues Theme"),
        ["webview"] = ("Para el editor hace falta WebView2 de Microsoft, que viene con Windows 11. Instálalo desde go.microsoft.com/fwlink/p/?LinkId=2124703.", "The editor needs Microsoft WebView2, included with Windows 11. Get it from go.microsoft.com/fwlink/p/?LinkId=2124703.", "Der Editor braucht Microsoft WebView2, das bei Windows 11 dabei ist. Du bekommst es unter go.microsoft.com/fwlink/p/?LinkId=2124703."),
    };

    public static string Idioma { get; private set; } = "es";

    public static void Usar(string preferido) =>
        Idioma = preferido is "es" or "en" or "de"
            ? preferido
            : CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch { "es" => "es", "de" => "de", _ => "en" };

    public static string T(string clave, params object[] datos)
    {
        var plantilla = Todos.TryGetValue(clave, out var t) ? Idioma switch { "es" => t.Es, "de" => t.De, _ => t.En } : clave;
        return datos.Length == 0 ? plantilla : string.Format(CultureInfo.CurrentCulture, plantilla, datos);
    }
}
