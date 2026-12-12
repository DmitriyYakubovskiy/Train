# OrderFlow

Учебный API для каталога товаров и резервирования остатков при создании заказа. Стек — ASP.NET Core, EF Core и PostgreSQL.

## Локальная настройка

Из папки `OrderFlow`, где находится `OrderFlow.slnx`, скопируй шаблоны для API и фабрики миграций.

```powershell
Copy-Item .\OrderFlow\appsettings.example.json .\OrderFlow\appsettings.json
Copy-Item .\OrderFlow.DataAccess\appsettings.example.json .\OrderFlow.DataAccess\appsettings.json
```

В обоих файлах укажи параметры своей локальной PostgreSQL в `ConnectionStrings:DbConnection`. Если сервер требует пароль, добавь `Password=...` в локальную строку подключения. Оба `appsettings.json` исключены из Git.

Примени существующие миграции и запусти API.

```powershell
dotnet ef database update --project .\OrderFlow.DataAccess --startup-project .\OrderFlow.DataAccess
dotnet run --project .\OrderFlow
```
