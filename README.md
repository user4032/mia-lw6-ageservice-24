# ЛР6 Налаштування CI/CD для SmartParking

Ожиховський Денис, номер у списку **24**. У методичці ЛР6 окремі варіанти за номером не задані. Використано SmartParking із ЛР5; AgeService для варіанта 24 + 5 = 29 збережений разом із тестами.

## Розгорнутий навчальний API

- Swagger: https://mia-lw6-smartparking-24-production.up.railway.app/swagger
- Готовність API та MongoDB: https://mia-lw6-smartparking-24-production.up.railway.app/health/ready
- Railway project: https://railway.com/project/e7453ef3-7fcd-4a54-bf1e-aad2193ba7a6

API та MongoDB розгорнуті в Railway production на пробному кредиті. GitHub autodeploy вимкнений. Повний CD зараз не активований: GitHub не запускає Actions через billing-блокування акаунта, а Railway не дозволяє створити project token до верифікації акаунта. Workflow підготовлений; успішний серверний запуск CI/CD ще потрібно продемонструвати після усунення цих обмежень.

## Локальний запуск

Потрібні .NET 8 SDK та MongoDB. MongoDB за замовчуванням: `mongodb://localhost:27017`.

```powershell
dotnet restore Lw6Solution.sln
dotnet build Lw6Solution.sln -c Release --no-restore
dotnet test Lw6Solution.sln -c Release --no-build
dotnet run --project SmartParkingApi --no-launch-profile -- --urls http://localhost:5086
```

Відкрийте `http://localhost:5086/swagger`. Інтеграційні тести на Windows запускають власну тимчасову MongoDB через Mongo2Go. Наявність постійно запущеної MongoDB для тестів не потрібна.

Для зовнішньої **тестової** MongoDB задайте `MONGODB_TEST_CONNECTION_STRING`. Тести створюють ізольовані бази `smart_parking_test_<guid>` і видаляють тільки ці бази після перевірки. У CI використовується MongoDB 7 у service container на Ubuntu.

## Що автоматизовано

`.github/workflows/deploy.yml` запускається при push у main, pull request до main і вручну. Job `verify` виконує restore → build → 63 unit-тести → 18 інтеграційних тестів → publish. Файли TRX зберігаються як артефакт навіть після падіння тестів.

Job `deploy` має `needs: verify`: помилка збірки чи будь-якого тесту блокує його. Деплой дозволено тільки для main, поза pull request, і після встановлення repository variable `DEPLOY_ENABLED=true`. До підключення реального сервісу цей job пропускається; це ще не свідчить про виконаний CD.

## Підключення Railway

1. Увійдіть у свій Railway з доступним тарифом чи кредитом. Створіть окремий навчальний проєкт і додайте MongoDB.
2. Додайте API з цього GitHub-репозиторію. Root Directory залиште `/`: Dockerfile у корені сам вибирає `SmartParkingApi/SmartParkingApi.csproj` із solution.
3. Додайте API variables:
   - `MongoDb__ConnectionString=${{MongoDB.MONGO_URL}}` — якщо сервіс бази названо MongoDB;
   - `MongoDb__DatabaseName=smart_parking_lw6`;
   - `ASPNETCORE_ENVIRONMENT=Production`.
4. У Deploy settings задайте Healthcheck Path `/health/ready`, timeout 120 секунд, restart On Failure. Згенеруйте домен для API; базу залиште доступною через приватну мережу Railway.
5. Перевірте `/swagger`, `/health/ready` та `/api/parking-zones` на публічному домені. Додайте тестову зону в Swagger, прочитайте й видаліть її.
6. Для CD через GitHub Actions додайте repository secrets `RAILWAY_TOKEN` (project token потрібного environment) та `RAILWAY_SERVICE_ID`. Токен не додавайте до коду або звіту.
7. Додайте repository variables `API_URL=https://<ваш-домен>` і `DEPLOY_ENABLED=true`.
8. Вимкніть незалежний GitHub autodeploy у Railway, щоб залишився один шлях деплою — job після успішних тестів. Якщо натомість обираєте вбудований autodeploy, обов'язково ввімкніть Wait for CI і вимкніть job deploy, щоб уникнути подвійного розгортання.

`PORT` задається платформою. API перевіряє його значення і слухає `0.0.0.0`. `/health/live` перевіряє запуск процесу; `/health/ready` додатково виконує MongoDB ping і повертає 503, якщо база недоступна. Зелений live без ready не означає, що весь API працездатний.

Dockerfile використовує офіційні .NET 8 образи, окремі етапи build/runtime й користувача `app`. JWT не додавався: цей навчальний API не містить JWT-автентифікації, тому приклади JwtSettings із методички до нього не застосовуються.

## Перевірка блокування регресії

Після першого успішного CD:

1. У `Lw6.UnitTests/AgeServiceTddTests.cs` тимчасово змініть `[InlineData(17, false)]` на `[InlineData(17, true)]`, зробіть commit і push у main.
2. Дочекайтеся завершення GitHub Actions: один unit-тест має впасти; `Deploy to Railway` має бути **skipped** через невдалий `verify`.
3. Збережіть скрін помилки та job, що пропущений. На Railway перевірте, що новий деплой цього коміту не з'явився.
4. Поверніть `false`, зробіть commit/push; дочекайтеся зелених тестів, CD і `/health/ready` = 200.

Проміжний хибний тест потрібен лише для демонстрації. Фінальна версія тесту має залишитися правильною.

## Діаграма і джерела

`Docs/deployment.drawio` — редагована UML Deployment Diagram. `Docs/deployment.png` та `.svg` — її експорт. `Docs/deployment-description.md` пояснює вузли і з'єднання.

- Методичка: https://docs-mai.vercel.app/docs/labs/lw6_deployment
- .NET у GitHub Actions: https://docs.github.com/en/actions/tutorials/build-and-test-code/net
- Railway Dockerfile: https://docs.railway.com/builds/dockerfiles
- Railway CLI для CD: https://docs.railway.com/cli/deploying
- Railway Wait for CI: https://docs.railway.com/deployments/github-autodeploys

Під час перевірки за HTTPS виправлено Location у відповіді POST: API повертає відносне посилання на створену зону, тому проксі не переводить клієнта на HTTP. Окремий інтеграційний тест перевіряє цю поведінку. Інтеграційні класи використовують спільну fixture в одній xUnit collection, щоб одночасний запуск Mongo2Go не створював конфліктів.
