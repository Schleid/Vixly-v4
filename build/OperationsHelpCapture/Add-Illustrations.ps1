param([switch]$SkipExisting)
$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot)
$topics = Get-Content -Raw "$PSScriptRoot/topics.json" | ConvertFrom-Json
$words = @{
    en = @('On this screen','Example task area with fictional data. Your available options may differ. Select the image to enlarge it.')
    fr = @('Sur cet écran',"Exemple de zone de travail avec des données fictives. Les options disponibles peuvent différer. Sélectionnez l’image pour l’agrandir.")
    es = @('En esta pantalla','Ejemplo del área de trabajo con datos ficticios. Las opciones disponibles pueden variar. Seleccione la imagen para ampliarla.')
}
foreach ($language in @('en','fr','es')) {
    foreach ($topic in $topics) {
        $file = Get-ChildItem "$root/src/Operations/Vixly.Operations.Resources/Help/$language" -Recurse -Filter "$($topic.slug).md"
        if (@($file).Count -ne 1) { throw "Missing or duplicate topic $language/$($topic.slug)" }
        $text = [IO.File]::ReadAllText($file.FullName)
        if ($text.Contains('## ' + $words[$language][0])) {
            if ($SkipExisting) { continue }
            throw "Already illustrated: $($file.FullName)"
        }
        $title = [regex]::Match($text,'(?m)^title: (.+)$').Groups[1].Value.Trim()
        $image = '/help/media/operations-v2/' + $language + '-' + $topic.slug + '.png'
        $text += "`n## $($words[$language][0])`n$($topic.$language)`n`n[![$title]($image)]($image)`n`n$($words[$language][1])`n"
        [IO.File]::WriteAllText($file.FullName,($text -replace '\r?\n',"`n"),[Text.UTF8Encoding]::new($false))
    }
}
