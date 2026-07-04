using System;
using System.Collections.Generic;

namespace BlacksmithStory.DTO
{
    [Serializable]
    public class SwordRecordDto
    {
        public string id;
        public string createdAtUtc;
        public string swordName;
        public string makerSignature;
        public string clientName;
        public string intendedUse;
        public string materialName;
        public string colorName;
        public int power;
        public int durability;
        public int elegance;
        public int storyValue;
        public string evaluationText;
        public string generatedStoryText;
        public int storyTemplateIndex;
        public string bladeShape;
        public string balanceType;
        public string craftQuality;
        public string ownerType;
        public string placeName;
        public string eventName;
        public string endingType;
        public string grade;
        public int totalScore;
        public List<BlueprintPointDto> blueprintPoints = new List<BlueprintPointDto>();
    }
}
