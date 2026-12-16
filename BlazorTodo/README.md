# Blazor Todo List — Трек 2

Учебный список задач на Blazor Web App с интерактивным серверным режимом, ASP.NET Core Identity, Entity Framework Core, SQLite и Bootstrap.

## Запуск

Из корня репозитория (нужен .NET 10 SDK):

```bash
dotnet restore BlazorTodo
dotnet run --project BlazorTodo
```

Открыть локальный адрес из строки `Now listening on` (по умолчанию http://localhost:5233). Нажать «Регистрация», создать тестовую учётную запись с любым корректным форматом email и паролем из 6 и более символов, включая цифру, заглавную, строчную букву и специальный символ. Затем создать задачу. Почтовый сервис для локального курса не подключён, подтверждение email отключено; это не публичное production-приложение. Не использовать реальные или повторно используемые пароли для демонстрации.

## Демонстрация

1. Зарегистрировать пользователя, открыть «Мои задачи».
2. Нажать «Новая задача»; попытка сохранить пустую форму показывает сообщения валидации.
3. Ввести заголовок, описание и дату окончания (необязательно), сохранить.
4. Изменить задачу, поставить отметку выполнения, применить фильтр и удалить.
5. Перезагрузить страницу или перезапустить приложение: задачи сохраняются в `App_Data/tasks.db`. Этот файл создаётся автоматически и не входит в Git.
6. Открыть другое окно браузера в приватном режиме, создать второго пользователя: доступны только его задачи.

## Структура

- `Models/TaskItem.cs` — Id, Title, Description, CreatedDate, FinishDate, IsDone, OwnerId; DataAnnotations.
- `Data/ApplicationDbContext.cs` — EF Core, `DbSet<TaskItem>`, связь задачи с пользователем.
- `Services/IDataService.cs` — интерфейс асинхронных операций. `MemoryDataService` — вариант хранения в памяти (лекция 3), `SqliteDataService` — реальная база (лекция 4). Для переключения на память: `dotnet run --project BlazorTodo -- --UseMemoryData=true`. В этом режиме задачи исчезают при остановке приложения, аккаунты остаются в SQLite.
- `Components/Pages/Home.razor` — карточки задач Bootstrap, фильтр, отметка выполнения и удаление.
- `Components/Pages/TaskForm.razor` — отдельная форма создания/редактирования с InputText, InputTextArea, InputDate, EditForm, ValidationMessage.
- `Components/Account` — стандартные компоненты шаблона ASP.NET Core Identity; `Program.cs` настраивает DI, авторизацию, БД.

## Материалы курса

[Blazor Todo List — видеолекции](https://disk.yandex.ru/d/ltWB1Ow11jaKqg). Проект использует .NET 10 и SQLite с EF Core для локального запуска; в примерах лекций используется .NET 8, местами MS SQL Server/LocalDB.
