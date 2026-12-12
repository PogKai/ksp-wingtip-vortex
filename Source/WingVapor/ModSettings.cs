using System;
using System.Globalization;
using System.IO;
using KSP.UI.Screens;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace VortexVapor
{
    // Player toggles and intensity dials, saved to PluginData/settings.cfg.
    public static class ModSettings
    {
        public const float MaxIntensity = 2f;

        static bool loaded;
        static bool vortexOn = true, vaporOn = true, vaporSheet = true, contrailOn = true, wakeBreakup = true;
        static float vortexIntensity = 1f, vaporIntensity = 1f, sheetDepth = 1f, vortexLength = 1f, vortexWidth = 1f;
        static float vortexSensitivity = 1f, vaporSensitivity = 1f;
        static float contrailStrength = 1f, contrailLength = 1f, contrailWidth = 1f, contrailStart = 1f;

        // The high-altitude contrail regime by ambient temperature: fully developed at or below Cold,
        // none above Warm; the band never narrows below BandMin. Per body, the band is lifted to what
        // the atmosphere can reach (ContrailBand).
        public const float ContrailTempWarmK = 253f, ContrailTempColdK = 233f, ContrailBandMinK = 12f;
        // Start = 0% moves the warm edge up this far (contrails start lower), 200% moves it down.
        public const float ContrailStartRangeK = 15f;

        // Set by the setters; the window saves shortly after the last change.
        public static bool Dirty;
        public static float ChangedAt;

        // What the effects multiply their strength by: 0 when off.
        public static float VortexScale { get { Ensure(); return vortexOn ? vortexIntensity : 0f; } }
        public static float VaporScale { get { Ensure(); return vaporOn ? vaporIntensity : 0f; } }

        public static bool VortexOn { get { Ensure(); return vortexOn; } set { Ensure(); if (vortexOn != value) { vortexOn = value; Touch(); } } }
        public static bool VaporOn { get { Ensure(); return vaporOn; } set { Ensure(); if (vaporOn != value) { vaporOn = value; Touch(); } } }
        public static float VortexIntensity { get { Ensure(); return vortexIntensity; } set { Ensure(); value = Clamp(value); if (vortexIntensity != value) { vortexIntensity = value; Touch(); } } }
        public static float VaporIntensity { get { Ensure(); return vaporIntensity; } set { Ensure(); value = Clamp(value); if (vaporIntensity != value) { vaporIntensity = value; Touch(); } } }

        public static float VortexSensitivity { get { Ensure(); return vortexSensitivity; } set { Ensure(); value = Clamp(value); if (vortexSensitivity != value) { vortexSensitivity = value; Touch(); } } }
        public static float VaporSensitivity { get { Ensure(); return vaporSensitivity; } set { Ensure(); value = Clamp(value); if (vaporSensitivity != value) { vaporSensitivity = value; Touch(); } } }
        // The slider's 0..2 as a factor on the load the effect reads: x0.5 at 0%, x1 at 100%, x2 at 200%.
        public static float VortexSensitivityGain { get { Ensure(); return Mathf.Pow(2f, vortexSensitivity - 1f); } }
        public static float VaporSensitivityGain { get { Ensure(); return Mathf.Pow(2f, vaporSensitivity - 1f); } }
        // Multipliers of the craft-scaled wake life and tube width, and the long-wave breakup of old wakes.
        public static float VortexLength { get { Ensure(); return vortexLength; } set { Ensure(); value = Clamp(value); if (vortexLength != value) { vortexLength = value; Touch(); } } }
        public static float VortexWidth { get { Ensure(); return vortexWidth; } set { Ensure(); value = Clamp(value); if (vortexWidth != value) { vortexWidth = value; Touch(); } } }
        public static bool WakeBreakup { get { Ensure(); return wakeBreakup; } set { Ensure(); if (wakeBreakup != value) { wakeBreakup = value; Touch(); } } }

        // Wing vapor raymarched (true) or drawn as the legacy particle puffs (false), and how high the
        // raymarched vapor stands off the wing, as a share of the default.
        public static bool VaporSheet { get { Ensure(); return vaporSheet; } set { Ensure(); if (vaporSheet != value) { vaporSheet = value; Touch(); } } }
        public static float SheetDepth { get { Ensure(); return sheetDepth; } set { Ensure(); value = Clamp(value); if (sheetDepth != value) { sheetDepth = value; Touch(); } } }

        // High-altitude contrails, a group of their own: on/off, then multipliers of the default look.
        public static bool ContrailOn { get { Ensure(); return contrailOn; } set { Ensure(); if (contrailOn != value) { contrailOn = value; Touch(); } } }
        public static float ContrailStrength { get { Ensure(); return contrailStrength; } set { Ensure(); value = Clamp(value); if (contrailStrength != value) { contrailStrength = value; Touch(); } } }
        public static float ContrailLength { get { Ensure(); return contrailLength; } set { Ensure(); value = Clamp(value); if (contrailLength != value) { contrailLength = value; Touch(); } } }
        public static float ContrailWidth { get { Ensure(); return contrailWidth; } set { Ensure(); value = Clamp(value); if (contrailWidth != value) { contrailWidth = value; Touch(); } } }
        public static float ContrailStart { get { Ensure(); return contrailStart; } set { Ensure(); value = Clamp(value); if (contrailStart != value) { contrailStart = value; Touch(); } } }

        // Kelvin the warm edge of the band moves by: positive when contrails are set to start lower.
        public static float ContrailStartShiftK { get { Ensure(); return (1f - contrailStart) * ContrailStartRangeK; } }

        static float Clamp(float v) { return Mathf.Clamp(v, 0f, MaxIntensity); }
        static void Touch() { Dirty = true; ChangedAt = Time.unscaledTime; }

        public static void ResetToDefaults()
        {
            Ensure();
            vortexOn = vaporOn = vaporSheet = contrailOn = wakeBreakup = true;
            contrailStart = 1f;
            ApplyPreset(1f, 1f, 1f);
        }

        // Sets every strength, length and width dial; switches and the contrail start are left alone.
        public static void ApplyPreset(float strength, float length, float width, float sensitivity = 1f)
        {
            Ensure();
            vortexSensitivity = vaporSensitivity = Clamp(sensitivity);
            vortexIntensity = vaporIntensity = contrailStrength = Clamp(strength);
            vortexLength = contrailLength = Clamp(length);
            vortexWidth = contrailWidth = Clamp(width);
            sheetDepth = 1f;
            Touch();
        }

        static void Ensure()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                string path = FilePath();
                if (path == null || !File.Exists(path)) return;
                ConfigNode node = ConfigNode.Load(path);
                if (node == null) return;
                vortexOn = ReadBool(node, "vortexEnabled", true);
                vaporOn = ReadBool(node, "vaporEnabled", true);
                vortexIntensity = Clamp(ReadFloat(node, "vortexIntensity", 1f));
                vaporIntensity = Clamp(ReadFloat(node, "vaporIntensity", 1f));
                vortexLength = Clamp(ReadFloat(node, "vortexLength", 1f));
                vortexSensitivity = Clamp(ReadFloat(node, "vortexSensitivity", 1f));
                vaporSensitivity = Clamp(ReadFloat(node, "vaporSensitivity", 1f));
                vortexWidth = Clamp(ReadFloat(node, "vortexWidth", 1f));
                wakeBreakup = ReadBool(node, "wakeBreakup", true);
                vaporSheet = ReadBool(node, "vaporSheet", true);
                sheetDepth = Clamp(ReadFloat(node, "sheetDepth", 1f));
                contrailOn = ReadBool(node, "contrailEnabled", true);
                contrailStrength = Clamp(ReadFloat(node, "contrailStrength", 1f));
                contrailLength = Clamp(ReadFloat(node, "contrailLength", 1f));
                contrailWidth = Clamp(ReadFloat(node, "contrailWidth", 1f));
                contrailStart = Clamp(ReadFloat(node, "contrailStart", 1f));
            }
            catch (Exception e) { Debug.Log("[VORTEX] settings: could not read, using defaults: " + e.Message); }
        }

        public static void Save()
        {
            Dirty = false;
            try
            {
                string path = FilePath();
                if (path == null) return;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                var node = new ConfigNode("WingtipVortexSettings");
                node.AddValue("vortexEnabled", vortexOn.ToString());
                node.AddValue("vaporEnabled", vaporOn.ToString());
                node.AddValue("vortexIntensity", vortexIntensity.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("vaporIntensity", vaporIntensity.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("vortexLength", vortexLength.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("vortexSensitivity", vortexSensitivity.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("vaporSensitivity", vaporSensitivity.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("vortexWidth", vortexWidth.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("wakeBreakup", wakeBreakup.ToString());
                node.AddValue("vaporSheet", vaporSheet.ToString());
                node.AddValue("sheetDepth", sheetDepth.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("contrailEnabled", contrailOn.ToString());
                node.AddValue("contrailStrength", contrailStrength.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("contrailLength", contrailLength.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("contrailWidth", contrailWidth.ToString("F2", CultureInfo.InvariantCulture));
                node.AddValue("contrailStart", contrailStart.ToString("F2", CultureInfo.InvariantCulture));
                node.Save(path);
            }
            catch (Exception e) { Debug.Log("[VORTEX] settings: could not save: " + e.Message); }
        }

        // The contrail band of a body in kelvin: the coldest air its temperature curve reaches lifts the cold
        // edge, so the band is reachable; non-positive samples are discarded (rescale mods can leave the
        // curve undefined at the top).
        public static void ContrailBand(CelestialBody body, out float cold, out float warm, out float minT, out float maxT)
        {
            cold = ContrailTempColdK; warm = ContrailTempWarmK; minT = ContrailTempColdK; maxT = ContrailTempWarmK;
            if (body == null || !body.atmosphere) return;
            double depth = body.atmosphereDepth;
            float lo = float.MaxValue, hi = float.MinValue;
            for (int s = 0; s <= 48; s++)
            {
                float t = (float)body.GetTemperature(depth * s / 48.0);
                if (t <= 1f || float.IsNaN(t) || float.IsInfinity(t)) continue;
                if (t < lo) lo = t;
                if (t > hi) hi = t;
            }
            if (lo == float.MaxValue) { lo = ContrailTempColdK; hi = ContrailTempWarmK; }
            minT = lo; maxT = hi;
            cold = Mathf.Max(ContrailTempColdK, lo);
            warm = Mathf.Max(ContrailTempWarmK, cold + ContrailBandMinK);
        }

        // The warm edge actually used: the body's, moved by the Start setting, never closer to the cold edge than BandMin.
        public static float ContrailWarmEdge(float cold, float bodyWarm)
        {
            return Mathf.Max(bodyWarm + ContrailStartShiftK, cold + ContrailBandMinK);
        }

        // About how high (km above sea level) contrails begin on this body with the current Start setting; -1 when the
        // air never gets that cold, NaN without an atmosphere. Cached until the body or the setting changes.
        static CelestialBody startBody;
        static float startFor = -1f, startKm;
        public static float ContrailStartKm(CelestialBody body)
        {
            if (body == null || !body.atmosphere) return float.NaN;
            Ensure();
            if (body == startBody && contrailStart == startFor) return startKm;
            startBody = body; startFor = contrailStart; startKm = -1f;
            float cold, warm, lo, hi;
            ContrailBand(body, out cold, out warm, out lo, out hi);
            float edge = ContrailWarmEdge(cold, warm);
            double depth = body.atmosphereDepth;
            for (int s = 0; s <= 400; s++)
            {
                double h = depth * s / 400.0;
                if (body.GetTemperature(h) <= edge) { startKm = (float)(h / 1000.0); break; }
            }
            return startKm;
        }

        // Next to the Plugins folder, like verbose.txt.
        static string FilePath()
        {
            string plugins = Path.GetDirectoryName(typeof(ModSettings).Assembly.Location);
            string root = plugins != null ? Path.GetDirectoryName(plugins) : null;
            return root != null ? Path.Combine(Path.Combine(root, "PluginData"), "settings.cfg") : null;
        }

        static bool ReadBool(ConfigNode node, string key, bool fallback)
        {
            bool v;
            return bool.TryParse(node.GetValue(key), out v) ? v : fallback;
        }

        static float ReadFloat(ConfigNode node, string key, float fallback)
        {
            float v;
            return float.TryParse(node.GetValue(key), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : fallback;
        }
    }

    // Settings window in flight: app-launcher button or Alt+V.
    [KSPAddon(KSPAddon.Startup.Flight, false)]
    public class ModSettingsWindow : MonoBehaviour
    {
        const int WindowId = 0x57545601;
        const float SaveDelay = 1f;   // s after the last change
        const float WindowWidth = 320f, BodyHeight = 170f;

        Rect rect = new Rect(140f, 140f, 290f, 10f);
        bool open, uiHidden;
        ApplicationLauncherButton button;
        Texture2D icon;

        void Start()
        {
            GameEvents.onGUIApplicationLauncherReady.Add(AddButton);
            GameEvents.onGUIApplicationLauncherDestroyed.Add(RemoveButton);
            GameEvents.onHideUI.Add(HideUI);
            GameEvents.onShowUI.Add(ShowUI);
            if (ApplicationLauncher.Ready) AddButton();
        }

        void OnDestroy()
        {
            GameEvents.onGUIApplicationLauncherReady.Remove(AddButton);
            GameEvents.onGUIApplicationLauncherDestroyed.Remove(RemoveButton);
            GameEvents.onHideUI.Remove(HideUI);
            GameEvents.onShowUI.Remove(ShowUI);
            RemoveButton();
            if (icon != null) Destroy(icon);
            if (ModSettings.Dirty) ModSettings.Save();
        }

        void HideUI() { uiHidden = true; }
        void ShowUI() { uiHidden = false; }

        void AddButton()
        {
            if (button != null || ApplicationLauncher.Instance == null) return;
            if (icon == null) icon = MakeIcon();
            button = ApplicationLauncher.Instance.AddModApplication(
                OnOpen, OnClose, null, null, null, null, ApplicationLauncher.AppScenes.FLIGHT, icon);
        }

        void RemoveButton()
        {
            if (button != null && ApplicationLauncher.Instance != null)
                ApplicationLauncher.Instance.RemoveModApplication(button);
            button = null;
        }

        void OnOpen() { open = true; }

        void OnClose()
        {
            open = false;
            if (ModSettings.Dirty) ModSettings.Save();
        }

        void Update()
        {
            bool alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            if (alt && Input.GetKeyDown(KeyCode.V))
            {
                // Through the button, so it stays lit with the window.
                if (button != null) { if (open) button.SetFalse(true); else button.SetTrue(true); }
                else { open = !open; if (!open && ModSettings.Dirty) ModSettings.Save(); }
            }

            // One write after a slider drag, not hundreds.
            if (ModSettings.Dirty && Time.unscaledTime - ModSettings.ChangedAt > SaveDelay) ModSettings.Save();
        }

        void OnGUI()
        {
            if (!open || uiHidden) return;
            GUI.skin = HighLogic.Skin;
            // Follows the game's UI scale setting.
            float scale = Mathf.Clamp(GameSettings.UI_SCALE, 0.5f, 3f);
            Matrix4x4 before = GUI.matrix;
            GUIUtility.ScaleAroundPivot(new Vector2(scale, scale), Vector2.zero);
            rect = GUILayout.Window(WindowId, rect, Draw, "Wingtip Vortex " + global::WingtipVortex.ModVersion, GUILayout.Width(WindowWidth));
            GUI.matrix = before;
            rect.x = Mathf.Clamp(rect.x, 0f, Screen.width / scale - 60f);
            rect.y = Mathf.Clamp(rect.y, 0f, Screen.height / scale - 40f);
        }

        void Draw(int id)
        {
            if (heading == null) heading = new GUIStyle(GUI.skin.toggle) { richText = true };
            if (note == null) note = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = false, clipping = TextClipping.Clip };
            if (tabStyle == null) tabStyle = new GUIStyle(GUI.skin.button) { richText = true };

            GUILayout.Space(4f);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Look", GUILayout.Width(40f));
            if (GUILayout.Button(new GUIContent("Subtle", "Fainter, shorter and thinner than the default."))) ModSettings.ApplyPreset(0.6f, 0.7f, 0.8f, 0.75f);
            if (GUILayout.Button(new GUIContent("Default", "Every dial back to 100%."))) ModSettings.ApplyPreset(1f, 1f, 1f);
            if (GUILayout.Button(new GUIContent("Cinematic", "Stronger, longer and thicker than the default."))) ModSettings.ApplyPreset(1.3f, 1.6f, 1.2f, 1.25f);
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            float tabWidth = (WindowWidth - GUI.skin.window.padding.horizontal - 2f * tabStyle.margin.left) / 3f;
            GUILayout.BeginHorizontal();
            TabButton(0, "Vortices", "Wingtip vortices", ModSettings.VortexOn, tabWidth);
            TabButton(1, "Vapor", "Wing vapor", ModSettings.VaporOn, tabWidth);
            TabButton(2, "Contrails", "High-altitude contrails", ModSettings.ContrailOn, tabWidth);
            GUILayout.EndHorizontal();

            // Fixed height, so the window is the same size on every tab.
            GUILayout.BeginVertical(GUILayout.Height(BodyHeight));
            if (tab == 0)
            {
                ModSettings.VortexOn = GUILayout.Toggle(ModSettings.VortexOn, " <b>Wingtip vortices</b>", heading);
                bool vortices = ModSettings.VortexOn;
                ModSettings.VortexIntensity = IntensityRow("Strength", "How bright the tip vortices are.", ModSettings.VortexIntensity, vortices);
                ModSettings.VortexSensitivity = IntensityRow("Sensitivity", "How readily vortices appear; higher shows them in gentler turns.", ModSettings.VortexSensitivity, vortices);
                ModSettings.VortexLength = IntensityRow("Length", "How long a vortex stays visible.", ModSettings.VortexLength, vortices);
                ModSettings.VortexWidth = IntensityRow("Width", "How thick the vortex is.", ModSettings.VortexWidth, vortices);
                bool was = GUI.enabled;
                GUI.enabled = was && vortices;
                ModSettings.WakeBreakup = GUILayout.Toggle(ModSettings.WakeBreakup, new GUIContent(" Natural wake breakup", "Old wakes go wavy and pinch into segments."));
                GUI.enabled = was;
            }
            else if (tab == 1)
            {
                ModSettings.VaporOn = GUILayout.Toggle(ModSettings.VaporOn, " <b>Wing vapor</b>", heading);
                ModSettings.VaporIntensity = IntensityRow("Density", "How thick the vapor over the wing looks.", ModSettings.VaporIntensity, ModSettings.VaporOn);
                bool raymarched = !Legacy;
                ModSettings.VaporSensitivity = IntensityRow("Sensitivity", "How readily vapor forms; higher forms it in gentler turns.", ModSettings.VaporSensitivity, ModSettings.VaporOn && raymarched);
                ModSettings.SheetDepth = IntensityRow("Height", "How far the vapor stands off the wing.", ModSettings.SheetDepth, ModSettings.VaporOn && raymarched);
                bool wasEnabled = GUI.enabled;
                GUI.enabled = wasEnabled && ModSettings.VaporOn;
                ModSettings.VaporSheet = !GUILayout.Toggle(Legacy, new GUIContent(" Legacy particle vapor", "The older particle puffs in place of the new vapor."));
                GUI.enabled = wasEnabled;
            }
            else
            {
                ModSettings.ContrailOn = GUILayout.Toggle(ModSettings.ContrailOn, " <b>High-altitude contrails</b>", heading);
                bool contrails = ModSettings.ContrailOn;
                ModSettings.ContrailStrength = IntensityRow("Strength", "How bright the contrails are.", ModSettings.ContrailStrength, contrails);
                ModSettings.ContrailLength = IntensityRow("Length", "How long a contrail lasts.", ModSettings.ContrailLength, contrails);
                ModSettings.ContrailWidth = IntensityRow("Width", "How thick a contrail is.", ModSettings.ContrailWidth, contrails);
                ModSettings.ContrailStart = IntensityRow("Starts", "The altitude where contrails begin; right is higher.", ModSettings.ContrailStart, contrails, StartText());
            }
            GUILayout.EndVertical();

            GUILayout.Space(10f);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Defaults")) ModSettings.ResetToDefaults();
            if (GUILayout.Button("Close"))
            {
                if (button != null) button.SetFalse(true); else OnClose();
            }
            GUILayout.EndHorizontal();
            // Fixed height, so the window does not jump as the pointer moves.
            if (Event.current.type == EventType.Repaint) tip = GUI.tooltip;
            GUILayout.Label(string.IsNullOrEmpty(tip) ? "Alt+V opens and closes this window." : tip, note, GUILayout.Height(16f));
            GUI.DragWindow();
        }

        GUIStyle heading, note, tabStyle;
        string tip;
        static int tab;   // 0 vortices, 1 vapor, 2 contrails; kept between scenes

        // A tab; greyed while its effect is switched off.
        void TabButton(int index, string label, string effect, bool on, float width)
        {
            var content = new GUIContent(on ? label : "<color=#909090>" + label + "</color>", effect + (on ? "." : ", switched off."));
            if (GUILayout.Toggle(tab == index, content, tabStyle, GUILayout.Width(width))) tab = index;
        }

        // Where contrails begin on the body being flown, shown on the Starts row in place of a percentage.
        static string StartText()
        {
            float km = ModSettings.ContrailStartKm(FlightGlobals.currentMainBody);
            if (float.IsNaN(km)) return "n/a";
            if (km < 0f) return "never";
            return km.ToString("F1", CultureInfo.InvariantCulture) + " km";
        }
        static bool Legacy { get { return !ModSettings.VaporSheet; } }

        // 0 to MaxIntensity in 5% steps, snapping to 100%; greyed out while its effect is off.
        static float IntensityRow(string label, string tooltip, float value, bool enabled, string valueText = null)
        {
            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && enabled;
            GUILayout.BeginHorizontal();
            GUILayout.Label(new GUIContent(label, tooltip), GUILayout.Width(78f));
            float raw = GUILayout.HorizontalSlider(value, 0f, ModSettings.MaxIntensity);
            GUILayout.Label(valueText ?? Mathf.RoundToInt(value * 100f) + "%", GUILayout.Width(44f));
            GUILayout.EndHorizontal();
            GUI.enabled = wasEnabled;
            // Unchanged until dragged, so a saved 0.97 is not rounded by drawing the window.
            if (raw == value) return value;
            float v = Mathf.Round(raw * 20f) / 20f;
            return Mathf.Abs(v - 1f) < 0.06f ? 1f : v;
        }

        // A wing seen from ahead with its tip vortex rolling up off the tip, white, 38x38 like the
        // stock launcher icons; drawn here (4x4 samples a pixel), no asset to ship.
        static Texture2D MakeIcon()
        {
            const int n = 38, sub = 4, coil = 240;
            // The wing, root at the left edge tapering to the tip; KSP's textures run bottom-up.
            var wing = new[] { new Vector2(1f, 21f), new Vector2(15f, 19.7f), new Vector2(15f, 18.3f), new Vector2(1f, 16f) };
            // The vortex: a spiral out from its core to the tip, 2.4 turns.
            var spiral = new Vector2[coil];
            for (int k = 0; k < coil; k++)
            {
                float f = 1f - k / (coil - 1f);
                float r = 0.6f + 9.9f * f, a = Mathf.PI + f * 2.4f * 2f * Mathf.PI;
                spiral[k] = new Vector2(25.5f + r * Mathf.Cos(a), 19f - r * Mathf.Sin(a));
            }
            var tex = new Texture2D(n, n, TextureFormat.ARGB32, false);
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float sum = 0f;
                    for (int sy = 0; sy < sub; sy++)
                        for (int sx = 0; sx < sub; sx++)
                        {
                            var q = new Vector2(x + (sx + 0.5f) / sub, y + (sy + 0.5f) / sub);
                            float near = float.MaxValue;
                            for (int k = 0; k + 1 < coil; k++) near = Mathf.Min(near, SegmentDistance(q, spiral[k], spiral[k + 1]));
                            sum += Inside(q, wing) ? 1f : Mathf.Clamp01(1.5f - near);
                        }
                    px[y * n + x] = new Color(1f, 1f, 1f, sum / (sub * sub));
                }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        static bool Inside(Vector2 p, Vector2[] poly)
        {
            bool c = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
                if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) c = !c;
            return c;
        }

        static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            return (p - (a + t * ab)).magnitude;
        }
    }
}
