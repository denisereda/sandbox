# Сквозное практическое задание

## Краткая документация на тестовый проект

Проект состоит из двух сервисов: `backend` (REST API на Go) и `frontend` (веб-интерфейс на Vue.js).

### Backend (`src/backend`)

- **Технологии:** Go 1.17, `chi` (HTTP-роутер), `zap` (логирование), `prometheus` (метрики),
  `lib/pq` (PostgreSQL).
- **Порт:** `8081` (задан в `cmd/api/main.go`).
- **Точка входа:** `./cmd/api/main.go`.
- **Эндпоинты:**

  | Метод | Путь | Назначение |
  | --- | --- | --- |
  | `GET` | `/products` | Список товаров |
  | `GET` | `/categories` | Список категорий |
  | `POST` | `/orders` | Создание заказа |
  | `GET` | `/auth/whoami` | Данные пользователя |
  | `GET` | `/health` | Health-check |
  | `GET` | `/metrics` | Метрики Prometheus |

- **Переменные окружения (PostgreSQL, опционально):**
  `DB_ENABLED` (по умолчанию `false`), `DB_HOST` (`localhost`), `DB_PORT` (`5432`),
  `DB_USER` (`postgres`), `DB_PASSWORD` (пусто), `DB_NAME` (`postgres`),
  `DB_SSLMODE` (`disable`). При `DB_ENABLED=true` сервис проверяет подключение при старте
  и создаёт таблицу `orders`, если её нет.

### Frontend (`src/frontend`)

- **Технологии:** Vue.js 3, Vue Router, Vuex, TypeScript, Axios.
- **Порт dev-сервера:** `8080`.
- **Адрес API:** задаётся переменной окружения `VUE_APP_API_URL` во время сборки
  (`src/frontend/src/services/api.service.ts`), например `http://localhost:8081`.
- **Точка входа:** `src/main.ts`, команды из `package.json` — `npm run serve` (dev)
  и `npm run build` (production-сборка в `dist/`).

### Локальная сборка и запуск

Требования: Go 1.17+, Node.js 16+, npm. Для работы с заказами в БД — PostgreSQL.

1. Запустить backend (в отдельном терминале):

   ```bash
   cd src/backend
   go mod download
   go run ./cmd/api/main.go
   ```

   Проверка: `curl http://localhost:8081/health`.

2. Запустить frontend (в отдельном терминале):

   ```bash
   cd src/frontend
   npm ci
   VUE_APP_API_URL=http://localhost:8081 npm run serve
   ```

   Приложение будет доступно по адресу, который выведет dev-сервер
   (по умолчанию `http://localhost:8080`).

3. Production-сборка frontend:

   ```bash
   cd src/frontend
   VUE_APP_API_URL=http://localhost:8081 npm run build
   ```

   Готовые файлы окажутся в `src/frontend/dist/`; их можно раздавать любым
   статическим веб-сервером.

4. Опционально — подключить PostgreSQL: поднять БД, создать базу/пользователя и
   запустить backend с переменными окружения:

   ```bash
   DB_ENABLED=true DB_HOST=localhost DB_PORT=5432 \
   DB_USER=postgres DB_PASSWORD=postgres DB_NAME=postgres \
   DB_SSLMODE=disable go run ./cmd/api/main.go
   ```

## Начальные требования

1. УЗ GitHab.
2. УЗ Yandex ID.
3. Регистрация и первый вход YC, с настройкой платежного средства.
4. Установка Docker (docker desktop / docker engine).
5. Установка Git.
6. Установка VSCode и расширений (Docker, Git Graph, YAML, markdownlint, Container Tools, Dev Containers).

## Этап 0

На предварительном этапе настройте инструменты для работы:

1. Проверить наличие и работоспособность Docker.
2. Проверить наличие VSCode.
3. Поставить Git + git bash (можно добавить средства GUI).
4. Проверить наличие УЗ на githab.com.
5. Создать репозиторий sandbox.
6. Создать / перейти в директорию для хранения проектов (source, projects) (ремарка по правилам именований репо в kebab-case).
7. Создать ключ, подложить ключ в GH.
8. Клонировать репозиторий на локальную машину.  
9. *Расположить в него необходимые файлы DevContainers (используя базовые команды терминала).
10. *Поставить DevContainers, запустить DevContainers, проверить работу утилит, остановить DevContainers.

> Использовать DevContainers только для случая, когда большинство участников не может полноценно настраивать рабочее место.  

## Этап 1: Docker, Yandex Cloud (локальная сборка, развертывание вручную на VM)

На первом этапе необходимо:

1. Получить исходный код сервиса от преподавателя и расположить его в корне репозитория. Код сервисов должен оказаться в директориях `./src/backend` и `./src/frontend`.
2. Собрать приложение в виде raw-артефакта на локальной машине (варианты сборки на выбор (в порядке предпочтения): сборка в docker-контейнере в интерактивном режиме, запуск команды сборки в сборочном контейнере в варианте `docker run -rm -v some-path/src:/some-path/src -v some-path/output:/some-path/output some-image dotnet build /some-path/src/some-file -o /some-path/output` (хорошо, но чуть сложнее для понимания и обучения, лучше сделать после прохождения первого способа), сборка в образе с дальнейшим вытаскиванием наружу через создание контейнера и вытаскивание артефакта из volume (можно но сложно и не является целевым вариантом для сборки "на коленке", однако заложит дальнейший фундамент для сборки под развертывание в контейнере)).
3. Запушить raw-артефакты артефакторий, предложенный преподавателем (создаем один артефакторий raw, hosted, с именем по паттерну `<surname>-raw`). Настроить версионирование сборки, самостоятельно предложить варианты. <-- НАЛИЧИЕ АРТЕФАКТОРИЯ с доступом по имени пользователя и паролю.
4. Поднять вручную виртуальную машину в облаке YC, получить к ней доступ через консоль.
5. Научиться передавать артефакты на удаленную машину с помощью подключения через SSH (утилита `scp`).
6. Получить и изучить [инструкцию](./docs/instructions/create-systemd-service.md) по настройке и запуску сервисов с помощью подсистемы `systemd`.
7. Научиться стягивать свежие артефакты на удаленную машину из артефактория и запустить полноценно приложение в подсистеме `systemd`.
8. *Создать конфигурацию terraform для создания VM на YC.

Скрипт сборки для каждого сервиса зафиксировать sh-файлах: `./src/service-path/build-raw.sh`.

Для сборки использовать переменные окружения: NEXUS_REPO_USER, NEXUS_REPO_PASS.
Переменные окружения описывать в файле `.env` в корне репозитория, предварительно исключив его из под контроля версий (.gitignore).

Копировать артефакты развертывания из артефактория в директории `/tmp/sandbox/<service-name>`.

Запускаемые артефакты развертывания расположить в директории `/opt/sandbox/<service-name>`.

## Этап 2: Docker, docker compose

1. Собрать решение в Docker локально.
2. Запустить сервисы локально.
3. Запустить сервисы в docker compose.
4. Развернуть решение в docker compose на удаленном сервере используя теги образов latest.
5. Настроить автоматизацию развертывания с использованием docker compose.

## Локальная сборка и запуск решения в docker

Для создания Dockerfile использовать наработки с прошлого урока.

Dockerfile назвать `Dockerfile` и расположить в директориях соответствующих сервисов.

Сценарии сборки должны быть созданы с использованием подхода multistage: стадия `builder` - для сборки, стадия `runtime` - для запуска приложения.

Для запуска приложения backend использовать тот же образ, что и для сборки.

Для запуска приложения frontend использовать образ node с установленным web-сервером `http-server`.

Скрипт сборки для каждого сервиса зафиксировать sh-файлах: `./src/service-path/build-docker.sh`.

Для сборки использовать переменные окружения: NEXUS_REPO_USER, NEXUS_REPO_PASS.

## Запуск решения в docker compose (без сборки)

При создании конфигурации docker compose:

1. Создать выделенную сеть для приложения.
2. Не использовать стадию сборки (ваш docker-compose.yml будете использоваться для развертывания приложения, поэтому стадия сборки не будет уместна).
3. Использовать тег `latest` для первичной проверки.
4. Подключить файл с переменными окружения к конфигурации и пробросить все необходимые параметры и секреты через переменные окружения (`env_file`).

Конфигурацию `docker-compose.yml` расположить в корне репозитория, использовать переменные окружения: REGISTRY, BACKEND_IMAGE, FRONTEND_IMAGE, IMAGE_TAG.

При тестировании использовать браузер на локальном хосте для полноценного запуска приложения и проверки его на работоспособность.

## Развертывание решения вручную в docker compose на VM (теги latest)

1. Перед развертыванием решения установить все необходимые компоненты экосистемы docker на VM.
2. Скопировать артефакты (`.env` и `docker-compose.yml`) на удаленную машину при помощи `scp` в директорию `/opt/sandbox`.
3. Запустить docker compose.

> Если для доступа к Nexus используется протокол http, то пропишите адрес хоста Nexus в /etc/docker/docker.json в качестве insecure-registries на целевой машине развертывания.

## Создание скрипта развертывания (используя docker compose и последнюю версию образа)

1. Для развертывания написать скрипт, который можно будет запустить с локальной машины, при этом скрипт скопирует файлы `.env` и `docker-compose.yml` в директорию `/opt/sandbox/` и запустит удаленно команды по поднятию приложения в docker compose.
2. Скрипт развертывания сохранить в виде bash-скрипта, он должен обеспечивать автоматизированное развертывание, учитывать все изменения, внесенные в docker-compose.yml и применять их при повторном запуске, учитывать изменения образа на удаленном registry даже в случае использования идентичного тега (например `latest`).

Развертывание на удаленном сервере описать в скрипте `deploy-docker-compose.sh` в корне репозитория.

## Этап 3: Github actions

1. Подготовить секреты и окружение GitHub для сборки и деплоя.
2. Реализовать пайплайн сборки приложения с публикацией образов в два registry (ghcr.io и Nexus) и сквозным версионированием.
3. Реализовать пайплайн развертывания приложения с использованием docker compose (ssh/scp).
4. Опционально: настроить ограничения и параллелизм пайплайна (`permissions`, `concurrency`).
5. *Добавить прогон модульных тестов (если они имеются в сервисах).

### Подготовка окружения

1. Убедитесь, что в репозитории на GitHub есть директория `.github/workflows/` — именно в ней GitHub ищет описания пайплайнов.
2. Создайте отдельную SSH-пару ключей для деплоя, публичную часть добавьте в `~/.ssh/authorized_keys` на VM. Не используйте свой личный ключ.
3. В **Settings → Secrets and variables → Actions** добавьте секреты:
   - `VM_HOST`, `VM_USER` — адрес и пользователь VM в YC;
   - `VM_SSH_KEY` — приватный ключ деплоя;
   - `VM_SSH_KNOWN_HOSTS` — вывод `ssh-keyscan <VM_HOST>`;
   - `NEXUS_HOST`, `NEXUS_REPO_USER`, `NEXUS_REPO_PASS` — доступ к Nexus;
   - `GHCR_PAT` — токен со scope `read:packages` для `docker login` на VM.
4. В **Settings → Environments** создайте окружение `production`; при желании включите **Required reviewers**, чтобы деплой требовал подтверждения.
5. Проверьте, что security group VM в YC разрешает входящий SSH (порт 22) — иначе раннер не сможет подключиться.

> Секреты не должны попадать в репозиторий и в логи пайплайна. Не включайте `set -x` в скриптах деплоя.

### Триггеры и структура пайплайна

1. Пайплайн запускается при пуше в любую ветку и вручную, обработка форков и `pull_request` не требуется.

2. Пайплайн описывается одним файлом `.github/workflows/ci.yml` с тремя job'ами:

   ```text
   version → build → deploy
   ```

3. `deploy` выполняется при пуше в любую ветку, а также при `workflow_dispatch` для повторного деплоя/отката:

   ```yaml
   if: github.ref_type == 'branch' || github.event_name == 'workflow_dispatch'
   needs: [version, test, build-ghcr]
   ```

   Все ветки деплоятся в один каталог `/opt/sandbox` и на один порт `8889`, поэтому побеждает последний запуск.

4. Ручной запуск (`workflow_dispatch`) принимает входной параметр `VERSION` — для повторного деплоя и отката.

### Требования к именованию образов

1. Имена — только lowercase, в kebab-case, без пробелов и подчёркиваний.
2. Компоненты называются `backend` и `frontend`; имя образа — `sandbox-<component>`.
3. В Nexus образ размещается в **личном hosted-репозитории** `<фамилия>-docker`:
   - `<NEXUS_HOST>/<фамилия>-docker/sandbox-backend:<tag>`;
   - `<NEXUS_HOST>/<фамилия>-docker/sandbox-frontend:<tag>`.
4. В ghcr.io вместо личного репозитория Nexus используется пространство имён владельца:
   - `ghcr.io/<owner>/sandbox-backend:<tag>`;
   - `ghcr.io/<owner>/sandbox-frontend:<tag>`.
5. Для деплоя с помощью docker compose полные наименования образов и registry необходимо передать через `.env` (`BACKEND_IMAGE`, `FRONTEND_IMAGE`, `REGISTRY`), чтобы `docker-compose.yml` не зависел от конкретного registry.

### Требования к версионированию

1. Версия вычисляется один раз за запуск пайплайна в UTC:

   ```sh
   VERSION=$(date -u +%Y%m%d-%H%M%S)
   ```

   Пример: `20261111-101500`.

2. Каждый образ получает теги:
   - `$VERSION` — всегда (неизменяемый, для деплоя и отката);
   - `sha-<7 символов SHA коммита>` — всегда (трассировка до коммита);
   - `latest` — **только для пуша в основную ветку** (`main`). Из feature-веток `latest` не публикуется, иначе последняя сборка любой ветки перезапишет стабильный тег.

3. Один образ собирается один раз и пушится в оба registry (не собирайте отдельно под каждый registry).
4. `VERSION` передаётся из job'а `version` в `build` и `deploy` через `outputs`, чтобы теги в ghcr.io и Nexus совпадали.
5. `VERSION` никогда не переиспользуется: повторная сборка того же коммита = новый timestamp.
6. Откат выполняется указанием предыдущего `VERSION` — пересборка не нужна.

### Пайплайн сборки (job `build`)

1. Job `version` вычисляет версию и отдаёт её дальше:

   ```yaml
   - run: echo "version=$(date -u +%Y%m%d-%H%M%S)" >> $GITHUB_OUTPUT
     id: version
   ```

2. Job `build` использует матрицу по компонентам (`backend`, `frontend`), чтобы не дублировать шаги. Внутри — только явные команды Docker, без специализированных actions:
   - `actions/checkout`;
   - шаг `Allow HTTP access to Nexus`: Nexus доступен по http, поэтому его хост прописывается в `/etc/docker/daemon.json` в `insecure-registries`, после чего демон перезапускается. Это единственное место настройки: тот же демон используется для `docker login`, `docker build` и `docker push`, отдельная настройка BuildKit не нужна;
   - `docker login` дважды — в `ghcr.io` (по `GITHUB_TOKEN`) и в Nexus (по `NEXUS_REPO_USER`/`NEXUS_REPO_PASS`), пароль передаётся через `--password-stdin`;
   - `docker build` собирает образ **один раз** и проставляет теги сразу для **обоих registry**:

     ```bash
     docker build \
       --tag "${GHCR_IMAGE}:${VERSION}" \
       --tag "${GHCR_IMAGE}:sha-${SHORT_SHA}" \
       --tag "${NEXUS_IMAGE}:${VERSION}" \
       --tag "${NEXUS_IMAGE}:sha-${SHORT_SHA}" \
       "./src/${COMPONENT}"
     ```

   - `latest` добавляется только для основной ветки:

     ```bash
     if [ "${GITHUB_REF}" = "refs/heads/main" ]; then
       TAGS+=(--tag "${GHCR_IMAGE}:latest" --tag "${NEXUS_IMAGE}:latest")
     fi
     ```

   - Имена registry задаются в `env` job'а:

     ```yaml
     GHCR_IMAGE: ghcr.io/${{ github.repository_owner }}/sandbox-${{ matrix.component }}
     NEXUS_IMAGE: ${{ secrets.NEXUS_HOST }}/sereda-${{ matrix.component }}-docker/sandbox-${{ matrix.component }}
     ```

     > `sereda` замените на свою фамилию.

   - `docker push --all-tags` отправляет собранный образ в оба registry:

     ```bash
     docker push --all-tags "${GHCR_IMAGE}"
     docker push --all-tags "${NEXUS_IMAGE}"
     ```

3. Проверка результата: образы видны в **Packages** и в Nexus, локально выполняется `docker pull ghcr.io/<owner>/sandbox-backend:latest`. После пуша в feature-ветку появились `$VERSION` и `sha-*`, а `latest` не изменился; после пуша в `main` обновился и `latest`.

### Пайплайн развертывания (job `deploy`)

1. Job выполняется после `build` при пуше в любую ветку, плюс `workflow_dispatch` для повторного деплоя/отката.
2. Образы всегда скачиваются из ghcr.io: `ghcr.io/<owner>/sandbox-backend` и `ghcr.io/<owner>/sandbox-frontend`.
3. Шаги деплоя «голым» ssh/scp:
   - `actions/checkout`;
   - сформировать `.env` из трёх переменных: `REPOSITORY_BACKEND`, `REPOSITORY_FRONTEND`, `IMAGE_TAG=$VERSION`;
   - `scp` на VM: `docker-compose.yml`, `.env`, `deploy-docker-compose-ci.sh`;
   - по `ssh`: `docker login ghcr.io`, `docker compose pull`, `docker compose up -d --remove-orphans --force-recreate`, `docker image prune -f`;
   - `curl` по health-эндпоинту; если проверка не прошла — пайплайн падает.
4. Для деплоя нужны секреты `VM_HOST`, `VM_USER`, `VM_SSH_KEY`, `VM_SSH_KNOWN_HOSTS` и встроенный `GITHUB_TOKEN` с правом `packages: read`.
5. Обновление `latest`: `docker compose pull` всегда забирает новый digest, `up -d` пересоздаёт контейнер при его изменении; если контейнер не обновился — добавьте `--force-recreate`.
6. Секреты используйте только в шагах деплоя и не выводите в лог.
7. Откат: запустите деплой вручную с `VERSION` предыдущей сборки — compose подтянет неизменяемый тег.

### Опциональные настройки пайплайна

1. Явно ограничьте права токена:

   ```yaml
   permissions:
     contents: read
     packages: write
   ```

   > Если в настройках репозитория `GITHUB_TOKEN` уже имеет доступ к пакетам, блок можно опустить. При ограниченных правах по умолчанию без `packages: write` пуш в ghcr.io не пройдёт.

2. Для сборки задайте отмену устаревших запусков одной ветки:

   ```yaml
   concurrency:
     group: build-${{ github.ref }}
     cancel-in-progress: true
   ```

3. Для деплоя запретите параллельные запуски:

   ```yaml
   concurrency:
     group: deploy-production
     cancel-in-progress: false
   ```

4. Проверьте поведение: два пуша подряд в одну ветку приведут к отмене первой сборки, а повторный запуск деплоя дожидается завершения текущего.

### Модульные тесты (*)

1. Добавьте job `test`, выполняемый до сборки; `build` и `deploy` зависят от него через `needs`.
2. Запускайте тесты в контейнере из стадии `builder`: `npm ci && npm test` или `mvn test` — окружение совпадает с локальным.
3. Публикуйте отчёты (JUnit, coverage) через `actions/upload-artifact`.
4. Включите job `test` в **Branch protection → Require status checks**.

### Дополнительные доработки (*)

1. Максимально упростите скрипты, чтобы использовалась только понятная вам логика.
2. По возможности уберите лишние опции.
3. По возможности уберите лишние actions.

## Этап 4: Пробуем kubernetes, helm

1. Разверните кластер managed k8s cluster Yandex Cloud.
2. Установите и настройте утилиту yc.
3. Установите `kubectl` и настройте для использования с вашим кластером.
4. Создайте нативные манифесты k8s для backend и frontend и задеплойте их его с помощью `kubectl`. Обратите внимание, что для frontend вам обязательно понадобится `service`, `NodePort`. Для проверки используйте команду: `kubectl exec -it -n default deployment/sandbox-backend -- /bin/sh`.
5. Удалите приложение перед использование конфигурации для helm.
6. Установите и настройте `helm`. Проверка соединения с кластером: `helm list`
7. Создайте простейший манифест с параметризацией параметров потребления сервисов, а так же версии. Версию мы будем передавать в тексте команды `helm update` (`helm template` для проверки).
8. Задеплойте свой первый релиз c помощью `helm`.
9. Откатите релиз с помощью команды `rollback` с версии 2 на версию 1.
10. Реализуйте отдельный пайплайн развертывания `cd.yml`, позволяющий сделать развертывание вручную, с указанием версии. В пайплайне CI (`ci.yml`) оставьте этапы версионирования, тестирования и сборки. `kube-config` сформируйте на агенте при помощи утилиты `yc`, предварительно настройте утилиту при помощи команды `yc init`, в качестве входных параметров конфига используйте авторизованный ключ для сервисного аккаунта, создайте его при помощи web-консоли YC, сохранив в секрет с именем `YC_SA_KEY`.

## Этап 5: Доработки

1. Включите опцию поддержки сохранения заказов в СУБД, разверните СУБД (последовательно: docker compose, helm), проверьте работоспособность локальной интеграции с помощью утилиты `psql` (установите утилиту, если требуется, для windows используйте образ с утилитой или аналог).
2. Оптимизируйте код Dockerfile для ваших образов согласно лучшим практикам: минимум слоев, слои от редко-меняющихся к часто-меняющимся, фиксация списка зависимостей по хэшам, оптимизация сборки в части минимизации количества установленных зависимостей (без `dev`, без `test`), возможно поделить стейджи сборки для `TEST` и для `PROD`. Добавьте `.dockerignore`, если это имеет смысл.
3. Установите ingress-контроллер (`nginx`) в свой кластер (см. официальную документацию от Yandex, либо можно поставить ingress-контроллер kubernetes). Вам предварительно потребуется статический адрес на YC (зайти в раздел VPC -> Публичные IP-адреса, адрес должен быть в фолдере с k8s-кластером).
4. Создайте конфигурацию (kube-манифест / helm chart) для ingress (http) для вашего приложения (вам потребуется собственный домен, доменная зона на YC (в фолдере с k8s-кластером), делегирование домена на Yandex Cloud NS, статический адрес (см. вышестоящий пункт), создаем ресурсы в одном фолдере). Желательно перевести настройки service sandbox-frontend на `ClusterIP`.
5. *Скорректируйте конфигурацию для ingress на https (вам потребуется выпуск самоподписанного сертификата LetsEncrypt на `sandbox.your.domain` или настройка `cert-manager`).
6. *Опишите развертывание вашего кластера / VM в terraform и потренируйтесь в создании / удалении кластера / VM.
7. *Создайте пайплайн создания инфраструктуры (кластера и всех смежных ресурсов, кроме тех, что планируете создавать и настраивать вручную).

### Настройка поддержки СУБД

Сохранение заказов в СУБД включается переменной окружения `DB_ENABLED`. По умолчанию (`false`) интеграция отключена: сервис не подключается к БД и не отправляет запросы на сохранение. При включении сервис проверяет подключение при старте и автоматически создаёт таблицу `orders`, если её нет.

| Переменная | Значение по умолчанию |
| --- | --- |
| `DB_ENABLED` | `false` |
| `DB_HOST` | `localhost` |
| `DB_PORT` | `5432` |
| `DB_USER` | `postgres` |
| `DB_PASSWORD` | пусто |
| `DB_NAME` | `postgres` |
| `DB_SSLMODE` | `disable` |

Для локальной проверки в `docker-compose.yml` добавьте сервис `postgres`, а в `.env` — переменные `DB_*` (при запуске в compose `DB_HOST=postgres`).

### Развертывание PostgreSQL в Kubernetes

#### Нативные манифесты (`kubectl`)

В каталоге `kubernetes/` добавлены манифесты для PostgreSQL:

| Файл | Ресурс | Назначение |
| --- | --- | --- |
| `postgres-secret.yaml` | Secret `sandbox-postgres` | Учётные данные БД (`POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB`) |
| `postgres-pvc.yaml` | PVC `sandbox-postgres-data` | PersistentVolumeClaim на 1Gi для данных |
| `postgres-deployment.yaml` | Deployment `sandbox-postgres` | Под с `postgres:15-alpine`, `strategy: Recreate`, probes через `pg_isready` |
| `postgres-service.yaml` | Service `sandbox-postgres` | ClusterIP, порт 5432 |

Backend в `backend-deployment.yaml` получает переменные `DB_*` (через `secretKeyRef`) и `initContainer`, который ждёт готовности PostgreSQL перед стартом.

Деплой:

```bash
./scripts/deploy-kubectl.sh
```

Скрипт сначала применяет инфраструктуру БД и ждёт `kubectl rollout status deployment/sandbox-postgres`, затем разворачивает backend/frontend.

#### Проверка PostgreSQL в Kubernetes

```bash
# Статус пода и тома
kubectl get pods -l app=sandbox-postgres
kubectl get pvc sandbox-postgres-data

# Подключение к БД через psql внутри пода
kubectl exec -it deployment/sandbox-postgres -- psql -U postgres -d postgres

# Список таблиц (таблица orders создаётся backend при первом включении DB_ENABLED)
kubectl exec -it deployment/sandbox-postgres -- psql -U postgres -d postgres -c '\dt'
```

#### Helm-чарт

В чарте `helm/sandbox/` добавлен шаблон `templates/postgres.yaml`, который создаёт Secret, PVC, Deployment и Service для PostgreSQL. backend в `templates/backend.yaml` получает переменные `DB_*` из того же Secret и ожидает БД через initContainer.

Новые параметры в `values.yaml`:

| Параметр | По умолчанию | Описание |
| --- | --- | --- |
| `postgres.enabled` | `true` | Включить развёртывание встроенной БД |
| `postgres.image` | `postgres` | Образ PostgreSQL |
| `postgres.tag` | `15-alpine` | Тег образа |
| `postgres.user` | `postgres` | Пользователь БД |
| `postgres.password` | `postgres` | Пароль БД |
| `postgres.database` | `postgres` | Имя БД |
| `postgres.port` | `5432` | Порт |
| `postgres.persistence.enabled` | `true` | Использовать PVC (при `false` — emptyDir) |
| `postgres.persistence.size` | `1Gi` | Размер тома |
| `postgres.persistence.storageClass` | `""` | StorageClass (по умолчанию из кластера) |
| `backend.db.enabled` | `true` | Включить интеграцию backend с БД |
| `backend.db.host` | `sandbox-postgres` | Имя сервиса БД |
| `backend.db.port` | `5432` | Порт БД |
| `backend.db.sslmode` | `disable` | Режим SSL |

Примеры:

```bash
# Переопределить пароль и размер тома
helm upgrade --install sandbox ./helm/sandbox \
  --namespace default \
  --set postgres.password='novy-parol' \
  --set postgres.persistence.size=2Gi \
  --wait --timeout 10m

# Отключить встроенную БД (использовать внешнюю)
helm upgrade --install sandbox ./helm/sandbox \
  --namespace default \
  --set postgres.enabled=false \
  --set backend.db.host='external-postgres.example.com' \
  --set backend.db.password='...' \
  --wait --timeout 10m
```

> PVC помечен `helm.sh/resource-policy: keep`, поэтому `helm uninstall` не удаляет данные БД. Для полного удаления тома удалите PVC вручную: `kubectl delete pvc sandbox-postgres-data`.

### Ручной выпуск сертификата Let's Encrypt

Сертификат выпускается вручную через `certbot` по протоколу DNS-01 (TXT-запись
в зоне домена) и затем кладётся в Kubernetes-секрет `sandbox-tls`.
cert-manager не используется.

#### Предварительные условия

- DNS-запись `sandbox.your.domain` указывает на статический IP
  ingress-контроллера (`XXX.XXX.XXX.XXX`).
- Установлены `certbot`, `kubectl`, `helm`.
- Есть доступ в консоль Yandex Cloud для правки DNS-зоны `your.domain`.

#### Установка ingress-nginx

```bash
./scripts/install-ingress-controller.sh
```

Скрипт берёт `STATIC_IP` из `.env` и ждёт, пока сервис получит этот адрес:

```bash
kubectl get service ingress-nginx-controller -n ingress-nginx
```

Удалить контроллер:

```bash
./scripts/delete-ingress-controller.sh
```

#### Выпуск сертификата

```bash
./scripts/letsencrypt.sh
```

Certbot выведет примерно такое:

```text
Please deploy a DNS TXT record under the name:
_acme-challenge.sandbox.denisereda.ru.
with the following value:
<значение>
```

Добавьте в Yandex Cloud DNS в зоне `your.domain` запись:

| Имя | Тип | Значение | TTL |
| --- | --- | --- | --- |
| `_acme-challenge.sandbox` | TXT | `<значение>` | 600 |

Проверьте, что запись разошлась:

```bash
dig +short TXT _acme-challenge.sandbox.your.domain @ns1.yandexcloud.net
```

Когда значение появится в ответе, нажмите Enter в certbot. Сертификат
сохранится в `.letsencrypt/`.

#### Создание секрета с сертификатом

```bash
./scripts/letsencrypt-tls.sh
```

#### Настройка Ingress

Если приложение развёрнуто через Helm, Ingress создаётся чартом:

```bash
helm upgrade --install sandbox ./helm/sandbox --namespace default
```

Для деплоя через kubectl:

```bash
kubectl apply -f kubernetes/ingress.yaml
```

> Если Ingress уже создан вручную, перед первым `helm upgrade` удалите его:
> `kubectl delete ingress sandbox`.

#### Проверка

```bash
curl -I https://sandbox.your.domain
```

Ожидается `HTTP/2 200` (или редирект от приложения). Сертификат должен быть
доверенным, без предупреждений браузера.

#### Примечания

- `.letsencrypt/` содержит приватные ключи и добавлен в `.gitignore`.
- Let's Encrypt ограничивает количество одинаковых сертификатов: 5 в неделю.
  Не перевыпускайте без необходимости.
- Сертификат выпускается только на `sandbox.your.domain`. `your.domain`
  и `www.your.domain` сейчас тоже указывают на этот IP, но без правил в
  Ingress будут отдавать 404. Чтобы включить их, добавьте домены в `-d` в
  скрипте и в `kubernetes/ingress.yaml`.
