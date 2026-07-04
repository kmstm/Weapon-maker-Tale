using System;
using UnityEngine;

namespace BlacksmithStory.Data
{
    [Serializable]
    public class SwordStats
    {
        [SerializeField] private int power;
        [SerializeField] private int durability;
        [SerializeField] private int elegance;
        [SerializeField] private int storyValue;

        public int Power { get { return power; } }
        public int Durability { get { return durability; } }
        public int Elegance { get { return elegance; } }
        public int StoryValue { get { return storyValue; } }

        public SwordStats(int power, int durability, int elegance, int storyValue)
        {
            this.power = power;
            this.durability = durability;
            this.elegance = elegance;
            this.storyValue = storyValue;
        }
    }
}
