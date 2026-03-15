## Backend:
-------------
.NET Web API (.NET 6 or later)
Entity Framework Core
SQL Server: 
Swagger (API documentation)

## Frontend:
-----------

Angular version 21.2.2.
TypeScript
HTML / CSS

## Database:
-------------
SQL Server
Entity Framework Core Migrations

## Project Structure:
--------------------
TaskBoardAssignment
│
├──> TaskBoard.Api        - .NET Web API backend
│
├──> task-board-ui        - Angular frontend
│
├──> screenshots          - UI screenshots
│
└── README.md

## Backend - Architecture:
-----------------------
Controller -> Service --> Repository --> Database

## Layers:
-------
Controllers: Handle HTTP requests and responses.

Services: Contain business logic and coordinate operations.

Repositories:Handle database interaction using Entity Framework Core.

Database:SQL Server database accessed through EF Core DbContext.

## API ENDPOINTS: 
---------------
GET    /api/tasks
POST   /api/tasks
DELETE /api/tasks/{id}
PUT   

## Nuget Packages-
----------------
Microsoft.EntityFrameworkCore
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.Tools
Swashbuckle.AspNetCore (Swagger)
Microsoft.AspNetCore.OpenApi

## Running the Application
------------------------
Backend (.NET API)

--Open the TaskBoard.Api project in Visual Studio
--Update the connection string in appsettings.json if required
--Run the project

Swagger will be available at:

https://localhost:7250/swagger

## Frontend (Angular)
------------------

--Angular project created correctly
-HTTP calls to API
--Tasks displayed in table
--Create task
--Delete task
--Clean layout

 ## Running - the app
 -----------------
--Navigae to Angular folder
cd task-board-ui

--install dependencues
npm install

--Run angular application
ng serve

--open application in browser
http://localhost:4200

## Working functionalities: 
------------------------
Backend
---
GET, POST, DELETE, PUT
Angular frontend consuming the API
Logging using ILogger
Global exception handling middleware
Swagger API documentation
Clean layered architecture
Asynchronous database operations
SQL Server integration with Entity Framework Core
concurrency handling using timestap
If a concurrency conflict occurs, EF Core throws a DbUpdateConcurrencyException.
UI- Angular:
------------
- Create task
- View tasks
- Delete task
- added css for better Look

## Due to time constraints, the following improvements could be added:

Update/Edit task functionality,
Task status filtering,
Pagination for large datasets,
UI enhancements and styling improvements,
Unit tests for API services,
Authentication and authorization,
modified date- based on updates.