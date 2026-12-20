# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

- The solution file `inventory.cars.slnx` uses the XML solution format and needs a recent .NET SDK (projects target `net10.0`).
- Client libraries in `inventory.cars.site/wwwroot/lib` (Bootstrap, jQuery, jquery-validation) are vendored into the repo, not managed by npm or LibMan.
- There is no test project yet; add any new project to `inventory.cars.slnx`.
- Work happens on `dev`; `master` is the main branch for PRs.
- Keep all UI elements in `inventory.cars.site`. API rules live in `inventory.cars.api/CLAUDE.md`; UI design rules in `inventory.cars.site/CLAUDE.md`.
