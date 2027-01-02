using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Terraria.GameContent;
using Terraria.ID;

namespace Terraria.ModLoader;

/// <summary>
/// Tests in this class only run if "throw new Exception("SetFactory instances must have unique names")" in SetFactory.TML.cs is commented out.
/// <br/> Set <see cref="DOTTallyTest.displayValues"/> to true to display results for each test
/// </summary>
[TestClass]
public class DOTTallyTest
{
	public record struct TestResult(int LifeRegen, int Damage);

	public struct RegressionTestData
	{
		public string Name = "No Name";
		public int Type;
		public List<int> Buffs;
		public Action<NPC> ApplyAction;
		public Action<NPC> UnapplyAction;

		public void Apply(NPC npc)
		{
			npc.SetDefaults(Type);
			for (int i = 0; i < npc.buffType.Length; i++) {
				npc.buffType[i] = 0;
				npc.buffTime[i] = 0;
			}

			if (Buffs != null) {
				foreach (var buff in Buffs) {
					npc.AddBuff(buff, 60);
				}
			}

			npc.UpdateNPC_BuffFlagsReset();
			npc.UpdateNPC_BuffSetFlags(false);

			ApplyAction?.Invoke(npc);
		}

		public void Unapply(NPC npc) => UnapplyAction?.Invoke(npc);

		public RegressionTestData(string name)
		{
			Name = name;
		}
	}

	private static List<RegressionTestData> regressionData;
	private static List<int> allBuffs;
	private static List<int> allBuffsWithoutExtras;

	private static bool displayValues = false;

	private static void WriteLine([CanBeNull] string value)
	{
		if (displayValues)
			Console.WriteLine(value);
	}

	private static RegressionTestData SingleBuffTest(int type)
	{
		return new RegressionTestData($"Single buff: {BuffID.Search.GetName(type)}") {
			Type = NPCID.DemonEye, // Chosen as it has no buff immunities
			Buffs = new() { type }
		};
	}

	[ClassInitialize]
	public static void ClassInit(TestContext context)
	{
		Program.SavePath = "."; // Prevents Main ctor exception
		BuffLoader.ResizeArrays(); // Allows the hooks to build
		Main.ShopHelper = new ShopHelper(); // Prevents NPCLoader.ResizeArrays exception
		for (int i = 0; i < NPCID.Count; i++) {
			ContentSamples.NpcsByNetId[i] = new NPC(); // Prevents NPCLoader.ResizeArrays exception
		}
		for (int n = 0; n < 256; n++) {
			Main.player[n] = new Player(); // Prevents NPCLoader.ResizeArrays exception
		}
		NPCLoader.ResizeArrays(false);

		Main.projectile = new Projectile[1001];
		for (int n = 0; n < 1001; n++) {
			Main.projectile[n] = new Projectile(); // Needed for BoneJavelin type buffs
			Main.projectile[n].whoAmI = n;
		}

		// Test the "All buffs" case properly for vanilla. This is not needed for modded due to NPC.SetLifeRegenBuff
		if (NPC.maxBuffs != BuffID.Count)
			throw new Exception("Change NPC.maxBuffs from 20 to BuffID.Count and re-run the test");

		allBuffs = Enumerable.Range(1, BuffID.Count - 1).ToList();

		allBuffsWithoutExtras = new List<int>(allBuffs);
		allBuffsWithoutExtras.Remove(BuffID.Oiled);
		allBuffsWithoutExtras.Remove(BuffID.Slimed);
		allBuffsWithoutExtras.Remove(BuffID.AcceleratePoisons);

		regressionData = new() {
			// SingleBuffTest lists all standalone buffs vanilla uses for DOT in code order
			SingleBuffTest(BuffID.Poisoned),
			SingleBuffTest(BuffID.Bleeding),
			SingleBuffTest(BuffID.Hemorrhage),
			SingleBuffTest(BuffID.OnFire),
			SingleBuffTest(BuffID.OnFire3),
			SingleBuffTest(BuffID.Frostburn),
			SingleBuffTest(BuffID.Frostburn2),
			SingleBuffTest(BuffID.CursedInferno),
			SingleBuffTest(BuffID.Venom),
			SingleBuffTest(BuffID.PotentAcid),
			SingleBuffTest(BuffID.ChlorophyteSpore),
			SingleBuffTest(BuffID.ShadowFlame),
			SingleBuffTest(BuffID.Oiled),
			SingleBuffTest(BuffID.BoneJavelin),
			SingleBuffTest(BuffID.TentacleSpike),
			SingleBuffTest(BuffID.EelWhipNPCDebuff),
			SingleBuffTest(BuffID.BloodButcherer),
			SingleBuffTest(BuffID.Daybreak),
			SingleBuffTest(BuffID.StardustMinionBleed),
			SingleBuffTest(BuffID.DryadsWardDebuff),
			SingleBuffTest(BuffID.SoulDrain),
			// Generic NPC, multiple buffs
			new RegressionTestData("Multiple buffs") {
				Type = NPCID.DemonEye,
				Buffs = new() { BuffID.OnFire, BuffID.Venom }
			},
			new RegressionTestData("All buffs without extras") {
				Type = NPCID.DemonEye,
				Buffs = allBuffsWithoutExtras
			},
			new RegressionTestData("All buffs") {
				Type = NPCID.DemonEye,
				Buffs = allBuffs
			},
			new RegressionTestData("Slimed buff with valid buff") {
				Type = NPCID.DemonEye,
				Buffs = new() { BuffID.OnFire, BuffID.Slimed }
			},
			new RegressionTestData("Slimed buff with invalid buff") {
				Type = NPCID.DemonEye,
				Buffs = new() { BuffID.Slow, BuffID.Slimed }
			},
			new RegressionTestData("Oiled buff with valid buff") {
				Type = NPCID.DemonEye,
				Buffs = new() { BuffID.OnFire, BuffID.Oiled }
			},
			new RegressionTestData("Oiled buff with invalid buff") {
				Type = NPCID.DemonEye,
				Buffs = new() { BuffID.Slow, BuffID.Oiled }
			},
			new RegressionTestData("Catalyst Band with valid buff") {
				Type = NPCID.DemonEye,
				Buffs = new() { BuffID.OnFire, BuffID.AcceleratePoisons },
			},
			new RegressionTestData("Catalyst Band with invalid buff") {
				Type = NPCID.DemonEye,
				Buffs = new() { BuffID.Slow, BuffID.AcceleratePoisons },
			},
			// Edge case NPCs
			// buffImmune should not apply the DOT
			new RegressionTestData("buffImmune") {
				Type = NPCID.FireImp, // Immune to OnFire
				Buffs = new() { BuffID.OnFire }
			},
			// Uses flat DOT
			new RegressionTestData("Wood Slime with On Fire!") {
				Type = NPCID.BlueSlime,
				Buffs = new() { BuffID.OnFire },
				ApplyAction = npc => npc.ai[1] = 9f
			},
			// Uses slimed multiplier ontop
			new RegressionTestData("Wood Slime with On Fire! + Slimed buff") {
				Type = NPCID.BlueSlime,
				Buffs = new() { BuffID.OnFire, BuffID.Slimed },
				ApplyAction = npc => npc.ai[1] = 9f
			},
			// Uses catalyst final multiplier ontop
			new RegressionTestData("Wood Slime with On Fire! + Slimed buff + Catalyst Band") {
				Type = NPCID.BlueSlime,
				Buffs = new() { BuffID.OnFire, BuffID.Slimed, BuffID.AcceleratePoisons },
				ApplyAction = npc => npc.ai[1] = 9f
			},
			// Supernatural life regen
			new RegressionTestData("Hellstone Lava Slime") {
				Type = NPCID.LavaSlime,
				ApplyAction = npc => {
					npc.ai[1] = 174f;
					npc.lavaWet = true;
				}
			},
			// Supernatural life regen unaffected by other buffs
			new RegressionTestData("Hellstone Lava Slime + All buffs") {
				Type = NPCID.LavaSlime,
				Buffs = allBuffs,
				ApplyAction = npc => {
					npc.ai[1] = 174f;
					npc.lavaWet = true;
				}
			},
			// Has buff but does not take damage from it
			new RegressionTestData("Torch Slime + On Fire!") {
				Type = NPCID.BlueSlime,
				Buffs = new() { BuffID.OnFire },
				ApplyAction = npc => {
					npc.ai[1] = 8f;
					Main.getGoodWorld = true;
				},
				UnapplyAction = _ => Main.getGoodWorld = false
			},
			// Attached projectile
			new RegressionTestData("Attached projectiles: 6x BoneJavelin") {
				Type = NPCID.DemonEye,
				Buffs = new() { BuffID.BoneJavelin },
				ApplyAction = npc => {
					for (int i = 0; i < 6; i++) {
						Main.projectile[i].active = true;
						Main.projectile[i].type = 598;
						Main.projectile[i].ai[0] = 1f;
						Main.projectile[i].ai[1] = npc.whoAmI;
					}
				},
				UnapplyAction = _ => {
					for (int i = 0; i < 6; i++) {
						Main.projectile[i].active = false;
						Main.projectile[i].type = 0;
						Main.projectile[i].ai[0] = 0f;
						Main.projectile[i].ai[1] = 0f;
					}
				},
			},
		};
	}

	[TestMethod]
	public void TestRegressions()
	{
		NPC npc = new NPC();
		foreach (var data in regressionData) {
			WriteLine($"Running {data.Name}...");

			data.Apply(npc);
			npc.DOTTally_Vanilla(out int damage);
			TestResult van = new TestResult(npc.lifeRegen, damage);

			data.Apply(npc);
			npc.DOTTally_TML(out damage, out NPC.LifeRegenStats stats);
			TestResult tml = new TestResult(npc.lifeRegen, damage);

			WriteLine($"van: {van}");
			WriteLine($"tml: {tml}");
			Assert.AreEqual(van, tml, $"'{data.Name}' test failed.");

			data.Unapply(npc);
		}

		WriteLine("All tests passed!");
	}
}
