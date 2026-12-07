$clipboard = (Get-Clipboard -Raw).Trim()

if ($clipboard.StartsWith('{')) {
    $token = ($clipboard | ConvertFrom-Json).access_token
} else {
    $token = $clipboard -replace '^(?i:Bearer)\s+', ''
    $token = $token.Trim('"')
}

if ($token -notmatch '^[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+$') {
    throw 'Copy the full JSON response or the access_token value from Postman.'
}

$payload = ($token.Split('.')[1]).Replace('-', '+').Replace('_', '/')
$padding = (4 - ($payload.Length % 4)) % 4
$payload += '=' * $padding

[Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($payload)) |
    ConvertFrom-Json |
    Select-Object sub, azp, aud