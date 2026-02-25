# Руководство для контрибьютеров

## Структура проекта и организация модулей

Проект представляет собой микросервисную архитектуру на .NET 8.0. Основные компоненты:
- Microservices: `AuthService`, `PolicyService`, `DashboardService`, `ChatService`, `PaymentService`, `PricingService`, `PolicySearchService`
- API Gateway: `AgentPortalApiGateway` (Ocelot)
- Frontend: `BlazorWasmClient`
- Orchestrator: `MicroservicesOrchestrator`

Каждый сервисorganisation:
- Основной код: `Domain/`, `Controllers/`, `Commands/`, `Queries/`
- API контракты: отдельный проект `.Api/`
- Тесты: `.Test/` (unit), `.IntegrationTest/` (integration), `.E2ETest/` (end-to-end)

## Команды сборки, тестирования и разработки

### Сборка
```bash
dotnet build
```

### Запуск
```bash
cd MicroservicesOrchestrator && dotnet run
# Приложение доступно по адресу http://localhost:5081
# Credentials: admin/admin
```

### Тестирование
```bash
dotnet test
```

### Отдельные тестовые проекты
```bash
dotnet test AuthService.Test
dotnet test PolicyService.IntegrationTest
dotnet test ChatService.E2ETest
```

## Стиль кода и правила именования

- Использовать PascalCase для классов, методов, публичных свойств
- Использовать camelCase для приватных полей и локальных переменных
- Интерфейсы начинать с префикса `I` (например, `IPolicyRepository`)
- Классы команд и запросов размещать в папках `Commands/` и `Queries/` с суффиксом `Handler`
- Domain сущности в `Domain/`, интеграционные слои в `Messaging/`
- Unit тесты: `[Fact]`, `[Theory]` с использованием xUnit
- Имена тестов: `MethodName_StateExpected_ResultDescription`

## Рекомендации по VCS: коммиты и пулл реквесты

### Сообщения коммитов
Использовать конвекцию Conventional Commits:
- `feat:` новая функциональность
- `fix:` исправление ошибок
- `chore:` обновление зависимостей, конфигураций
- `docs:` обновление документации

Примеры:
- `feat: upgrade target framework to .NET 8`
- `fix: disable orchestrator https`
- `chore: update test packages`

### Пулл реквесты
- Связывать Pull Request с соответствующим issue (если есть)
- Добавлять описание изменений
- Указывать ссылку на связанные PR типа Merge pull request #63
- Для пулл реквестов с фичами использовать заголовок в формате префикса
- Запускать тесты перед отправкой PR

## Специфичные для агентства инструкции

### Запуск с Docker
```bash
cd scripts
docker-compose up
```

### Архитектура
- Сервисы общаются через HTTP/REST и SignalR
- Используется CQRS паттерн (Commands/Queries)
- Domain Driven Design в микросервисах
- API Gateway для маршрутизации запросов