using System;
using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader;

namespace Terraria;

public partial class NPC
{
	private readonly HashSet<int> _buffTypesForLifeRegenChecks = new();
	private void ClearLifeRegenBuffs() => _buffTypesForLifeRegenChecks.Clear();

	/// <summary>
	/// Sets a buff to be a life regeneration affecting buff, causing it to apply its life regen modifications to the NPC for this tick.
	/// <br/> This is only to be used together with whenever a vanilla "damage over time" buff flag (e.g. <c><see cref="NPC.poisoned"/></c>) is set in a context such as <see cref="ModBuff.Update(NPC, ref int)"/>.
	/// <br/> Only checked via <see cref="HasLifeRegenBuff(int)"/> and <see cref="HasLifeRegenBuff(bool[])"/>.
	/// </summary>
	/// <param name="type">Buff type.</param>
	public void SetLifeRegenBuff(int type) => _buffTypesForLifeRegenChecks.Add(type);

	/// <summary>
	/// Explicitly for use during <see cref="ModBuff.ModifyLifeRegen"/> and similar instead of <see cref="NPC.HasBuff"/> and <see cref="NPC.FindBuffIndex"/>.
	/// Works like <see cref="NPC.HasBuff"/> but also includes buffs set via <see cref="NPC.SetLifeRegenBuff"/>.
	/// </summary>
	/// <param name="type">Buff type.</param>
	/// <returns>Whether or not this NPC currently has a (de)buff of the provided type.</returns>
	public bool HasLifeRegenBuff(int type)
	{
		if (buffImmune[type])
			return false;

		if (_buffTypesForLifeRegenChecks.Contains(type))
			return true;

		for (int i = 0; i < maxBuffs; i++) {
			if (buffTime[i] > 0 && buffType[i] == type)
				return true;
		}

		return false;
	}

	/// <summary>
	/// A set version of <see cref="NPC.HasLifeRegenBuff(int)"/>.
	/// </summary>
	/// <param name="buffSet">A set of length <see cref="BuffLoader.BuffCount"/> to check against.</param>
	/// <returns>Whether or not this NPC currently has a (de)buff that is included in the provided set.</returns>
	public bool HasLifeRegenBuff(bool[] buffSet)
	{
		foreach (int type in _buffTypesForLifeRegenChecks) {
			if (!buffImmune[type] && buffSet[type])
				return true;
		}

		for (int i = 0; i < maxBuffs; i++) {
			if (buffTime[i] > 0 && buffType[i] > 0 && !buffImmune[buffType[i]] && buffSet[buffType[i]])
				return true;
		}

		return false;
	}

	// Tracks additions to individual stats across all buffs
	internal struct DOTTallyBuffAggregation
	{
		internal Dictionary<int, LifeRegenBuffModifiers> Buffs { get; init; }
		internal int Natural { get; private set; } = 0;
		internal int Loss { get; private set; } = 0;
		internal int DamageNumber { get; private set; } = 0;

		internal void Add(int buffType, LifeRegenBuffModifiers buffModifiers)
		{
			Buffs[buffType] = buffModifiers;

			Natural += buffModifiers.Natural;
			Loss += buffModifiers.LossFinal;
			if (DamageNumber < buffModifiers.DamageNumber)
				DamageNumber = buffModifiers.DamageNumber;
		}

		public DOTTallyBuffAggregation()
		{
			Buffs = new();
		}
	}

	/// <summary>
	/// Snapshot of all buff and NPC contributions towards life regeneration. Values in this struct that are negative represent "damage over time".
	/// </summary>
	public readonly struct LifeRegenStats
	{
		// From buffs
		/// <summary>
		/// Final values for all modifications affecting this NPC. Use at your own discretion, indexed by the buff type, is not included if buff is not applied to the NPC.
		/// <br/> Use <see cref="GetContributionFromBuff"/> instead if you just need a single buff's contribution towards <see cref="NPC.LifeRegen"/>.
		/// </summary>
		public Dictionary<int, LifeRegenBuffModifiers> Buffs { get; init; }
		/// <summary>
		/// The number displayed above the NPC as it takes damage.
		/// </summary>
		public int DamageNumber { get; init; } = 0;
		/// <summary>
		/// All contributions from buffs towards life regeneration. For getting single contributions, use <see cref="GetContributionFromBuff"/>.
		/// <br/> To access the underlying base stats and modifications, access <see cref="Buffs"/> directly.
		/// </summary>
		public int FromBuffs { get; init; } = 0;

		// From NPC
		private bool NoNatural { get; } = false;
		/// <summary>
		/// Bonus life regeneration from the NPC added through <see cref="LifeRegenNPCModifiers.AddBonusRegen"/>.
		/// </summary>
		public int Bonus { get; init; } = 0;
		/// <summary>
		/// Damage over time cap from the NPC set by <see cref="LifeRegenNPCModifiers.SetLifeRegenLossCap"/>. Defaults to -<see cref="int.MaxValue"/> otherwise.
		/// </summary>
		public int LossCap { get; init; } = 0;

		// Final
		/// <summary>
		/// The final <see cref="NPC.LifeRegen"/> value excluding the <see cref="Bonus"/>. Effectively, the "damage over time" if negative.
		/// </summary>
		public int BeforeBonus { get; init; } = 0;
		/// <summary>
		/// The final <see cref="NPC.LifeRegen"/> value assigned to the NPC, taking everything from buffs and NPC into account, including <see cref="LossCap"/>.
		/// </summary>
		public int Final { get; init; } = 0;

		/// <summary>
		/// Returns true if "damage over time" reaches or exceeds <see cref="LossCap"/>
		/// </summary>
		public bool IsCapped() => LossCap == BeforeBonus;

		/// <summary>
		/// Returns <c><see cref="LossCap"/> / <see cref="FromBuffs"/></c> if <see cref="IsCapped"/>, otherwise 1f.
		/// <br/> Can be used in conjunction with <see cref="GetContributionFromBuff"/> to calculate exact contribution from a buff towards <see cref="FromBuffs"/>.
		/// </summary>
		public float GetCapPercent()
		{
			if (LossCap == 0)
				return 0f;

			return IsCapped() ? (float)LossCap / FromBuffs : 1f;
		}

		/// <summary>
		/// Gets the contribution towards <see cref="FromBuffs"/> from this buff.
		/// <br/> To account for the damage cap, multiply by <see cref="GetCapPercent"/>.
		/// </summary>
		/// <param name="buffType">Buff type.</param>
		/// <returns>Final contribution towards <see cref="FromBuffs"/>.</returns>
		public float GetContributionFromBuff(int buffType)
		{
			if (!Buffs.TryGetValue(buffType, out LifeRegenBuffModifiers modifiers))
				return 0;

			int natural = NoNatural ? 0 : modifiers.Natural;
			return natural - modifiers.LossFinal;
		}

		public LifeRegenStats()
		{
			Buffs = new();
		}

		internal LifeRegenStats(DOTTallyBuffAggregation buffAggregation, bool noNatural, int fromBuffs, int bonus, int lossCap, int beforeBonus, int final, int damage)
		{
			Buffs = buffAggregation.Buffs;
			NoNatural = noNatural;
			FromBuffs = fromBuffs;
			Bonus = bonus;
			LossCap = lossCap;
			Final = final;
			BeforeBonus = beforeBonus;
			DamageNumber = damage;
		}
	}

	internal void DOTTally_TML(out int damage, out LifeRegenStats stats)
	{
		HashSet<int> buffTypes = new(_buffTypesForLifeRegenChecks);
		for (int i = 0; i < maxBuffs; i++) {
			if (buffTime[i] > 0 && buffType[i] > 0) {
				buffTypes.Add(buffType[i]);
			}
		}

		DOTTallyBuffAggregation buffAggregation = new();
		foreach (int buffType in buffTypes) {
			DOTTally_TML_Buff(ref buffAggregation, buffType);
		}

		LifeRegenNPCModifiers npcModifiers = DOTTally_TML_NPC();
		npcModifiers.Export(buffAggregation, out this.lifeRegen, out damage, out stats);
	}

	// #TMLDOTTally Part 1 of UpdateNPC_BuffApplyDOTs reimplementation
	// Parts that are dependent on buffs
	internal void DOTTally_TML_Buff(ref DOTTallyBuffAggregation aggregation, int buffType)
	{
		LifeRegenBuffModifiers buffModifiers = new LifeRegenBuffModifiers(this);
		if (buffType == BuffID.Poisoned) //poisoned
			buffModifiers.AddDamage(12);
		else if (buffType == BuffID.Bleeding) //bleeding
			buffModifiers.AddDamage(24, 4);
		else if (buffType == BuffID.Hemorrhage) //hemorrhage
			buffModifiers.AddDamage(200, 40);
		else if (buffType == BuffID.OnFire && (type != 1 || ai[1] != 8f || !Main.getGoodWorld)) //onFire
			buffModifiers.AddDamage(8);
		else if (buffType == BuffID.OnFire3) //onFire3
			buffModifiers.AddDamage(30, 5);
		else if (buffType == BuffID.Frostburn) //onFrostBurn
			buffModifiers.AddDamage(16, 2);
		else if (buffType == BuffID.Frostburn2) //onFrostBurn2
			buffModifiers.AddDamage(50, 10);
		else if (buffType == BuffID.CursedInferno) //onFire2
			buffModifiers.AddDamage(48, 10);
		else if (buffType == BuffID.Venom) //venom
			buffModifiers.AddDamage(60, 15);
		else if (buffType == BuffID.PotentAcid) //potentAcid
			buffModifiers.AddDamage(180, 60);
		else if (buffType == BuffID.ChlorophyteSpore) //chlorophyteSpore
			buffModifiers.AddDamage(180, 60);
		else if (buffType == BuffID.ShadowFlame) //shadowFlame
			buffModifiers.AddDamage(30, 5);
		else if (buffType == BuffID.Oiled && HasLifeRegenBuff(BuffID.Sets.TriggersOiled)) //oiled && (onFire || onFire2 || onFire3 || onFrostBurn || onFrostBurn2 || shadowFlame)
			buffModifiers.AddDamage(50, 10);
		else if (buffType == BuffID.BoneJavelin) //javelined
			buffModifiers.AddStackedProjectile(598, 3, 1);
		else if (buffType == BuffID.TentacleSpike) //tentacleSpiked
			buffModifiers.AddStackedProjectile(971, 3, 1);
		else if (buffType == BuffID.EelWhipNPCDebuff) //markedByEelWhip
			buffModifiers.AddDamage(100, 50);
		else if (buffType == BuffID.BloodButcherer) //bloodButchered
			buffModifiers.AddStackedProjectile(975, 4, 1);
		else if (buffType == BuffID.Daybreak) //daybreak
			buffModifiers.AddStackedProjectile(636, 100, 4);
		else if (buffType == BuffID.StardustMinionBleed) //celled
			buffModifiers.AddStackedProjectile(614, 20, 1);
		else if (buffType == BuffID.DryadsWardDebuff) { //dryadBane
			int dryadsBaneDamagePerSecond = GetDryadsBaneDamagePerSecond();
			buffModifiers.AddDamage(dryadsBaneDamagePerSecond * 2, dryadsBaneDamagePerSecond / 3);
		}
		else if (buffType == BuffID.SoulDrain && realLife == -1) //soulDrain
			buffModifiers.AddDamage(50, 5);

		// Lifted from DOTTally.AddFlamable
		if (BuffID.Sets.Flammable[buffType]) {
			if (drippingSlime)
				buffModifiers.ScaleBaseDamage(2);

			if (type == 1 && ai[1] == 9f)
				buffModifiers.AddFlatDamage(16);
		}

		if (acceleratePoisons && BuffID.Sets.AcceleratedByCatalystBand[buffType])
			buffModifiers.ScaleFinalDamage(2);

		CombinedHooks.ModifyLifeRegenBuff(buffType, this, ref buffModifiers);
		buffModifiers.Export(buffType, ref aggregation);
	}

	// #TMLDOTTally Part 2 of UpdateNPC_BuffApplyDOTs reimplementation
	// Parts that are independent of buffs, but rather properties of the NPC
	internal LifeRegenNPCModifiers DOTTally_TML_NPC()
	{
		LifeRegenNPCModifiers npcModifiers = new LifeRegenNPCModifiers(this);
		if (type == 59 && ai[1] == 174f && lavaWet)
			npcModifiers.AddBonusRegen(32);

		if (type == 1) {
			if (ai[1] == 29f)
				npcModifiers.AddBonusRegen(16);
			else if (ai[1] == 364f || ai[1] == 1104f || ai[1] == 365f || ai[1] == 1105f || ai[1] == 366f || ai[1] == 1106f)
				npcModifiers.AddBonusRegen(24);
		}

		NPCLoader.ModifyLifeRegenNPC(this, ref npcModifiers);
		return npcModifiers;
	}

	/// <summary>
	/// Life regeneration modification interface for NPCs.
	/// <br/> Use <see cref="SetLifeRegenLossCap"/> to set a maximum damage cap for damage over time.
	/// <br/> Use <see cref="PreventNaturalRegen"/> to disable natural life regeneration.
	/// <br/> Use <see cref="AddBonusRegen"/> to add unconditional life regeneration.
	/// </summary>
	public struct LifeRegenNPCModifiers
	{
		// Modifiers
		internal int Bonus { get; private set; } = 0;

		internal NPC NPC { get; init; }

		private int lossCap = int.MaxValue;
		/// <summary>
		/// Sets an inclusive upper bound on the final damage applied to the NPC, including natural regeneration, but not bonus regeneration.
		/// <br/> Can be set by multiple mods, in which case the lowest limit will be used.
		/// <br/> Cannot be set to less than 0, with 0 turning off "damage over time" entirely.
		/// </summary>
		public void SetLifeRegenLossCap(int limit) => lossCap = Math.Min(lossCap, Math.Max(limit, 0));

		private bool preventNaturalRegen = false;
		/// <summary>
		/// If natural regeneration is present on this NPC, calling this will prevent it.
		/// </summary>
		public void PreventNaturalRegen() => preventNaturalRegen = true;

		private bool IsNaturalRegenPrevented() => preventNaturalRegen;

		/// <summary>
		/// Unconditional life regeneration applied after damage over time.
		/// <br/> Used by slimes that contain certain items like <see cref="ItemID.LifeCrystal"/>.
		/// </summary>
		/// <param name="amount">Additional bonus regeneration. Has to be positive.</param>
		public void AddBonusRegen(int amount)
		{
			if (amount > 0)
				Bonus += amount;
		}

		internal void Export(DOTTallyBuffAggregation buffAggregation, out int lifeRegen, out int damage, out LifeRegenStats stats)
		{
			int natural = buffAggregation.Natural;
			bool noNaturalRegen = IsNaturalRegenPrevented();
			if (natural > 0 && noNaturalRegen)
				natural = 0;

			int loss = buffAggregation.Loss;
			int fromBuffs = natural - loss;
			int beforeBonus = lifeRegen = Math.Max(fromBuffs, -lossCap);
			lifeRegen += Bonus;

			damage = -1;
			if (buffAggregation.DamageNumber != 0)
				damage = Math.Min(buffAggregation.DamageNumber, lossCap / 2);

			stats = new LifeRegenStats(buffAggregation, noNaturalRegen, fromBuffs, Bonus, -lossCap, beforeBonus, lifeRegen, damage);
		}

		public LifeRegenNPCModifiers(NPC npc)
		{
			NPC = npc;
		}
	}

	/// <summary>
	/// Life regeneration modification interface for a single buff.
	/// <br/> Use <see cref="AddDamage"/> to apply a "damage over time" effect, which automatically disables natural life regeneration.
	/// <br/> To re-enable natural life regeneration, use <see cref="AllowNaturalRegen"/>, and apply it via <see cref="AddNaturalRegen"/>.
	/// <br/> Use <see cref="AddFlatDamage"/>, <see cref="ScaleBaseDamage"/>, and <see cref="ScaleFinalDamage"/> to adjust bonuses and multipliers.
	/// </summary>
	public struct LifeRegenBuffModifiers
	{
		// Base stats
		/// <summary>
		/// Natural (positive) life regeneration. Can be added onto with <see cref="AddNaturalRegen"/>. Always 0 if <see cref="AddDamage"/> has been called without <see cref="AllowNaturalRegen"/>.
		/// </summary>
		public int Natural { get; private set; } = 0;
		/// <summary>
		/// The base "damage over time" value. Can be added onto with <see cref="AddDamage"/>.
		/// </summary>
		public int LossBase { get; private set; } = 0;
		/// <summary>
		/// The number that will appear above the NPC as it takes damage. Can be added onto with <see cref="AddDamage"/>.
		/// </summary>
		public int DamageNumber { get; private set; } = 0;

		// Modifiers
		/// <summary>
		/// Flat increase to "damage over time", applied after <see cref="LossBaseMultiplier"/>. Can be added onto with <see cref="AddFlatDamage"/>.
		/// </summary>
		public int LossFlat { get; private set; } = 0;
		/// <summary>
		/// Multiplicative increase (or decrease) to "damage over time" applied to <see cref="LossBase"/>. Can be accumulated via <see cref="ScaleBaseDamage"/>.
		/// </summary>
		public float LossBaseMultiplier { get; private set; } = 1f;
		/// <summary>
		/// Multiplicative increase (or decrease) to "damage over time" applied after <see cref="LossFlat"/>. Can be accumulated via <see cref="ScaleFinalDamage"/>.
		/// </summary>
		public float LossFinalMultiplier { get; private set; } = 1f;

		/// <summary>
		/// Final "damage over time" value after application of "damage over time" stats and modifications.
		/// </summary>
		public int LossFinal { get; private set; } = 0;

		internal NPC NPC { get; init; }

		private bool blockNaturalRegen = false;
		private bool allowNaturalRegen = false; // Acts as an override

		/// <summary>
		/// By default, any damage added via <see cref="AddDamage"/> will prevent natural regeneration added through <see cref="AddNaturalRegen"/>. Call this to allow it.
		/// </summary>
		public void AllowNaturalRegen() => allowNaturalRegen = true;

		private bool IsNaturalRegenAllowed() => allowNaturalRegen || !blockNaturalRegen;

		/// <summary>
		/// Adds (positive) life regeneration, which will be blocked by any damage, unless explicitly allowed via <see cref="AllowNaturalRegen"/>.
		/// </summary>
		/// <param name="regen">Additional natural life regeneration. Has to be positive.</param>
		public void AddNaturalRegen(int regen)
		{
			if (regen > 0)
				Natural += regen;
		}

		/// <summary>
		/// Applies damage over time. Values will be accumulated if called multiple times on the same buff.
		/// <br/> By default, will prevent natural regeneration added through <see cref="AddNaturalRegen"/>. Call <see cref="AllowNaturalRegen"/> to allow it.
		/// </summary>
		/// <param name="regenLoss">Represents the amount of life lost every 120 ticks (2 seconds).</param>
		/// <param name="damageNumber">Denotes the number that will appear above the NPC as it takes damage. Set it to half of <paramref name="regenLoss"/> to make it appear once per second. Only the highest value will apply across multiple buffs, but consecutive <see cref="AddDamage"/> will accumulate.</param>
		public void AddDamage(int regenLoss, int damageNumber = 0)
		{
			if (regenLoss <= 0)
				return;

			blockNaturalRegen = true;
			LossBase += regenLoss;
			DamageNumber += damageNumber;
		}

		/// <summary>
		/// Flat increase to the damage after <see cref="ScaleBaseDamage"/>.
		/// <br/> Used by slimes that contain <see cref="ItemID.Wood"/> and are affected by <see cref="BuffID.Sets.Flammable"/> buffs.
		/// </summary>
		/// <param name="flat">Additional damage. Has to be positive.</param>
		public void AddFlatDamage(int flat)
		{
			if (flat > 0)
				LossFlat += flat;
		}

		/// <summary>
		/// Affects base damage before <see cref="AddFlatDamage"/>.
		/// <br/> Used by <see cref="BuffID.Slimed"/> to increase damage of <see cref="BuffID.Sets.Flammable"/> buffs.
		/// </summary>
		/// <param name="mult">Damage multiplier. Has to be non-negative.</param>
		public void ScaleBaseDamage(float mult)
		{
			if (mult >= 0)
				LossBaseMultiplier *= mult;
		}

		/// <summary>
		/// Affects all damage including after <see cref="AddFlatDamage"/>.
		/// <br/> Used by <see cref="ItemID.CatalystBand"/>.
		/// </summary>
		/// <param name="mult">Damage multiplier. Has to be non-negative.</param>
		public void ScaleFinalDamage(float mult)
		{
			if (mult >= 0)
				LossFinalMultiplier *= mult;
		}

		/// <summary>
		/// Adds damage whenever the given projectile is sticking inside the NPC, similar to <see cref="AddDamage"/>. Vanilla examples are <see cref="BuffID.BoneJavelin"/> and <see cref="BuffID.Daybreak"/>.
		/// <br/> <b>It only works if Projectile.ai[0] is 1 when sticking and Projectile.ai[1] is the target npc index.</b>
		/// </summary>
		/// <param name="projTypeToLookFor">The projectile type.</param>
		/// <param name="damagePerSecond">How much damage per second one stuck projectile inflicts. Has to be positive.</param>
		/// <param name="expectedDamagePerSecondDivider">Additional divider to lower the displayed damage popup. Usually set to 1 unless <paramref name="damagePerSecond"/> is high.</param>
		public void AddStackedProjectile(int projTypeToLookFor, int damagePerSecond, int expectedDamagePerSecondDivider = 1)
		{
			if (damagePerSecond <= 0)
				return;

			int whoAmI = NPC.whoAmI;
			int num = 0;
			for (int i = 0; i < 1000; i++) {
				if (Main.projectile[i].active && Main.projectile[i].type == projTypeToLookFor && Main.projectile[i].ai[0] == 1f && Main.projectile[i].ai[1] == (float)whoAmI)
					num++;
			}

			if (num == 0)
				num = 1;

			int expectedAmountPerSecond = num * damagePerSecond / expectedDamagePerSecondDivider;
			AddDamage(num * 2 * damagePerSecond, expectedAmountPerSecond);
		}

		// Also applies final modifications to stats before aggregating
		internal void Export(int buffType, ref DOTTallyBuffAggregation buffAggregation)
		{
			// No lifeRegenLoss if AddDamage was never called. Prevents flat increases to buffs without baseline damage
			LossFinal = LossBase > 0 ? (int)((LossBase * LossBaseMultiplier + LossFlat) * LossFinalMultiplier) : 0;
			if (!IsNaturalRegenAllowed())
				Natural = 0;

			buffAggregation.Add(buffType, this);
		}

		internal LifeRegenBuffModifiers(NPC npc)
		{
			NPC = npc;
		}
	}
}
