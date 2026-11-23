
MinimalWebApp
Egyszerű ASP.NET Core Web API alkalmazás, amely a .NET 8 platformra épül.
Funkciók

- Hangulat lekérdezése REST API végponton keresztül
- OpenAPI támogatás
- Controller alapú architektúra
- Egyszerűen bővíthető új végpontokkal
Technológiák

- .NET 8
- ASP.NET Core Web API
- OpenAPI
- C#
Elérhető végpontok
Hangulat lekérdezése
GET /Mood
Példa válasz:
A világ hangulata: Cool
vagy
A világ hangulata: Remek
Fejlesztői környezet
Követelmények

- .NET 8 SDK
- Visual Studio 2022 vagy újabb
Projekt futtatása
A repository klónozása:
git clone https://github.com/vargasrac/MinimalWebApp.git
Belépés a projekt könyvtárába:
cd MinimalWebApp
Az alkalmazás indítása:
dotnet run
OpenAPI dokumentáció
Fejlesztői környezetben az OpenAPI dokumentáció az alkalmazás indulása után érhető el.
Jövőbeli fejlesztési tervek

- Health Check végpont
- Verzióinformáció végpont
- GitHub Actions build pipeline
- Automatikus Ubuntu deployment
- Docker támogatás
- Nginx reverse proxy konfiguráció
- HTTPS támogatás
Projekt célja
A projekt célja az ASP.NET Core Web API fejlesztés, Linux üzemeltetés és CI/CD folyamatok gyakorlása egy egyszerű, de fokozatosan bővíthető alkalmazáson keresztül.
Licenc
Szabadon felhasználható tanulási és oktatási célokra.
