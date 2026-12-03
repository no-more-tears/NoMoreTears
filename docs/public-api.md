## Public API

Централізований опис усіх ендпоінтів нашої системи, доступних для інтеграції зовнішніх систем. На усі ендпоінти накладено глобальний rate limit, крім того є деякі, для яких вказано особливі параметри ліміту.

<div align="center">
  <h3>Happy hacking!</h3>
</div>

### Загальні відомості

- **Content-Type:** `application/json`
- **Авторизація:** `Authorization: Bearer <accessToken>`. Ендпоінти з доступом Anonymous токена не потребують.
- **Токени:** access-token живе 15 хвилин, refresh-token живе 7 днів і змінюється при кожному оновленні.
- **Формати:** ідентифікатори: UUID, дати: ISO 8601 (`2026-10-29T18:08:06+00:00`).
- **Мова відповідей:** `Accept-Language: uk` (або параметр `?culture=uk`) повертає `title` і `detail` помилок українською, без нього або для інших мов відповідь англійською. Обрана мова повертається в заголовку `Content-Language`.
- Успішна відповідь повертається зі статусом `200 OK`.
- Порушення бізнес-правил домену (наприклад, недоступна дія для поточного статусу заявки) повертається зі статусом `422 Unprocessable Content` і заголовком `Business rule violation`.

### Загальний формат відповіді при помилці

```json
{
  "type": "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
  "title": "Validation error",
  "status": 400,
  "detail": "Field 'Identifier': Email or username is required.",
  "instance": "POST /api/identity/login",
  "traceId": "00-c055f07b4facc94fa73330899dc3a9a7-d92195cff61217cf-00",
  "requestId": "0HNPM21UG6MQT:00000001"
}
```
### Endpoints

| Модуль | Документація |
|--|--|
| Identity | [Identity/Endpoints/README.md](https://github.com/no-more-tears/NoMoreTears/blob/main/src/Modules/Identity/HostSide/Endpoints/README.md) |
| Masters | [Masters/Endpoints/README.md](https://github.com/no-more-tears/NoMoreTears/blob/main/src/Modules/Masters/HostSide/Endpoints/README.md) |
| Requests | [Requests/Endpoints/README.md](https://github.com/no-more-tears/NoMoreTears/blob/main/src/Modules/Requests/HostSide/Endpoints/README.md) |
| Dispatch | [Dispatch/Endpoints/README.md](https://github.com/no-more-tears/NoMoreTears/blob/main/src/Modules/Dispatch/HostSide/Endpoints/README.md) |
| Trust | [Trust/Endpoints/README.md](https://github.com/no-more-tears/NoMoreTears/blob/main/src/Modules/Trust/HostSide/Endpoints/README.md) |
| Notification (HTTP + SignalR) | [Notification/Endpoints/README.md](https://github.com/no-more-tears/NoMoreTears/blob/main/src/Modules/Notification/HostSide/Endpoints/README.md) |

### Асинхронні операції

- Завантаження файлів (Masters, фото заявок Requests) повертає `202 Accepted` із заголовком `Location` на ресурс статусу. Результат приходить SignalR-сповіщенням.
- Строки заявок (прострочення очікування, автоматичне завершення) обробляє фоновий хост Requests, тому статус змінюється із затримкою до хвилини після строку.
- Стрічка майстра (Dispatch) будується з подій Requests і Masters, тому опублікована заявка з'являється в ній із невеликою затримкою. Наступну хвилю відкриває фоновий хост Dispatch із затримкою до 15 секунд після закінчення вікна хвилі. Майстри нової хвилі отримують SignalR-сповіщення `dispatch.feed.offered`. Стрічку варто оновлювати не частіше ніж раз на `refreshAfterSeconds` (30 секунд).
- Репутація, знімки заявок і автоматичні заходи Trust оновлюються з подій Requests, Masters і Dispatch із невеликою затримкою. Файли доказів Trust завантажуються синхронно (`POST /api/trust/evidence-files` повертає `200 OK`). Фоновий хост Trust щохвилини закриває інциденти з минулим строком апеляції, ескалює неперевірені заходи і завершує заходи з минулим строком, а щогодини перераховує застарілі репутації.
- Листи (Identity) надсилає модуль Notification асинхронно, після фіксації транзакції (transactional outbox).
- Одночасна зміна того самого ресурсу повертає `409 Conflict`: дані треба перечитати й повторити дію.