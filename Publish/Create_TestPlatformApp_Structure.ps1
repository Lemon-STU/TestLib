Add-Type -AssemblyName System.Windows.Forms
# Open a folder browser dialog
$folderBrowser = New-Object System.Windows.Forms.FolderBrowserDialog
$folderBrowser.Description = "Select the folder where 'TestPlatformApp' will be created"
$folderBrowser.ShowNewFolderButton = $true

if ($folderBrowser.ShowDialog() -eq [System.Windows.Forms.DialogResult]::OK) {
    $rootPath = $folderBrowser.SelectedPath
    $basePath = Join-Path -Path $rootPath -ChildPath "TestPlatformApp"

    # Check if the main folder exists
    if (Test-Path $basePath) {
        $result = [System.Windows.Forms.MessageBox]::Show(
            "'TestPlatformApp' already exists at this location.`nDo you want to keep the existing folder?",
            "Directory Already Exists",
            [System.Windows.Forms.MessageBoxButtons]::YesNo,
            [System.Windows.Forms.MessageBoxIcon]::Question
        )

        if ($result -eq [System.Windows.Forms.DialogResult]::No) {
            $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
            $backupPath = "${basePath}_Backup_$timestamp"
            Rename-Item -Path $basePath -NewName (Split-Path -Leaf $backupPath)
            [System.Windows.Forms.MessageBox]::Show("Existing folder was renamed to:`n$backupPath", "Folder Backed Up")
        }
    }

    # List of folders to create
    $directories = @(
        "$basePath\Scr\HMI",
        "$basePath\Scr\Server",
        "$basePath\Scr\Drivers",
        "$basePath\Scr\Tools",
        "$basePath\Scr\MES",
        "$basePath\Scr\Doc",

        "$basePath\Publish\TestManager\Bin",
        "$basePath\Publish\TestManager\CoreMain\CfgCoreMain",
        "$basePath\Publish\TestManager\Configuration\Globals",
        "$basePath\Publish\TestManager\Configuration\Reference",
        "$basePath\Publish\TestManager\Configuration\TestLimits\OBC_Ford",
        "$basePath\Publish\TestManager\Configuration\TestLimits\OBC_Stellantis",
        "$basePath\Publish\TestManager\Configuration\Relay_Path\OBC_Ford",
        "$basePath\Publish\TestManager\Configuration\Relay_Path\OBC_Stellantis",
        "$basePath\Publish\TestManager\Configuration\Settings\OBC_Ford",
        "$basePath\Publish\TestManager\Configuration\Settings\OBC_Stellantis",
        "$basePath\Publish\TestManager\Configuration\Instruments\DIO",
        "$basePath\Publish\TestManager\Configuration\Instruments\PLCConfig",
        "$basePath\Publish\TestManager\Configuration\Instruments\Matrix",
        "$basePath\Publish\TestManager\Configuration\Automation\PLC",
        "$basePath\Publish\TestManager\Configuration\TestStand_Env",

        "$basePath\Publish\TestManager\TS_InterfaceTestSeq\I_Drivers",
        "$basePath\Publish\TestManager\TS_InterfaceTestSeq\I_Wrappers",
        "$basePath\Publish\TestManager\TS_InterfaceTestSeq\I_SequenceH",

        "$basePath\Publish\TestManager\TestSequence\OBC_Ford\OBC_Ford_Ver_0",
        "$basePath\Publish\TestManager\TestSequence\OBC_Ford\OBC_Ford_Ver_9",
        "$basePath\Publish\TestManager\TestSequence\OBC_Stellantis\OBC_Stellantis_V",
        "$basePath\Publish\TestManager\TestSequence\OBC_Stellantis\OBC_Stellantis_Vx",

        "$basePath\Publish\TestManager\Doc",

        "$basePath\Publish\TestManager\Log\SysLog",
        "$basePath\Publish\TestManager\Log\TestLog",
        "$basePath\Publish\TestManager\Log\TSLog",

        "$basePath\Publish\HMI\Bin",
        "$basePath\Publish\Server\Bin",

        "$basePath\Installers"
    )

    # Create all folders
    foreach ($dir in $directories) {
        New-Item -Path $dir -ItemType Directory -Force | Out-Null
    }

    # Confirmation message with pause
    $confirmation = New-Object Windows.Forms.Form
    $confirmation.Text = "Structure Created"
    $confirmation.Width = 400
    $confirmation.Height = 150

    $label = New-Object Windows.Forms.Label
    $label.Text = "✅ Folder structure created successfully at:`n$basePath"
    $label.Dock = 'Fill'
    $label.TextAlign = 'MiddleCenter'
    $confirmation.Controls.Add($label)

    $confirmation.TopMost = $true
    $confirmation.Show()
    Start-Sleep -Seconds 3
    $confirmation.Close()
} else {
    [System.Windows.Forms.MessageBox]::Show("Operation cancelled.", "Cancelled")
}
