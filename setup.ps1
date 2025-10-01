Write-Host "🚀 CalSync - Setup Script" -ForegroundColor Cyan
Write-Host "==========================" -ForegroundColor Cyan

Write-Host ""
Write-Host "📋 Prerequisites Check:" -ForegroundColor Yellow

# Check Node.js
try {
    $nodeVersion = node --version
    Write-Host "✅ Node.js: $nodeVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ Node.js not found. Please install Node.js 18+" -ForegroundColor Red
    exit 1
}

# Check .NET
try {
    $dotnetVersion = dotnet --version
    Write-Host "✅ .NET: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ .NET not found. Please install .NET 8 SDK" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "🔧 Installing Dependencies..." -ForegroundColor Yellow

# Install frontend dependencies
Write-Host "📦 Installing frontend dependencies..." -ForegroundColor White
Set-Location frontend
npm install
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Frontend dependencies installed" -ForegroundColor Green
} else {
    Write-Host "❌ Failed to install frontend dependencies" -ForegroundColor Red
    exit 1
}

Set-Location ..

Write-Host ""
Write-Host "🏗️  Building Projects..." -ForegroundColor Yellow

# Build backend
Write-Host "🔨 Building backend..." -ForegroundColor White
Set-Location backend
dotnet build
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Backend built successfully" -ForegroundColor Green
} else {
    Write-Host "❌ Failed to build backend" -ForegroundColor Red
    exit 1
}

Set-Location ..

# Build frontend
Write-Host "🔨 Building frontend..." -ForegroundColor White
Set-Location frontend
npm run build
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Frontend built successfully" -ForegroundColor Green
} else {
    Write-Host "❌ Failed to build frontend" -ForegroundColor Red
    exit 1
}

Set-Location ..

Write-Host ""
Write-Host "✅ Setup completed successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "📋 Next Steps:" -ForegroundColor Yellow
Write-Host "1. Copy .env.example to .env and configure your Google Calendar settings"
Write-Host "2. For development: Run 'npm run dev' in frontend/ and 'dotnet run' in backend/"
Write-Host "3. For deployment: Configure environment variables in Vercel and deploy"
Write-Host ""
Write-Host "📖 See README.md for detailed instructions" -ForegroundColor Cyan
