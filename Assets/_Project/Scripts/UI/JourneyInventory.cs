using System.Collections.Generic;
using UnityEngine;

// Permanent and quest possessions use their existing save flags and never occupy resource slots.
public static class JourneyInventory
{
    public readonly struct Entry
    {
        public readonly string Name, Description;
        public readonly int Count;
        public readonly Sprite Icon;
        public bool IsEmpty => Count == 0;
        public Entry(string name, string description, int count, Sprite icon)
        { Name = name; Description = description; Count = count; Icon = icon; }
    }

    public static void Fill(List<Entry> entries, WorldStateStore world, bool hasLantern)
    {
        void Add(string name, string description, string icon) =>
            entries.Add(new Entry(name, description, 1, DongSonUi.Sprite(icon)));
        void Owned(StateSet set, string id, string name, string description, string icon)
        {
            if (world.Has(set, id)) Add(name, description, icon);
        }
        void Relic(string restored, string name, string description, string first, string second, string third)
        {
            if (world.Has(StateSet.Puzzles, restored))
            {
                Add(name, "Restored. " + description, "Drum");
                return;
            }
            string[] ids = { first, second, third };
            for (int i = 0; i < ids.Length; i++)
            {
                string piece = restored == WorldIds.RelicRestoredC1
                    ? new[] { "Drum Face", "Drum Body", "Drum Base" }[i] : name + " · Fragment " + (i + 1);
                Owned(StateSet.Fragments, ids[i], piece, $"Collect all three fragments to restore the relic.", "Drum");
            }
        }

        Add("Bronze Dagger", "An's weapon for close-range combat.", "Knife");
        if (hasLantern) Add("Lotus Lantern", "Reveals inscriptions and stuns enemies with focused light.", "Fire");
        Owned(StateSet.Abilities, WorldIds.MovementKit, "Golden Turtle's Blessing", "Press Left Ctrl to dodge roll. Attack after rolling to follow up.", "Seal");
        Owned(StateSet.Abilities, WorldIds.AbilityWind, "Lac Bird Feather", "Step into wind columns to reach higher ground.", "Feather");
        Owned(StateSet.Abilities, WorldIds.AbilityEarth, "Mountain Seal", "Aim at an earth tile ahead and press E to raise or lower it.", "Seal");
        Owned(StateSet.Abilities, WorldIds.AbilityWater, "Water Gem", "Use water shrines to adjust the water level.", "Gem");
        Owned(StateSet.BossTools, "c2_tool_long_gio_lon", "Greater Wind Feather", "Activates wind columns in the Lac Bird arena.", "Feather");
        Owned(StateSet.BossTools, WorldIds.ToolAnNuiLon, "Greater Mountain Seal", "Controls earth tiles from a distance in the Stone Centipede arena.", "Seal");
        Owned(StateSet.BossTools, WorldIds.ToolNgocTrieu, "Tide Gem", "Use the central shrine to drain the arena during the Water Dragon fight.", "Gem");
        if (!world.Has(StateSet.Puzzles, WorldIds.PuzzleDenNgap))
            Owned(StateSet.Pickups, WorldIds.KeyDenNgap, "Flooded Temple Key", "Unlocks a passage in the Flooded Temple.", "Key");

        Relic(WorldIds.RelicRestoredC1, "Golden Turtle's Bronze Drum", "Relic of the Golden Turtle Shrine.",
            WorldStateStore.DrumA, WorldStateStore.DrumB, WorldStateStore.DrumC);
        Relic("c2_relic_restored", "Sun of the Lac Bird", "Relic of the Lac Bird.", "c2_frag_1", "c2_frag_2", "c2_frag_3");
        Relic(WorldIds.RelicRestoredC3, "Mountain Ring", "Relic of the Mountain Spirit.", "c3_frag_1", "c3_frag_2", "c3_frag_3");
        Relic(WorldIds.RelicRestoredC4, "Wave Ring", "Relic of the Water Spirit.", "c4_frag_1", "c4_frag_2", "c4_frag_3");
    }
}
