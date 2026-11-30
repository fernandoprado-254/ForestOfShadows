Add-Type -AssemblyName System.Drawing

$sourcePath = 'C:\Users\jiroo\OneDrive\Imágenes\forest of curses\IMG-20261126-WA0002.jpg'
$targetPath = Join-Path $PSScriptRoot 'Assets\Resources\Sprites\MagoAzul.png'

if (-not (Test-Path -LiteralPath $sourcePath)) {
    throw "No se encontró la imagen adjunta: $sourcePath"
}
$input = [System.Drawing.Bitmap]::new($sourcePath)
$output = [System.Drawing.Bitmap]::new($input.Width, $input.Height,
    [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$graphics = [System.Drawing.Graphics]::FromImage($output)
$graphics.DrawImageUnscaled($input, 0, 0)
$queue = [System.Collections.Queue]::new()
$marked = [bool[,]]::new($output.Width, $output.Height)
$enqueueBackground = {
    param($x, $y)
    if ($x -lt 0 -or $y -lt 0 -or $x -ge $output.Width -or $y -ge $output.Height -or $marked[$x, $y]) { return }
    $pixel = $output.GetPixel($x, $y)
    if ($pixel.R -le 40 -and $pixel.G -le 40 -and $pixel.B -le 40) {
        $marked[$x, $y] = $true
        $queue.Enqueue(@($x, $y))
    }
}
for ($x = 0; $x -lt $output.Width; $x++) {
    & $enqueueBackground $x 0
    & $enqueueBackground $x ($output.Height - 1)
}
for ($y = 0; $y -lt $output.Height; $y++) {
    & $enqueueBackground 0 $y
    & $enqueueBackground ($output.Width - 1) $y
}
while ($queue.Count -gt 0) {
    $point = $queue.Dequeue()
    $x = [int]$point[0]; $y = [int]$point[1]
    $pixel = $output.GetPixel($x, $y)
    $output.SetPixel($x, $y, [System.Drawing.Color]::FromArgb(0, $pixel.R, $pixel.G, $pixel.B))
    & $enqueueBackground ($x + 1) $y
    & $enqueueBackground ($x - 1) $y
    & $enqueueBackground $x ($y + 1)
    & $enqueueBackground $x ($y - 1)
}
$output.Save($targetPath, [System.Drawing.Imaging.ImageFormat]::Png)
$graphics.Dispose(); $output.Dispose(); $input.Dispose()
Write-Output "Sprite actualizado: $targetPath"
