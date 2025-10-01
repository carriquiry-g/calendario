# 📅 CalSync - Estado de Gaston

Una aplicación web responsive que muestra si Gaston debería estar trabajando o estudiando según su calendario de Google.

## 🚀 Características

- ✅ **Conexión segura con Google Calendar** usando API key y calendario público
- 🔐 **Seguridad robusta** con rate limiting y validación de requests
- 🌐 **Interfaz en español** con formato de fecha y hora local
- 📱 **Diseño responsive** para desktop y móvil
- 🎨 **UI moderna y dark** con animaciones suaves
- ⚡ **Optimizada para Vercel** con funciones serverless

## 🛠️ Stack Técnico

- **Frontend**: React + Vite
- **Backend**: C# + .NET 8 (Serverless functions)
- **Deployment**: Vercel
- **API**: Google Calendar API v3

## 📋 Configuración

### 1. Google Calendar Setup

1. Ve a [Google Cloud Console](https://console.cloud.google.com/)
2. Crea un nuevo proyecto o selecciona uno existente
3. Habilita la Google Calendar API
4. Crea credenciales (API Key)
5. Configura tu calendario como público o obtén el Calendar ID

### 2. Variables de Entorno

Crea las siguientes variables en Vercel:

```bash
GOOGLE_API_KEY=tu_api_key_de_google
GOOGLE_CALENDAR_ID=tu_calendar_id@gmail.com
```

### 3. Deployment en Vercel

1. Conecta tu repositorio con Vercel
2. Configura las variables de entorno
3. Deploy automático

## 🔧 Desarrollo Local

### Prerequisites

- Node.js 18+
- .NET 8 SDK

### Setup

1. **Clona el repositorio**

   ```bash
   git clone <tu-repo>
   cd CalSync
   ```

2. **Configura variables de entorno**

   ```bash
   cp .env.example .env
   # Edita .env con tus valores
   ```

3. **Instala dependencias del frontend**

   ```bash
   cd frontend
   npm install
   ```

4. **Ejecuta en desarrollo**

   **Frontend (Puerto 5000):**

   ```bash
   cd frontend
   npm run dev
   ```

   **Backend (Puerto 8080):**

   ```bash
   cd backend
   dotnet run
   ```

### 🧪 Testing

```bash
# Frontend
cd frontend
npm run lint

# Backend
cd backend
dotnet test
```

## 🔒 Características de Seguridad

### ✅ Rate Limiting

- **60 requests/minuto** por IP
- **1000 requests/hora** por IP
- Identificación por X-Forwarded-For (compatible con Vercel)

### ✅ Validación de Datos

- Sanitización de IDs de eventos (hashing no reversible)
- Minimización de datos (solo summary y horarios)
- Validación de configuración al inicio

### ✅ Headers de Seguridad

- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `X-XSS-Protection: 1; mode=block`
- `Referrer-Policy: strict-origin-when-cross-origin`

### ✅ CORS Seguro

- Desarrollo: `localhost:5000`
- Producción: Solo dominios `.vercel.app`

### ✅ Cache con Privacidad

- Cache de 5 minutos para eventos
- Limpieza automática de cache expirado
- Sin logging de datos sensibles

## 🔍 API Endpoints

### GET `/api/status`

Devuelve el estado actual de Gaston.

**Response:**

```json
{
  "status": "trabajando|estudiando|libre",
  "message": "Gaston debería estar trabajando ahora mismo.",
  "workSchedule": "Horario de trabajo hoy: 09:00 - 17:00",
  "colorIndicator": "green|yellow|gray",
  "calendarAvailable": true
}
```

**Status Codes:**

- `200`: Success
- `429`: Rate limit exceeded
- `500`: Internal server error

## 📊 Estados de la Aplicación

| Estado        | Indicador | Condición               |
| ------------- | --------- | ----------------------- |
| 🟢 Trabajando | Verde     | Evento "Trabajo" activo |
| 🟡 Estudiando | Amarillo  | Evento "Estudio" activo |
| ⚪ Libre      | Gris      | Sin eventos activos     |

## 🌍 Detección de Eventos

La aplicación detecta el tipo de evento basándose en palabras clave en el título:

**Trabajo:**

- "trabajo", "work", "office"

**Estudio:**

- "estudio", "universidad", "clase", "study", "university", "class"

## 🚨 Troubleshooting

### Calendar no disponible

- Verificar API Key
- Verificar Calendar ID
- Verificar que el calendario sea público
- Revisar límites de API de Google

### Errors de CORS

- Verificar dominio en producción
- Verificar configuración de Vercel

### Rate Limiting

- Implementado por IP
- Se resetea automáticamente

## 📝 Changelog

### v1.0.0

- ✅ Implementación inicial
- ✅ Seguridad completa
- ✅ Deployment en Vercel
- ✅ UI responsive en español
