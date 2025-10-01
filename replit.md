# Gaston Calendar Status Application

## Overview

A single-page web application that displays Gaston's current status (working, studying, or free) by connecting to his private Google Calendar. The application categorizes calendar events as either "Trabajo" (Work) or "Estudio" (Study) and displays real-time status information in Spanish with color-coded visual indicators. Built with a React frontend and C# .NET backend, the application emphasizes privacy-by-design principles.

## User Preferences

Preferred communication style: Simple, everyday language.

## System Architecture

### Frontend Architecture (React + Vite)
- **Framework**: React 19.1.1 with Vite as the build tool and development server
- **Styling**: CSS with dark theme UI using gradient backgrounds (purple/indigo color scheme)
- **Responsive Design**: Mobile-first approach with flexbox layouts, max-width containers for desktop
- **State Management**: Component-level state for calendar data and current time
- **API Communication**: Vite proxy configured to route `/api` requests to backend on port 8080
- **Development Server**: Runs on port 5000, accessible from all network interfaces with `allowedHosts: true`
- **Warning Banner**: Yellow-themed notification when Google Calendar is unavailable

**Key Design Decisions**:
- Vite chosen for fast development experience and modern React support
- Dark UI theme with gradient background to reduce eye strain and create modern aesthetic
- Animations (fadeIn) for smooth user experience
- Real-time updates to show current time and status
- Graceful degradation when calendar API is unavailable

### Backend Architecture (C# .NET 8.0)
- **Framework**: ASP.NET Core 8.0 Web API (minimal API approach)
- **API Documentation**: Swagger/OpenAPI integration for development
- **Google Calendar Integration**: HTTP client to Replit Google Calendar connector proxy
- **Service Layer**: Separate services for Google Calendar integration and status determination
- **Development Server**: Listens on 0.0.0.0:8080 for accessibility across network

**Key Design Decisions**:
- RESTful API architecture for clean separation between frontend and backend
- Minimal data fetching approach - only retrieves today's events to protect privacy
- No persistent data storage - operates as stateless API service
- CORS configured to allow frontend requests during development
- Returns `CalendarAvailable` flag in API response to distinguish no events from API failure

### Privacy & Security Architecture
- **Data Minimization**: Only fetches current day's events, no historical data storage
- **No External Analytics**: Application does not send data to third-party services
- **Credential Protection**: Calendar identifiers and personal event details not exposed to frontend
- **Logging**: Information level logging, minimal exposure of sensitive data
- **Event Categorization**: Events filtered and categorized server-side before sending to client

**Security Considerations**:
- Google OAuth 2.0 flow via Replit Connector for secure calendar access
- Environment-based configuration for sensitive credentials
- Backend acts as proxy to prevent exposing Google API credentials to browser

### Application Logic Flow
1. **Status Determination**: Backend analyzes current time against today's calendar events
2. **Case 1 (Green - Working)**: Current time falls within a "Trabajo" event
3. **Case 2 (Yellow - Studying)**: Current time falls within an "Estudio" event, display work schedule if available
4. **Case 3 (White/Neutral - Free)**: Not currently in any scheduled event
5. **Calendar Unavailable**: Shows warning banner when Google Calendar API cannot be reached

**Response Format**:
- Status indicator (color and message)
- Current activity description in Spanish
- Work schedule times when applicable
- Calendar availability flag
- Real-time clock display on frontend

## External Dependencies

### Google Services
- **Google Calendar API v3**: Primary integration for reading calendar events
- **Replit Google Calendar Connector**: Authorized connection ID: `conn_google-calendar_01K6G02V2DAKNJ6ER20Z91S7N6`
- **Required Setup**: The connector requires proper OAuth authorization through Replit

### NuGet Packages (Backend)
- `Google.Apis.Calendar.v3` (1.69.0.3746): Calendar API client library
- `Google.Apis.Auth` (1.69.0): Authentication library
- `Google.Apis.Core` (1.69.0): Core Google API functionality
- `Microsoft.AspNetCore.OpenApi` (8.0.18): API documentation
- `Swashbuckle.AspNetCore` (6.6.2): Swagger UI implementation
- `Newtonsoft.Json`: JSON serialization
- `System.Management` (7.0.2): System-level operations (dependency)

### NPM Packages (Frontend)
- `react` (19.1.1): UI framework
- `react-dom` (19.1.1): DOM rendering
- `vite` (7.1.7): Build tool and dev server
- `@vitejs/plugin-react` (5.0.3): React integration for Vite
- `eslint` and related plugins: Code quality enforcement

### Runtime Requirements
- **.NET 8.0 Runtime**: Required for backend execution
- **Node.js 20**: Required for frontend development and build
- **Google Calendar API Access**: Valid Replit connector authorization needed for calendar integration

## Project Structure

```
.
├── backend/
│   ├── Models/
│   │   ├── CalendarEvent.cs
│   │   └── StatusResponse.cs
│   ├── Services/
│   │   ├── GoogleCalendarService.cs
│   │   └── StatusService.cs
│   ├── Program.cs
│   └── GastonCalendarApi.csproj
├── frontend/
│   ├── src/
│   │   ├── App.jsx
│   │   ├── App.css
│   │   ├── index.css
│   │   └── main.jsx
│   ├── vite.config.js
│   └── package.json
├── .gitignore
└── replit.md
```

## Setup and Configuration

### Google Calendar Connector Setup

The application requires a configured Google Calendar connector. The connection was authorized with ID `conn_google-calendar_01K6G02V2DAKNJ6ER20Z91S7N6`. To properly configure:

1. The Replit Google Calendar connector must be fully authorized through the Replit UI
2. Ensure proper OAuth permissions are granted for calendar read access
3. The connector uses environment variables:
   - `REPL_IDENTITY_KEY`: Replit authentication key
   - `REPLIT_USERID`: User ID for connector access

### Running the Application

Both workflows are configured and run automatically:

**Backend API** (Port 8080):
```bash
cd backend && dotnet run
```

**Frontend** (Port 5000):
```bash
cd frontend && npm run dev
```

The frontend is accessible at the Replit preview URL on port 5000.

## Event Categorization

Events are automatically categorized based on their summary (title):

- **"Trabajo"**: Events containing keywords like "trabajo", "work", or "office"
- **"Estudio"**: Events containing keywords like "estudio", "universidad", "clase", "study", "university", or "class"
- **"Otro"**: All other events (not displayed in status)

## Status Display Logic

1. **Green Indicator (Trabajando)**: "Gaston debería estar trabajando ahora mismo."
   - Displayed when current time is within a "Trabajo" event
   - Shows work schedule times

2. **Yellow Indicator (Estudiando)**: "Gaston no está trabajando ahora mismo, pero debería estar en la universidad."
   - Displayed when current time is within an "Estudio" event
   - Shows work schedule if there's a work event today

3. **Gray Indicator (Libre con trabajo programado)**: "Gaston no está trabajando ahora mismo."
   - Displayed when not in any event but has work scheduled today
   - Shows work schedule times

4. **Gray Indicator (Libre sin trabajo)**: "Gaston no trabaja hoy."
   - Displayed when no work events are scheduled for today

5. **Calendar Unavailable Warning**: Yellow banner with warning icon
   - Displayed when the Google Calendar API cannot be reached
   - Message: "El calendario no está disponible en este momento. Es posible que necesite configurarse la conexión con Google Calendar."

## Recent Changes (October 1, 2025)

- Implemented complete React + Vite frontend with Spanish localization
- Created C# .NET 8 backend with minimal API approach
- Integrated Google Calendar via Replit Connector
- Added graceful degradation for calendar unavailability
- Configured Vite proxy for local development
- Implemented color-coded status indicators (green, yellow, gray)
- Added responsive dark theme UI with gradient backgrounds
- Configured automated workflows for both frontend and backend
- Added calendar availability warning banner
