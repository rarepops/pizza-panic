# pizza-panic

A local-multiplayer couch driving game where up to four players race around a
procedurally generated city delivering pizzas. Built in Unity by a team of
IT University of Copenhagen students over a few weeks in November 2017. Its
working title was **deliver-this**.

> ### ⚠️ Source archive — art and audio are missing
>
> This repository is a **code archive**. The original binary assets (textures,
> sprites, 3D road/building models, audio, the controller plug-in DLLs, and the
> city source `.psd`) were stored in Git LFS, and those LFS objects were never
> preserved — they 404 on the old BitBucket remote and the upstream
> `Jalict/deliver-this` repository no longer exists. The dead LFS pointers and
> their `.meta` files have been stripped from history. What remains is the full
> C# source, the scenes and prefabs (Unity YAML), the project settings, and the
> one image that happened to be committed outside LFS (`Wallpaper.PNG`).
>
> The project will open in Unity but render with missing meshes/materials. It is
> published for the **code and design**, not as a runnable build.

## How it works

- **Drive and deliver.** Each player controls a car with a proper little vehicle
  model — torque/steering/downforce, a rechargeable **boost**, and a **fuel**
  gauge that drains faster the longer a round runs. Delivering refuels you, so
  you have to keep working to stay alive.
- **Procedural city.** `CityGenerator` reads a texture pixel-by-pixel ("Tex to
  City") and lays down road tiles — straights, turns, crossings, T-splits — plus
  randomly stacked buildings (bottom / middle / roof prefabs), factories, and
  diners. Editing the source image reshapes the whole map.
- **Objective system.** Each player is given a rotating **pickup → exchange →
  deliver** objective for a resource (a pizza), with a floating **objective
  pointer / arrow** (both screen-space and world-space variants) guiding them to
  the next spot. `ResourceHandler` spawns and recycles resources around the city.
- **Couch competition.** Split-screen cameras, a character/car select menu with
  per-player colored cars, loss & restart handling, randomized horns, tyre
  screech tied to drifting, and a controller **cheat code** combo.

## Controls

Built for **Xbox 360 / XInput controllers** (up to four, via the bundled
XInputDotNet plug-in); one player can also use the keyboard. Steer, accelerate,
brake, boost, and honk; the cheat-code input is a button sequence on the pad.

## Project layout

```
Assets/
  Scripts/
    CityGenerator.cs / City.cs / RoadKernels.cs   # texture -> tiled city
    Vehicle.cs / PlayerInput.cs                    # driving + XInput, boost, fuel
    Objective.cs / Pickup.cs / Exchange.cs /
      Deliver.cs / Resource.cs / ResourceHandler.cs # delivery loop
    ObjectivePointer/                              # screen- & world-space arrows
    CameraSplitter.cs / RPGCamera.cs               # split-screen
    PlayerInstantiater*.cs / PlayerOptIn.cs        # menu & joining
    GameManager.cs / LevelManager.cs / Music.cs    # flow, scoring, audio
  Scenes/        # City, CityWithStartMenu, CharacterSelectMenu, + test scenes
  Textures/Wallpaper.PNG                           # the one surviving image
Packages/ , ProjectSettings/                       # Unity 2017.3 project
```

## Running it

Open the folder with **Unity 2017.3** (`ProjectSettings/ProjectVersion.txt`
pins `2017.3.0b10`) and load `Assets/Scenes/CityWithStartMenu.unity`. Because the
art and audio assets are gone (see the note above), expect missing meshes and
materials — the value here is the source, not a playable build. Plug in Xbox
controllers for multiplayer.

## Credits

A team project by **Rares-Sebastian Popa**, **Frans Peter Larsen**,
**Mads Engberg**, **Sven Santema**, and **Jalict** (whose `deliver-this`
repository the project was originally built on) at the IT University of
Copenhagen, November 2017.

> *"SHOULD BE EASY TO DO"* — Sven Santema

## License

Copyright © 2017–2026 Rares-Sebastian Popa, Frans Peter Larsen, Mads Engberg,
Sven Santema, and the deliver-this team.

Licensed under the [PolyForm Strict License 1.0.0](LICENSE.md) — you may read and
run the software for noncommercial purposes, but may not distribute it or
distribute modified versions. See [LICENSE.md](LICENSE.md) for the full terms.
