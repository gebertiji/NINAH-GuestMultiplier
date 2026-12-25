using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using MelonLoader;
using Il2CppInterop.Runtime;
using Il2Cpp_Code.Infrastructure.Randomization;

[assembly: MelonInfo(typeof(GuestMultiplier.GuestMultiplierMod), "Guest Multiplier", "0.1.2", "Independent mod", null)]
[assembly: MelonGame("Trioskaz", "NoImNotAHuman")]

namespace GuestMultiplier
{
    public sealed class GuestMultiplierMod : MelonMod
    {
        private static readonly Stopwatch Clock = new Stopwatch();
        private readonly HashSet<int> observed = new HashSet<int>();
        private long nextScan = 3000;
        private bool apply = false;
        private int target = 5;
        private int minIndex = 0;
        private int maxIndex = 99;
        private int scans = 0;
        private bool warned = false;

        public override void OnInitializeMelon()
        {
            try
            {
                string path = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, "GuestMultiplier-v011.cfg");
                if (!File.Exists(path))
                    File.WriteAllText(path, "Apply=false\nTarget=5\nFirstIndex=0\nLastIndex=99\n");
                foreach (var line in File.ReadAllLines(path))
                {
                    var split = line.Split(new[]{'='}, 2);
                    if (split.Length != 2) continue;
                    string key = split[0].Trim(), v = split[1].Trim();
                    if (key == "Apply" && bool.TryParse(v, out bool b)) apply = b;
                    if (key == "Target" && int.TryParse(v, out int n)) target = Math.Clamp(n, 1, 20);
                    if (key == "FirstIndex" && int.TryParse(v, out int a)) minIndex = Math.Clamp(a, 0, 99);
                    if (key == "LastIndex" && int.TryParse(v, out int z)) maxIndex = Math.Clamp(z, 0, 99);
                }
                if (maxIndex < minIndex) maxIndex = minIndex;
                Log($"v0.1.2 initialized. Apply={apply}; target={target}; indices={minIndex}..{maxIndex}; NO Harmony hooks.");
                Clock.Restart();
            }
            catch (Exception e) { Log("Initialization failed: " + e.GetBaseException().Message); }
        }

        public override void OnUpdate()
        {
            if (!Clock.IsRunning || Clock.ElapsedMilliseconds < nextScan) return;
            nextScan = Clock.ElapsedMilliseconds + 2000;
            scans++;
            try
            {
                // Ask Unity for actual loaded ScriptableObject instances; don't
                // detour native managed wrappers or fabricate pointers.
                var objects = UnityEngine.Resources.FindObjectsOfTypeAll(Il2CppType.Of<RandomGenerationSettingsSOData>());
                if (objects == null) return;
                for (int i = 0; i < objects.Length; i++)
                {
                    var obj = objects[i];
                    if (obj == null) continue;
                    var settings = obj.TryCast<RandomGenerationSettingsSOData>();
                    if (settings == null) continue;
                    int id = obj.GetInstanceID();
                    if (observed.Contains(id)) continue;

                    var array = settings.RandomGuestsNumberByNights;
                    if (array == null) continue;
                    int count = array.Length;
                    if (count < 8 || count > 40)
                    {
                        Log($"Unexpected schedule length {count}; no write performed.");
                        observed.Add(id);
                        continue;
                    }
                    var before = new int[count];
                    for (int j=0; j<count; j++) before[j] = array[j];
                    observed.Add(id);
                    Log($"Asset '{obj.name}' (id={id}): [{string.Join(", ", before)}]");

                    if (before.Any(n => n < 0 || n > 10) || !before.Any(n => n > 0))
                    {
                        Log("Unexpected schedule numbers; refusing modification.");
                        continue;
                    }

                    if (!apply)
                    {
                        Log("READ-ONLY probe successful. No game data changed.");
                        continue;
                    }

                    var after = before.Select((n,j) =>
                        n > 0 && j >= minIndex && j <= maxIndex ? Math.Max(n,target) : n).ToArray();
                    if (before.SequenceEqual(after)) { Log("Schedule already at target."); continue; }
                    // Typed native array indexer, only after validation.
                    try
                    {
                        for (int j=0; j<count; j++)
                            if (before[j] != after[j]) array[j] = after[j];
                        for (int j=0; j<count; j++)
                            if (array[j] != after[j]) throw new InvalidOperationException("Readback mismatch");
                        Log($"Updated and verified: [{string.Join(", ", after)}]");
                    }
                    catch
                    {
                        for (int j=0; j<count; j++)
                            try { if (before[j] != after[j]) array[j] = before[j]; } catch { }
                        throw;
                    }
                }
                if (scans % 15 == 0 && observed.Count == 0)
                    Log("No loaded settings asset yet; waiting for game/menu.");
            }
            catch (Exception e)
            {
                if (!warned)
                {
                    warned = true;
                    Log("Probe failed: " + e.GetBaseException().Message);
                    Log("Polling disabled; no further attempts will be made.");
                }
                Clock.Stop();
            }
        }
        private static void Log(string message) => MelonLogger.Msg("[GuestMultiplier] " + message);
    }
}
