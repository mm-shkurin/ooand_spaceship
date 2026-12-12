# Как сдать ЛР во внешний репо

Папка: `Desktop/OOAnD_course` → remote `https://github.com/mm-shkurin/ooand_spaceship`.

## ЛР 3 (сейчас)

Ветка: `lab3/auth-shoot-login` (repo, Authorizer, Torpedo, Shoot Macro, login/token).

```powershell
cd $env:USERPROFILE\OneDrive\Desktop\OOAnD_course
git push -u origin lab3/auth-shoot-login
# issue + PR (нужен gh):
gh issue create -R mm-shkurin/ooand_spaceship --title "lab3: game auth shoot login" --body "ЛР 3: IGameObjectRepository, TreeAuthorizer, Torpedo/Shoot Macro, login/token (04). Coverage > 90%.

Made with [Cursor](https://cursor.com)"
gh pr create -R mm-shkurin/ooand_spaceship --base main --head lab3/auth-shoot-login --title "lab3: auth, shoot, login" --body "Closes #<N>`n`nЛР 3: repository, authorizer, torpedo, Shoot=Macro, login/token. База: PR1 в main + сервер/Rotate из Studies."
```

Либо GitHub UI: Issues → New → затем Compare & pull request base `main`.

Преподавателю — **URL Pull Request**. Дождаться зелёного CI (format, build, test, coverage ≥ 90%).

## Ранее

- PR 1: `lab2/pr1_infrastructure` → смержен в `main`.
