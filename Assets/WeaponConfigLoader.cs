using System;
using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public sealed class WeaponConfigLoader : MonoBehaviour
{
    [SerializeField] private string url = "https://stepakiller.github.io/unity-remote-config/weapons.csv";
    [SerializeField] private string weaponId = "pistol";
    [SerializeField] private Weapon weapon = new Weapon();
    [SerializeField] private string source = "Loading";

    private bool loading;
    private GUIStyle heading;
    private GUIStyle label;

    private static string CachePath => Path.Combine(Application.persistentDataPath, "weapons.csv");

    private void Start() => Reload();

    public void Reload()
    {
        if (!loading)
            StartCoroutine(Load());
    }

    private IEnumerator Load()
    {
        loading = true;
        string error;
        if (Uri.TryCreate(url, UriKind.Absolute, out var address) &&
            address.Scheme == Uri.UriSchemeHttps)
        {
            using var request = UnityWebRequest.Get(address);
            request.timeout = 8;
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string csv = request.downloadHandler.text;
                if (WeaponCsv.TryRead(csv, weaponId, out var stats, out error))
                {
                    Apply("Remote", stats);
                    SaveCache(csv);
                    loading = false;
                    yield break;
                }
            }
            else
            {
                error = request.error;
            }
        }
        else
        {
            error = "Config URL must be a valid HTTPS address.";
        }

        Debug.LogWarning($"Remote weapon config unavailable: {error}", this);
        if (TryLoadCache(out var cached, out error))
        {
            Apply("Cache", cached);
        }
        else
        {
            Debug.LogError($"Local weapon config unavailable: {error} Using defaults.", this);
            Apply("Defaults", (8, 0.75f));
        }
        loading = false;
    }

    private bool TryLoadCache(out (int damage, float cooldown) stats, out string error)
    {
        try
        {
            return WeaponCsv.TryRead(File.ReadAllText(CachePath), weaponId, out stats, out error);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            stats = default;
            error = exception.Message;
            return false;
        }
    }

    private void SaveCache(string csv)
    {
        string temporaryPath = CachePath + ".tmp";
        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(temporaryPath, csv);
            if (File.Exists(CachePath))
                File.Replace(temporaryPath, CachePath, null);
            else
                File.Move(temporaryPath, CachePath);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Debug.LogWarning($"Could not save the weapon config cache: {exception.Message}", this);
        }
    }

    private void Apply(string configSource, (int damage, float cooldown) stats)
    {
        source = configSource;
        weapon.Apply(stats.damage, stats.cooldown);
        Debug.Log($"[{source}] {weaponId}: damage={weapon.Damage}, cooldown={FormatCooldown()} s", this);
    }

    private string FormatCooldown() => weapon.Cooldown.ToString(CultureInfo.InvariantCulture);

    private void OnGUI()
    {
        heading ??= new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold };
        label ??= new GUIStyle(GUI.skin.label) { fontSize = 17 };

        GUILayout.BeginArea(new Rect(30, 30, Mathf.Min(620, Screen.width - 60), 270), GUI.skin.box);
        GUILayout.Label("Weapon config", heading);
        GUILayout.Label($"Weapon: {weaponId}", label);
        GUILayout.Label($"Damage: {weapon.Damage}    Cooldown: {FormatCooldown()} s", label);
        GUILayout.Label($"Source: {(loading ? "Loading" : source)}", label);
        GUI.enabled = !loading;
        url = GUILayout.TextField(url);
        if (GUILayout.Button("Reload config", GUILayout.Height(32)))
            Reload();
        GUI.enabled = true;
        GUILayout.EndArea();
    }
}
