namespace GHelper.Mode
{
    internal class Modes
    {
        static Dictionary<string, string> settings = new Dictionary<string, string>
        {
            { "mode_base", "_" },
            { "mode_name", "_" },
            { "powermode", "string" },
            { "limit_total", "int" },
            { "limit_slow", "int" },
            { "limit_fast", "int" },
            { "limit_cpu", "int" },
            { "limit_crossload", "int" },
            { "limit_gpucpu", "int" },
            { "limit_cputemp", "int" },
            { "fan_profile_cpu", "string" },
            { "fan_profile_gpu", "string" },
            { "fan_profile_mid", "string" }, 
            { "gpu_power", "int" },
            { "gpu_boost", "int" },
            { "gpu_temp", "int" },
            { "gpu_core", "int" },
            { "gpu_memory", "int" },
            { "gpu_clock_limit", "int" },
            { "cpu_temp", "_" },
            { "cpu_uv", "_" },
            { "cpu_uv_cores", "_" },
            { "igpu_uv", "_" },
            { "auto_boost", "int" },
            { "auto_apply", "int" },
            { "auto_apply_power", "int" },
            { "auto_uv", "_" },
            { "hysteresis_up", "int" },
            { "hysteresis_down", "int" }
        };

        const int maxModes = 20;

        public static Dictionary<int, string> GetDictonary()
        {
            return GetList().ToDictionary(id => id, GetName);
        }

        // Optional ordered shortcuts. Fall back to the stock layout for invalid or missing IDs.
        public static List<int>? GetButtons()
        {
            var ids = AppConfig.GetString("mode_buttons")?.Split(',');
            if (ids == null || ids.Length is < 3 or > 4) return null;

            List<int> buttons = new();
            foreach (var id in ids)
            {
                if (!int.TryParse(id, out int mode) || mode < 0 || mode >= maxModes ||
                    !Exists(mode) || buttons.Contains(mode)) return null;

                buttons.Add(mode);
            }
            return buttons;
        }

        public static List<int> GetList()
        {
            List<int> modes = new() { 2, 0, 1 };
            for (int i = 3; i < maxModes; i++)
            {
                if (Exists(i)) modes.Add(i);
            }

            return modes;
        }

        public static void Remove(int mode)
        {
            if (GetButtons()?.Contains(mode) == true) AppConfig.Remove("mode_buttons");
            foreach (string clean in settings.Keys)
            {
                AppConfig.Remove(clean + "_" + mode);
            }
        }

        public static int Add()
        {
            int currentMode = GetCurrent();

            for (int i = 3; i < maxModes; i++)
            {
                if (Exists(i)) continue;

                AppConfig.Set("mode_base_" + i, GetCurrentBase());
                AppConfig.Set("mode_name_" + i, "Custom " + (i - 2));

                if (Exists(currentMode))
                {
                    foreach (var kvp in settings)
                    {
                        if (kvp.Value == "_") continue;

                        string sourceKey = kvp.Key + "_" + currentMode;
                        string targetKey = kvp.Key + "_" + i;

                        if (!AppConfig.Exists(sourceKey)) continue;

                        if (kvp.Value == "int")
                            AppConfig.Set(targetKey, AppConfig.Get(sourceKey));
                        else
                            AppConfig.Set(targetKey, AppConfig.GetString(sourceKey));
                    }
                }

                return i;
            }
            return -1;
        }

        public static void InitFullSpeed()
        {
            int vivoMode = Program.acpi.DeviceGet(AsusACPI.VivoBookMode);
            if (vivoMode < 0) return;
            Logger.WriteLine($"VivoBookMode: {vivoMode} (0x{vivoMode:X})");
            if ((vivoMode & 0x40000) == 0) return;

            for (int i = 3; i < maxModes; i++)
                if (GetBase(i) == AsusACPI.PerformanceFullSpeed) return;

            for (int i = 3; i < maxModes; i++)
            {
                if (Exists(i)) continue;
                AppConfig.Set("mode_base_" + i, AsusACPI.PerformanceFullSpeed);
                AppConfig.Set("mode_name_" + i, "Full Speed");
                return;
            }
        }

        public static int GetCurrent()
        {
            return AppConfig.Get("performance_mode");
        }

        public static bool IsCurrentCustom()
        {
            return GetCurrent() > 2;
        }

        public static void SetCurrent(int mode)
        {
            AppConfig.Set("performance_" + Program.PerformanceKey(), mode);
            AppConfig.Set("performance_mode", mode);
        }

        public static int GetCurrentBase()
        {
            return GetBase(GetCurrent());
        }

        public static string GetCurrentName()
        {
            return GetName(GetCurrent());
        }

        public static bool Exists(int mode)
        {
            return GetBase(mode) >= 0;
        }

        public static int GetBase(int mode)
        {
            if (mode >= 0 && mode <= 2)
                return mode;
            else
                return AppConfig.Get("mode_base_" + mode);
        }

        public static string GetName(int mode)
        {
            string name = AppConfig.GetString("mode_name_" + mode);
            if (!string.IsNullOrWhiteSpace(name)) return name;

            switch (mode)
            {
                case 0:
                    return Properties.Strings.Balanced;
                case 1:
                    return Properties.Strings.Turbo;
                case 2:
                    return Properties.Strings.Silent;
                default:
                    return "Custom " + (mode - 2);
            }
        }


        public static int GetNext(bool back = false, bool allModes = false)
        {
            var modes = allModes ? GetList() : GetButtons() ?? GetList();
            int index = modes.IndexOf(GetCurrent());

            if (back)
            {
                index--;
                if (index < 0) index = modes.Count - 1;
                return modes[index];
            }
            else
            {
                index++;
                if (index > modes.Count - 1) index = 0;
                return modes[index];
            }
        }
    }
}
