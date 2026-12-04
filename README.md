# ЛР6 AgeService

Денис Ожиховський, ПІ-241, номер у списку 24.

Логіку AgeService з попередньої роботи збережено: IsAdult перевіряє поріг 18 років,
YearsToRetirement рахує роки до налаштовуваного навчального порога (типово 60).
Значення 60 є умовою програмного прикладу, а не твердженням про законодавство.

## Проєкти

- Lw6.AgeService — логіка AgeService.
- Lw6.AgeServiceApi — HTTP-обгортка, Swagger і healthcheck.
- Lw6.AgeService.Tests — лише 13 unit-тестів AgeService.

База даних та інтеграційні тести Mongo2Go для цього прикладу не потрібні.

## Запуск

Відкрити Lw6Solution.sln у Visual Studio. Startup Project — Lw6.AgeServiceApi.
Для тестів відкрити Test → Test Explorer → Run All Tests.

```powershell
dotnet build Lw6Solution.sln -c Release
dotnet test Lw6.AgeService.Tests/Lw6.AgeService.Tests.csproj -c Release
dotnet run --project Lw6.AgeServiceApi -- --urls http://localhost:5096
```

Swagger: http://localhost:5096/swagger

## HTTP-методи

- GET /health/ready — Healthy та service = AgeService.
- GET /api/age/is-adult?age=17 — isAdult = false.
- GET /api/age/is-adult?age=18 — isAdult = true.
- GET /api/age/years-to-retirement?age=20 — yearsToRetirement = 40.
- GET /api/age/years-to-retirement?age=60&retirementAge=65 — yearsToRetirement = 5.
- Некоректний вік або навчальний поріг — HTTP 400.

## Демонстрація падіння

У Lw6.AgeService.Tests/AgeServiceTddTests.cs змінити
`[InlineData(17, false)]` на `[InlineData(17, true)]`, зберегти й запустити тести.
Очікувано: 12 Passed, 1 Failed, Expected True / Actual False.
Повернути false — усі 13 тестів мають пройти.

Для демонстрації у GitHub Actions потрібні commit і push кожної версії.
Workflow спочатку виконує verify; deploy залежить від нього через needs: verify.
Невдалий тест блокує deploy. DEPLOY_ENABLED має залишатися false, доки не
налаштовані RAILWAY_TOKEN, RAILWAY_SERVICE_ID та API_URL і не відновлено Actions.
Локальний запуск F5 не запускає unit-тести автоматично.

## Railway

Dockerfile збирає саме Lw6.AgeServiceApi. PORT передає Railway; API слухає
0.0.0.0. Healthcheck — /health/ready. Swagger увімкнений у Production.
railway.toml задає Dockerfile, healthcheck та перезапуск після помилки.

Фактичні результати локальних HTTP-перевірок — Evidence/local-http.json.
Звіт і скріншоти мають відображати реальний стан: базовий ручний деплой
не замінює демонстрацію автоматичного CD з GitHub Actions.
