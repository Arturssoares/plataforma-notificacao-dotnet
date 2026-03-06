Esta pasta é o local esperado para as migrations do EF Core.

Comandos:
dotnet tool install --global dotnet-ef
dotnet ef migrations add Inicial -p ./src/Notification.Infraestrutura -s ./src/Notification.Api
dotnet ef database update -p ./src/Notification.Infraestrutura -s ./src/Notification.Api
