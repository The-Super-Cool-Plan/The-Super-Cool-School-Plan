param(
    [string]$Root = "src"
)

function Get-RelativePath($from, $to) {
    $fromUri = New-Object System.Uri($from)
    $toUri = New-Object System.Uri($to)
    $head = ".."

    $relativeUri = $fromUri.MakeRelativeUri($toUri)
    $relativePath = Join-Path $head $relativeUri.ToString()

    return $relativePath -replace '/', '\'
}

# Anchor to solution directory
$solutionDir = Split-Path -Parent $PSScriptRoot

# Find .sln or .slnx
$solutionFile = Get-ChildItem -Path $solutionDir -Filter *.sln* | Select-Object -First 1

if (-not $solutionFile) {
    Write-Host "ERROR: No solution file found next to build folder."
    exit 1
}

$solutionPath = $solutionFile.FullName
Write-Host "Using solution file: $solutionPath"

# Main project file
$mainProject = Join-Path $solutionDir "ContextCollector/ContextCollector.csproj"
Write-Host "Main project file: $mainProject"

# Load XML
[xml]$xml = Get-Content $mainProject

# Ensure ItemGroup exists
$itemGroup = $xml.Project.ItemGroup | Where-Object { $_.ProjectReference }
if (-not $itemGroup) {
    $itemGroup = $xml.CreateElement("ItemGroup")
    $xml.Project.AppendChild($itemGroup) | Out-Null
}

# Find all projects under src/
$projects = Get-ChildItem -Path (Join-Path $solutionDir $Root) -Recurse -Filter *.csproj

if($projects.Count -eq 0) {
    Write-Host "No projects found under $Root"
    exit 1
}

foreach ($proj in $projects) {
    $projFull = $proj.FullName

    # Compute relative path from ContextCollector.csproj
    $relativePath = Get-RelativePath (Split-Path $mainProject) $projFull

    Write-Host "Relative project path: $relativePath"

    # Skip self-reference
    if ($projFull -eq $mainProject) { continue }

    # Check if already referenced
    $already = $xml.Project.ItemGroup.ProjectReference |
               Where-Object { $_.Include -eq $relativePath }

    if (-not $already) {
        Write-Host "Adding ProjectReference: $relativePath"

        $ref = $xml.CreateElement("ProjectReference")
        $ref.SetAttribute("Include", $relativePath)
        $itemGroup.AppendChild($ref) | Out-Null
    }
}

# Save changes
$xml.Save($mainProject)
Write-Host "Updated project file saved."
