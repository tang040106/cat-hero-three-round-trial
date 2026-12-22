using System;
using System.IO;
using System.Text;
using CatHeroTrial.Core;
using UnityEditor;
using UnityEngine;

public static class ProjectValidation
{
    public static void RunSimulation()
    {
        ValidateCoreInvariants();
        ValidateTargetSelection();

        SimulationReport report = BattleSimulation.Run(20, 1001);
        Directory.CreateDirectory("docs");
        string path = Path.Combine("docs", "simulation-results.md");
        File.WriteAllText(path, report.ToMarkdown(), new UTF8Encoding(false));

        Debug.Log("SIMULATION_REPORT games=" + report.Games +
                  " wins=" + report.Wins +
                  " winRate=" + report.WinRate.ToString("P1") +
                  " avgRounds=" + report.AverageRounds.ToString("F2") +
                  " avgRemainingHp=" + report.AverageRemainingHp.ToString("F2"));

        if (report.WinRate < 0.5d || report.WinRate > 0.7d)
        {
            throw new Exception("20-game simulation win rate must be within 50%-70%, got " +
                                report.WinRate.ToString("P1"));
        }

        SimulationReport attackReport = BattleSimulation.RunAttackOnly(20, 1001);
        SimulationReport defaultAttackReport = BattleSimulation.RunAttackOnly(1, GameDatabase.DefaultSeed);
        Debug.Log("ATTACK_ONLY_REPORT games=" + attackReport.Games +
                  " wins=" + attackReport.Wins +
                  " winRate=" + attackReport.WinRate.ToString("P1") +
                  " avgRounds=" + attackReport.AverageRounds.ToString("F2"));
        Debug.Log("DEFAULT_SEED_ATTACK_ONLY result=" +
                  (defaultAttackReport.Wins > 0 ? "Victory" : "Defeat") +
                  " rounds=" + defaultAttackReport.Records[0].Rounds);

        if (attackReport.WinRate > 0.3d)
        {
            throw new Exception("Attack-only strategy win rate must stay at or below 30%, got " +
                                attackReport.WinRate.ToString("P1"));
        }

        if (defaultAttackReport.Wins > 0)
        {
            throw new Exception("Attack-only strategy must not win on the default browser seed.");
        }

        Debug.Log("CORE_INVARIANTS_OK");
    }

    private static void ValidateTargetSelection()
    {
        var normalEngine = new BattleEngine();
        normalEngine.StartNewGame(GameDatabase.DefaultSeed);
        normalEngine.State.Round = 4; // 普攻回合
        normalEngine.State.Heroes[0].Hp = 40;
        normalEngine.State.Heroes[1].Hp = 50;
        normalEngine.State.Heroes[2].Hp = 50;
        var healCard = new CardInstance { InstanceId = 9999, Definition = GameDatabase.HealingPurr };
        normalEngine.State.Hand.Add(healCard);
        string healMessage;
        if (!normalEngine.PlayCard(healCard, -1, out healMessage))
        {
            throw new Exception("Failed to play HealingPurr in target regression test: " + healMessage);
        }
        if (normalEngine.State.Heroes[0].Hp <= normalEngine.State.Heroes[1].Hp ||
            normalEngine.State.Heroes[0].Hp <= normalEngine.State.Heroes[2].Hp)
        {
            throw new Exception("HealingPurr test did not make 橘猫战士 the highest-HP hero.");
        }
        normalEngine.EndPlayerTurn();
        if (!normalEngine.LastEnemyAttackText.Contains("橘猫战士"))
        {
            throw new Exception("Normal attack did not target the highest-HP hero after healing: " + normalEngine.LastEnemyAttackText);
        }

        var heavyEngine = new BattleEngine();
        heavyEngine.StartNewGame(GameDatabase.DefaultSeed);
        heavyEngine.State.Round = 3; // 重击回合
        heavyEngine.State.Heroes[0].Hp = 80;
        heavyEngine.State.Heroes[1].Hp = 50;
        heavyEngine.State.Heroes[2].Hp = 40;
        heavyEngine.EndPlayerTurn();
        if (!heavyEngine.LastEnemyAttackText.Contains("白猫祭司"))
        {
            throw new Exception("Heavy attack did not target the lowest-HP hero: " + heavyEngine.LastEnemyAttackText);
        }

        Debug.Log("TARGET_SELECTION_OK normal=橘猫战士 heavy=白猫祭司");
    }
    private static void ValidateCoreInvariants()
    {
        var definitions = GameDatabase.CreateStartingDeckDefinitions();
        if (definitions.Count < 8)
        {
            throw new Exception("Deck must contain at least 8 cards.");
        }

        bool hasDamage = false;
        bool hasShield = false;
        bool hasHeal = false;
        bool hasDraw = false;
        bool hasElement = false;
        for (int i = 0; i < definitions.Count; i++)
        {
            CardDefinition card = definitions[i];
            if (card.PrimaryType == CardPrimaryType.Damage) hasDamage = true;
            if (card.PrimaryType == CardPrimaryType.Shield) hasShield = true;
            if (card.PrimaryType == CardPrimaryType.Heal) hasHeal = true;
            if (card.DrawCount > 0) hasDraw = true;
            if (card.Element == ElementType.Fire || card.Element == ElementType.Wind || card.Element == ElementType.Water) hasElement = true;
        }

        if (!hasDamage || !hasShield || !hasHeal || !hasDraw || !hasElement)
        {
            throw new Exception("Deck must preserve damage/shield/heal/element/draw experiences.");
        }

        var engine = new BattleEngine();
        engine.StartNewGame(GameDatabase.DefaultSeed);
        if (engine.State.Round != 1 || engine.State.Energy != 3 || engine.State.Hand.Count != 5 ||
            engine.State.Boss.Hp != GameDatabase.BossMaxHp)
        {
            throw new Exception("Initial battle state does not match hard requirements.");
        }

        engine.EndPlayerTurn();
        if (engine.State.Status == BattleStatus.Playing && engine.State.Round != 2)
        {
            throw new Exception("Ending the first turn did not advance to round 2.");
        }

        engine.Restart();
        if (engine.State.Round != 1 || engine.State.Energy != 3 || engine.State.Hand.Count != 5 ||
            engine.State.Boss.Hp != GameDatabase.BossMaxHp || engine.State.Status != BattleStatus.Playing)
        {
            throw new Exception("Restart did not reset battle state.");
        }
    }
}