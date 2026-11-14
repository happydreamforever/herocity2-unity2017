using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using UnityEditor;
using UnityEngine;

// Native resource/import audit only. Player input, rendering and prose quality
// have separate acceptance checks; this method never pretends to test gameplay.
public static class HeroCity2017EnglishAudit
{
    [Serializable] public class ConfigCheck
    {
        public string path;
        public int elements;
        public int attributes;
        public bool localizedResourceSelected;
    }
    [Serializable] public class Report
    {
        public string unity;
        public string scope = "Native UTF-8 Resources import, JSON schemas, English targets, overlay bounds and localized XML selection. Not gameplay, rendered-layout or editorial acceptance.";
        public int textRows;
        public int spriteRows;
        public int regions;
        public int duplicateTextKeys;
        public int duplicateSpriteKeys;
        public List<ConfigCheck> configs = new List<ConfigCheck>();
        public List<string> errors = new List<string>();
        public bool passed;
    }
    static readonly Regex Chinese = new Regex("[\\u3400-\\u9fff]");
    static Report report;
    static void Require(bool condition, string message)
    {
        if (!condition) report.errors.Add(message);
    }
    static TextAsset Resource(string path)
    {
        var asset = Resources.Load<TextAsset>(path);
        if (asset == null) throw new InvalidOperationException("Missing TextAsset Resources/" + path);
        return asset;
    }
    static string Utf8(TextAsset asset)
    {
        var decoded = new UTF8Encoding(false, true).GetString(asset.bytes).TrimStart('\ufeff');
        Require(decoded == asset.text.TrimStart('\ufeff'), "Native text decoding differs from strict UTF-8: " + asset.name);
        return decoded;
    }
    static bool Number(float value) { return !float.IsNaN(value) && !float.IsInfinity(value); }
    static void CheckText()
    {
        var table = JsonUtility.FromJson<HeroCityEnglish.Table>(Utf8(Resource("Localization/EnglishGameText")));
        Require(table != null && table.rows != null, "EnglishGameText has no rows array.");
        if (table == null || table.rows == null) return;
        report.textRows = table.rows.Length;
        Require(report.textRows >= 7000, "EnglishGameText has fewer than 7000 expected translations.");
        var keys = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < table.rows.Length; i++)
        {
            var row = table.rows[i];
            if (row == null) { report.errors.Add("Null EnglishGameText row: " + i); continue; }
            Require(!string.IsNullOrEmpty(row.source), "Empty translation source at row " + i);
            Require(!string.IsNullOrWhiteSpace(row.target), "Empty translation target at row " + i);
            Require(!Chinese.IsMatch(row.target ?? ""), "Chinese remains in EnglishGameText target row " + i);
            if (!keys.Add(row.source ?? "")) report.duplicateTextKeys++;
        }
        Require(report.duplicateTextKeys == 0, "Duplicate EnglishGameText source keys: " + report.duplicateTextKeys);
    }
    static void CheckSprites()
    {
        var table = JsonUtility.FromJson<EnglishSpriteLabels.Table>(Utf8(Resource("Localization/EnglishSpriteLabels")));
        Require(table != null && table.rows != null && table.rows.Length > 0, "EnglishSpriteLabels has no reviewed rows.");
        if (table == null || table.rows == null) return;
        report.spriteRows = table.rows.Length;
        var keys = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < table.rows.Length; i++)
        {
            var row = table.rows[i];
            if (row == null) { report.errors.Add("Null EnglishSpriteLabels row: " + i); continue; }
            string key;
            if (!string.IsNullOrEmpty(row.texture)) key = "texture|" + row.texture;
            else
            {
                Require(!string.IsNullOrEmpty(row.sprite), "Missing sprite identifier at row " + i);
                Require(!string.IsNullOrEmpty(row.atlas), "Missing atlas identifier/wildcard at row " + i);
                key = (row.atlas ?? "*") + "|" + row.sprite;
            }
            if (!keys.Add(key)) report.duplicateSpriteKeys++;
            Require(row.regions != null && row.regions.Length > 0, "No reviewed text regions at sprite row " + i);
            if (row.regions == null) continue;
            for (int j = 0; j < row.regions.Length; j++)
            {
                var region = row.regions[j];
                if (region == null) { report.errors.Add("Null region at sprite row " + i); continue; }
                report.regions++;
                string where = "sprite row " + i + " region " + j;
                Require(!string.IsNullOrWhiteSpace(region.target), "Missing English region label: " + where);
                Require(!Chinese.IsMatch(region.target ?? ""), "Chinese remains in region target: " + where);
                Require(Number(region.x) && Number(region.y) && Number(region.width) && Number(region.height), "Non-finite normalized bounds: " + where);
                Require(region.x >= 0f && region.y >= 0f && region.width > 0f && region.height > 0f &&
                    region.x + region.width <= 1.05f && region.y + region.height <= 1.05f,
                    "Invalid normalized text region bounds: " + where);
                Require(Number(region.red) && Number(region.green) && Number(region.blue) &&
                    region.red >= 0f && region.red <= 1f && region.green >= 0f && region.green <= 1f && region.blue >= 0f && region.blue <= 1f,
                    "Invalid mask color: " + where);
            }
        }
        Require(report.duplicateSpriteKeys == 0, "Duplicate EnglishSpriteLabels keys: " + report.duplicateSpriteKeys);
    }
    static void CheckConfig(string path)
    {
        var expected = Resource(path);
        // Unity 2017 has no TextAsset(string) constructor. A different imported
        // table is a safe sentinel and must never be destroyed as a temporary.
        var sentinel = Resource("Config/System/Audio");
        TextAsset selected = HeroCityEnglishConfig.Select(sentinel, path);
        var check = new ConfigCheck { path = path, localizedResourceSelected = selected == expected };
        report.configs.Add(check);
        Require(check.localizedResourceSelected, "Localized Resources table was not selected: " + path);
        var xml = new XmlDocument();
        xml.LoadXml(Utf8(selected));
        foreach (XmlNode node in xml.SelectNodes("//*"))
        {
            check.elements++;
            if (node.Attributes == null) continue;
            foreach (XmlAttribute attribute in node.Attributes)
            {
                check.attributes++;
                Require(!Chinese.IsMatch(attribute.Value), "Chinese display/config attribute remains: " + path + "/" + node.Name + "@" + attribute.Name);
            }
            foreach (XmlNode child in node.ChildNodes)
                if (child.NodeType == XmlNodeType.Text || child.NodeType == XmlNodeType.CDATA)
                    Require(!Chinese.IsMatch(child.Value ?? ""), "Chinese text node remains: " + path + "/" + node.Name);
        }
        Require(check.elements > 0, "Empty localized XML: " + path);
    }
    public static void Run()
    {
        report = new Report { unity = Application.unityVersion };
        try { CheckText(); } catch (Exception e) { report.errors.Add("Text resource audit: " + e.Message); }
        try { CheckSprites(); } catch (Exception e) { report.errors.Add("Sprite resource audit: " + e.Message); }
        foreach (string path in new[] { "Config/Games/army", "Config/System/text", "Config/UI/UILabelText", "Config/Maps/map_181003" })
            try { CheckConfig(path); } catch (Exception e) { report.errors.Add("XML audit " + path + ": " + e.Message); }
        report.passed = report.errors.Count == 0;
        string root = Directory.GetParent(Application.dataPath).FullName;
        Directory.CreateDirectory(System.IO.Path.Combine(root, "Verification"));
        File.WriteAllText(System.IO.Path.Combine(root, "Verification/english-native-audit.json"), JsonUtility.ToJson(report, true));
        Debug.Log("English native audit: text rows=" + report.textRows + ", sprite rows=" + report.spriteRows + ", regions=" + report.regions + ", errors=" + report.errors.Count);
        EditorApplication.Exit(report.passed ? 0 : 1);
    }
}
