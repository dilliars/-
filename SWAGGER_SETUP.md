# Настройка и использование Swagger

## ✅ Swagger теперь настроен и работает!

### Как использовать Swagger UI

1. **Запустите приложение:**
   ```bash
   dotnet run
   ```

2. **Откройте в браузере:**
   - HTTP: http://localhost:5236
   - HTTPS: https://localhost:7027

3. **Swagger UI будет доступен по корневому адресу** (благодаря `RoutePrefix = string.Empty`)

### Возможности Swagger UI

- ✅ Просмотр всех API endpoints
- ✅ Интерактивное тестирование API
- ✅ Автоматическая документация
- ✅ JWT Bearer Authentication
- ✅ Примеры запросов и ответов

### Аутентификация через Swagger

1. Сначала зарегистрируйте пользователя через `/api/auth/register`
2. Войдите через `/api/auth/login`
3. Скопируйте полученный JWT token
4. Нажмите кнопку "Authorize" в Swagger UI
5. Введите: `Bearer YOUR_TOKEN` (или просто токен)
6. Теперь все защищённые endpoints доступны для тестирования

### Тестовые данные для регистрации

**Администратор:**
```json
{
  "email": "admin@dance.com",
  "password": "Admin123!",
  "firstName": "Admin",
  "lastName": "Admin",
  "role": "Администратор",
  "phoneNumber": "+79991234567"
}
```

**Ученик:**
```json
{
  "email": "student@dance.com",
  "password": "Student123!",
  "firstName": "Student",
  "lastName": "Test",
  "role": "Ученик",
  "phoneNumber": "+79991234568"
}
```

**Тренер:**
```json
{
  "email": "trainer@dance.com",
  "password": "Trainer123!",
  "firstName": "Trainer",
  "lastName": "Name",
  "role": "Тренер",
  "phoneNumber": "+79991234569"
}
```

### Полезные endpoints для начала

1. **Регистрация:** `POST /api/auth/register`
2. **Вход:** `POST /api/auth/login`
3. **Просмотр тарифов (публичный):** `GET /api/tariffs`
4. **Просмотр расписания (публичный):** `GET /api/scheduleitems`
5. **Просмотр танцевальных направлений (публичный):** `GET /api/dancestyles`

### Обратите внимание

- Swagger доступен только в режиме Development
- В Production рекомендуется отключить Swagger UI
- JWT токены действительны 60 минут (настраивается в `appsettings.json`)


