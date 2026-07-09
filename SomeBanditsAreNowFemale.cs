using System;
using HarmonyLib;
using Helpers;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SomeBanditsAreNowFemale
{
    public sealed class SomeBanditsAreNowFemaleSettings : AttributeGlobalSettings<SomeBanditsAreNowFemaleSettings>
    {
        public SomeBanditsAreNowFemaleSettings()
        {
            FemaleBanditPercentage = 20;
        }

        public override string Id { get { return "SomeBanditsAreNowFemale"; } }
        public override string DisplayName { get { return "女匪比例设置"; } }
        public override string FolderName { get { return "SomeBanditsAreNowFemale"; } }
        public override string FormatType { get { return "json2"; } }

        [SettingPropertyGroup("基础设置")]
        [SettingPropertyInteger("女匪占比（%）", 0, 100, "0'%'",
            RequireRestart = false,
            HintText = "保存后对新生成的匪队生效，已有队伍不变。")]
        public int FemaleBanditPercentage { get; set; }
    }

    public class SubModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            new Harmony("SomeBanditsAreNowFemale.e147.compat").PatchAll();
        }

        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
            if (campaignGameStarter != null)
            {
                campaignGameStarter.AddBehavior(new FemaleBanditRatioBehavior());
            }
        }
    }

    internal sealed class FemaleBanditRatioBehavior : CampaignBehaviorBase
    {
        public override void RegisterEvents()
        {
            CampaignEvents.BeforeGameMenuOpenedEvent.AddNonSerializedListener(this, OnBeforeGameMenuOpened);
            CampaignEvents.MapEventStarted.AddNonSerializedListener(this, OnMapEventStarted);
        }

        public override void SyncData(IDataStore dataStore)
        {
        }

        private void OnBeforeGameMenuOpened(MenuCallbackArgs args)
        {
            if (PlayerEncounter.IsActive)
            {
                FemaleBanditRatioHelper.ApplyToParty(PlayerEncounter.EncounteredMobileParty);
            }
        }

        private void OnMapEventStarted(MapEvent mapEvent, PartyBase attackerParty, PartyBase defenderParty)
        {
            if (attackerParty != null)
            {
                FemaleBanditRatioHelper.ApplyToParty(attackerParty.MobileParty);
            }

            if (defenderParty != null)
            {
                FemaleBanditRatioHelper.ApplyToParty(defenderParty.MobileParty);
            }
        }
    }

    internal static class FemaleBanditRatioHelper
    {
        private static readonly Tuple<string, string>[] TroopPairs =
        {
            Tuple.Create("looter", "looter_female"),
            Tuple.Create("imperial_recruit", "imperial_woman_recruit"),
            Tuple.Create("imperial_infantryman", "imperial_infantrywoman"),
            Tuple.Create("imperial_trained_infantryman", "imperial_trained_infantrywoman"),
            Tuple.Create("imperial_veteran_infantryman", "imperial_veteran_infantrywoman"),
            Tuple.Create("imperial_legionary", "imperial_woman_legionary"),
            Tuple.Create("imperial_menavliaton", "imperial_menavliaton_woman"),
            Tuple.Create("imperial_elite_menavliaton", "imperial_elite_menavliaton_woman"),
            Tuple.Create("imperial_archer", "imperial_woman_archer"),
            Tuple.Create("imperial_trained_archer", "imperial_trained_woman_archer"),
            Tuple.Create("imperial_veteran_archer", "imperial_veteran_woman_archer"),
            Tuple.Create("imperial_palatine_guard", "imperial_palatine_woman_guard"),
            Tuple.Create("bucellarii", "woman_bucellarii"),
            Tuple.Create("imperial_crossbowman", "imperial_crossbowoman"),
            Tuple.Create("imperial_sergeant_crossbowman", "imperial_sergeant_crossbowoman"),
            Tuple.Create("sea_raiders_bandit", "sea_raiders_bandit_female"),
            Tuple.Create("sea_raiders_raider", "sea_raiders_raider_female"),
            Tuple.Create("sea_raiders_chief", "sea_raiders_chief_female"),
            Tuple.Create("nord_youngling", "nord_youngling_female"),
            Tuple.Create("nord_drengr", "nord_drengr_female"),
            Tuple.Create("nord_huntsman", "nord_huntsman_female"),
            Tuple.Create("nord_axe_warrior", "nord_axe_warrior_female"),
            Tuple.Create("nord_spear_warrior", "nord_spear_warrior_female"),
            Tuple.Create("nord_freeman_archer", "nord_freeman_archer_female"),
            Tuple.Create("nord_boandi", "nord_boandi_female"),
            Tuple.Create("nord_hew-bearer", "nord_hew_bearer_female"),
            Tuple.Create("nord_vargr", "nord_vargr_female"),
            Tuple.Create("nord_marksman", "nord_marksman_female"),
            Tuple.Create("nord_berserkr", "nord_berserkr_female"),
            Tuple.Create("nord_skjaldbrestir", "nord_skjaldbrestir_female"),
            Tuple.Create("nord_ulfhednar", "nord_ulfhednar_female"),
            Tuple.Create("nord_skathi", "nord_skathi_female"),
            Tuple.Create("mountain_bandits_bandit", "mountain_bandits_bandit_female"),
            Tuple.Create("mountain_bandits_raider", "mountain_bandits_raider_female"),
            Tuple.Create("mountain_bandits_chief", "mountain_bandits_chief_female"),
            Tuple.Create("forest_bandits_bandit", "forest_bandits_bandit_female"),
            Tuple.Create("forest_bandits_raider", "forest_bandits_raider_female"),
            Tuple.Create("forest_bandits_chief", "forest_bandits_chief_female"),
            Tuple.Create("desert_bandits_bandit", "desert_bandits_bandit_female"),
            Tuple.Create("desert_bandits_raider", "desert_bandits_raider_female"),
            Tuple.Create("desert_bandits_chief", "desert_bandits_chief_female"),
            Tuple.Create("steppe_bandits_bandit", "steppe_bandits_bandit_female"),
            Tuple.Create("steppe_bandits_raider", "steppe_bandits_raider_female"),
            Tuple.Create("steppe_bandits_chief", "steppe_bandits_chief_female"),
            Tuple.Create("mounted_pillager", "mounted_pillager_female"),
            Tuple.Create("mounted_ransacker", "mounted_ransacker_female")
        };

        public static void ApplyToParty(MobileParty mobileParty)
        {
            if (mobileParty == null || !mobileParty.IsBandit || mobileParty.MemberRoster == null)
            {
                return;
            }

            foreach (Tuple<string, string> pair in TroopPairs)
            {
                CharacterObject male = CharacterObject.Find(pair.Item1);
                CharacterObject female = CharacterObject.Find(pair.Item2);
                if (male == null || female == null)
                {
                    continue;
                }

                int maleCount = mobileParty.MemberRoster.GetTroopCount(male);
                int femaleCount = mobileParty.MemberRoster.GetTroopCount(female);
                int targetFemaleCount = GetTargetFemaleCount(maleCount + femaleCount);
                int convertToFemaleCount = Math.Min(Math.Max(0, targetFemaleCount - femaleCount), maleCount);
                int convertToMaleCount = Math.Min(Math.Max(0, femaleCount - targetFemaleCount), femaleCount);

                if (convertToFemaleCount > 0)
                {
                    mobileParty.MemberRoster.AddToCounts(male, -convertToFemaleCount, false, 0, 0, true, -1);
                    mobileParty.MemberRoster.AddToCounts(female, convertToFemaleCount, false, 0, 0, true, -1);
                }

                if (convertToMaleCount > 0)
                {
                    mobileParty.MemberRoster.AddToCounts(female, -convertToMaleCount, false, 0, 0, true, -1);
                    mobileParty.MemberRoster.AddToCounts(male, convertToMaleCount, false, 0, 0, true, -1);
                }
            }

            mobileParty.MemberRoster.RemoveZeroCounts();
        }

        private static int GetTargetFemaleCount(int totalCount)
        {
            if (totalCount <= 0)
            {
                return 0;
            }

            float femaleRatio = Math.Max(0f, Math.Min(1f, SomeBanditsAreNowFemaleSettings.Instance.FemaleBanditPercentage / 100f));
            float exactTarget = totalCount * femaleRatio;
            int targetCount = (int)Math.Floor(exactTarget);
            float fractionalPart = exactTarget - targetCount;

            if (fractionalPart > 0f && MBRandom.RandomFloat < fractionalPart)
            {
                targetCount++;
            }

            return Math.Min(targetCount, totalCount);
        }
    }
}
