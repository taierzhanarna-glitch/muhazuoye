# Қорғау сценарийі (5–7 минут)

## 1. Жоба мақсаты — 1 минут

ASP.NET Core MVC .NET 10 студенттерді басқару жүйесі. Қабаттар: Controller, View, Model, EF Core SQLite және Cookie Authentication.

## 2. Негізгі функциялар — 2 минут

Admin ретінде кіріп, студенттер тізімін көрсетіңіз: қосу, көру, өзгерту, жою, аты/мамандығы бойынша іздеу, pagination және JPG/PNG avatar тексеруі.

## 3. Қауіпсіздік — 1 минут

Student рөлі Admin бетіне кіре алмайды. Құпиясөз PBKDF2 арқылы хэштеледі. Production-да ExceptionHandler, HSTS және HTTPS redirect бар. Seed құпиясөздері environment variable арқылы беріледі.

## 4. Тест және debugging — 1 минут

T01–T12 тест есебін ашыңыз. Екі түзетілген мәселені түсіндіріңіз: HTTPS Development іске қосылмауы және ескі SQLite схемасының жаңа TestCases кестесін білмеуі. Debug output, RequestId және ILogger дәлелдерін көрсетіңіз.

## 5. Release/IIS — 1–2 минут

`dotnet publish -c Release -o ./publish` командасын көрсетіңіз. IIS Application Pool параметрі — No Managed Code. Production базасы publish алдында backup және explicit migration арқылы дайындалады. Сәтсіз release кезінде rollback жасалады.

## Қойылатын сұрақтарға жауап

- Неліктен Development пен Production бөлек? Development debug ыңғайлы, Production Stack Trace көрсетпейді және схемаға автоматты өзгеріс енгізбейді.
- Неліктен әр request сайын migration жасалмайды? Қате migration, lock және деректердің бұзылу қаупі бар.
- Неліктен құпиясөз кодта жоқ? Git тарихынан жойылмай қалуы мүмкін, сондықтан environment variable/secret store қолданылады.
