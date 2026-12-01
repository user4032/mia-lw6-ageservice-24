# Розгортання SmartParking

Схема показує цільову архітектуру ЛР6. Вузли GitHub Actions існують лише протягом запуску workflow; API та MongoDB працюють у Railway. Фактичне розгортання потрібно підтвердити URL і логами сервісу.

На комп'ютері розробника розміщено Visual Studio, .NET SDK і вихідний код. Команда git push передає коміт у GitHub. Репозиторій зберігає solution, Dockerfile та workflow, що є артефактами розгортання.

GitHub Actions запускає Ubuntu runner. На ньому .NET SDK відновлює залежності, збирає solution і виконує unit-тести. Для інтеграційних тестів runner піднімає окремий service container MongoDB 7; тестові бази ізольовані й не використовують дані Railway. Job verify також перевіряє dotnet publish і зберігає TRX.

Лише після успішного verify job deploy отримує секрет RAILWAY_TOKEN і завантажує перевірений коміт через Railway CLI. Docker builder створює runtime-образ SmartParkingApi.dll. Залежність needs: verify зупиняє доставлення, якщо хоча б один тест невдалий. Для pull request виконуються перевірки без деплою.

Railway запускає ASP.NET Core API у Linux-контейнері. Платформа завершує TLS і маршрутизує HTTPS-запити на порт, переданий через PORT. Користувач відкриває Swagger або REST endpoints браузером. API звертається до MongoDB через приватну мережу, а дані бази зберігаються на volume /data/db.

Readiness /health/ready перевіряє зв'язок із MongoDB. Новий контейнер має пройти цей healthcheck, перш ніж стати доступним. Після CD workflow додатково запитує публічні /health/ready та /api/parking-zones.

Секрети й робочі дані не входять до Docker-образу. GitHub зберігає токен як Actions secret; Railway передає параметри MongoDb через environment variables. У схемі показано напрямок доставки артефактів і мережеві з'єднання, а не лише порядок кроків алгоритму.
