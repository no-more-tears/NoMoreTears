## Endpoints

Документація ендпоінтів модуля Dispatch.

Dispatch будує стрічку майстра: обирає кандидатів для опублікованої заявки, рахує їхній бал і пропонує заявку хвилями. Заявку приймає модуль Requests ([`POST /api/requests/jobs/{requestId}/accept`](../../../Requests/HostSide/Endpoints/README.md#25-post-apirequestsjobsrequestidaccept)). Dispatch дізнається про прийняття з події `RequestAcceptedEvent`, закриває розподіл і враховує заявку в навантаженні майстра.

### Розподіл

Кожна публікація заявки (`RequestPublishedEvent`) і кожне продовження (`RequestPublicationExtendedEvent`) створюють новий розподіл. Попередній відкритий розподіл тієї самої заявки знімається.

| Статус | Опис |
|--|--|
| `Open` | Заявку пропонують кандидатам поточної хвилі до `acceptanceDeadline` |
| `Accepted` | Заявку прийняв майстер (`acceptedMasterId`, `expectedArrivalAt`) |
| `Withdrawn` | Заявку знято зі стрічки: строк сплив, клієнт скасував заявку або її опублікували знову |

Розподіл фіксує версію параметрів (`policyId`), за якою його сплановано. Пізніші зміни параметрів на нього не впливають.

### Кандидати

Кандидатом є майстер, який зараз:

- верифікований, має верифіковану зону обслуговування і доступ до стрічки (дані Masters, `MasterAccessUpdatedEvent`);
- має верифіковану категорію заявки, а адреса заявки входить у його зону (коло або полігон);
- доступний, працює за графіком і не призупинений;
- може взяти заявку: має менше активних заявок, ніж дозволяє ліміт, не перебуває на охолодженні після відмови, не обмежений частотою прийняття і не очікує на додаткову перевірку.

### Бал і пояснення

```
Score = (wRep·Rep + wProx·Prox + wRel·Rel + wFair·Fair) · (1 − penalty) + bonus
```

| Фактор | Формула | Вага за замовчуванням |
|--|--|--|
| `Reputation` | репутація з Trust (`ReputationRecalculatedEvent`), від 0 до 1 | 0.35 |
| `Proximity` | `max(0, 1 − відстань / радіус зони)` | 0.25 |
| `Reliability` | частка завершених заявок · (1 − частка неявок) за 90 днів | 0.25 |
| `Fairness` | `1 − min(1, прийнято за 7 днів / медіана когорти)` | 0.15 |

- `penalty`: штраф 0.20 для майстра з обмеженням Trust (санкція `Restriction`).
- `bonus`: бонус 0.10 кандидатам першої хвилі повторної публікації після зриву (`publicationNumber > 1`).

Майстер бачить лише власний бал: значення, вагу і внесок кожного фактора. Дані інших кандидатів йому недоступні.

### Хвилі

| Хвиля | Кому | Тривалість за замовчуванням |
|--|--|--|
| 1 | 20 % найкращих кандидатів, але щонайменше 5 | 10 хв |
| 2 | 50 % найкращих кандидатів | 20 хв |
| 3 | усі кандидати | до `acceptanceDeadline` |

- Кожна хвиля додає наступних за балом кандидатів. Ті, кому заявку вже запропонували, її не втрачають.
- 15 % місць кожної хвилі зарезервовано для новачків (менше ніж 10 завершених заявок).
- Майстри із заходом `WaveOneExclusion` або з обмеженням не потрапляють у першу хвилю.
- Кожне відкриття хвилі публікує `RequestOfferedEvent`. Notification надсилає кожному майстру хвилі сповіщення `dispatch.feed.offered`.

### Заходи і ліміти

| Захід | Джерело | Вплив |
|--|--|--|
| `Restriction` | санкція Trust `Restriction` | штраф до балу, немає першої хвилі |
| `WaveOneExclusion` | тимчасовий захід Trust | немає першої хвилі |
| `Cooldown` | тимчасовий захід Trust | нових заявок немає до кінця заходу |
| `AcceptanceThrottle` | тимчасовий захід Trust | наступна заявка не раніше ніж через 10 хв після останнього прийняття |
| `StepUpVerification` | тимчасовий захід Trust | нових заявок немає до зняття заходу |

- Ліміт активних заявок за замовчуванням дорівнює 3. Відмова від заявки (`RequestFailedEvent` з `MasterRefusal`) запускає охолодження на 30 хв.
- Якщо медіана часу реакції останніх 5 прийнять менша за 2 с, Dispatch вимагає додаткову перевірку і публікує `AutomationSuspectedEvent`. Час реакції рахується від моменту, коли заявку запропонували майстру. До підтвердження підтримкою ([2.4](#24-post-apidispatchsupportmastersmasteridconfirm-step-up)) майстер не отримує нових заявок.
- Ліміти Dispatch визначають, хто потрапляє в стрічку. Саме прийняття перевіряє Requests за своїми правилами. Параметр `acceptanceAttemptsPerMinute` зберігається у версії параметрів, але Dispatch його не застосовує.

### Фонові задачі

Хост `Dispatch.HostSide.BackgroundJobs` кожні 15 с (`Dispatch:Jobs`) відкриває наступну хвилю розподілів, вікно поточної хвилі яких минуло. Задача бере advisory lock, тому кілька екземплярів хоста безпечні.

### Події, які обробляє модуль

| Подія | Модуль | Дія |
|--|--|--|
| `MasterAccessUpdatedEvent` | Masters | оновлює категорії, зону, графік, доступність і призупинення майстра |
| `RequestPublishedEvent`, `RequestPublicationExtendedEvent` | Requests | планує розподіл |
| `RequestExpiredEvent` | Requests | знімає розподіл |
| `RequestCancelledEvent` | Requests | знімає розподіл або звільняє місце майстра, якщо заявку скасовано після прийняття |
| `RequestAcceptedEvent` | Requests | закриває розподіл і додає заявку до активних заявок майстра |
| `RequestCompletedEvent`, `RequestFailedEvent` | Requests | звільняє місце майстра і враховує результат у надійності |
| `ReputationRecalculatedEvent` | Trust | оновлює репутацію |
| `SanctionImposedEvent`, `SanctionLiftedEvent` | Trust | застосовує або знімає `Restriction` |
| `TemporaryMeasureAppliedEvent`, `TemporaryMeasureLiftedEvent` | Trust | застосовує або знімає заходи з таблиці вище |

## 1. Стрічка майстра

### 1.1 GET /api/dispatch/feed

**Доступ:** Master

Заявки, запропоновані поточному майстру, спершу з найвищим балом. Майстер бачить заявку, поки вона відповідає його категоріям, зоні та графіку. Якщо майстер зараз не отримує заявок (`isReceivingRequests`) або не може взяти нову (`canTakeOn`), список порожній, а `status` пояснює причину. Клієнт оновлює стрічку не частіше ніж раз на `refreshAfterSeconds`.

#### Response

```json
{
  "status": {
    "isReceivingRequests": true,
    "canTakeOn": true,
    "activeRequests": 1,
    "activeRequestsLimit": 3,
    "cooldownUntil": null,
    "nextAcceptanceAllowedAt": null,
    "isStepUpRequired": false,
    "isExcludedFromWaveOne": false,
    "isRestricted": false
  },
  "items": [
    {
      "requestId": "019a7a10-5f3e-7c11-9d2a-3b7e2f4c8a01",
      "distributionId": "019a7a10-6a02-7d4e-8f1b-0c9d2e3f4a55",
      "categoryId": "01a188c6-ef8c-7f93-b4f5-66d07a531083",
      "publicationNumber": 1,
      "isRepublication": false,
      "wave": 1,
      "offeredAt": "2026-12-03T14:10:00+00:00",
      "acceptanceDeadline": "2026-12-04T14:10:00+00:00",
      "score": {
        "total": 0.7425,
        "weightedSum": 0.7425,
        "penalty": 0,
        "bonus": 0,
        "factors": [
          { "name": "Reputation", "value": 0.9, "weight": 0.35, "contribution": 0.315 },
          { "name": "Proximity", "value": 0.65, "weight": 0.25, "contribution": 0.1625 },
          { "name": "Reliability", "value": 0.86, "weight": 0.25, "contribution": 0.215 },
          { "name": "Fairness", "value": 0.333, "weight": 0.15, "contribution": 0.05 }
        ]
      }
    }
  ],
  "refreshAfterSeconds": 30
}
```

### 1.2 GET /api/dispatch/feed/{requestId}

**Доступ:** Master

Одна заявка стрічки з поясненням балу у форматі елемента `items` з [1.1](#11-get-apidispatchfeed). Якщо заявку не запропоновано майстру, розподіл закрито або строк сплив, ендпоінт повертає `404`.

### 1.3 GET /api/dispatch/me

**Доступ:** Master

Стан поточного майстра в Dispatch: показники для балу, активні заявки, заходи і медіана часу реакції. Якщо Dispatch ще не отримав даних про майстра, ендпоінт повертає `404`.

#### Response

```json
{
  "masterId": "0b8f3c2e-6a1d-4e0f-8c7b-5d2a9e1f3b44",
  "status": {
    "isReceivingRequests": true,
    "canTakeOn": true,
    "activeRequests": 1,
    "activeRequestsLimit": 3,
    "cooldownUntil": null,
    "nextAcceptanceAllowedAt": null,
    "isStepUpRequired": false,
    "isExcludedFromWaveOne": false,
    "isRestricted": false
  },
  "performance": {
    "reputation": 0.9,
    "completionRate": 0.9,
    "noShowRate": 0.05,
    "reliability": 0.855,
    "completedRequests": 42,
    "acceptedLastWeek": 4
  },
  "categoryIds": ["01a188c6-ef8c-7f93-b4f5-66d07a531083"],
  "isAvailable": true,
  "suspendedUntil": null,
  "activeAssignments": [
    { "requestId": "019a7a0f-1b2c-7a3d-9e4f-5a6b7c8d9e01", "acceptedAt": "2026-12-03T09:30:00+00:00" }
  ],
  "measures": [
    {
      "id": "019a7a01-2c3d-7e4f-8a9b-0c1d2e3f4a5b",
      "kind": "WaveOneExclusion",
      "startsAt": "2026-12-01T00:00:00+00:00",
      "endsAt": "2026-12-08T00:00:00+00:00",
      "liftedAt": null,
      "isActive": true
    }
  ],
  "medianReactionTimeInSeconds": 41.5,
  "automationSuspectedAt": null,
  "accessSnapshotAt": "2026-12-01T08:00:00+00:00",
  "createdAt": "2026-11-20T10:00:00+00:00",
  "lastUpdatedAt": "2026-12-03T09:30:00+00:00"
}
```

## 2. Підтримка

### 2.1 GET /api/dispatch/support/distributions

**Доступ:** PlatformSupport, PlatformAdministrator

Сторінка розподілів, спершу найновіші.

#### Query-параметри

| Параметр | Тип | Обов'язковий | Опис |
|--|--|--|--|
| `requestId` | uuid | ні | Розподіли заявки |
| `masterId` | uuid | ні | Розподіли, у яких майстер є кандидатом |
| `status` | string | ні | Фільтр за статусом: `Open`, `Accepted`, `Withdrawn` |
| `pageNumber` | int | ні | Номер сторінки, від 1 (за замовчуванням 1) |
| `pageSize` | int | ні | Розмір сторінки, 1–100 (за замовчуванням 20) |

#### Response

```json
{
  "items": [
    {
      "id": "019a7a10-6a02-7d4e-8f1b-0c9d2e3f4a55",
      "requestId": "019a7a10-5f3e-7c11-9d2a-3b7e2f4c8a01",
      "publicationNumber": 1,
      "categoryId": "01a188c6-ef8c-7f93-b4f5-66d07a531083",
      "status": "Open",
      "currentWave": 2,
      "candidatesCount": 14,
      "acceptanceDeadline": "2026-12-04T14:10:00+00:00",
      "acceptedMasterId": null,
      "createdAt": "2026-12-03T14:10:00+00:00",
      "lastUpdatedAt": "2026-12-03T14:20:00+00:00"
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 1,
  "totalPages": 1,
  "hasNextPage": false
}
```

### 2.2 GET /api/dispatch/support/distributions/{distributionId}

**Доступ:** PlatformSupport, PlatformAdministrator

Розподіл з усіма кандидатами, їхніми хвилями і балами. Так арбітр може пояснити, чому заявку запропонували саме цим майстрам.

#### Response

```json
{
  "id": "019a7a10-6a02-7d4e-8f1b-0c9d2e3f4a55",
  "requestId": "019a7a10-5f3e-7c11-9d2a-3b7e2f4c8a01",
  "publicationNumber": 1,
  "isRepublication": false,
  "categoryId": "01a188c6-ef8c-7f93-b4f5-66d07a531083",
  "location": { "latitude": 50.4501, "longitude": 30.5234 },
  "policyId": "6f1b2c3d-4e5f-4a6b-8c7d-9e0f1a2b3c4d",
  "status": "Open",
  "currentWave": 2,
  "waveOpenedAt": "2026-12-03T14:20:00+00:00",
  "nextWaveAt": "2026-12-03T14:40:00+00:00",
  "acceptanceDeadline": "2026-12-04T14:10:00+00:00",
  "acceptedMasterId": null,
  "acceptedAt": null,
  "expectedArrivalAt": null,
  "withdrawnAt": null,
  "candidates": [
    {
      "masterId": "0b8f3c2e-6a1d-4e0f-8c7b-5d2a9e1f3b44",
      "wave": 1,
      "isNewcomer": false,
      "offeredAt": "2026-12-03T14:10:00+00:00",
      "score": {
        "total": 0.7425,
        "weightedSum": 0.7425,
        "penalty": 0,
        "bonus": 0,
        "factors": [
          { "name": "Reputation", "value": 0.9, "weight": 0.35, "contribution": 0.315 },
          { "name": "Proximity", "value": 0.65, "weight": 0.25, "contribution": 0.1625 },
          { "name": "Reliability", "value": 0.86, "weight": 0.25, "contribution": 0.215 },
          { "name": "Fairness", "value": 0.333, "weight": 0.15, "contribution": 0.05 }
        ]
      }
    }
  ],
  "createdAt": "2026-12-03T14:10:00+00:00",
  "lastUpdatedAt": "2026-12-03T14:20:00+00:00"
}
```

### 2.3 GET /api/dispatch/support/masters/{masterId}

**Доступ:** PlatformSupport, PlatformAdministrator

Стан майстра в Dispatch у форматі [1.3](#13-get-apidispatchme).

### 2.4 POST /api/dispatch/support/masters/{masterId}/confirm-step-up

**Доступ:** PlatformSupport, PlatformAdministrator

Підтверджує, що майстер пройшов додаткову перевірку після підозри на автоматизацію. Dispatch знімає вимогу перевірки, очищає історію часу реакції і публікує `StepUpConfirmedEvent`. Захід Trust `StepUpVerification` при цьому не знімається, його знімає Trust. Якщо Dispatch не вимагав перевірки, ендпоінт повертає `422`. Відповідь у форматі [1.3](#13-get-apidispatchme).

## 3. Параметри розподілу

Параметри версіонуються. Зміна створює нову версію з моментом набуття чинності, тому історія версій є журналом змін. Міграції створюють версію за замовчуванням, чинну з 2026-01-01.

### 3.1 GET /api/dispatch/policies

**Доступ:** PlatformSupport, PlatformAdministrator

Сторінка версій, спершу ті, що набули чинності пізніше. Елементи у форматі [3.4](#34-post-apidispatchpolicies).

#### Query-параметри

| Параметр | Тип | Обов'язковий | Опис |
|--|--|--|--|
| `pageNumber` | int | ні | Номер сторінки, від 1 (за замовчуванням 1) |
| `pageSize` | int | ні | Розмір сторінки, 1–100 (за замовчуванням 20) |

### 3.2 GET /api/dispatch/policies/current

**Доступ:** PlatformSupport, PlatformAdministrator

Чинна зараз версія у форматі [3.4](#34-post-apidispatchpolicies).

### 3.3 GET /api/dispatch/policies/{policyId}

**Доступ:** PlatformSupport, PlatformAdministrator

Версія у форматі [3.4](#34-post-apidispatchpolicies).

### 3.4 POST /api/dispatch/policies

**Доступ:** PlatformAdministrator

Створює нову версію і повертає `201 Created` із заголовком `Location` на [3.3](#33-get-apidispatchpoliciespolicyid). Без `effectiveFrom` версія чинна одразу, момент у минулому повертає `422`. Нова версія застосовується до розподілів, створених після `effectiveFrom`.

Правила:

- ваги невід'ємні, їхня сума дорівнює 1;
- `republicationBonus` від 0 до 1, `restrictionPenalty` від 0 до значення, меншого за 1;
- хвилі пронумеровані з 1, кожна охоплює більшу частку (`topShare`), ніж попередня; лише остання хвиля фінальна (без `windowInMinutes`);
- `newcomerQuota.share` від 0 до 1, `completedRequestsThreshold` не менше 1;
- ліміти активних заявок і спроб прийняття не менші за 1, охолодження не від'ємне, інтервал обмеження додатний.

#### Body

```json
{
  "weights": { "reputation": 0.35, "proximity": 0.25, "reliability": 0.25, "fairness": 0.15 },
  "republicationBonus": 0.1,
  "restrictionPenalty": 0.2,
  "waves": [
    { "number": 1, "topShare": 0.2, "minimumCandidates": 5, "windowInMinutes": 10 },
    { "number": 2, "topShare": 0.5, "minimumCandidates": 0, "windowInMinutes": 20 },
    { "number": 3, "topShare": 1, "minimumCandidates": 0, "windowInMinutes": null }
  ],
  "newcomerQuota": { "share": 0.15, "completedRequestsThreshold": 10 },
  "limits": {
    "activeRequestsLimit": 3,
    "cooldownAfterRefusalInMinutes": 30,
    "acceptanceAttemptsPerMinute": 10,
    "throttledAcceptanceIntervalInMinutes": 10
  },
  "effectiveFrom": "2026-12-10T00:00:00+00:00"
}
```

#### Response

```json
{
  "id": "019a8b20-1c2d-7e3f-9a4b-5c6d7e8f9a01",
  "weights": { "reputation": 0.35, "proximity": 0.25, "reliability": 0.25, "fairness": 0.15 },
  "republicationBonus": 0.1,
  "restrictionPenalty": 0.2,
  "waves": [
    { "number": 1, "topShare": 0.2, "minimumCandidates": 5, "windowInMinutes": 10, "isFinal": false },
    { "number": 2, "topShare": 0.5, "minimumCandidates": 0, "windowInMinutes": 20, "isFinal": false },
    { "number": 3, "topShare": 1, "minimumCandidates": 0, "windowInMinutes": null, "isFinal": true }
  ],
  "newcomerQuota": { "share": 0.15, "completedRequestsThreshold": 10 },
  "limits": {
    "activeRequestsLimit": 3,
    "cooldownAfterRefusalInMinutes": 30,
    "acceptanceAttemptsPerMinute": 10,
    "throttledAcceptanceIntervalInMinutes": 10
  },
  "effectiveFrom": "2026-12-10T00:00:00+00:00",
  "createdAt": "2026-12-03T15:00:00+00:00"
}
```