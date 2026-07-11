using System;
using System.Collections.Generic;

namespace BlacksmithStory.SwordCrafting
{
    [Serializable]
    public class SwordData
    {
        public string swordName;
        public string materialName;
        public string handleName;
        public SwordQualityGrade qualityGrade;
        public float qualityScore;
        public float taleCounter;
        public float activity;
        public List<string> craftingParticipantNames = new List<string>();
    }
}
