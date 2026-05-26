# Dzen Match Three — Summary (client & menu)

Статус на момент документа: **клиент готов к будущему PostgreSQL API**; бэкенд и NAS отложены. Фокус — игра, UI/UX.

---

## Меню и навигация

| Экран | Сцена | Назначение |
|-------|-------|------------|
| Main Menu | `Assets/Scenes/MainMenu.unity` | 6 кнопок, Play → имя → Level Select |
| Level Select | `Assets/UI/Menu/Scenes/LevelSelectMenu.unity` | 3 уровня, lock/unlock по прогрессу |
| Settings | `SettingsMenu.unity` | Звук, громкость, вибрация, сложность |
| Statistics | `StatisticsMenu.unity` | Счётчики + Sync status |
| About / Achievements | stub-страницы | Заглушки под будущий контент |

**Play flow:** MainMenu → (диалог имени при первом запуске) → Level Select → Level N.

**Back / Escape:** подменю → MainMenu; MainMenu → выход.

---

## Профиль и прогресс (локально, PlayerPrefs)

- **GameProfile** — имя (3–16 символов), скрытый `PlayerId` (8 символов).
- **GameProgress** — игры, best score, маска пройденных уровней, `HighestUnlockedLevel`.
- Level 1 открыт сразу; прохождение уровня N открывает N+1.

---

## Статистика и синхронизация (offline-first)

### Клиент

| Компонент | Роль |
|-----------|------|
| `StatsSyncQueue` | JSON-очередь в `persistentDataPath/stats_sync_queue.json` |
| `StatsSyncCoordinator` | Offline / Pending / Synced, `TrySync()` |
| `HttpStatsSyncService` | **HTTP-клиент** (по умолчанию) |
| `GameStatsSyncServiceStub` | Только если `useStubService` в конфиге |
| `StatsSyncRunner` | На `GameManager`: sync при старте и resume |

### Конфиг

`Assets/Resources/StatsSyncConfig.asset`:

| Поле | Значение по умолчанию |
|------|------------------------|
| `gameId` | `dzen-match-three` |
| `baseUrl` | `https://stats.example.local` (placeholder) |
| `healthPath` | `/health` |
| `eventsPath` | `/api/events` |
| `syncEnabled` | true |
| `useStubService` | false |

### HTTP-контракт (для будущего ASP.NET + PostgreSQL)

**Health:** `GET {baseUrl}/health` → 2xx = online.

**Upload:** `POST {baseUrl}/api/events`

```json
{
  "gameId": "dzen-match-three",
  "events": [
    {
      "gameId": "dzen-match-three",
      "eventId": "…",
      "playerId": "…",
      "displayName": "…",
      "type": "level_completed",
      "levelIndex": 0,
      "score": 1400,
      "gamesPlayed": 5,
      "bestScore": 1400,
      "levelsClearedMask": 1,
      "completedAtUtc": "2026-05-25T12:00:00.0000000Z",
      "synced": false
    }
  ]
}
```

- **Идемпотентность:** сервер должен принимать повтор по `eventId` без дублей.
- **Multi-game:** каждая игра — свой `gameId`; одна PostgreSQL, несколько сервисов.

### Поведение без бэкенда

- Очередь **всегда пишется локально** при прохождении уровня.
- HTTP к placeholder URL **не проходит** → Statistics показывает **Sync: Pending** (или Offline без сети).
- Для теста без сервера: в `StatsSyncConfig` включить `useStubService` + флаги stub.

---

## UI / UX (сделано)

- SlimUI Main Menu, muted gold `MenuUiColors.GoldPrimary`.
- Settings: toggle звука, slider громкости, dropdown вибрации, сложность → gameplay.
- `MenuTransition` — overlay fade (fix чёрного экрана Android на cold start).
- `MenuPlayerNamePrompt` — обязательное имя при первом Play.
- `MenuStatisticsController` — live stats + sync label.

---

## Gameplay hooks

- `GameManager.SetScore` → `GameProgress.RecordScore`
- `GameManager.LoadLevel` → unlock check, `RecordGameStarted`
- Level complete → `StatsSyncCoordinator.RecordLevelCompleted` → очередь + sync

---

## Отложено (бэкенд)

- ASP.NET Core API на NAS (Docker)
- PostgreSQL: `games`, `players`, `player_stats`, `stats_events` (партиции по месяцам)
- Ротация сырых событий, бэкапы
- Admin / dashboard для нескольких игр

**Клиент менять не потребуется** — достаточно выставить реальный `baseUrl` в `StatsSyncConfig`.

---

## Следующие шаги (UI/UX / игра)

- Редактирование имени в Settings (опционально)
- Achievements — реальные условия вместо stub
- About — контент, версия, ссылки
- Полировка Level Select (иконки, preview уровней)
- Баланс порогов очков, подсказки, вибрация на победе

---

## Editor

- **Tools → Menu → Build Menu Scenes** — пересборка подменю
- **Tools → Menu → Install Menu Polish** — fade, SFX, name prompt на MainMenu
