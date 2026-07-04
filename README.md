# page-object-lab

Учебный проект: Page Object Model на Selenium + NUnit.

## Что тестируем

Публичная страница для практики автоматизации: https://the-internet.herokuapp.com/login

- `LoginPage.cs` — Page Object: прячет локаторы элементов страницы (`By.Id`, `By.CssSelector`) за понятными методами (`Login(username, password)`, `GetFlashMessageText()`). Тесты не знают про сами селекторы — только вызывают методы страницы.
- `LoginTests.cs` — два сценария:
  - успешный логин (`tomsmith` / `SuperSecretPassword!`) → сообщение об успехе
  - неверные креды → сообщение об ошибке

## Как запустить

Требуется установленный Google Chrome (тесты запускаются в headless-режиме, окно браузера не появится).

```
cd PageObjectLab
dotnet test
```

Selenium 4.x сам определяет версию установленного Chrome и подтягивает подходящий driver (Selenium Manager) — вручную скачивать/настраивать ChromeDriver не нужно.

## Известный нюанс

Если на машине уже есть **другой, устаревший** `chromedriver.exe` где-то в `PATH` (например, от старого курса/проекта) — он может перехватить выбор раньше Selenium Manager и вызвать ошибку вида:
```
session not created: This version of ChromeDriver only supports Chrome version XXX
Current browser version is YYY
```
Решение: найти его (`where chromedriver` в cmd/PowerShell) и убрать с `PATH` (переименовать/удалить файл, либо поправить переменную `PATH`) — тогда Selenium Manager сам скачает актуальную версию.
