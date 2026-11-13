using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class HeroCity2017ProbeRecovery
{
    [Serializable] public class Row { public Vector3 position; public float[] rgbCoefficients; }
    [Serializable] public class Input { public Row[] rows; }
    [Serializable] public class Report { public int probes; public int coefficientsVerified; public int interpolatedCoefficientsVerified; public List<string> errors = new List<string>(); }
    public static void ValidateConvertedProbes()
    {
        string root = Directory.GetParent(Application.dataPath).FullName;
        var report = new Report();
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var input = JsonUtility.FromJson<Input>(File.ReadAllText(System.IO.Path.Combine(root, "Migration/light-probe-conversion-input.json")));
            var probes = AssetDatabase.LoadAssetAtPath<LightProbes>("Assets/Resources/Textures/LightProbes.asset");
            if (probes == null || probes.count != input.rows.Length) throw new InvalidOperationException("Converted probe count mismatch.");
            LightmapSettings.lightProbes = probes;
            report.probes = probes.count;
            var baked = probes.bakedProbes;
            var positions = probes.positions;
            for (int i = 0; i < probes.count; i++)
            {
                if ((positions[i] - input.rows[i].position).sqrMagnitude > 0.00000001f)
                    throw new InvalidOperationException("Original probe position changed: " + i);
                SphericalHarmonicsL2 interpolated;
                LightProbes.GetInterpolatedProbe(positions[i], null, out interpolated);
                for (int channel = 0; channel < 3; channel++)
                    for (int coefficient = 0; coefficient < 9; coefficient++)
                    {
                        float expected = input.rows[i].rgbCoefficients[coefficient * 3 + channel];
                        if (baked[i][channel, coefficient] != expected)
                            throw new InvalidOperationException("Original SH coefficient changed: " + i + ":" + channel + ":" + coefficient);
                        report.coefficientsVerified++;
                        if (Mathf.Abs(interpolated[channel, coefficient] - expected) > 0.002f)
                            throw new InvalidOperationException("Probe interpolation changed: " + i + ":" + channel + ":" + coefficient + " expected=" + expected + " actual=" + interpolated[channel, coefficient]);
                        report.interpolatedCoefficientsVerified++;
                    }
            }
        }
        catch (Exception e) { report.errors.Add(e.ToString()); Debug.LogException(e); }
        finally { EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); }
        File.WriteAllText(System.IO.Path.Combine(root, "Verification/light-probe-format-conversion.json"), JsonUtility.ToJson(report, true));
        EditorApplication.Exit(report.errors.Count == 0 ? 0 : 1);
    }
}
