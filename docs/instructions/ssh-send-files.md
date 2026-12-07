# Отправка файлов на удаленную VM

```bash

# Сжатие
tar -czvf archive.tar.gz /папка

# Отправка по SSH
scp archive.tar.gz some-user@XXX.XXX.XXX.XXX:/home/some-user/

# Распаковка в существующую директорию 
tar -xzvf archive.tar.gz -C /путь/куда/распаковать
```
