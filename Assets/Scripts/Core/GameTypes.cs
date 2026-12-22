using System;
using System.Collections.Generic;

namespace CatHeroTrial.Core
{
    public enum ElementType
    {
        Physical,
        Fire,
        Wind,
        Water,
        Nature
    }

    public enum CardPrimaryType
    {
        Damage,
        Shield,
        Heal
    }

    public enum TargetMode
    {
        Boss,
        Hero,
        AutoLowestHero
    }

    public enum BattleStatus
    {
        Playing,
        Victory,
        Defeat
    }

    public enum DefeatReason
    {
        None,
        AllCatsDown,
        RoundLimit
    }

    public sealed class CardDefinition
    {
        public string Id;
        public string Name;
        public int Cost;
        public ElementType Element;
        public CardPrimaryType PrimaryType;
        public int BaseDamage;
        public int ShieldAmount;
        public int HealAmount;
        public int DrawCount;
        public int BurnPerTurn;
        public int BurnTurns;
        public bool ClearBurn;
        public bool BonusIfTargetBurning;
        public int BonusIfTargetBurningAmount;
        public string Description;

        public TargetMode TargetMode
        {
            get
            {
                if (PrimaryType == CardPrimaryType.Damage) return TargetMode.Boss;
                if (PrimaryType == CardPrimaryType.Heal) return TargetMode.AutoLowestHero;
                return TargetMode.Hero;
            }
        }
    }

    public sealed class CardInstance
    {
        public int InstanceId;
        public CardDefinition Definition;
    }

    public sealed class HeroState
    {
        public string Name;
        public string Role;
        public int MaxHp;
        public int Hp;
        public int Shield;
        public int BurnTurns;
        public int BurnDamage;
        public string PassiveText;
        public bool FirstDamageReductionUsed;

        public bool IsAlive
        {
            get { return Hp > 0; }
        }
    }

    public sealed class BossState
    {
        public string Name;
        public ElementType Element;
        public int MaxHp;
        public int Hp;
        public int BurnTurns;
        public int BurnDamage;

        public bool IsAlive
        {
            get { return Hp > 0; }
        }

        public bool IsBurning
        {
            get { return BurnTurns > 0; }
        }
    }

    public sealed class BossIntent
    {
        public string Name;
        public int Damage;
        public string TargetDescription;
        public string NextHint;
        public bool IsCharge;
        public bool IsHeavy;
    }

    public sealed class BattleState
    {
        public int Seed;
        public int Round;
        public int MaxRounds;
        public int Energy;
        public int MaxEnergy;
        public int CardsPlayedThisTurn;
        public int DamageCardsPlayedThisTurn;
        public int TotalDamageDealt;
        public int TotalDamageTaken;
        public int ShieldsGained;
        public int HealingDone;
        public BattleStatus Status;
        public DefeatReason DefeatReason;
        public BossState Boss;
        public List<HeroState> Heroes = new List<HeroState>();
        public List<CardInstance> DrawPile = new List<CardInstance>();
        public List<CardInstance> DiscardPile = new List<CardInstance>();
        public List<CardInstance> Hand = new List<CardInstance>();
        public List<string> Log = new List<string>();
        public Dictionary<string, int> CardPlayCounts = new Dictionary<string, int>();
        public Random Rng;
    }
}