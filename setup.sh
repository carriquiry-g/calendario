#!/bin/bash

echo "🚀 CalSync - Setup Script"
echo "=========================="

echo ""
echo "📋 Prerequisites Check:"

# Check Node.js
if command -v node &> /dev/null; then
    NODE_VERSION=$(node --version)
    echo "✅ Node.js: $NODE_VERSION"
else
    echo "❌ Node.js not found. Please install Node.js 18+"
    exit 1
fi

# Check .NET
if command -v dotnet &> /dev/null; then
    DOTNET_VERSION=$(dotnet --version)
    echo "✅ .NET: $DOTNET_VERSION"
else
    echo "❌ .NET not found. Please install .NET 8 SDK"
    exit 1
fi

echo ""
echo "🔧 Installing Dependencies..."

# Install frontend dependencies
echo "📦 Installing frontend dependencies..."
cd frontend && npm install
if [ $? -eq 0 ]; then
    echo "✅ Frontend dependencies installed"
else
    echo "❌ Failed to install frontend dependencies"
    exit 1
fi

cd ..

echo ""
echo "🏗️  Building Projects..."

# Build backend
echo "🔨 Building backend..."
cd backend && dotnet build
if [ $? -eq 0 ]; then
    echo "✅ Backend built successfully"
else
    echo "❌ Failed to build backend"
    exit 1
fi

cd ..

# Build frontend
echo "🔨 Building frontend..."
cd frontend && npm run build
if [ $? -eq 0 ]; then
    echo "✅ Frontend built successfully"
else
    echo "❌ Failed to build frontend"
    exit 1
fi

cd ..

echo ""
echo "✅ Setup completed successfully!"
echo ""
echo "📋 Next Steps:"
echo "1. Copy .env.example to .env and configure your Google Calendar settings"
echo "2. For development: Run 'npm run dev' in frontend/ and 'dotnet run' in backend/"
echo "3. For deployment: Configure environment variables in Vercel and deploy"
echo ""
echo "📖 See README.md for detailed instructions"
