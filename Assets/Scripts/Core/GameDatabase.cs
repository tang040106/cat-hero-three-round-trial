using System.Collections.Generic;

namespace CatHeroTrial.Core
{
    public static class GameDatabase
    {
        public const int MaxHandSize = 8;
        public const int MaxShield = 30;
        public const int DefaultSeed = 20261217;
        public const int BossMaxHp = 280;
        public const int BossNormalAttack = 60;
        public const int BossHeavyAttack = 75;
        public const int TankMaxHp = 80;
        public const int AssassinMaxHp = 60;
        public const int PriestMaxHp = 60;

        public static readonly CardDefinition Slash = new CardDefinition
        {
            Id = "slash", Name = "爪击", Cost = 1, Element = ElementType.Physical,
            PrimaryType = CardPrimaryType.Damage, BaseDamage = 12,
            Description = "造成 12 物理伤害"
        };

        public static readonly CardDefinition IronTailDefense = new CardDefinition
        {
            Id = "iron_tail_defense", Name = "铁尾防御", Cost = 1, Element = ElementType.Physical,
            PrimaryType = CardPrimaryType.Shield, ShieldAmount = 26,
            Description = "获得 26 护盾（上限 30）"
        };

        public static readonly CardDefinition FlameClaw = new CardDefinition
        {
            Id = "flame_claw", Name = "火焰爪", Cost = 2, Element = ElementType.Fire,
            PrimaryType = CardPrimaryType.Damage, BaseDamage = 18,
            BurnPerTurn = 3, BurnTurns = 2,
            Description = "造成 18 火伤害\n施加燃烧 3×2"
        };

        public static readonly CardDefinition WindBlade = new CardDefinition
        {
            Id = "wind_blade", Name = "风刃", Cost = 1, Element = ElementType.Wind,
            PrimaryType = CardPrimaryType.Damage, BaseDamage = 10, DrawCount = 1,
            Description = "造成 10 风伤害\n抽 1 张牌"
        };

        public static readonly CardDefinition WaterCurtain = new CardDefinition
        {
            Id = "water_curtain", Name = "水幕", Cost = 1, Element = ElementType.Water,
            PrimaryType = CardPrimaryType.Shield, ShieldAmount = 22, ClearBurn = true,
            Description = "获得 22 护盾\n清除目标燃烧"
        };

        public static readonly CardDefinition HealingPurr = new CardDefinition
        {
            Id = "healing_purr", Name = "治愈呼噜", Cost = 1, Element = ElementType.Nature,
            PrimaryType = CardPrimaryType.Heal, HealAmount = 24,
            Description = "治疗最低血猫 24\n白猫存活时额外 +2"
        };

        public static readonly CardDefinition CatGodDescends = new CardDefinition
        {
            Id = "cat_god_descends", Name = "喵神降临", Cost = 3, Element = ElementType.Fire,
            PrimaryType = CardPrimaryType.Damage, BaseDamage = 30,
            BonusIfTargetBurning = true, BonusIfTargetBurningAmount = 10,
            Description = "造成 30 火伤害\n目标燃烧时额外 +10"
        };

        public static List<HeroState> CreateHeroes()
        {
            return new List<HeroState>
            {
                new HeroState
                {
                    Name = "橘猫战士", Role = "坦克", MaxHp = TankMaxHp, Hp = TankMaxHp,
                    PassiveText = "每回合首次受到的伤害 -2"
                },
                new HeroState
                {
                    Name = "黑猫刺客", Role = "输出", MaxHp = AssassinMaxHp, Hp = AssassinMaxHp,
                    PassiveText = "Boss 生命低于 50% 时伤害 +3"
                },
                new HeroState
                {
                    Name = "白猫祭司", Role = "治疗", MaxHp = PriestMaxHp, Hp = PriestMaxHp,
                    PassiveText = "存活时全部治疗效果 +2"
                }
            };
        }

        public static BossState CreateBoss()
        {
            return new BossState
            {
                Name = "机关鼠王", Element = ElementType.Wind,
                MaxHp = BossMaxHp, Hp = BossMaxHp,
                BurnTurns = 0, BurnDamage = 0
            };
        }

        public static List<CardDefinition> CreateStartingDeckDefinitions()
        {
            var deck = new List<CardDefinition>();
            AddCopies(deck, Slash, 4);
            AddCopies(deck, IronTailDefense, 2);
            AddCopies(deck, FlameClaw, 2);
            AddCopies(deck, WindBlade, 1);
            AddCopies(deck, WaterCurtain, 1);
            AddCopies(deck, HealingPurr, 1);
            AddCopies(deck, CatGodDescends, 1);
            return deck;
        }

        private static void AddCopies(List<CardDefinition> deck, CardDefinition definition, int count)
        {
            for (int i = 0; i < count; i++)
            {
                deck.Add(definition);
            }
        }

        public static string ElementName(ElementType element)
        {
            switch (element)
            {
                case ElementType.Fire: return "火";
                case ElementType.Wind: return "风";
                case ElementType.Water: return "水";
                case ElementType.Nature: return "自然";
                default: return "物理";
            }
        }

        public static float ElementMultiplier(ElementType attack, ElementType defend)
        {
            if (attack == ElementType.Physical || attack == ElementType.Nature)
            {
                return 1f;
            }

            if (attack == defend)
            {
                return 1f;
            }

            if ((attack == ElementType.Fire && defend == ElementType.Wind) ||
                (attack == ElementType.Wind && defend == ElementType.Water) ||
                (attack == ElementType.Water && defend == ElementType.Fire))
            {
                return 1.5f;
            }

            if ((attack == ElementType.Wind && defend == ElementType.Fire) ||
                (attack == ElementType.Water && defend == ElementType.Wind) ||
                (attack == ElementType.Fire && defend == ElementType.Water))
            {
                return 0.75f;
            }

            return 1f;
        }

        public static string GetElementHint(ElementType attack, ElementType defend)
        {
            float multiplier = ElementMultiplier(attack, defend);
            return ElementName(attack) + " → " + ElementName(defend) + " " +
                   multiplier.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "×";
        }
    }
}