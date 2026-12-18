using System;
using Yx.ModSdk;

namespace CardDowngrade
{
    /// <summary>
    /// 卡牌降级：备战与斗法时把其它道友的卡牌样式降级为基础样式，自己的不变，不动战斗逻辑。
    /// </summary>
    public sealed partial class ModMain : YxMod
    {
        bool _initialized;

        public override void OnLoad(ModContext ctx)
        {
            Initialize(ctx);
        }

        public override void OnGameReady()
        {
            EnsureInitialized();
#if YX_GAME
            UpdateGame();
#endif
        }

        public override void OnUpdate()
        {
            EnsureInitialized();
#if YX_GAME
            UpdateGame();
#endif
        }

        public override void OnDisable()
        {
            if (Context != null) Context.Log.Info("卡牌降级已停用");
        }

        void EnsureInitialized()
        {
            if (_initialized) return;
            ModContext ctx = Context;
            if (ctx != null) Initialize(ctx);
        }

        void Initialize(ModContext ctx)
        {
            if (_initialized) return;
            _initialized = true;
#if YX_GAME
            InstallGameHooks(ctx);
#endif
            ctx.Log.Info("卡牌降级已加载");
        }
    }
}
