# ✅ Task Manager — ASP.NET Core API + Angular

A full-stack task management app: create, list, update, complete and delete tasks.

## ✨ Backend features

- REST API: `GET /api/Tasks` (paginated), `GET /api/Tasks/{id}`, `POST`, `PUT /api/Tasks/{id}`, `DELETE /api/Tasks/{id}`
- **Service + Repository layers**: controllers never touch `DbContext` directly
- **Soft delete**: `BaseEntity.IsDeleted` + an EF Core **global query filter** (`HasQueryFilter(t => !t.IsDeleted)`), so deleted tasks disappear from every query automatically
- **Pagination** with `pageNumber` / `pageSize`
- DTOs for requests and responses, validation, correct HTTP status codes
- CORS configured for the Angular client

## 🖥 Frontend

- Angular + Angular Material
- Reactive forms for add / update
- Task list, task details, add and update pages
- `HttpClient` API integration, light state management with `BehaviorSubject`

## 🗄 Database

SQL Server, `TaskItems` table: `Id`, `Title`, `Description`, `IsCompleted`, `CreatedAt`, `IsDeleted`.
Bonus query, all completed tasks created this month: [`Return_all_completed_tasks_created_this_month_query.sql`](Return_all_completed_tasks_created_this_month_query.sql)

## 🛠 Tech Stack

`.NET 8` · `ASP.NET Core Web API` · `Entity Framework Core` · `SQL Server` · `Angular` · `Angular Material` · `RxJS`

## 🚀 Getting Started

```bash
git clone https://github.com/remondaraafat/Task-Manager.git
cd Task-Manager/Task
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=TaskManager;Trusted_Connection=True;TrustServerCertificate=True"
dotnet ef database update
dotnet run
```
