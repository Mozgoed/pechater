# pechater
Программа позволяет быстро напечатать текст в окне другого приложения

## Скачать

[![Скачать pechater.exe](https://img.shields.io/badge/Скачать-pechater.exe-brightgreen?style=for-the-badge)](https://github.com/Mozgoed/pechater/releases/latest/download/pechater.exe)

[Все релизы](https://github.com/Mozgoed/pechater/releases)

Для запуска нужен .NET Framework 4.8 или 4.8.1. Достаточно скачать один файл `pechater.exe`.

## Разработка

Создавайте рабочие ветки от `develop`. В этой ветке GitHub Actions собирает Debug и Release и запускает тесты без публикации.
После переноса проверенных изменений в `main` GitHub Actions повторно проверяет Release и публикует `pechater.exe`.

Для локальной сборки установите MSBuild и .NET Framework 4.8 Developer Pack.

```powershell
msbuild pechater.sln /p:Configuration=Release
.\pechater.Tests\bin\Release\pechater.Tests.exe
```
