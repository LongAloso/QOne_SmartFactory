param([string]$Output = "QOne_SmartFactory.sln")

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$outputPath = Join-Path $repoRoot $Output
$projectTypeGuid = '{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}'
$projects = Get-ChildItem -Path $repoRoot -Recurse -Filter '*.csproj' -File |
    Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' } |
    Sort-Object FullName

function Get-DeterministicGuid([string]$Value) {
    $md5 = [System.Security.Cryptography.MD5]::Create()
    try {
        $bytes = [System.Text.Encoding]::UTF8.GetBytes($Value.ToLowerInvariant())
        return '{' + ([Guid]::new($md5.ComputeHash($bytes))).ToString().ToUpperInvariant() + '}'
    }
    finally {
        $md5.Dispose()
    }
}

$projectRows = @()
$configurationRows = @()
foreach ($project in $projects) {
    $relativePath = $project.FullName.Substring($repoRoot.Length + 1)
    $guid = Get-DeterministicGuid $relativePath
    $name = [System.IO.Path]::GetFileNameWithoutExtension($project.Name)
    $projectRows += "Project(`"$projectTypeGuid`") = `"$name`", `"$relativePath`", `"$guid`"`r`nEndProject"
    $configurationRows += "`t`t$guid.Debug|Any CPU.ActiveCfg = Debug|Any CPU`r`n`t`t$guid.Debug|Any CPU.Build.0 = Debug|Any CPU`r`n`t`t$guid.Release|Any CPU.ActiveCfg = Release|Any CPU`r`n`t`t$guid.Release|Any CPU.Build.0 = Release|Any CPU"
}

$solution = "Microsoft Visual Studio Solution File, Format Version 12.00`r`n# Visual Studio Version 17`r`nVisualStudioVersion = 17.0.31903.59`r`nMinimumVisualStudioVersion = 10.0.40219.1`r`n" +
    ($projectRows -join "`r`n") + "`r`nGlobal`r`n`tGlobalSection(SolutionConfigurationPlatforms) = preSolution`r`n`t`tDebug|Any CPU = Debug|Any CPU`r`n`t`tRelease|Any CPU = Release|Any CPU`r`n`tEndGlobalSection`r`n`tGlobalSection(ProjectConfigurationPlatforms) = postSolution`r`n" +
    ($configurationRows -join "`r`n") + "`r`n`tEndGlobalSection`r`nEndGlobal`r`n"

[System.IO.File]::WriteAllText($outputPath, $solution, [System.Text.UTF8Encoding]::new($false))
Write-Output "Wrote $($projects.Count) projects to $outputPath"
