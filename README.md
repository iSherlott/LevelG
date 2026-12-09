# LevelG

Experimental procedural 2D world renderer built with C# and Windows Forms.

## Purpose

This independent prototype explores procedural world generation, chunk loading and 2D gameplay. Procedural chunk generation and streaming, player collisions, a camera, and a minimap.

## Run locally

Windows and the .NET 8 SDK with Windows Forms support. There are no explicit third-party NuGet package dependencies in this baseline.

    dotnet build LevelG.csproj
    dotnet run --project LevelG.csproj

A / D to move and Space to jump.

## Project timeline and status

The earliest available local commit is dated 2026-01-24. The published source baseline is dated 2026-01-25. This is an experimental portfolio snapshot; no support or release schedule is promised.

Build verified on Windows: no errors; one nullable-reference warning in chunk persistence. Gameplay was not tested.

This is a source snapshot with a new Git history. It omits the unverified artwork and uncommitted local work.

## Permissions

The author's original source is visible for review. Use, modification or redistribution requires prior written permission by email from [Sherlott Silva](https://github.com/iSherlott), subject to any conditions specified in that permission. Third-party dependencies and tools remain subject to their own licenses.