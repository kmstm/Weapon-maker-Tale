using System;
using UnityEngine;

namespace BlacksmithStory.Data
{
    [Serializable]
    public class MaterialChoice
    {
        [SerializeField] private string materialName;
        [SerializeField] private int durabilityBonus;
        [SerializeField] private int powerBonus;
        [SerializeField] private int eleganceBonus;

        public string MaterialName { get { return materialName; } }
        public int DurabilityBonus { get { return durabilityBonus; } }
        public int PowerBonus { get { return powerBonus; } }
        public int EleganceBonus { get { return eleganceBonus; } }

        public MaterialChoice(string materialName, int durabilityBonus, int powerBonus, int eleganceBonus)
        {
            this.materialName = materialName;
            this.durabilityBonus = durabilityBonus;
            this.powerBonus = powerBonus;
            this.eleganceBonus = eleganceBonus;
        }
    }
}
