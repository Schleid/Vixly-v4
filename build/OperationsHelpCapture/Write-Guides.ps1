param([Parameter(Mandatory)][string]$InputFile)
$ErrorActionPreference = 'Stop'
$root = Split-Path (Split-Path $PSScriptRoot)
$articles = Get-Content -Raw -LiteralPath $InputFile | ConvertFrom-Json
foreach ($language in @('en','fr','es')) {
    $suffix = if ($language -eq 'en') { '' } else { '.' + $language }
    [xml]$resources = Get-Content -Raw -LiteralPath "$root/src/Operations/Vixly.Operations.Resources/OperationsText$suffix.resx"
    $labels = @{}
    foreach ($entry in $resources.root.data) { $labels[$entry.name] = [string]$entry.value }
    foreach ($article in $articles) {
        $copy = $article.$language
        $body = [regex]::Replace($copy.body, '\[\[([^\]]+)\]\]', {
            param($match)
            $key = $match.Groups[1].Value
            if (-not $labels.ContainsKey($key)) { throw "Missing $language label $key" }
            '**' + $labels[$key] + '**'
        })
        $review = if ($language -eq 'en') { 'ok' } else { 'needs-review' }
        $sources = ($article.sources | ForEach-Object { '  - src/Operations/' + $_ }) -join "`n"
        $permissions = $article.permissions -join ', '
        $routes = $article.routes -join ', '
        $text = "---`nslug: $($article.slug)`ntitle: $($copy.title)`nsummary: $($copy.summary)`nsection: $($article.section)`norder: $($article.order)`npermissions: [$permissions]`nconditions: []`nroutes: [$routes]`nrelated: [workspace-at-a-glance]`nsources:`n$sources`nupdated: 2026-11-11`nreview: $review`n---`n`n$body`n"
        $folder = "$root/src/Operations/Vixly.Operations.Resources/Help/$language/$($article.section)"
        [IO.Directory]::CreateDirectory($folder) | Out-Null
        $target = "$folder/$($article.slug).md"
        if (Test-Path -LiteralPath $target) { throw "Refusing to overwrite existing article $target" }
        [IO.File]::WriteAllText($target, $text, [Text.UTF8Encoding]::new($false))
    }
}
