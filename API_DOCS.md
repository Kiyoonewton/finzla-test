# SpendGuard API Documentation

Base URL (local): `http://localhost:5000`

All responses are JSON. Error responses use `{ "error": "message" }`.

---

## GET /limits

Returns all category limits.

**Response 200**
```json
[
  {
    "id": 1,
    "category": "Food & Dining",
    "limitAmount": 50000,
    "period": "monthly",
    "createdAt": "2026-06-01T00:00:00Z"
  },
  {
    "id": 2,
    "category": "Transport",
    "limitAmount": 20000,
    "period": "monthly",
    "createdAt": "2026-06-01T00:00:00Z"
  }
]
```

---

## POST /limits

Creates a new category limit. One limit per category is enforced.

**Request body**
```json
{
  "category": "Utilities",
  "limitAmount": 8000,
  "period": "monthly"
}
```

| Field         | Type   | Required | Notes                                                                 |
|---------------|--------|----------|-----------------------------------------------------------------------|
| `category`    | string | ✅        | One of: Food & Dining, Transport, Entertainment, Shopping, Utilities, Health, Other |
| `limitAmount` | number | ✅        | Must be > 0                                                          |
| `period`      | string | ✅        | `"monthly"` or `"weekly"`                                            |

**Response 201**
```json
{
  "id": 5,
  "category": "Utilities",
  "limitAmount": 8000,
  "period": "monthly",
  "createdAt": "2026-06-09T14:22:00Z"
}
```

**Response 400** — validation failure
```json
{ "error": "LimitAmount must be a positive number." }
```

**Response 409** — duplicate category
```json
{ "error": "A limit for 'Utilities' already exists." }
```

---

## GET /activities

Returns all activity records, ordered by date descending.

**Response 200**
```json
[
  {
    "id": 6,
    "category": "Food & Dining",
    "description": "KFC",
    "amount": 9000,
    "date": "2026-06-09T00:00:00Z"
  },
  {
    "id": 4,
    "category": "Food & Dining",
    "description": "Shoprite Groceries",
    "amount": 12000,
    "date": "2026-06-07T00:00:00Z"
  }
]
```

---

## GET /limit-summary

Returns each limit with aggregated usage and a calculated status.

**Status rules:**
| Condition            | Status     |
|----------------------|------------|
| Usage < 80%          | `On Track` |
| 80% ≤ Usage ≤ 100%  | `Warning`  |
| Usage > 100%         | `Exceeded` |

**Response 200**
```json
[
  {
    "limitId": 3,
    "category": "Entertainment",
    "limitAmount": 15000,
    "period": "monthly",
    "totalUsage": 18000,
    "usagePercent": 120,
    "status": "Exceeded",
    "activities": [
      { "id": 13, "category": "Entertainment", "description": "Gaming credits", "amount": 3000, "date": "2026-06-08T00:00:00Z" },
      { "id": 12, "category": "Entertainment", "description": "Spotify",         "amount": 3500, "date": "2026-06-05T00:00:00Z" },
      { "id": 11, "category": "Entertainment", "description": "Cinema tickets",  "amount": 6000, "date": "2026-06-03T00:00:00Z" },
      { "id": 10, "category": "Entertainment", "description": "Netflix & Showmax","amount": 5500, "date": "2026-06-01T00:00:00Z" }
    ]
  },
  {
    "limitId": 2,
    "category": "Transport",
    "limitAmount": 20000,
    "period": "monthly",
    "totalUsage": 18200,
    "usagePercent": 91,
    "status": "Warning",
    "activities": [...]
  },
  {
    "limitId": 1,
    "category": "Food & Dining",
    "limitAmount": 50000,
    "period": "monthly",
    "totalUsage": 39000,
    "usagePercent": 78,
    "status": "On Track",
    "activities": [...]
  }
]
```

---

## Swagger UI

When running locally, interactive docs are available at:
`http://localhost:5000/swagger`
