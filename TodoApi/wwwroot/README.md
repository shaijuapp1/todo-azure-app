# Todo App Frontend

This directory contains the frontend files for the Todo API application.

## Files:
- `index.html` - Main HTML page with embedded CSS and JavaScript
- This serves as a single-page application that connects to the Todo API

## Features:
- ✅ Add new tasks
- ✅ View all tasks  
- ✅ Mark tasks as completed
- ✅ Delete tasks
- ✅ Responsive design
- ✅ Real-time updates
- ✅ Error handling
- ✅ Loading states

## Access:
The frontend is available at: http://localhost:5195 (when the API server is running)

## API Integration:
The frontend automatically connects to the API endpoints at the same origin:
- GET /api/todos - Load all tasks
- POST /api/todos - Create new task  
- PATCH /api/todos/{id}/complete - Mark as completed
- DELETE /api/todos/{id} - Delete task