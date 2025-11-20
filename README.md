# Task Management System

## Description
Full-stack Task Management System built with ASP.NET Core Web API, SQL Server, and Angular.  
Allows creating, updating, listing, and deleting tasks.

## Backend
- CRUD operations with Service & Repository layers
- Soft delete via BaseEntity
- Pagination support
- DTOs for API responses
- SQL Server database (hosted)
- Validation & proper HTTP status codes

## Frontend
- Angular with Angular Material
- Reactive forms for Add/Update Task
- Task List, Task Details, Add Task, Update Task pages
- API integration with HttpClient
- Minor state management using BehaviorSubject

## Database
- Hosted SQL Server
- Tasks table: Id, Title, Description, IsCompleted, CreatedAt

## Deployment
- Frontend and backend hosted locally
- Connection string points to the global hosted database

## Notes
- No migrations needed (global DB)
- Login credentials for DB provided

