# StellarDamnation

Goal is to create strategy game with maps and stuff.
By default it will be a board game using hexagonal tiles.

For now it will be a prototype.

## Projects

All projects should be named `StellarDamnation.<projectType>`.

- **StellarDamnation.Game** — C# game project library where game logic will live.
- **StellarDamnation.Api** — Web API having the game as a library; it will only format all data to be sent/received.
- **StellarDamnation.AppHost** — Aspire app host.
- **StellarDamnation.Web** — (demo) web page that uses Vite + React + TypeScript.

## Details

- On the web, use [hey-api/openapi-ts](https://heyapi.dev/openapi-ts/) to automatically serialize all types.
- On the game side, all data will be stored in a SQLite file for now (at least).
- In the API project, use OpenAPI; each API should have a separate file. API groups should be separated by folders.

## Skills

- [csharp-dedup](Skills/csharp-dedup.md) — when writing C# code, never repeat function implementations; extract shared helpers that classes redirect to.
- [tickets](Skills/tickets.md) — ticket workflow for big tasks.

## Future

The game will eventually be integrated into Godot, but first we need to check if all things will work out this way. that why API project exist as middle man 
