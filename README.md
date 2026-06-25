# SingletonKit

A tiny, self-contained **MonoBehaviour singleton** base for Unity. Lazy auto-create on first
access, one-time scene lookup, `DontDestroyOnLoad`, and a guard that prevents re-spawn after
destruction. **Zero dependencies** (only `UnityEngine`), `namespace MyCore`.

Extracted and cleaned from a production game's `MySingleton` — the project-specific
`SingletonTracker` coupling was removed so this is a true drop-in.

## Install

Add via Package Manager UI (*Add package from git URL…*) or `Packages/manifest.json`:
```json
"com.mycore.singletonkit": "https://github.com/thinhtranbmt/singletonkit-unity.git#v0.1.0"
```
Drop `#v0.1.0` to track `main`.

## Usage

```csharp
using MyCore;

public class AudioManager : MySingleton<AudioManager>
{
    public void Play(string clip) { /* ... */ }
}

// anywhere:
AudioManager.Instance.Play("click");

if (MySingleton<AudioManager>.IsActive) { /* exists and not destroyed */ }
```

Need lifecycle hooks? Override and chain to base:
```csharp
protected override void Awake()
{
    base.Awake();      // sets the instance + DontDestroyOnLoad
    // your init
}

protected override void OnDestroy()
{
    // your cleanup
    base.OnDestroy();  // clears the instance, blocks re-spawn
}
```

## Behaviour notes
- First `Instance` access does a one-time `FindObjectOfType<T>()`; if none exists, it creates a
  new `GameObject` and adds the component.
- After the instance is destroyed, `Instance` returns `null` (with a warning) instead of
  silently recreating it — avoids "zombie" singletons during teardown/quit.
- `Instance` is not thread-safe; call it from the main thread (standard for MonoBehaviours).

## License
See [LICENSE.md](LICENSE.md) (MIT).
