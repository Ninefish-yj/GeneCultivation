using System;
using Code.Core;

namespace Code.Realm
{
    public static class EraBridge
    {
        private static bool _initialized = false;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;
            try
            {
                if (DSReflectionHelper.GetEraManager() == null)
                {
                    DSDebug.Warning("[EraBridge] era_manager 为空，纪元桥接不可用");
                    return;
                }
                DSDebug.Verbose("[EraBridge] 纪元桥接初始化完成");
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[EraBridge] 初始化失败: {e.Message}");
            }
        }

        public static bool SwitchToTranscendentAge()
        {
            try
            {
                var mgr = DSReflectionHelper.GetEraManager();
                if (mgr == null) return false;

                var trueGodAge = AssetManager.era_library.get("age_ds_transcendent");
                if (trueGodAge == null)
                {
                    DSDebug.Verbose("[EraBridge] 未找到 age_ds_transcendent");
                    return false;
                }

                mgr.setAgeToSlot(trueGodAge, 0);
                DSDebug.Verbose("[EraBridge] 已切换到超神纪元（age_ds_transcendent）");
                return true;
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[EraBridge] 切换到超神纪元失败: {e.Message}");
                return false;
            }
        }

        public static void OnTranscendenceBreakthrough(int newTier)
        {
            try
            {
                if (newTier >= 13)
                {
                    DSDebug.Verbose($"[EraBridge] 突破到{newTier}阶，切换到超神纪元");
                    SwitchToTranscendentAge();
                }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[EraBridge] 突破触发时代切换失败: {e.Message}");
            }
        }
    }
}
