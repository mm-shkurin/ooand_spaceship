# Как запушить корсет и открыть PR

Папка: `Desktop/OOAnD_course` (чистый репозиторий под сдачу).

## 0. Создать пустой репо на GitHub

Например `mm-shkurin/OOAnD` (или новый). Скопировать URL.

## 1. Корсет уже на `main` (локально)

В этой папке уже есть git: ветка `main` = каркас, ветка `lab2/pr1_infrastructure` = решение ЛР 2 PR 1.

Если git ещё не инициализирован — см. команды в конце.

## 2. Привязать remote и запушить main

```powershell
cd $env:USERPROFILE\OneDrive\Desktop\OOAnD_course
git remote add origin https://github.com/<YOU>/OOAnD.git
git push -u origin main
```

## 3. Запушить ветку с ЛР и открыть PR

```powershell
git push -u origin lab2/pr1_infrastructure
gh pr create --base main --head lab2/pr1_infrastructure --title "lab2: PR1 infrastructure (GameScope, WorkerPool, AutoRegistrar)" --body "ЛР 2 / PR 1: GameScope, Register/RegisterOwned, ScopedCommand, WorkerPool, AutoRegistrar+.txt, Vector/Move."
```

Либо через GitHub UI: Compare & pull request → base `main`.

## 4. Преподавателю

Скинуть **URL Pull Request** (не ссылку на репозиторий целиком).

Дождаться зелёного CI (format, build, test, coverage ≥ 90%).

---

### Если нужно пересоздать git с нуля

```powershell
cd $env:USERPROFILE\OneDrive\Desktop\OOAnD_course
# корсет-only snapshot уже в ветке main; решение — в lab2/pr1_infrastructure
git remote add origin https://github.com/<YOU>/OOAnD.git
git push -u origin main
git push -u origin lab2/pr1_infrastructure
```
