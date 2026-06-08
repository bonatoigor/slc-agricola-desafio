# Inicia a gravação do Log
Start-Transcript -Path ".\restore.log" -Force

# Inicia o cronômetro
$cronometro = [System.Diagnostics.Stopwatch]::StartNew()

# Configurações
$HostName = "localhost"
$Port = "5432"
$User = "usuario"
$Password = "senha"
$NewDatabase = "HubMeteorologico"
$DumpFile = "HubMeteorologicoExercicio.dump"

# Define a senha na variável de ambiente
$env:PGPASSWORD = $Password

Write-Host "--- Iniciando processo de Restore ---" -ForegroundColor Cyan
Write-Host "Data/Hora de início: $(Get-Date)"

# Verifica se o arquivo existe
if (-not (Test-Path $DumpFile)) {
    Write-Host "Erro: O arquivo $DumpFile não foi encontrado." -ForegroundColor Red
    $env:PGPASSWORD = $null
    Stop-Transcript
    exit
}

# 1. Cria o banco de dados novo
Write-Host "Passo 1: Criando banco de dados $NewDatabase..." -ForegroundColor Yellow
createdb -h $HostName -p $Port -U $User -O $User $NewDatabase 2>&1 | Out-Default

# 2. Executa o Restore
Write-Host "Passo 2: Restaurando dados..." -ForegroundColor Yellow
# O '2>&1 | Out-Default' garante que as mensagens do Postgres apareçam no console e no log
pg_restore -h $HostName -p $Port -U $User -d $NewDatabase -O -v $DumpFile 2>&1 | Out-Default

if ($LASTEXITCODE -eq 0) {
    Write-Host "Restore finalizado com sucesso em $NewDatabase!" -ForegroundColor Green
} else {
    Write-Host "O restore finalizou com avisos ou erros. Verifique acima." -ForegroundColor Red
}

# Limpa a senha
$env:PGPASSWORD = $null

# Para o cronômetro
$cronometro.Stop()

Write-Host "------------------------------------------------"
Write-Host "Processo finalizado."
Write-Host "Tempo total de execução: $($cronometro.Elapsed.ToString('hh\:mm\:ss\.fff'))" -ForegroundColor Yellow
Write-Host "------------------------------------------------"

# Finaliza a gravação do Log
Stop-Transcript