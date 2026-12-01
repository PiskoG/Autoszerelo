# Autószerelő munkanyilvántartó

Webes alkalmazás egy autószerelő műhely ügyfeleinek és javítási munkáinak nyilvántartására, munkaóra-becsléssel.

## Technológiák
- .NET 10
- **Backend:** ASP.NET Core Web API (controllerek), Entity Framework Core + SQLite, Swagger
- **Frontend:** Blazor Standalone WebAssembly
- **Tesztek:** xUnit, NSubstitute (service-ek), in-memory SQLite (repositoryk)

## Projektek
| Projekt   | Szerepe |
|---        |---      |
| `Autoszerelo.Api` | Web API: controllerek → service-ek (üzleti logika) → repositoryk (adatelérés) |
| `Autoszerelo.Contracts` | Közös DTO-k és validációs szabályok (a backend és a frontend is használja) |
| `Autoszerelo.Frontend` | Blazor WebAssembly felület |
| `Autoszerelo.Tests`  | Unit tesztek |

## Futtatás
1. `dotnet build`
2. Indítsd el az API-t (`Autoszerelo.Api`, **http** profil) → http://localhost:5000/swagger
   Az adatbázis (`autoszerelo.db`) induláskor automatikusan létrejön.
3. Indítsd el a frontendet (`Autoszerelo.Frontend`, **http** profil).

Tesztek: `dotnet test`

## Munkaóra-becslés
**Képlet:** kategória óraszáma × kor szorzó × súlyosság szorzó × leterheltség szorzó

A követelményben átfedő tartományhatárokat **alul zárt, felül nyitott** intervallumként értelmeztük:

| Kor (év)  | Szorzó    |   | Nem befejezett munkák | Szorzó| 
|           |           |---|                       |       |
| 0–4       | 0.5       |   | 0–1                   | 1.0   |
| 5–9       | 1.0       |   | 2–4                   | 1.2   |
| 10–19     | 1.5       |   | 5–6                   | 1.4   |
| 20+       | 2.0       |   | 7+                    | 2.0   |

- A kor = aktuális év − gyártási év.
- A leterheltség a **már meglévő** nem befejezett munkák száma (az éppen felvett vagy módosított munka nélkül).
- A becslés felvételkor kerül kiszámításra és tárolásra. Módosításkor csak akkor számolódik újra, ha a kategória, a gyártási év vagy a súlyosság megváltozik.

## Üzleti szabályok
- Új munka mindig **Felvett munka** állapotban indul.
- Az állapot csak egy lépést léphet előre: Felvett munka → Elvégzés alatt → Befejezett.
- **Befejezett** állapothoz kötelező a javítási napló.
- A munka ügyfele módosításkor nem cserélhető. Ügyfél törlésekor a munkái is törlődnek.
- A gyártási év 1900 és az aktuális év között lehet. A rendszám formátuma `ABC-123`.

## Validáció
A szabályok a közös `Contracts` projektben vannak (DataAnnotations + `IValidatableObject`), így a **frontend** (Blazor `EditForm`) és a **backend** (`[ApiController]`, 400-as válasz) ugyanazokat ellenőrzi. Az üzleti szabályokat a service réteg is kikényszeríti.