# SmartTaskManager

Console task manager with clean layers:
- `Application` - use cases and DTO mapping
- `Domain` - entities, enums, repository contracts
- `Infrastructure` - JSON persistence
- `CLI` - interactive menu

## Features
- Create, list, update, delete tasks
- Tasks are stored in `tasks.json`
- Structured logging via Serilog
- Basic unit tests for `TaskService`

## Requirements
- .NET SDK 10.0+

## Run
```powershell
dotnet restore .\SmartTaskManager.csproj
dotnet run --project .\SmartTaskManager.csproj
```

## Logging
Serilog is configured in `Program.cs`:
- Console sink
- Rolling file sink: `logs/smarttaskmanager-YYYYMMDD.log`

## Tests
Run tests:
```powershell
dotnet test .\tests\SmartTaskManager.Tests\SmartTaskManager.Tests.csproj
```

Included tests (5):
- create task assigns id/createdAt
- get by id returns null for missing task
- update throws for empty id
- update preserves createdAt when not provided
- delete removes task

## Error Handling
`try/catch` is implemented at two levels:
- CLI command execution (`Program.cs`) with user-safe messages + logging
- service/repository layers with contextual exceptions (`InvalidOperationException`)
