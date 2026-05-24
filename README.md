# Smart Offer Slot Booking System

A full-stack web application for businesses to create offers and customers to book slots.

## Tech Stack
- **Backend**: .NET 8 Web API + PostgreSQL + Entity Framework Core
- **Frontend**: React + TypeScript + Tailwind CSS
- **Auth**: JWT Bearer Authentication
- **Docs**: Swagger UI

## Features
- Admin login & dashboard
- Create/manage offers with time slots
- Public offer listing with category filter
- Customer slot booking with confirmation
- Real-time seat availability tracking

## Setup

### Backend
`ash
cd Backend
dotnet run
`
API runs at: http://localhost:5225
Swagger: http://localhost:5225/swagger

### Frontend
`ash
cd frontend
npm install
npm start
`
App runs at: http://localhost:3000

## Database
PostgreSQL - Connection string in appsettings.json
