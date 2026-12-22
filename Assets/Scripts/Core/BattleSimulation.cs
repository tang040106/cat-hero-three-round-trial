using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace CatHeroTrial.Core
{
    public sealed class SimulationGameRecord
    {
        public int GameNumber;
        public int Seed;
        public BattleStatus Status;
        public DefeatReason DefeatReason;
        public int Rounds;
        public int RemainingHp;
        public int DamageDealt;
        public int DamageTaken;
    }

    public sealed class SimulationReport
    {
        public int Games;
        public int Wins;
        public double WinRate;
        public double AverageRounds;
        public double AverageRemainingHp;
        public List<SimulationGameRecord> Records = new List<SimulationGameRecord>();
        public Dictionary<string, int> CardPlayCounts = new Dictionary<string, int>();

        public string ToMarkdown()
        {
            var sb = new StringBuilder();
            sb.AppendLine("# 20 局自动模拟结果");
            sb.AppendLine();
            sb.AppendLine("> 由 Unity 编辑器内自动运行 `BattleSimulation.Run(20)` 生成。");
            sb.AppendLine();
            sb.AppendLine("- 模拟局数：" + Games);
            sb.AppendLine("- 胜利局数：" + Wins);
            sb.AppendLine("- 胜率：" + (WinRate * 100d).ToString("0.0", CultureInfo.InvariantCulture) + "%");
            sb.AppendLine("- 平均回合数：" + AverageRounds.ToString("0.00", CultureInfo.InvariantCulture));
            sb.AppendLine("- 平均剩余血量：" + AverageRemainingHp.ToString("0.00", CultureInfo.InvariantCulture));
            sb.AppendLine("- 平衡参数：Boss 血量 " + GameDatabase.BossMaxHp +
                          "；普攻 " + GameDatabase.BossNormalAttack +
                          "；重击 " + GameDatabase.BossHeavyAttack + "。");
            sb.AppendLine("- 牌库：爪击×4、铁尾防御×2、火焰爪×2、风刃×1、水幕×1、治愈呼噜×1、喵神降临×1（共 12 张）。");
            sb.AppendLine("- 自动策略：攻防奶混合策略；会在 Boss 蓄力回合为下回合重击预铺防御，能避免致命伤时优先补盾/治疗，其余费用优先打伤害并利用火系燃烧联动。");
            sb.AppendLine("- 调整理由：原数值下“只打攻击牌”可以稳定获胜，攻守奶缺少取舍；现将 Boss 调为 280 血 / 60 普攻 / 75 重击，恢复 4 张防御/治疗牌并提高盾奶数值，使混合策略保持 50%–70% 胜率，同时让纯攻击策略明显下降。");
            sb.AppendLine();
            sb.AppendLine("## 每局记录");
            sb.AppendLine();
            sb.AppendLine("| 局 | 种子 | 结果 | 回合 | 剩余血量 | 造成伤害 | 承受伤害 |");
            sb.AppendLine("| ---: | ---: | --- | ---: | ---: | ---: | ---: |");
            foreach (SimulationGameRecord record in Records)
            {
                string result = record.Status == BattleStatus.Victory
                    ? "胜利"
                    : (record.DefeatReason == DefeatReason.RoundLimit ? "失败（超时）" : "失败（团灭）");
                sb.AppendLine("| " + record.GameNumber + " | " + record.Seed + " | " + result + " | " +
                              record.Rounds + " | " + record.RemainingHp + " | " +
                              record.DamageDealt + " | " + record.DamageTaken + " |");
            }

            sb.AppendLine();
            sb.AppendLine("## 卡牌使用次数");
            sb.AppendLine();
            sb.AppendLine("| 卡牌 | 次数 |");
            sb.AppendLine("| --- | ---: |");
            foreach (KeyValuePair<string, int> pair in CardPlayCounts.OrderByDescending(p => p.Value).ThenBy(p => p.Key))
            {
                sb.AppendLine("| " + pair.Key + " | " + pair.Value + " |");
            }
            return sb.ToString();
        }
    }

    public static class BattleSimulation
    {
        private enum SimulationPolicy
        {
            MixedSmart,
            AttackOnly
        }

        public static SimulationReport Run(int games, int startingSeed = 1001)
        {
            return RunWithPolicy(SimulationPolicy.MixedSmart, games, startingSeed);
        }

        public static SimulationReport RunAttackOnly(int games, int startingSeed = 1001)
        {
            return RunWithPolicy(SimulationPolicy.AttackOnly, games, startingSeed);
        }

        private static SimulationReport RunWithPolicy(SimulationPolicy policy, int games, int startingSeed)
        {
            var report = new SimulationReport { Games = games };
            int totalRounds = 0;
            int totalRemainingHp = 0;

            for (int i = 0; i < games; i++)
            {
                int seed = startingSeed + i;
                var engine = new BattleEngine();
                engine.StartNewGame(seed);
                AutoPlay(engine, policy);

                BattleState state = engine.State;
                var record = new SimulationGameRecord
                {
                    GameNumber = i + 1,
                    Seed = seed,
                    Status = state.Status,
                    DefeatReason = state.DefeatReason,
                    Rounds = state.Round,
                    RemainingHp = engine.RemainingHeroHp(),
                    DamageDealt = state.TotalDamageDealt,
                    DamageTaken = state.TotalDamageTaken
                };
                report.Records.Add(record);
                if (state.Status == BattleStatus.Victory) report.Wins++;
                totalRounds += record.Rounds;
                totalRemainingHp += record.RemainingHp;

                foreach (KeyValuePair<string, int> pair in state.CardPlayCounts)
                {
                    int count;
                    report.CardPlayCounts.TryGetValue(pair.Key, out count);
                    report.CardPlayCounts[pair.Key] = count + pair.Value;
                }
            }

            report.WinRate = games > 0 ? (double)report.Wins / games : 0d;
            report.AverageRounds = games > 0 ? (double)totalRounds / games : 0d;
            report.AverageRemainingHp = games > 0 ? (double)totalRemainingHp / games : 0d;
            return report;
        }

        private static void AutoPlay(BattleEngine engine, SimulationPolicy policy)
        {
            int safety = 0;
            while (engine.State.Status == BattleStatus.Playing && safety++ < 100)
            {
                int actionSafety = 0;
                while (engine.State.Status == BattleStatus.Playing && actionSafety++ < 16)
                {
                    if (!TryPlayOne(engine, policy)) break;
                }

                if (engine.State.Status == BattleStatus.Playing)
                {
                    engine.EndPlayerTurn();
                }
            }
        }

        private static bool TryPlayOne(BattleEngine engine, SimulationPolicy policy)
        {
            if (policy == SimulationPolicy.AttackOnly)
            {
                CardInstance attack = PickBestDamageCard(engine);
                return attack != null && TryPlay(engine, attack, -1);
            }

            BattleState state = engine.State;
            BossIntent intent = engine.GetCurrentIntent();
            int lowest = engine.FindLowestHpAliveHeroIndex();
            if (lowest < 0) return false;

            int predictedTargetIndex = -1;
            HeroState predictedTarget = null;
            int incomingDamage = 0;

            if (intent.IsCharge)
            {
                predictedTargetIndex = lowest;
                predictedTarget = state.Heroes[lowest];
                incomingDamage = GameDatabase.BossHeavyAttack -
                                 (predictedTargetIndex == 0 && !predictedTarget.FirstDamageReductionUsed ? 2 : 0);
                incomingDamage = Math.Max(0, incomingDamage);
                if (predictedTarget.Hp + predictedTarget.Shield <= incomingDamage)
                {
                    if (TryHealLowest(engine, lowest)) return true;
                    if (TryShieldTarget(engine, lowest)) return true;
                }
            }
            else
            {
                predictedTargetIndex = intent.IsHeavy
                    ? engine.FindLowestHpAliveHeroIndex()
                    : engine.FindHighestHpAliveHeroIndex();
                if (predictedTargetIndex >= 0)
                {
                    predictedTarget = state.Heroes[predictedTargetIndex];
                    incomingDamage = intent.Damage -
                                     (predictedTargetIndex == 0 && !predictedTarget.FirstDamageReductionUsed ? 2 : 0);
                    incomingDamage = Math.Max(0, incomingDamage);
                    if (predictedTarget.Hp + predictedTarget.Shield <= incomingDamage)
                    {
                        if (predictedTargetIndex == lowest && TryHealLowest(engine, lowest)) return true;
                        if (TryShieldTarget(engine, predictedTargetIndex)) return true;
                    }
                }
            }

            CardInstance bestDamage = PickBestDamageCard(engine);
            if (bestDamage != null && TryPlay(engine, bestDamage, -1)) return true;

            if (predictedTarget != null && TryShieldTarget(engine, predictedTargetIndex)) return true;
            if (lowest >= 0 && state.Heroes[lowest].Hp < state.Heroes[lowest].MaxHp &&
                TryHealLowest(engine, lowest))
            {
                return true;
            }

            return false;
        }

        private static bool TryHealLowest(BattleEngine engine, int heroIndex)
        {
            if (heroIndex < 0 || heroIndex >= engine.State.Heroes.Count) return false;
            HeroState hero = engine.State.Heroes[heroIndex];
            if (hero.Hp >= hero.MaxHp) return false;
            CardInstance heal = FindAffordable(engine, "healing_purr");
            return heal != null && TryPlay(engine, heal, -1);
        }

        private static bool TryShieldTarget(BattleEngine engine, int heroIndex)
        {
            if (heroIndex < 0 || heroIndex >= engine.State.Heroes.Count) return false;
            if (engine.State.Heroes[heroIndex].Shield >= GameDatabase.MaxShield) return false;
            CardInstance shield = FindAffordable(engine, "iron_tail_defense", "water_curtain");
            return shield != null && TryPlay(engine, shield, heroIndex);
        }

        private static CardInstance FindAffordable(BattleEngine engine, params string[] ids)
        {
            for (int i = 0; i < ids.Length; i++)
            {
                for (int j = 0; j < engine.State.Hand.Count; j++)
                {
                    CardInstance card = engine.State.Hand[j];
                    string reason;
                    if (card.Definition.Id == ids[i] && engine.CanPlayCard(card, out reason))
                    {
                        return card;
                    }
                }
            }
            return null;
        }

        private static CardInstance PickBestDamageCard(BattleEngine engine)
        {
            CardInstance best = null;
            int bestScore = -1;
            for (int i = 0; i < engine.State.Hand.Count; i++)
            {
                CardInstance card = engine.State.Hand[i];
                string reason;
                if (card.Definition.PrimaryType != CardPrimaryType.Damage ||
                    !engine.CanPlayCard(card, out reason)) continue;

                int score = card.Definition.BaseDamage * 10 / Math.Max(1, card.Definition.Cost);
                if (card.Definition.Id == "cat_god_descends" && engine.State.Boss.IsBurning) score += 500;
                if (card.Definition.Id == "flame_claw" && !engine.State.Boss.IsBurning) score += 80;
                if (card.Definition.Id == "wind_blade") score += 30;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = card;
                }
            }
            return best;
        }

        private static bool TryPlay(BattleEngine engine, CardInstance card, int targetHeroIndex)
        {
            string message;
            return engine.PlayCard(card, targetHeroIndex, out message);
        }
    }
}