# Unity Remote Config

Open the project in Unity 6000.4.0f1, open `Assets/ConfigDemo.unity` and enter Play mode. The `Weapon Config` object shows the active weapon and source in the Inspector. The same values appear in the Game view and Console.

[Published CSV](https://stepakiller.github.io/unity-remote-config/weapons.csv)

Set a broken URL in the Game view and click **Reload config** to test the cache fallback. The last valid CSV is stored as `weapons.csv` in `Application.persistentDataPath`. With an empty cache, the defaults are 8 damage and 0.75 seconds.
