# Bug-Free Chainsaw

Desktop 3D TPP crime-drama prototype about the rise of Pablo Escobar and the Medellin cartel.

Target direction:

- Unity 6 URP as the shipping engine.
- Custom gameplay, mission, influence, heat, dialogue, and world-state systems.
- No custom renderer, physics engine, asset importer, or full world editor.
- Visual identity: Sun-Burnt Crime Noir, a stylized crime realism look built for modest hardware.

## First Milestone

The first playable target is **First Route**:

1. Pablo starts in Barrio/Hills.
2. He meets a contact.
3. He enters a vehicle and drives through a checkpoint route.
4. He completes a delivery in Industrial/Warehouses.
5. The world state updates influence and heat.

## Local Verification

The Unity editor is required to run the Unity EditMode and PlayMode tests. The pure mission/world-state domain smoke test can run without Unity:

```powershell
dotnet run --project tools/DomainSmokeTests/DomainSmokeTests.csproj
```

Expected output:

```text
Domain smoke tests passed.
```
