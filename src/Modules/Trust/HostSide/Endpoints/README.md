## Endpoints

Документація ендпоінтів модуля Trust.

Trust веде відгуки й репутацію майстрів, скарги та інциденти, санкції і тимчасові заходи автоматичних правил. Trust не змінює заявки: він бачить їх через події Requests (`RequestAcceptedEvent`, `RequestCompletedEvent`, `RequestFailedEvent`, `RequestCancelledEvent`) і зберігає власний знімок учасників і результату. Санкції та заходи застосовують інші модулі (Dispatch, Masters) за подіями Trust.

### Відгуки і репутація

- Відгук залишає клієнт завершеної заявки протягом 14 днів після завершення, один відгук на заявку. Оцінка від 1 до 5, коментар до 2000 символів.
- Якщо пара клієнт–майстер має щонайменше 3 відгуки з оцінкою 5 за 30 днів, вага всіх таких відгуків пари знижується до 0.5.
- Якщо на заявку відкрито інцидент, відгук заморожується (`Frozen`) до закриття інциденту. Відгук виключається (`Excluded`), лише якщо інцидент `SelfBoosting` або `RatingBurst` підтвердив порушення. В інших випадках відгук знову стає активним.

| Статус відгуку | Опис |
|--|--|
| `Active` | Відгук видно публічно, він впливає на репутацію |
| `Frozen` | Відгук очікує на рішення інциденту |
| `Excluded` | Відгук виключено з репутації |

```
Reputation = ((v / (v + m)) · R + (m / (v + m)) · C) / 5
```

| Позначення | Значення |
|--|--|
| `v` | кількість активних відгуків майстра з вагою більше 0 |
| `m` | 10 (апріорна кількість відгуків) |
| `R` | середня оцінка майстра; вага відгуку = вага · 0.5^(вік у днях / 180) |
| `C` | середня оцінка платформи за 90 днів; якщо відгуків немає, 3.0 |

- `completionRate` і `noShowRate` рахуються за заявками, прийнятими майстром за 90 днів. Скасування клієнтом після прийняття не враховуються.
- Репутація перераховується після кожного відгуку, результату заявки чи закриття інциденту. Фонова задача раз на годину перераховує репутації, старші за 1 добу, бо вага відгуків з часом зменшується.
- Кожен перерахунок публікує `ReputationRecalculatedEvent`.

### Інциденти

| Статус | Опис |
|--|--|
| `Open` | Інцидент відкрито, сторони подають докази |
| `InReview` | Інцидент узяв на розгляд арбітр (`arbiterId`) |
| `Decided` | Рішення ухвалено, триває строк апеляції |
| `UnderAppeal` | Сторона подала апеляцію, її розглядає PlatformAdministrator |
| `Closed` | Інцидент закрито |

| Тип | Джерело |
|--|--|
| `Complaint` | скарга клієнта або майстра на заявку |
| `RepeatedNoShows` | правило `RepeatedNoShows` |
| `MasterCancellationSeries` | правило `MasterCancellationSeries` |
| `RatingBurst`, `SelfBoosting`, `GeoAnomaly` | зарезервовано, сигналів поки немає |

- Скаргу подає учасник заявки у виконанні, завершеної або зірваної, протягом 14 днів після завершення. На заявку може бути лише один відкритий інцидент.
- Заява до 4000 символів. Докази містять до 10 файлів по 25 МіБ (`image/jpeg`, `image/png`, `image/webp`, `image/heic`, `video/mp4`, `application/pdf`).
- Якщо за 90 днів відхилено щонайменше 3 скарги учасника, його нові скарги приймаються лише з файлами і мають низький пріоритет (`priority: Low`).
- Докази приймаються 48 год після відкриття (`evidenceDeadline`). Перша реакція підтримки очікується протягом 48 год (`firstReactionDue`), рішення — протягом 7 днів (`decisionDue`). Рішення можна ухвалити лише після завершення збору доказів.
- Апеляцію подає сторона інциденту протягом 7 днів після рішення (`appealDeadline`). Якщо апеляції немає, фонова задача закриває інцидент після цього строку.
- Якщо апеляція скасовує рішення про порушення (`DecisionOverturned`), санкції цього інциденту знімаються.
- `finalOutcome` враховує рішення апеляції.

### Санкції

Санкцію накладає підтримка на сторону інциденту з підтвердженим порушенням, одну санкцію на сторону в межах інциденту.

| Крок | Майстер | Клієнт | Тривалість |
|--|--|--|--|
| 1 | `Warning` | `Warning` | без строку |
| 2 | `Restriction` | `PublicationRestriction` | 7 днів |
| 3 | `Suspension` | `PublicationBlock` | 30 днів |
| 4 | `Deverification` | `AccountBlock` | без строку |

- Крок драбини (`ladderStep`) — наступний після останньої чинної або завершеної, але не знятої санкції сторони. Нижчий крок накласти не можна. Вищий крок дозволено з обґрунтуванням, тоді `isStepSkipped` дорівнює `true`.
- Накладення і зняття публікують `SanctionImposedEvent` і `SanctionLiftedEvent`.

### Тимчасові заходи

| Правило | Кому | Умова | Наслідки | Строк |
|--|--|--|--|--|
| `RepeatedNoShows` | майстру | 2 неявки за 30 днів | `FeedSuspension`, також відкривається інцидент | 7 днів |
| `MasterCancellationSeries` | майстру | 3 відмови після прийняття за 7 днів | `Cooldown` (24 год), `WaveOneExclusion`, також відкривається інцидент | 7 днів |
| `SuspectedAutomation` | майстру | `AutomationSuspectedEvent` від Dispatch | `StepUpVerification`, `AcceptanceThrottle` | до зняття |
| `ClientAbuse` | клієнту | 3 скасування після прийняття за 30 днів | `PublicationLimit`, `PhoneConfirmation` | 30 днів |
| `SelfBoosting`, `DuplicateAccount` | майстру | зарезервовано, сигналів поки немає | `ReviewFreeze`, `ReputationExclusion` / `VerificationHold` | до зняття |

| Статус | Опис |
|--|--|
| `PendingReview` | Захід діє і очікує перегляду людиною протягом 48 год (`reviewDue`) |
| `Escalated` | Підтримка не переглянула захід вчасно, його переглядає PlatformAdministrator |
| `Confirmed` | Захід підтверджено, він діє до `expiresAt` |
| `Lifted` | Захід знято |
| `Expired` | Строк заходу минув |

- Правило не застосовується повторно, поки попередній захід того самого правила не завершився.
- Оскарження (`contest`) повертає захід на перегляд і переносить `reviewDue` на 48 год.
- Подія `TemporaryMeasureAppliedEvent` містить лише типи наслідків. Dispatch застосовує `Cooldown` до `expiresAt` заходу, а не на 24 год.
- Завершення заходу за строком не публікує подію: споживачі зважають на `expiresAt`.

### Фонові задачі

Хост `Trust.HostSide.BackgroundJobs` (`Trust:Jobs`) запускає три задачі. Кожна бере advisory lock, тому кілька екземплярів хоста безпечні.

| Задача | Інтервал | Дія |
|--|--|--|
| `IncidentClosingJob` | 1 хв | закриває інциденти з минулим строком апеляції і розморожує або виключає відгуки їхніх заявок |
| `MeasureReviewJob` | 1 хв | ескалює неперевірені заходи і завершує заходи з минулим строком |
| `ReputationRecalculationJob` | 1 год | перераховує репутації, старші за 1 добу |

Розмір пакета кожної задачі — 100 записів (`BatchSize`).

### Події, які обробляє модуль

| Подія | Модуль | Дія |
|--|--|--|
| `MasterProfileCreatedEvent` | Masters | створює репутацію майстра |
| `RequestAcceptedEvent` | Requests | зберігає знімок заявки з клієнтом і майстром |
| `RequestCompletedEvent` | Requests | позначає заявку завершеною, перераховує репутацію |
| `RequestFailedEvent` | Requests | `NoShow` і `MasterRefusal`: зберігає результат, перевіряє правила `RepeatedNoShows` і `MasterCancellationSeries` |
| `RequestCancelledEvent` | Requests | скасування після прийняття: зберігає результат, перевіряє правило `ClientAbuse` |
| `AutomationSuspectedEvent` | Dispatch | застосовує захід `SuspectedAutomation` |

### Події, які публікує модуль

| Подія | Коли |
|--|--|
| `ReputationRecalculatedEvent` | репутацію перераховано |
| `IncidentOpenedEvent` | інцидент відкрито (скарга або правило) |
| `IncidentDecidedEvent` | ухвалено рішення щодо інциденту |
| `IncidentClosedEvent` | інцидент закрито |
| `SanctionImposedEvent`, `SanctionLiftedEvent` | санкцію накладено або знято |
| `TemporaryMeasureAppliedEvent`, `TemporaryMeasureLiftedEvent` | захід застосовано або знято |

Notification надсилає сповіщення `trust.incident.opened`, `trust.incident.decided`, `trust.sanction.imposed` і `trust.measure.applied`.

## 1. Відгуки і репутація

### 1.1 POST /api/trust/reviews

**Доступ:** Client

Залишає відгук на завершену заявку.

#### Body

```json
{
  "requestId": "019a7a10-5f3e-7c11-9d2a-3b7e2f4c8a01",
  "rating": 5,
  "comment": "Швидко і акуратно."
}
```

#### Response

```json
{
  "id": "019a8c30-2b1a-7d4e-8f1b-0c9d2e3f4a10",
  "requestId": "019a7a10-5f3e-7c11-9d2a-3b7e2f4c8a01",
  "clientId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e01",
  "masterId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e02",
  "rating": 5,
  "comment": "Швидко і акуратно.",
  "status": "Active",
  "weight": 1,
  "countsTowardReputation": true,
  "createdAt": "2026-12-03T16:00:00+00:00"
}
```

### 1.2 GET /api/trust/reviews/me

**Доступ:** Client

Сторінка відгуків поточного клієнта, спершу найновіші. Елементи у форматі [1.1](#11-post-apitrustreviews).

#### Query-параметри

| Параметр | Тип | Обов'язковий | Опис |
|--|--|--|--|
| `pageNumber` | int | ні | Номер сторінки, від 1 (за замовчуванням 1) |
| `pageSize` | int | ні | Розмір сторінки, 1–100 (за замовчуванням 20) |

### 1.3 GET /api/trust/masters/{masterId}/profile

**Доступ:** Client, Master, PlatformSupport, PlatformAdministrator

Публічні показники довіри майстра. `reputation` від 0 до 1, `verifiedReviews` — кількість відгуків, що впливають на репутацію. Якщо Trust не знає майстра, ендпоінт повертає `404`.

#### Response

```json
{
  "masterId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e02",
  "reputation": 0.82,
  "verifiedReviews": 12,
  "averageRating": 4.6,
  "completionRate": 0.95,
  "noShowRate": 0.02,
  "completedRequests": 48,
  "memberSince": "2026-03-01T09:00:00+00:00",
  "calculatedAt": "2026-12-03T16:00:00+00:00"
}
```

### 1.4 GET /api/trust/masters/{masterId}/reviews

**Доступ:** Client, Master, PlatformSupport, PlatformAdministrator

Сторінка активних відгуків майстра без даних клієнта, спершу найновіші. Query-параметри як у [1.2](#12-get-apitrustreviewsme).

#### Response

```json
{
  "items": [
    {
      "id": "019a8c30-2b1a-7d4e-8f1b-0c9d2e3f4a10",
      "rating": 5,
      "comment": "Швидко і акуратно.",
      "createdAt": "2026-12-03T16:00:00+00:00"
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 1,
  "totalPages": 1,
  "hasNextPage": false
}
```

## 2. Скарги та інциденти

### 2.1 POST /api/trust/evidence-files

**Доступ:** Client, Master

Завантажує файл доказу (`multipart/form-data`, поле `file`, до 25 МіБ). Тип файлу перевіряється за вмістом. Отриманий `id` передається у `fileIds` скарги або доказів. Файл можна прикріпити один раз і лише власником.

#### Response

```json
{
  "id": "019a8c31-0a1b-7c2d-8e3f-4a5b6c7d8e01",
  "contentType": "image/jpeg",
  "sizeInBytes": 845120,
  "incidentId": null,
  "uploadedAt": "2026-12-03T16:05:00+00:00"
}
```

### 2.2 POST /api/trust/complaints

**Доступ:** Client, Master

Подає скаргу на заявку і відкриває інцидент `Complaint`. Скаржник — поточний користувач, суб'єкт — інший учасник заявки. Відповідь `201 Created` з адресою [2.4](#24-get-apitrustincidentsincidentid).

#### Body

```json
{
  "requestId": "019a7a10-5f3e-7c11-9d2a-3b7e2f4c8a01",
  "statement": "Майстер не прийшов у погоджений час.",
  "fileIds": [ "019a8c31-0a1b-7c2d-8e3f-4a5b6c7d8e01" ]
}
```

#### Response

```json
{
  "id": "019a8c32-3c4d-7e5f-8a6b-7c8d9e0f1a01",
  "kind": "Complaint",
  "requestId": "019a7a10-5f3e-7c11-9d2a-3b7e2f4c8a01",
  "subject": { "role": "Master", "userId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e02" },
  "complainant": { "role": "Client", "userId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e01" },
  "priority": "Normal",
  "summary": "Майстер не прийшов у погоджений час.",
  "status": "Open",
  "openedAt": "2026-12-03T16:10:00+00:00",
  "evidenceDeadline": "2026-12-05T16:10:00+00:00",
  "firstReactionDue": "2026-12-05T16:10:00+00:00",
  "decisionDue": "2026-12-10T16:10:00+00:00",
  "isFirstReactionOverdue": false,
  "isDecisionOverdue": false,
  "arbiterId": null,
  "takenIntoReviewAt": null,
  "decision": null,
  "appealDeadline": null,
  "appeal": null,
  "appealDecision": null,
  "finalOutcome": null,
  "closedAt": null,
  "evidence": [
    {
      "id": "019a8c32-3c4d-7e5f-8a6b-7c8d9e0f1a02",
      "submittedBy": { "role": "Client", "userId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e01" },
      "statement": "Майстер не прийшов у погоджений час.",
      "files": [ { "index": 0, "contentType": "image/jpeg", "sizeInBytes": 845120 } ],
      "submittedAt": "2026-12-03T16:10:00+00:00"
    }
  ],
  "auditTrail": [
    {
      "id": "019a8c32-3c4d-7e5f-8a6b-7c8d9e0f1a03",
      "action": "IncidentOpened",
      "actor": { "role": "Client", "userId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e01" },
      "details": null,
      "occurredAt": "2026-12-03T16:10:00+00:00"
    }
  ]
}
```

### 2.3 GET /api/trust/incidents

**Доступ:** Client, Master

Сторінка інцидентів, де поточний користувач є суб'єктом або скаржником, спершу найновіші. Query-параметри як у [1.2](#12-get-apitrustreviewsme).

#### Response

```json
{
  "items": [
    {
      "id": "019a8c32-3c4d-7e5f-8a6b-7c8d9e0f1a01",
      "kind": "Complaint",
      "requestId": "019a7a10-5f3e-7c11-9d2a-3b7e2f4c8a01",
      "subject": { "role": "Master", "userId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e02" },
      "complainant": { "role": "Client", "userId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e01" },
      "priority": "Normal",
      "status": "Open",
      "openedAt": "2026-12-03T16:10:00+00:00",
      "decisionDue": "2026-12-10T16:10:00+00:00",
      "isFirstReactionOverdue": false,
      "isDecisionOverdue": false,
      "finalOutcome": null
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 1,
  "totalPages": 1,
  "hasNextPage": false
}
```

### 2.4 GET /api/trust/incidents/{incidentId}

**Доступ:** Client, Master

Інцидент у форматі [2.2](#22-post-apitrustcomplaints). Сторона бачить лише власні докази. Якщо користувач не є стороною інциденту, ендпоінт повертає `404`.

### 2.5 POST /api/trust/incidents/{incidentId}/evidence

**Доступ:** Client, Master

Додає пояснення і файли сторони до `evidenceDeadline`. Відповідь у форматі [2.2](#22-post-apitrustcomplaints).

#### Body

```json
{
  "statement": "Я попередив клієнта про затримку телефоном.",
  "fileIds": []
}
```

### 2.6 POST /api/trust/incidents/{incidentId}/appeal

**Доступ:** Client, Master

Подає апеляцію на рішення до `appealDeadline`. Відповідь у форматі [2.2](#22-post-apitrustcomplaints).

#### Body

```json
{
  "statement": "Рішення не врахувало мої докази."
}
```

## 3. Заходи і санкції користувача

### 3.1 GET /api/trust/measures

**Доступ:** Client, Master

Сторінка тимчасових заходів поточного користувача, спершу найновіші. Query-параметри як у [1.2](#12-get-apitrustreviewsme). Елементи у форматі [4.10](#410-get-apitrustsupportmeasuresmeasureid).

### 3.2 POST /api/trust/measures/{measureId}/contest

**Доступ:** Client, Master

Оскаржує захід, застосований до поточного користувача. Пояснення до 1000 символів. Відповідь у форматі [4.10](#410-get-apitrustsupportmeasuresmeasureid).

#### Body

```json
{
  "statement": "Відмови були через хворобу, довідку додам у підтримку."
}
```

### 3.3 GET /api/trust/sanctions

**Доступ:** Client, Master

Сторінка санкцій поточного користувача, спершу найновіші. Query-параметри як у [1.2](#12-get-apitrustreviewsme). Елементи у форматі [4.6](#46-post-apitrustsupportincidentsincidentidsanctions).

## 4. Підтримка

### 4.1 GET /api/trust/support/incidents

**Доступ:** PlatformSupport, PlatformAdministrator

Черга інцидентів: спершу звичайний пріоритет, далі за `decisionDue`. Елементи у форматі [2.3](#23-get-apitrustincidents).

#### Query-параметри

| Параметр | Тип | Обов'язковий | Опис |
|--|--|--|--|
| `status` | string | ні | `Open`, `InReview`, `Decided`, `UnderAppeal`, `Closed` |
| `kind` | string | ні | Тип інциденту |
| `participantId` | uuid | ні | Інциденти, де користувач є суб'єктом або скаржником |
| `requestId` | uuid | ні | Інциденти заявки |
| `pageNumber` | int | ні | Номер сторінки, від 1 (за замовчуванням 1) |
| `pageSize` | int | ні | Розмір сторінки, 1–100 (за замовчуванням 20) |

### 4.2 GET /api/trust/support/incidents/{incidentId}

**Доступ:** PlatformSupport, PlatformAdministrator

Справа інциденту: інцидент з усіма доказами (формат [2.2](#22-post-apitrustcomplaints)), чинні заходи і санкції сторін.

#### Response

```json
{
  "incident": { "id": "019a8c32-3c4d-7e5f-8a6b-7c8d9e0f1a01", "kind": "Complaint", "status": "InReview" },
  "activeMeasures": [],
  "sanctions": []
}
```

### 4.3 POST /api/trust/support/incidents/{incidentId}/take

**Доступ:** PlatformSupport, PlatformAdministrator

Бере відкритий інцидент на розгляд. Поточний користувач стає арбітром. Відповідь у форматі [2.2](#22-post-apitrustcomplaints).

### 4.4 POST /api/trust/support/incidents/{incidentId}/decision

**Доступ:** PlatformSupport, PlatformAdministrator

Ухвалює рішення щодо інциденту на розгляді після `evidenceDeadline` і публікує `IncidentDecidedEvent`. Відгуки заявки лишаються замороженими до закриття інциденту. Відповідь у форматі [2.2](#22-post-apitrustcomplaints).

#### Body

```json
{
  "outcome": "ViolationConfirmed",
  "justification": "Неявку підтверджено перепискою і фото."
}
```

`outcome`: `ViolationConfirmed` або `ViolationNotConfirmed`.

### 4.5 POST /api/trust/support/incidents/{incidentId}/appeal-decision

**Доступ:** PlatformAdministrator

Ухвалює рішення щодо апеляції, закриває інцидент і розморожує або виключає відгуки заявки. `DecisionOverturned` змінює результат і знімає санкції інциденту. Відповідь у форматі [2.2](#22-post-apitrustcomplaints).

#### Body

```json
{
  "outcome": "DecisionUpheld",
  "justification": "Нових обставин не наведено."
}
```

`outcome`: `DecisionUpheld` або `DecisionOverturned`.

### 4.6 POST /api/trust/support/incidents/{incidentId}/sanctions

**Доступ:** PlatformSupport, PlatformAdministrator

Накладає санкцію на сторону інциденту з підтвердженим порушенням.

#### Body

```json
{
  "subjectRole": "Master",
  "step": 2,
  "justification": "Друга підтверджена неявка за місяць."
}
```

#### Response

```json
{
  "id": "019a8c40-5e6f-7a8b-9c0d-1e2f3a4b5c01",
  "incidentId": "019a8c32-3c4d-7e5f-8a6b-7c8d9e0f1a01",
  "subject": { "role": "Master", "userId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e02" },
  "step": 2,
  "ladderStep": 2,
  "isStepSkipped": false,
  "kind": "Restriction",
  "justification": "Друга підтверджена неявка за місяць.",
  "arbiterId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e09",
  "imposedAt": "2026-12-06T10:00:00+00:00",
  "expiresAt": "2026-12-13T10:00:00+00:00",
  "liftedAt": null,
  "isActive": true,
  "auditTrail": [
    {
      "id": "019a8c40-5e6f-7a8b-9c0d-1e2f3a4b5c02",
      "action": "SanctionImposed",
      "actor": { "role": "PlatformSupport", "userId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e09" },
      "details": "Друга підтверджена неявка за місяць.",
      "occurredAt": "2026-12-06T10:00:00+00:00"
    }
  ]
}
```

### 4.7 GET /api/trust/support/incidents/{incidentId}/evidence/{evidenceId}/files/{fileIndex}

**Доступ:** PlatformSupport, PlatformAdministrator

Повертає вміст файлу доказу з його `Content-Type`.

### 4.8 GET /api/trust/support/sanctions

**Доступ:** PlatformSupport, PlatformAdministrator

Сторінка санкцій, спершу найновіші. Елементи у форматі [4.6](#46-post-apitrustsupportincidentsincidentidsanctions).

#### Query-параметри

| Параметр | Тип | Обов'язковий | Опис |
|--|--|--|--|
| `subjectId` | uuid | ні | Санкції користувача |
| `isActive` | bool | ні | Лише чинні або лише нечинні санкції |
| `pageNumber` | int | ні | Номер сторінки, від 1 (за замовчуванням 1) |
| `pageSize` | int | ні | Розмір сторінки, 1–100 (за замовчуванням 20) |

### 4.9 POST /api/trust/support/sanctions/{sanctionId}/lift

**Доступ:** PlatformSupport, PlatformAdministrator

Знімає чинну санкцію з обґрунтуванням і публікує `SanctionLiftedEvent`. Відповідь у форматі [4.6](#46-post-apitrustsupportincidentsincidentidsanctions).

#### Body

```json
{
  "justification": "Санкцію накладено помилково."
}
```

### 4.10 GET /api/trust/support/measures/{measureId}

**Доступ:** PlatformSupport, PlatformAdministrator

Тимчасовий захід з журналом дій. `duration` наслідку має формат `d.hh:mm:ss`, `null` означає дію до кінця заходу.

#### Response

```json
{
  "id": "019a8c50-7a8b-7c9d-8e0f-1a2b3c4d5e01",
  "rule": "MasterCancellationSeries",
  "reasonCode": "MasterCancellationSeries",
  "subject": { "role": "Master", "userId": "019a6f00-1a2b-7c3d-8e4f-5a6b7c8d9e02" },
  "requestId": "019a7a10-5f3e-7c11-9d2a-3b7e2f4c8a01",
  "incidentId": "019a8c50-7a8b-7c9d-8e0f-1a2b3c4d5e02",
  "explanation": "Три відмови після прийняття за 7 днів.",
  "effects": [
    { "kind": "Cooldown", "duration": "1.00:00:00" },
    { "kind": "WaveOneExclusion", "duration": null }
  ],
  "startsAt": "2026-12-03T17:00:00+00:00",
  "expiresAt": "2026-12-10T17:00:00+00:00",
  "reviewDue": "2026-12-05T17:00:00+00:00",
  "isReviewOverdue": false,
  "status": "PendingReview",
  "isActive": true,
  "contest": null,
  "reviewer": null,
  "reviewJustification": null,
  "endedAt": null,
  "auditTrail": [
    {
      "id": "019a8c50-7a8b-7c9d-8e0f-1a2b3c4d5e03",
      "action": "MeasureApplied",
      "actor": { "role": "System", "userId": null },
      "details": null,
      "occurredAt": "2026-12-03T17:00:00+00:00"
    }
  ]
}
```

### 4.11 GET /api/trust/support/measures

**Доступ:** PlatformSupport, PlatformAdministrator

Сторінка заходів, спершу ті, що найраніше потребують перегляду. Елементи у форматі [4.10](#410-get-apitrustsupportmeasuresmeasureid).

#### Query-параметри

| Параметр | Тип | Обов'язковий | Опис |
|--|--|--|--|
| `status` | string | ні | `PendingReview`, `Escalated`, `Confirmed`, `Lifted`, `Expired` |
| `rule` | string | ні | Автоматичне правило |
| `subjectId` | uuid | ні | Заходи користувача |
| `pageNumber` | int | ні | Номер сторінки, від 1 (за замовчуванням 1) |
| `pageSize` | int | ні | Розмір сторінки, 1–100 (за замовчуванням 20) |

### 4.12 POST /api/trust/support/measures/{measureId}/confirm

**Доступ:** PlatformSupport, PlatformAdministrator

Підтверджує захід після перегляду. Ескальований захід підтверджує лише PlatformAdministrator. Body як у [4.9](#49-post-apitrustsupportsanctionssanctionidlift). Відповідь у форматі [4.10](#410-get-apitrustsupportmeasuresmeasureid).

### 4.13 POST /api/trust/support/measures/{measureId}/lift

**Доступ:** PlatformSupport, PlatformAdministrator

Знімає захід і публікує `TemporaryMeasureLiftedEvent`. Ескальований захід знімає лише PlatformAdministrator. Body як у [4.9](#49-post-apitrustsupportsanctionssanctionidlift). Відповідь у форматі [4.10](#410-get-apitrustsupportmeasuresmeasureid).