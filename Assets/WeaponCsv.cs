using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

internal static class WeaponCsv
{
    private const string Field = @"[ \t]*(?:""((?:[^""]|"""")*)""|([^"",\r\n]*?))[ \t]*";
    private static readonly Regex Row = new Regex("^" + Field + "," + Field + "," + Field + "$");

    internal static bool TryRead(string csv, string weaponId, out (int damage, float cooldown) stats, out string error)
    {
        stats = default;
        using var reader = new StringReader(csv.TrimStart('\uFEFF'));
        if (!TryFields(reader.ReadLine(), out var header) ||
            header[0] != "id" || header[1] != "damage" || header[2] != "cooldown")
        {
            error = "Expected CSV header id,damage,cooldown.";
            return false;
        }

        var ids = new HashSet<string>(StringComparer.Ordinal);
        bool found = false;
        string line;
        int lineNumber = 1;
        while ((line = reader.ReadLine()) != null)
        {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (!TryFields(line, out var fields) || string.IsNullOrWhiteSpace(fields[0]) || !ids.Add(fields[0]) ||
                !int.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int damage) || damage < 0 ||
                !float.TryParse(fields[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float cooldown) ||
                !float.IsFinite(cooldown) || cooldown <= 0f)
            {
                error = $"Invalid values or duplicate ID on CSV line {lineNumber}.";
                return false;
            }

            if (fields[0] == weaponId)
            {
                stats = (damage, cooldown);
                found = true;
            }
        }

        error = found ? null : $"No weapon with ID '{weaponId}'.";
        return found;
    }

    private static bool TryFields(string line, out string[] fields)
    {
        var match = Row.Match(line ?? string.Empty);
        fields = null;
        if (!match.Success)
            return false;

        fields = new string[3];
        for (int i = 0; i < fields.Length; i++)
        {
            var quoted = match.Groups[i * 2 + 1];
            fields[i] = quoted.Success
                ? quoted.Value.Replace("\"\"", "\"")
                : match.Groups[i * 2 + 2].Value;
        }

        return true;
    }
}
