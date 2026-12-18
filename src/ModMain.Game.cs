#if YX_GAME
using System;
using System.Collections.Generic;
using Proto;
using UnityEngine;
using Yx.ModSdk;
using Yx.Shared;

namespace CardDowngrade
{
    public sealed partial class ModMain
    {
        readonly List<CardItem> _enemyCards = new List<CardItem>();
        int _opponentPanelDepth;

        void InstallGameHooks(ModContext ctx)
        {
            try
            {
                ISubscription sub = ctx.Hooks.TryPostfix("BattleCharacterUI", "PostProcessName", 1, OnPostProcessNamePostfix);
                if (sub == null)
                {
                    ctx.Log.Warn("敌方卡牌识别钩子未挂上：BattleCharacterUI.PostProcessName");
                }
            }
            catch (Exception e)
            {
                ctx.Log.Warn("敌方卡牌识别钩子失败：" + e.Message);
            }
            try
            {
                ISubscription sub = ctx.Hooks.TryPrefix("CardItem", "ApplyCardFace", 4, OnApplyCardFacePrefix);
                if (sub == null)
                {
                    ctx.Log.Warn("卡面基础化钩子未挂上：CardItem.ApplyCardFace");
                }
            }
            catch (Exception e)
            {
                ctx.Log.Warn("卡面基础化钩子失败：" + e.Message);
            }
            try
            {
                ISubscription sub = ctx.Hooks.TryPrefix("OpponentInfoPanel", "Refresh", 1, OnOpponentPanelRefreshPrefix);
                if (sub == null)
                {
                    ctx.Log.Warn("备战阶段对手卡面钩子未挂上：OpponentInfoPanel.Refresh prefix");
                }
            }
            catch (Exception e)
            {
                ctx.Log.Warn("备战阶段对手卡面钩子失败：" + e.Message);
            }
            try
            {
                ISubscription sub = ctx.Hooks.TryPostfix("OpponentInfoPanel", "Refresh", 1, OnOpponentPanelRefreshPostfix);
                if (sub == null)
                {
                    ctx.Log.Warn("备战阶段对手卡面恢复钩子未挂上：OpponentInfoPanel.Refresh postfix");
                }
            }
            catch (Exception e)
            {
                ctx.Log.Warn("备战阶段对手卡面恢复钩子失败：" + e.Message);
            }
        }

        void UpdateGame()
        {
            // 防止 Refresh 中途异常导致标记残留；正常情况下它会在同一帧里成对清除。
            _opponentPanelDepth = 0;
            RebuildEnemyCards();
        }

        void RebuildEnemyCards()
        {
            _enemyCards.Clear();
            try
            {
                BattleManager manager = BattleManager.Instance;
                if (manager == null) return;
                List<BattleExecuter> execs = manager.allBattleExecuters;
                if (execs == null) return;
                for (int i = 0; i < execs.Count; i++)
                {
                    BattleExecuter ex = execs[i];
                    if (ex == null) continue;
                    bool executing = false;
                    try { executing = ex.isExecuting; }
                    catch (Exception) { }
                    if (!executing) continue;

                    BattleCharacter left = null;
                    BattleCharacter right = null;
                    try { left = ex.leftCharacter; }
                    catch (Exception) { }
                    try { right = ex.rightCharacter; }
                    catch (Exception) { }

                    bool selfLeft = IsSelfCharacter(left);
                    bool selfRight = IsSelfCharacter(right);
                    int enemy = EnemySide.Decide(selfLeft, selfRight);
                    BattleCharacter target = enemy == EnemySide.Left ? left : (enemy == EnemySide.Right ? right : null);
                    if (target == null) continue;

                    BattleCharacterUI ui = null;
                    try { ui = target.characterUI; }
                    catch (Exception) { }
                    if (ui == null) continue;

                    try
                    {
                        List<CardItem> cards = ui.battleCardItems;
                        if (cards == null) continue;
                        for (int j = 0; j < cards.Count; j++)
                        {
                            CardItem card = cards[j];
                            if (card == null) continue;
                            if (!_enemyCards.Contains(card)) _enemyCards.Add(card);
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        static bool IsSelfCharacter(BattleCharacter character)
        {
            if (character == null) return false;
            string uid = null;
            try
            {
                if (character.battleTempData != null) uid = character.battleTempData.uid;
            }
            catch (Exception)
            {
            }
            if (string.IsNullOrEmpty(uid))
            {
                try
                {
                    BattleCharacterUI ui = character.characterUI;
                    if (ui != null && ui.tempData != null) uid = ui.tempData.uid;
                }
                catch (Exception)
                {
                }
            }
            if (string.IsNullOrEmpty(uid)) return false;
            try
            {
                return GameClientUtil.IsSelf(uid);
            }
            catch (Exception)
            {
                return false;
            }
        }

        void OnPostProcessNamePostfix(HookContext h)
        {
            try
            {
                BattleCharacterUI ui = h.Instance as BattleCharacterUI;
                if (ui == null) return;

                string uid = null;
                try
                {
                    if (ui.tempData != null) uid = ui.tempData.uid;
                }
                catch (Exception)
                {
                }
                if (string.IsNullOrEmpty(uid))
                {
                    BattleTempData data = h.Args[0] as BattleTempData;
                    if (data != null) uid = data.uid;
                }
                if (string.IsNullOrEmpty(uid)) return;

                bool self = false;
                try { self = GameClientUtil.IsSelf(uid); }
                catch (Exception) { }
                if (!self)
                {
                    bool hasSelf = false;
                    try
                    {
                        BattleResult battle = BattleManager.currentBattleResult;
                        if (battle != null)
                        {
                            hasSelf = GameClientUtil.IsSelf(battle.p1.publicData.uid)
                                || GameClientUtil.IsSelf(battle.p2.publicData.uid);
                        }
                    }
                    catch (Exception)
                    {
                    }
                    if (!hasSelf) return;
                }

                List<CardItem> cards = null;
                try { cards = ui.battleCardItems; }
                catch (Exception) { }
                if (cards == null) return;

                for (int i = 0; i < cards.Count; i++)
                {
                    CardItem card = cards[i];
                    if (card == null) continue;
                    if (self)
                    {
                        _enemyCards.Remove(card);
                    }
                    else if (!_enemyCards.Contains(card))
                    {
                        _enemyCards.Add(card);
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        bool OnApplyCardFacePrefix(HookContext h)
        {
            try
            {
                CardItem card = h.Instance as CardItem;
                if (card == null) return true;

                bool enemy = _opponentPanelDepth > 0;
                if (!enemy)
                {
                    for (int i = 0; i < _enemyCards.Count; i++)
                    {
                        if (_enemyCards[i] == card)
                        {
                            enemy = true;
                            break;
                        }
                    }
                }
                if (!enemy) return true;

                // 参数顺序：cardConfig, overrideCardSprite, skinId, cardSkins。
                // 只清皮肤，保留卡牌本身的重绘/变体 override（例如澄心、双卡面）。
                h.Args[2] = 0;
                h.Args[3] = null;
            }
            catch (Exception)
            {
            }
            return true;
        }

        bool OnOpponentPanelRefreshPrefix(HookContext h)
        {
            _opponentPanelDepth++;
            return true;
        }

        void OnOpponentPanelRefreshPostfix(HookContext h)
        {
            if (_opponentPanelDepth > 0) _opponentPanelDepth--;
        }

    }
}
#endif
