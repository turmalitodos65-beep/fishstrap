using System.Collections.Generic;
using Bloxstrap.Enums;

namespace Bloxstrap.Models
{
    public static class PerformancePresets
    {
        public static void ApplyPreset(string mode)
        {
            var flags = new Dictionary<string, object>();

            switch (mode)
            {
                case "Competitive": // FPS Máximo / Baixa Latência
                    flags["DFIntTaskSchedulerTargetFps"] = 240;
                    flags["FFlagDisablePostFx"] = true;
                    flags["FIntDebugForceMSAASamples"] = 1;
                    flags["DFFlagDebugRenderForceTechnologyVoxel"] = true;
                    flags["DFIntTextureQualityOverride"] = 0;
                    flags["FIntRenderShadowIntensity"] = 0;
                    break;

                case "Quality": // Gráficos / Iluminação Máxima
                    flags["DFIntTaskSchedulerTargetFps"] = 144;
                    flags["FFlagDisablePostFx"] = false;
                    flags["FIntDebugForceMSAASamples"] = 4;
                    flags["DFFlagDebugRenderForceTechnologyVoxel"] = false;
                    flags["DFIntTextureQualityOverride"] = 3;
                    flags["FIntRenderShadowIntensity"] = 100;
                    break;

                case "PowerSaver": // Modo Poupança (60 FPS estáveis)
                    flags["DFIntTaskSchedulerTargetFps"] = 60;
                    flags["FFlagDisablePostFx"] = true;
                    flags["FIntDebugForceMSAASamples"] = 1;
                    flags["DFIntTextureQualityOverride"] = 1;
                    break;
            }

            foreach (var flag in flags)
            {
                App.FastFlags.SetValue(flag.Key, flag.Value);
            }
            App.FastFlags.Save();
        }
    }
}
