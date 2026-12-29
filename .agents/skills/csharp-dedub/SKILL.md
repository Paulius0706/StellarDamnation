---
name: csharp-dedub
description: Use this skill when writing or modifying C# code in this project.
---

## No duplicated implementations

- Never repeat a function implementation. If two classes need the same function, extract it into a shared helper and have both classes redirect (delegate) to it.
- The helper should live in a shared location that both classes can reach.

## Helper visibility

- Prefer making the helper visible only to the specified shared object namespace (e.g. `internal` class/extension methods, or a namespace-scoped helper class).
- If the classes are in different namespaces, visibility rules do not matter — just place the helper where both can use it (e.g. a shared/common namespace or folder).

## Example

```csharp
// Before: duplicated logic in two classes
// After: single implementation in a helper, both classes redirect to it
internal static class HexHelpers
{
    public static HexCoordinate Neighbor(HexCoordinate hex, HexDirection direction) { /* single implementation */ }
}

public class HexMap
{
    public HexCoordinate GetNeighbor(HexCoordinate hex, HexDirection direction) => HexHelpers.Neighbor(hex, direction);
}
```