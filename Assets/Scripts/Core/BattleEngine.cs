using System;
using System.Collections.Generic;
using System.Globalization;

namespace CatHeroTrial.Core
{
    public sealed class BattleEngine
    {
        public BattleState State { get; private set; }
        public string LastEffectText { get; private set; } = string.Empty;
        public string LastEnemyAttackText { get; private set; } = string.Empty;
        public bool LastEffectTargetsEnemy { get; private set; }
        public bool LastEffectTargetsAlly { get; private set; }

        private int _nextInstanceId;

        public void StartNewGame(int seed = GameDatabase.DefaultSeed)
        {
            _nextInstanceId = 1;
            LastEffectText = string.Empty;
            LastEnemyAttackText = string.Empty;
            LastEffectTargetsEnemy = false;
            LastEffectTargetsAlly = false;
            State = new BattleState
            {
                Seed = seed,
                Round = 1,
                MaxRounds = 10,
                Energy = 3,
                MaxEnergy = 3,
                Status = BattleStatus.Playing,
                DefeatReason = DefeatReason.None,
                Rng = new Random(seed)
            };

            State.Heroes.AddRange(GameDatabase.CreateHeroes());
            State.Boss = GameDatabase.CreateBoss();

            List<CardDefinition> definitions = GameDatabase.CreateStartingDeckDefinitions();
            for (int i = 0; i < definitions.Count; i++)
            {
                State.DrawPile.Add(new CardInstance
                {
                    InstanceId = _nextInstanceId++,
                    Definition = definitions[i]
                });
            }

            Shuffle(State.DrawPile);
            AddLog("战斗开始：固定种子 " + seed + "，玩家先手。");
            DrawCards(5, true);
            AddLog("第 1 回合：能量 3，起手 5 张。");
        }

        public void Restart()
        {
            int seed = State != null ? State.Seed : GameDatabase.DefaultSeed;
            StartNewGame(seed);
        }

        public BossIntent GetCurrentIntent()
        {
            int cycle = (State.Round - 1) % 3;
            BossIntent intent;
            if (cycle == 0)
            {
                int target = FindHighestHpAliveHeroIndex();
                intent = new BossIntent
                {
                    Name = "普攻", Damage = GameDatabase.BossNormalAttack,
                    TargetDescription = "当前生命最高的猫" + TargetNameSuffix(target),
                    IsCharge = false, IsHeavy = false
                };
            }
            else if (cycle == 1)
            {
                intent = new BossIntent
                {
                    Name = "蓄力", Damage = 0,
                    TargetDescription = "本回合不造成伤害",
                    IsCharge = true, IsHeavy = false
                };
            }
            else
            {
                int target = FindLowestHpAliveHeroIndex();
                intent = new BossIntent
                {
                    Name = "重击", Damage = GameDatabase.BossHeavyAttack,
                    TargetDescription = "当前生命最低的猫" + TargetNameSuffix(target),
                    IsCharge = false, IsHeavy = true
                };
            }

            intent.NextHint = BuildNextIntentHint(State.Round + 1);
            return intent;
        }

        private string TargetNameSuffix(int heroIndex)
        {
            if (heroIndex < 0 || heroIndex >= State.Heroes.Count) return string.Empty;
            return "（" + State.Heroes[heroIndex].Name + "）";
        }

        private string BuildNextIntentHint(int nextRound)
        {
            if (nextRound > State.MaxRounds)
            {
                return "已到最大回合";
            }

            int cycle = (nextRound - 1) % 3;
            if (cycle == 0) return "下回合：普攻 " + GameDatabase.BossNormalAttack + "（当前生命最高的猫）";
            if (cycle == 1) return "下回合：蓄力 0（重击 +50%）";
            return "下回合：重击 " + GameDatabase.BossHeavyAttack + "（当前生命最低的猫）";
        }

        public bool CanPlayCard(CardInstance card, out string reason)
        {
            reason = string.Empty;
            if (State == null || State.Status != BattleStatus.Playing)
            {
                reason = "战斗已结束";
                return false;
            }

            if (card == null || !State.Hand.Contains(card))
            {
                reason = "手牌中没有这张牌";
                return false;
            }

            if (card.Definition.Cost > State.Energy)
            {
                reason = "能量不足";
                return false;
            }

            if (card.Definition.TargetMode == TargetMode.Hero && FindLowestHpAliveHeroIndex() < 0)
            {
                reason = "没有可选择的我方目标";
                return false;
            }

            if (card.Definition.TargetMode == TargetMode.AutoLowestHero && FindLowestHpAliveHeroIndex() < 0)
            {
                reason = "没有可治疗的我方目标";
                return false;
            }

            return true;
        }

        public bool PlayCard(CardInstance card, int targetHeroIndex, out string message)
        {
            string reason;
            if (!CanPlayCard(card, out reason))
            {
                message = reason;
                return false;
            }

            CardDefinition definition = card.Definition;
            if (definition.TargetMode == TargetMode.Hero)
            {
                if (targetHeroIndex < 0 || targetHeroIndex >= State.Heroes.Count ||
                    !State.Heroes[targetHeroIndex].IsAlive)
                {
                    message = "请选择一只存活的我方猫英雄";
                    return false;
                }
            }

            LastEffectText = string.Empty;
            LastEffectTargetsEnemy = false;
            LastEffectTargetsAlly = false;
            State.Hand.Remove(card);
            State.Energy -= definition.Cost;
            State.CardsPlayedThisTurn++;

            int count;
            State.CardPlayCounts.TryGetValue(definition.Name, out count);
            State.CardPlayCounts[definition.Name] = count + 1;

            if (definition.PrimaryType == CardPrimaryType.Damage)
            {
                ResolveDamageCard(definition);
            }
            else if (definition.PrimaryType == CardPrimaryType.Shield)
            {
                ResolveShieldCard(card, targetHeroIndex);
            }
            else
            {
                ResolveHealCard(definition);
            }

            State.DiscardPile.Add(card);
            message = "已打出 " + definition.Name;
            return true;
        }

        private void ResolveDamageCard(CardDefinition definition)
        {
            State.DamageCardsPlayedThisTurn++;
            bool bossWasBurning = State.Boss.IsBurning;
            float multiplier = GameDatabase.ElementMultiplier(definition.Element, State.Boss.Element);
            double roll = 0.95d + State.Rng.NextDouble() * 0.10d;
            int damage = (int)Math.Round(definition.BaseDamage * (double)multiplier * roll, MidpointRounding.AwayFromZero);

            var notes = new List<string>();
            if (multiplier > 1.0001f)
            {
                notes.Add("克制 " + multiplier.ToString("0.00", CultureInfo.InvariantCulture) + "×");
            }
            else if (multiplier < 0.9999f)
            {
                notes.Add("逆克 " + multiplier.ToString("0.00", CultureInfo.InvariantCulture) + "×");
            }

            if (State.DamageCardsPlayedThisTurn >= 3)
            {
                damage += 5;
                notes.Add("连击 +5");
            }

            if (definition.BonusIfTargetBurning && bossWasBurning)
            {
                damage += definition.BonusIfTargetBurningAmount;
                notes.Add("燃烧目标 +" + definition.BonusIfTargetBurningAmount);
            }

            bool assassinAlive = State.Heroes.Count >= 2 && State.Heroes[1].IsAlive;
            if (assassinAlive && State.Boss.Hp * 2 < State.Boss.MaxHp)
            {
                damage += 3;
                notes.Add("黑猫被动 +3");
            }

            damage = Math.Max(0, damage);
            int actualDamage = Math.Min(State.Boss.Hp, damage);
            State.Boss.Hp -= actualDamage;
            State.TotalDamageDealt += actualDamage;
            string relationLabel;
            if (definition.Element == ElementType.Physical)
            {
                relationLabel = "无克制 ×1.0";
            }
            else if (multiplier > 1.0001f)
            {
                relationLabel = "顺克 ×1.5";
            }
            else if (multiplier < 0.9999f)
            {
                relationLabel = "逆克 ×0.75";
            }
            else
            {
                relationLabel = "同属性 ×1.0";
            }
            LastEffectText = definition.Name + "  " + relationLabel + "\n-" + actualDamage;
            LastEffectTargetsEnemy = true;

            string noteText = notes.Count > 0 ? "（" + string.Join("，", notes.ToArray()) + "）" : string.Empty;
            AddLog("打出 " + definition.Name + " → Boss 受到 " + damage + " 伤害" + noteText + "。");

            if (definition.BurnPerTurn > 0 && State.Boss.IsAlive)
            {
                State.Boss.BurnDamage = definition.BurnPerTurn;
                State.Boss.BurnTurns = definition.BurnTurns;
                AddLog("Boss 被施加燃烧：" + definition.BurnPerTurn + "×" + definition.BurnTurns + "。");
            }

            if (definition.DrawCount > 0 && State.Boss.IsAlive)
            {
                DrawCards(definition.DrawCount, false);
            }

            if (State.Boss.Hp <= 0)
            {
                FinishVictory();
            }
        }

        private void ResolveShieldCard(CardInstance card, int targetHeroIndex)
        {
            HeroState target = State.Heroes[targetHeroIndex];
            int before = target.Shield;
            target.Shield = Math.Min(GameDatabase.MaxShield, target.Shield + card.Definition.ShieldAmount);
            int gained = target.Shield - before;
            State.ShieldsGained += gained;
            LastEffectText = card.Definition.Name + "  +" + gained + " 盾";
            LastEffectTargetsAlly = true;

            if (card.Definition.ClearBurn)
            {
                target.BurnTurns = 0;
                target.BurnDamage = 0;
            }

            AddLog(card.Definition.Name + " → " + target.Name + " 获得 " + gained + " 护盾" +
                   (card.Definition.ClearBurn ? "，并清除燃烧" : string.Empty) + "。");
        }

        private void ResolveHealCard(CardDefinition definition)
        {
            int targetIndex = FindLowestHpAliveHeroIndex();
            if (targetIndex < 0) return;

            HeroState target = State.Heroes[targetIndex];
            bool priestAlive = State.Heroes.Count >= 3 && State.Heroes[2].IsAlive;
            int amount = definition.HealAmount + (priestAlive ? 2 : 0);
            int before = target.Hp;
            target.Hp = Math.Min(target.MaxHp, target.Hp + amount);
            int actual = target.Hp - before;
            State.HealingDone += actual;
            LastEffectText = definition.Name + "  +" + actual + " 血";
            LastEffectTargetsAlly = true;

            AddLog("治愈呼噜 → " + target.Name + " 恢复 " + actual + " 点生命" +
                   (priestAlive ? "（祭司被动 +2）" : string.Empty) + "。");
        }

        public void EndPlayerTurn()
        {
            if (State == null || State.Status != BattleStatus.Playing) return;

            LastEnemyAttackText = string.Empty;
            AddLog("玩家结束回合。");
            ResolveBossBurn();
            if (State.Status != BattleStatus.Playing) return;

            ResolveHeroBurns();
            if (State.Status != BattleStatus.Playing) return;

            ExecuteBossAction();
            if (State.Status != BattleStatus.Playing) return;

            if (State.Round >= State.MaxRounds)
            {
                FinishDefeat(DefeatReason.RoundLimit);
                return;
            }

            State.Round++;
            State.Energy = State.MaxEnergy;
            State.CardsPlayedThisTurn = 0;
            State.DamageCardsPlayedThisTurn = 0;
            for (int i = 0; i < State.Heroes.Count; i++)
            {
                if (State.Heroes[i].IsAlive)
                {
                    State.Heroes[i].FirstDamageReductionUsed = false;
                }
            }

            AddLog("第 " + State.Round + " 回合开始：能量重置为 3，抽 2 张。");
            DrawCards(2, false);
        }

        private void ResolveBossBurn()
        {
            if (!State.Boss.IsBurning || !State.Boss.IsAlive) return;

            int damage = Math.Min(State.Boss.Hp, State.Boss.BurnDamage);
            State.Boss.Hp -= damage;
            State.TotalDamageDealt += damage;
            State.Boss.BurnTurns--;
            AddLog("燃烧结算：Boss 受到 " + damage + " 伤害，剩余燃烧回合 " + State.Boss.BurnTurns + "。");

            if (State.Boss.Hp <= 0)
            {
                FinishVictory();
            }
        }

        private void ResolveHeroBurns()
        {
            for (int i = 0; i < State.Heroes.Count; i++)
            {
                HeroState hero = State.Heroes[i];
                if (!hero.IsAlive || hero.BurnTurns <= 0) continue;

                int damage = Math.Min(hero.Hp, hero.BurnDamage);
                hero.Hp -= damage;
                hero.BurnTurns--;
                State.TotalDamageTaken += damage;
                AddLog(hero.Name + " 燃烧结算，受到 " + damage + " 伤害。");
            }

            if (AllCatsDown())
            {
                FinishDefeat(DefeatReason.AllCatsDown);
            }
        }

        private void ExecuteBossAction()
        {
            int cycle = (State.Round - 1) % 3;
            if (cycle == 1)
            {
                AddLog(State.Boss.Name + " 蓄力：本回合不造成伤害，下回合重击 +50%。");
                return;
            }

            if (cycle == 0)
            {
                int target = FindHighestHpAliveHeroIndex();
                ApplyBossDamage(target, GameDatabase.BossNormalAttack, "普攻");
            }
            else
            {
                int target = FindLowestHpAliveHeroIndex();
                ApplyBossDamage(target, GameDatabase.BossHeavyAttack, "重击");
            }
        }

        private void ApplyBossDamage(int targetIndex, int baseDamage, string actionName)
        {
            if (targetIndex < 0 || targetIndex >= State.Heroes.Count) return;
            HeroState target = State.Heroes[targetIndex];
            if (!target.IsAlive) return;

            int damage = baseDamage;
            if (targetIndex == 0 && !target.FirstDamageReductionUsed)
            {
                damage = Math.Max(0, damage - 2);
                target.FirstDamageReductionUsed = true;
            }

            int absorbed = Math.Min(target.Shield, damage);
            target.Shield -= absorbed;
            int hpDamage = damage - absorbed;
            target.Hp = Math.Max(0, target.Hp - hpDamage);
            State.TotalDamageTaken += hpDamage;

            int passiveReduction = targetIndex == 0 ? Math.Max(0, baseDamage - damage) : 0;
            AddLog(State.Boss.Name + " " + actionName + " → " + target.Name +
                   " 受到 " + damage + " 伤害" +
                   (absorbed > 0 ? "，护盾吸收 " + absorbed : string.Empty) +
                   (passiveReduction > 0 ? "，坦克被动 -2" : string.Empty) + "。");

            string attackLine = target.Name + (hpDamage > 0 ? " -" + hpDamage : " 未掉血");
            if (absorbed > 0) attackLine += " 盾" + absorbed;
            else if (passiveReduction > 0) attackLine += " 被动" + passiveReduction;
            LastEnemyAttackText = State.Boss.Name + " " + actionName + "\n" + attackLine;

            if (AllCatsDown())
            {
                FinishDefeat(DefeatReason.AllCatsDown);
            }
        }

        private void DrawCards(int count, bool initial)
        {
            int drawn = 0;
            for (int i = 0; i < count; i++)
            {
                if (State.DrawPile.Count == 0)
                {
                    if (State.DiscardPile.Count == 0) break;
                    State.DrawPile.AddRange(State.DiscardPile);
                    State.DiscardPile.Clear();
                    Shuffle(State.DrawPile);
                }

                if (State.DrawPile.Count == 0) break;
                int last = State.DrawPile.Count - 1;
                CardInstance card = State.DrawPile[last];
                State.DrawPile.RemoveAt(last);
                State.Hand.Add(card);
                drawn++;

                if (State.Hand.Count > GameDatabase.MaxHandSize)
                {
                    int overflowIndex = State.Hand.Count - 1;
                    CardInstance burned = State.Hand[overflowIndex];
                    State.Hand.RemoveAt(overflowIndex);
                    State.DiscardPile.Add(burned);
                    AddLog("手牌超过上限 8，爆掉最右一张：" + burned.Definition.Name + "。");
                }
            }

            if (!initial && drawn > 0)
            {
                AddLog("抽了 " + drawn + " 张牌。");
            }
        }

        private void Shuffle(List<CardInstance> cards)
        {
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = State.Rng.Next(i + 1);
                CardInstance temp = cards[i];
                cards[i] = cards[j];
                cards[j] = temp;
            }
        }

        public int FindLowestHpAliveHeroIndex()
        {
            int best = -1;
            int bestHp = int.MaxValue;
            for (int i = 0; i < State.Heroes.Count; i++)
            {
                HeroState hero = State.Heroes[i];
                if (hero.IsAlive && hero.Hp < bestHp)
                {
                    bestHp = hero.Hp;
                    best = i;
                }
            }
            return best;
        }

        public int FindHighestHpAliveHeroIndex()
        {
            int best = -1;
            int bestHp = -1;
            for (int i = 0; i < State.Heroes.Count; i++)
            {
                HeroState hero = State.Heroes[i];
                if (hero.IsAlive && hero.Hp > bestHp)
                {
                    bestHp = hero.Hp;
                    best = i;
                }
            }
            return best;
        }

        public int RemainingHeroHp()
        {
            int total = 0;
            for (int i = 0; i < State.Heroes.Count; i++)
            {
                total += Math.Max(0, State.Heroes[i].Hp);
            }
            return total;
        }

        private bool AllCatsDown()
        {
            for (int i = 0; i < State.Heroes.Count; i++)
            {
                if (State.Heroes[i].IsAlive) return false;
            }
            return true;
        }

        private void FinishVictory()
        {
            if (State.Status != BattleStatus.Playing) return;
            State.Status = BattleStatus.Victory;
            AddLog("战斗胜利：Boss 血量降至 0。");
        }

        private void FinishDefeat(DefeatReason reason)
        {
            if (State.Status != BattleStatus.Playing) return;
            State.Status = BattleStatus.Defeat;
            State.DefeatReason = reason;
            AddLog(reason == DefeatReason.RoundLimit
                ? "战斗失败：第 10 回合结束 Boss 仍存活。"
                : "战斗失败：三只猫全部倒下。");
        }

        private void AddLog(string message)
        {
            State.Log.Add(message);
        }
    }
}