ASP.NET Core GET API - Sample Project
=====================================

Requirements:
- .NET 8 SDK
- Visual Studio 2022 or VS Code

Run:
1. Extract the ZIP.
2. Open a terminal in the project folder.
3. Run: dotnet restore
4. Run: dotnet run
5. Open the URL printed in the terminal and add /api/students

Endpoint:
GET /api/students

Sample response:
[
  { "id": 1, "name": "Haider" },
  { "id": 2, "name": "Ali" },
  { "id": 3, "name": "Ahmed" }
]

Swagger is enabled in Development mode. Visit /swagger when the app is running.
