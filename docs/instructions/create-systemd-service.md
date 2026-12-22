# Создание systemd-сервиса

## 1. Unit-файл

Создайте файл `/etc/systemd/system/myapp.service`:

```ini
[Unit]
Description=My App
After=network.target

[Service]
Type=exec
User=appuser
WorkingDirectory=/opt/myapp
ExecStart=/opt/myapp/myapp
Restart=on-failure

[Install]
WantedBy=multi-user.target
```

Замените `myapp`, `/opt/myapp` и `appuser` на свои значения. Пользователь `appuser` должен быть создан заранее — см. [Создание сервисного пользователя](add-service-user.md).

## 2. Запуск

```bash
sudo systemctl daemon-reload
sudo systemctl enable --now myapp
```

## 3. Проверка

```bash
systemctl status myapp
journalctl -u myapp -f
```

## 4. Дополнительно

Полное описание директив: [systemd.service](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html) или `man systemd.service`.
