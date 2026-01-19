# Valetax Test API

REST API для управления древовидными структурами + журнал исключений.

## Стек

- ASP.NET Core 8
- Entity Framework Core
- PostgreSQL
- JWT Auth

## Запуск

```bash
# БД (через docker-compose)
docker-compose up -d

# Приложение
dotnet restore
dotnet run
```

Swagger: https://localhost:5001/swagger

Миграции применятся автоматом при старте.

## API

### Auth
`POST /api.user.partner.rememberMe?code=test-code-123` - получить JWT token

Тестовый код: `test-code-123`

### Tree
- `POST /api.user.tree.get?treeName={name}` - получить дерево (создастся если нет)
- `POST /api.user.tree.node.create` - создать узел
- `POST /api.user.tree.node.delete` - удалить узел (ошибка если есть дети)
- `POST /api.user.tree.node.rename` - переименовать

### Journal
- `POST /api.user.journal.getRange` - список исключений (пагинация + фильтры)
- `POST /api.user.journal.getSingle` - детали исключения

Детали в Swagger.

## Exception Handling

**SecureException** - ошибки бизнес-логики:
```json
{
  "type": "Secure",
  "id": "638136064526554554",
  "data": { "message": "You have to delete all children nodes first" }
}
```

**Остальные** - Internal server error:
```json
{
  "type": "Exception",  
  "id": "638136064187111634",
  "data": { "message": "Internal server error ID = 638136064187111634" }
}
```

Всё логируется в БД с query/body параметрами и стеком.

## Структура

```
Controllers/ - API endpoints
Data/ - DbContext
DTOs/ - Response/request models  
Models/ - Database entities
Middleware/ - Exception handling
Exceptions/ - SecureException
```
