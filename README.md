# Farm Tank Monitoring System

A comprehensive monitoring system for farm water tanks built with ASP.NET Core Web API backend and React TypeScript frontend.

## Features

### Backend (ASP.NET Core Web API)
- **Architecture**: Clean architecture with SOLID principles
- **Patterns**: Repository pattern, CQRS with DTOs
- **Database**: Entity Framework Core with In-Memory database
- **API Documentation**: Swagger/OpenAPI integration
- **Logging**: Built-in ASP.NET Core logging

### Frontend (React TypeScript SPA)
- **Dashboard**: Visual representation of all 100 tanks
- **Real-time Updates**: Auto-refresh every 30 seconds
- **Tank Status Visualization**: Color-coded tank status (Green/Yellow/Red)
- **Interactive Tank Cards**: Click to view detailed information
- **Filtering**: Filter by tank status (All/Critical/Warning/Normal)
- **Search**: Search tanks by name
- **Tank Level Updates**: Manual level updates with sensor reading history

## Tank Status System

- **Capacity**: 100L per tank
- **Critical Level**: ≤ 20L (Red)
- **Warning Level**: 21-30L (Yellow/Orange)
- **Normal Level**: > 30L (Green)

## API Endpoints

### Tanks Controller
- `GET /api/tanks` - Get all tanks
- `GET /api/tanks/critical` - Get tanks in critical state
- `GET /api/tanks/{id}` - Get tank details
- `POST /api/tanks` - Create new tank
- `PUT /api/tanks/level` - Update tank level
- `PUT /api/tanks/levels/bulk` - Bulk update tank levels
- `DELETE /api/tanks/{id}` - Delete tank (soft delete)

### Sensor Readings Controller
- `GET /api/sensorreadings/tank/{tankId}` - Get reading history
- `GET /api/sensorreadings/tank/{tankId}/latest` - Get latest reading
- `GET /api/sensorreadings/tank/{tankId}/range` - Get readings in date range

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Node.js 18+
- npm

### Backend Setup
1. Navigate to the backend directory:
   ```bash
   cd backend
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run the API:
   ```bash
   dotnet run --urls="http://localhost:5000"
   ```

4. Access Swagger UI at: `http://localhost:5000`

### Frontend Setup
1. Navigate to the frontend directory:
   ```bash
   cd frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm start
   ```

4. Access the application at: `http://localhost:3000`

## Project Structure

### Backend
```
backend/
├── Controllers/           # API controllers
├── Models/               # Domain entities
├── DTOs/                 # Data transfer objects
│   ├── Commands/         # Command DTOs
│   ├── Queries/          # Query DTOs
│   └── Responses/        # Response DTOs
├── Services/             # Business logic services
│   ├── Interfaces/       # Service interfaces
│   └── Implementations/  # Service implementations
├── Repositories/         # Data access layer
│   ├── Interfaces/       # Repository interfaces
│   └── Implementations/  # Repository implementations
├── Data/                 # Entity Framework context
└── Mappings/             # AutoMapper profiles
```

### Frontend
```
frontend/
├── src/
│   ├── components/       # React components
│   ├── services/         # API service layer
│   ├── types/           # TypeScript type definitions
│   └── App.tsx          # Main application component
└── public/              # Static assets
```

## Key Features Implemented

### SOLID Principles
- **Single Responsibility**: Each class has one reason to change
- **Open/Closed**: Open for extension, closed for modification
- **Liskov Substitution**: Derived classes are substitutable for base classes
- **Interface Segregation**: Clients depend only on interfaces they use
- **Dependency Inversion**: Depend on abstractions, not concretions

### Repository Pattern
- Abstraction layer between business logic and data access
- Testable and maintainable code structure
- Easy to swap data sources

### CQRS with DTOs
- Separate models for Commands, Queries, and Responses
- Clear separation of read and write operations
- Optimized data transfer objects

### Frontend Features
- Responsive design for mobile and desktop
- Real-time tank status visualization
- Interactive tank management
- Error handling and loading states
- Type-safe API integration

## Sample Data
The system automatically seeds 100 tanks with:
- Random initial levels (0-100L)
- 7 days of hourly sensor readings per tank
- Realistic level variations over time

## Technology Stack

### Backend
- ASP.NET Core 8.0
- Entity Framework Core (In-Memory)
- AutoMapper
- Swagger/OpenAPI

### Frontend
- React 18 with TypeScript
- Axios for HTTP requests
- CSS3 with Flexbox/Grid
- Modern ES6+ features

## Future Enhancements
- Real-time WebSocket updates
- Historical data charts
- Alert notifications
- User authentication
- Tank location mapping
- Export functionality
- Mobile app