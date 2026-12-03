# backend2

Backend-сервис на .NET 10.

## Запуск

```bash
dotnet run --project src/backend2
```

## Настройки

| Переменная | По умолчанию | Описание |
|---|---|---|
| `PORT` | `81` | Порт HTTP-сервера |
| `LOG_ENABLED` | `false` | Включить логирование в файл и stdout |
| `LOG_DIR` | `/var/log/sandbox/backend2` | Каталог для файлов логов |
| `DB_ENABLED` | `false` | Включить сохранение заказов в PostgreSQL |
| `DB_HOST` | `localhost` | Хост PostgreSQL |
| `DB_PORT` | `5432` | Порт PostgreSQL |
| `DB_USER` | `postgres` | Пользователь PostgreSQL |
| `DB_PASSWORD` | пусто | Пароль PostgreSQL |
| `DB_NAME` | `postgres` | База данных |
| `DB_SSLMODE` | `disable` | Режим SSL |

`PORT` имеет приоритет над `ASPNETCORE_URLS`. Если `PORT` не задан, используется `ASPNETCORE_URLS`, иначе порт `81`.

## Логи

Логи пишутся одновременно в stdout и в `${LOG_DIR}/backend-YYYYMMDD.log`. Файлы ротируются ежедневно, хранятся 14 дней.

При `LOG_ENABLED=false` логирование отключается полностью.
