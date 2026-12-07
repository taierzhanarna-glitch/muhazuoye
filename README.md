# Студенттерді басқару жүйесі — 7-апта Capstone

GitHub: https://github.com/taierzhanarna-glitch/muhazuoye

Бұл жоба ASP.NET Core MVC және .NET 10 негізінде жасалған студенттерді басқару жүйесі. Жүйеде тіркелу, кіру/шығу, Admin және Student рөлдері, рұқсатты тексеру, студенттер CRUD, іздеу, пагинация, аватар жүктеу, тест нәтижесін тіркеу және қазақша/қытайша тіл ауыстыру бар.

## Жүйелік талаптар

- .NET 10 SDK
- Visual Studio Community 2026 немесе PowerShell
- IIS үшін .NET 10 Hosting Bundle және ASP.NET Core Module

## Іске қосу

```powershell
dotnet restore
$env:Seed__AdminPassword = "өзінің-күрделі-admin-құпиясөзі"
$env:Seed__StudentPassword = "өзінің-күрделі-student-құпиясөзі"
dotnet run --launch-profile http
```

Браузерде `http://localhost:5244` ашыңыз. Құпиясөздер кодта, README-де немесе Git репозиторийінде сақталмайды. Егер `app.db` ішінде пайдаланушылар бұрыннан бар болса, seed-құпиясөздер қажет емес.

## Рөлдер және функциялар

- **Admin**: барлық студенттерді көру, қосу, өзгерту, жою, аты/мамандығы бойынша іздеу және беттер арасында ауысу.
- **Student**: өзінің профилін және аватарын өзгерту; Admin беттеріне кіре алмайды.
- **Файл тексеруі**: JPG, JPEG, PNG және 2 MB шегі.
- **Қауіпсіздік**: PBKDF2 құпиясөз хэші, Cookie Authentication, Production ExceptionHandler, HSTS және HTTPS redirection.
- **Тіл**: навигация мен негізгі беттерде 中文 / Қазақша ауыстырғышы бар.

## Дерекқор және Production тәртібі

Development кезінде ғана `DbInitializer` SQLite базасын және тест деректерін дайындайды. Production кезінде қолданба `EnsureCreated` орындамайды және кестелерді әр іске қосқанда өзгертпейді; база алдын ала миграция/SQL deployment арқылы дайын болуы керек.

```powershell
$env:ConnectionStrings__DefaultConnection = "Data Source=C:\secure\student-production.db"
$env:ASPNETCORE_ENVIRONMENT = "Production"
dotnet ./publish/作业7.dll
```

Production іске қоспас бұрын:

1. Дерекқордың backup көшірмесін жасаңыз.
2. Миграцияны staging ортада тексеріңіз.
3. Миграцияны бір рет, аудитпен орындаңыз.
4. Release smoke test іске қосыңыз.
5. Сәтсіздік болса, backup/алдыңғы Release арқылы rollback жасаңыз.

## Тест жоспары және дәлелдер

Сайттағы **Тест есебі** бөлімінде 12 сценарий бар: T01–T12. Әр тест үшін мәртебе, нақты нәтиже, ескерту және screenshot/evidence жолы тіркеледі. Бастапқы мәртебе — **Орындалмаған**; жүйе нәтижені автоматты түрде жалған `Өтті` деп қоймайды.

Толық есеп үлгісі: [`docs/TEST-REPORT-KK.md`](docs/TEST-REPORT-KK.md). Әр орындалған сценарийден кейін браузердің screenshot-ын `evidence/` бумасына сақтап, сайттағы «Дәлел жолы» өрісіне салыңыз.

## Нақты түзетілген мәселелер

1. HTTPS Development іске қосылмады: жергілікті сертификат/7139 порт мәселесі анықталды. Development үшін HTTP profile (`http://localhost:5244`) қолданылды, ал Production HTTPS redirect сақталды.
2. Ескі SQLite базасында `TestCases` кестесі болмады: `EnsureCreated` бар базаның схемасына жаңа кесте қоспайтыны анықталды. Development compatibility SQL қосылды, ал Production автоматты схема өзгертпейді.
3. Бұрын seed-құпиясөздер кодта болған: олар жойылып, `Seed__AdminPassword` және `Seed__StudentPassword` environment variable талап етілді.

## Release және IIS

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\publish.ps1
```

Немесе:

```powershell
dotnet publish -c Release -o .\publish
```

IIS қадамдары:

1. .NET 10 Hosting Bundle орнатыңыз.
2. IIS Application Pool үшін **No Managed Code** таңдаңыз.
3. Сайттың Physical Path мәнін `publish` бумасына қойыңыз.
4. App Pool identity үшін база және `wwwroot/uploads` бумаларына минималды рұқсат беріңіз.
5. Production environment variables-ты сервер арқылы беріңіз.
6. HTTPS binding және backup/rollback жоспарын тексеріңіз.

Publish дәлелдері `artifacts/publish-evidence.txt` файлына жазылады. Сервердің нақты URL-і мен screenshot-ы deployment жасалғаннан кейін қосылады.

## Қорғау жоспары (5–7 минут)

1. 1 минут: жүйе мақсаты және MVC қабаттары.
2. 2 минут: Admin студенттер CRUD, іздеу, пагинация және файл тексеруі.
3. 1 минут: Student профилі, рөлдік шектеу және тіл ауыстыру.
4. 1 минут: тест есебі, екі түзетілген қате және Debugger/ILogger дәлелдері.
5. 1–2 минут: Release publish, Production конфигурациясы, IIS No Managed Code және rollback.

Толық мәтін: [`docs/DEMO-KK.md`](docs/DEMO-KK.md).

## Commit және репозиторий дәлелі

Соңғы commit ID алу:

```powershell
git rev-parse HEAD
git status --short
git remote -v
```

Репозиторий: https://github.com/taierzhanarna-glitch/muhazuoye
