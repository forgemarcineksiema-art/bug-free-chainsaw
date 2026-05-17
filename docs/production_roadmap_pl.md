# Pablo / Medellin - Roadmap Produkcyjny

## Milestone 0: Fundament Repo i Unity

Status: rozpoczęty w tym commicie.

Zakres:

- Unity 6 URP manifest i podstawowe ProjectSettings.
- Git LFS dla assetow binarnych.
- Core domain: mission runner, world state, region influence/heat.
- Runtime Unity: interakcje, pojazd, mission trigger, HUD, greybox builder.
- Smoke test lokalny przez `dotnet`.

## Milestone 1: First Route Playable

Cel: jedna grywalna sekwencja od startu do konsekwencji.

Zakres:

- Wygenerowac scene przez menu `Pablo Medellin/Create Dev Greybox Scene`.
- Dopiac podstawowy Input System asset albo pozostawic fallback WASD/E.
- Usprawnic enter/exit vehicle.
- Dodac prosta kamere follow.
- Zrobic manualny pass wydajnosci na laptopie.
- Uruchomic Unity EditMode i PlayMode tests.

Acceptance:

- Gracz przechodzi First Route bez recznego ustawiania obiektow w scenie.
- HUD pokazuje misje i influence/heat.
- Po dostawie `first_route_complete` jest ustawione.

## Milestone 2: Sun-Burnt Crime Noir Art Pass

Cel: greybox przestaje wygladac jak techniczna makieta.

Zakres:

- Proste modularne bryly barrio, centrum i magazynow.
- Paleta kolorow regionow.
- Decale, szyldy, slupy, barykady, droga, murki.
- Low/mid-poly auto i sylwetka Pablo.
- Color grading i baked/faked lighting pod URP.

Acceptance:

- Screenshot od razu komunikuje Medellin/crime/noir, nie genericki prototyp.
- Mapa zachowuje pustke tras, ale ma czytelne punkty orientacyjne.

## Milestone 3: Influence / Heat Gameplay

Cel: misje zmieniaja swiat, nie tylko checkboxy.

Zakres:

- Region screen lub mapa.
- Heat wpływa na checkpointy i patrol pressure.
- Influence odblokowuje kontakty albo bezpieczniejsze trasy.
- Kontakt Hernan ma loyalty/fear i prosty dialog po misji.

Acceptance:

- Ten sam przejazd czuje sie inaczej przy wyzszym heat.
- Gracz rozumie, ze wladza Pablo ma cene.

## Milestone 4: Pitch + Recruitment Build

Cel: pokazac projekt komus z zewnatrz.

Zakres:

- 60-90 sekund capture z First Route.
- EN one-pager aktualizowany do realnego builda.
- Lista potrzebnych rol: environment art, animation, audio, Unity gameplay.
- Ryzyka prawne i historyczne spisane jako osobny gate.
