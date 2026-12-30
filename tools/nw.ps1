# Run the project CLI without relying on the Microsoft Store alias.
$interpreters = @()
if ($env:NW_PYTHON) {
    $interpreters += $env:NW_PYTHON
} else {
    $interpreters += Get-Command python.exe,py.exe -CommandType Application -All -ErrorAction SilentlyContinue |
        Where-Object { $_.Source -notlike '*\Microsoft\WindowsApps\*' } |
        Select-Object -ExpandProperty Source
    foreach ($entry in $env:Path.Split(';')) {
        if ($entry -match '^(.+\\OpenAI\.CodexPrimaryRuntime[^\\]*\\dependencies)\\') {
            $interpreters += "$($Matches[1])\python\python.exe"
            break
        }
    }
}
foreach ($candidate in $interpreters) {
    if (-not (Test-Path -LiteralPath $candidate -PathType Leaf)) { continue }
    & $candidate -B -c 'import sys; sys.exit(sys.version_info < (3, 11))'
    if ($LASTEXITCODE -eq 0) {
        & $candidate -B -X utf8 (Join-Path $PSScriptRoot 'nw.py') @args
        exit $LASTEXITCODE
    }
}
throw 'Set NW_PYTHON to a Python 3.11+ executable and retry.'
