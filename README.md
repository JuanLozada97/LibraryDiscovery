# LibraryDiscovery

API para descubrir libros a partir de un fragmento de texto (blob): extrae títulos, autores, ISBN, etc. y devuelve candidatos enlazados a Open Library, usando un plan generado por Gemini.

## Estructura

- **LibraryDiscovery.Api** – ASP.NET Core 8, controladores, Swagger.
- **LibraryDiscovery.Application** – Casos de uso (descubrimiento), planificación, matching, puertos.
- **LibraryDiscovery.Domain** – Modelos y contratos de dominio.
- **LibraryDiscovery.Infrastructure** – Cliente Open Library, cliente Gemini (planificador).

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Configuración

Variables/claves recomendadas:

- **GEMINI_API_KEY** – API key de Google AI (Gemini). Usada para el planificador que decide pasos de búsqueda.

Otras opciones en `appsettings.json` / `appsettings.Development.json`:

- **OpenLibrary** – `BaseUrl`, `SearchPath`, `UserAgent`.
- **Gemini** – `Model`, `TimeoutMs`.
- **Discovery** – `MaxResults`, `MaxSteps`, `MaxWorkFetches`, `MaxAuthorFetches`.

## Ejecución

```bash
cd src/LibraryDiscovery.Api
dotnet run
```

Swagger en desarrollo: `https://localhost:<puerto>/swagger`.

## API

### POST /api/Discovery

Cuerpo (JSON):

```json
{
  "blob": "Texto libre con título, autor, ISBN, etc."
}
```

Respuesta: lista de candidatos con título, autor, año, portada, enlaces a Open Library y una explicación breve del match.

## Licencia

Privado / según tu criterio.
