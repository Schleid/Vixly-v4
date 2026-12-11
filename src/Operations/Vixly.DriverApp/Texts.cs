using System.Globalization;

namespace Vixly.DriverApp;

// =========================================================
// FILE: Texts.cs
//
// PURPOSE:
// The driver app's own words in English, French and Spanish (driver and customer apps design 2026-12-10, section 13).
//
// RESPONSIBILITIES:
// - Give the phrase for a key in the phone's language
//
// IMPORTANT NOTES:
// - Only the app's own screens (join, location notice, printer, menu); the driver's pages come from the company's site in the person's language
// - Never names Vixly or another company: the app's own name comes from the build (white label)
// =========================================================
public static class Texts
{
    private static readonly Dictionary<string, string[]> All = new(StringComparer.Ordinal)
    {
        ["join"] = new[] { "Ask your manager for the code on the Printers page (Add a phone), then scan it.", "Demandez à votre responsable le code de la page Imprimantes (Ajouter un téléphone), puis scannez-le.", "Pida a su responsable el código de la página Impresoras (Añadir un teléfono) y escanéelo." },
        ["scan"] = new[] { "Scan the code", "Scanner le code", "Escanear el código" },
        ["or_type"] = new[] { "Or type the company's address and the code:", "Ou saisissez l'adresse de l'entreprise et le code :", "O escriba la dirección de la empresa y el código:" },
        ["address"] = new[] { "Company address", "Adresse de l'entreprise", "Dirección de la empresa" },
        ["code"] = new[] { "Code", "Code", "Código" },
        ["join_button"] = new[] { "Join", "Rejoindre", "Unirse" },
        ["join_failed"] = new[] { "This code did not work. Ask for a new one.", "Ce code n'a pas fonctionné. Demandez-en un nouveau.", "Este código no funcionó. Pida uno nuevo." },
        ["location_title"] = new[] { "Your position during your routes", "Votre position pendant vos tournées", "Su ubicación durante sus rutas" },
        ["location_body"] = new[]
        {
            "While a route you started is out, this app sends your phone's position to your company every 30 seconds, even when the app is closed or the screen is off. It is used to show your route on the map, to order your stops and to tell each customer when you are a few minutes away. Nothing is sent outside a running route: it stops when the route is back or you sign out. A notice stays in the phone's status bar while it is on.",
            "Pendant qu'une tournée que vous avez démarrée est en cours, cette application envoie la position de votre téléphone à votre entreprise toutes les 30 secondes, même application fermée ou écran éteint. Elle sert à montrer votre tournée sur la carte, à ordonner vos arrêts et à prévenir chaque client quand vous êtes à quelques minutes. Rien n'est envoyé en dehors d'une tournée en cours : l'envoi s'arrête au retour de la tournée ou à la déconnexion. Un avis reste dans la barre d'état tant qu'il est actif.",
            "Mientras una ruta que usted inició está en curso, esta aplicación envía la ubicación de su teléfono a su empresa cada 30 segundos, incluso con la aplicación cerrada o la pantalla apagada. Sirve para mostrar su ruta en el mapa, ordenar sus paradas y avisar a cada cliente cuando usted está a pocos minutos. No se envía nada fuera de una ruta en curso: se detiene al volver la ruta o al cerrar sesión. Un aviso permanece en la barra de estado mientras está activo."
        },
        ["location_continue"] = new[] { "Continue", "Continuer", "Continuar" },
        ["location_later"] = new[] { "Not now", "Plus tard", "Ahora no" },
        ["sharing"] = new[] { "Your route is out: your position is shared with your company.", "Votre tournée est en cours : votre position est partagée avec votre entreprise.", "Su ruta está en curso: su ubicación se comparte con su empresa." },
        ["sharing_channel"] = new[] { "Route in progress", "Tournée en cours", "Ruta en curso" },
        ["printer_menu"] = new[] { "Printer", "Imprimante", "Impresora" },
        ["leave_menu"] = new[] { "Leave this company", "Quitter cette entreprise", "Salir de esta empresa" },
        ["leave_confirm"] = new[] { "This phone forgets the company, your sign-in and the printer. Continue?", "Ce téléphone oublie l'entreprise, votre connexion et l'imprimante. Continuer ?", "Este teléfono olvida la empresa, su sesión y la impresora. ¿Continuar?" },
        ["yes"] = new[] { "Yes", "Oui", "Sí" },
        ["no"] = new[] { "No", "Non", "No" },
        ["offline"] = new[] { "No connection. The page opens again when the phone is back online.", "Pas de connexion. La page se rouvre dès que le téléphone est en ligne.", "Sin conexión. La página se abre de nuevo cuando el teléfono vuelva a estar en línea." },
        ["joined"] = new[] { "Printing for {0}.", "Impression pour {0}.", "Imprimiendo para {0}." },
        ["find"] = new[] { "Find printers nearby", "Chercher les imprimantes proches", "Buscar impresoras cercanas" },
        ["choose"] = new[] { "Choose the printer next to you:", "Choisissez l'imprimante à côté de vous :", "Elija la impresora junto a usted:" },
        ["none_found"] = new[] { "No printer found. Turn it on, check its Bluetooth, and try again.", "Aucune imprimante trouvée. Allumez-la, vérifiez son Bluetooth et réessayez.", "No se encontró ninguna impresora. Enciéndala, compruebe su Bluetooth e inténtelo de nuevo." },
        ["printer"] = new[] { "Printer: {0}", "Imprimante : {0}", "Impresora: {0}" },
        ["shipping"] = new[] { "This printer holds shipping labels (4 x 6 in)", "Cette imprimante contient des étiquettes d'expédition (4 x 6 po)", "Esta impresora tiene etiquetas de envío (4 x 6 pulg.)" },
        ["status"] = new[] { "Printed: {0}. Failed: {1}.", "Imprimées : {0}. Échecs : {1}.", "Impresas: {0}. Fallidas: {1}." },
        ["stopped"] = new[] { "This phone was stopped on the Printers page. Join again with a new code.", "Ce téléphone a été arrêté sur la page Imprimantes. Rejoignez avec un nouveau code.", "Este teléfono se detuvo en la página Impresoras. Vuelva a unirse con un código nuevo." },
        ["keep_open"] = new[] { "Labels print while this screen is open.", "Les étiquettes s'impriment tant que cet écran est ouvert.", "Las etiquetas se imprimen mientras esta pantalla esté abierta." },
        ["change_printer"] = new[] { "Choose another printer", "Choisir une autre imprimante", "Elegir otra impresora" }
    };

    public static string Get(string key, params object[] values)
    {
        string language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        int index = language == "fr" ? 1 : language == "es" ? 2 : 0;
        string text = All.TryGetValue(key, out string[]? phrases) ? phrases[index] : key;
        return values.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, values);
    }
}
