using System;
using System.IO;
using BlacksmithStory.Calculators;
using BlacksmithStory.Data;
using BlacksmithStory.DTO;
using UnityEngine;

namespace BlacksmithStory.Managers
{
    public class SwordRecordManager : MonoBehaviour
    {
        [SerializeField] private string fileName = "sword-records.json";

        private readonly SwordStoryGenerator storyGenerator = new SwordStoryGenerator();

        public SwordRecordListDto Records { get; private set; } = new SwordRecordListDto();
        public string SavePath { get { return Path.Combine(Application.persistentDataPath, fileName); } }

        private void Awake()
        {
            Load();
        }

        public SwordRecordDto SaveRecord(ForgedSwordData sword, CraftingCycleManager cycle)
        {
            if (sword == null || cycle == null)
            {
                return null;
            }

            SwordRecordDto dto = new SwordRecordDto();
            dto.id = Guid.NewGuid().ToString("N");
            dto.createdAtUtc = DateTime.UtcNow.ToString("o");
            dto.swordName = sword.SwordName;
            dto.makerSignature = sword.MakerSignature;
            dto.clientName = sword.Commission != null ? sword.Commission.ClientName : "";
            dto.intendedUse = sword.Commission != null ? sword.Commission.IntendedUse : "";
            dto.materialName = sword.Material != null ? sword.Material.MaterialName : "";
            dto.colorName = sword.ColorName;
            dto.power = sword.Stats != null ? sword.Stats.Power : 0;
            dto.durability = sword.Stats != null ? sword.Stats.Durability : 0;
            dto.elegance = sword.Stats != null ? sword.Stats.Elegance : 0;
            dto.storyValue = sword.Stats != null ? sword.Stats.StoryValue : 0;
            dto.evaluationText = sword.EvaluationText;

            SwordStoryResult story = GenerateStory(sword, cycle);
            ApplyStory(dto, story);

            for (int i = 0; i < cycle.BlueprintPoints.Count; i++)
            {
                Vector2 point = cycle.BlueprintPoints[i];
                dto.blueprintPoints.Add(new BlueprintPointDto(point.x, point.y));
            }

            Records.records.Add(dto);
            Save();
            return dto;
        }

        public SwordStoryResult GenerateStory(ForgedSwordData sword, CraftingCycleManager cycle)
        {
            return storyGenerator.Generate(sword, cycle != null ? cycle.BlueprintPoints : null);
        }

        public void Load()
        {
            if (!File.Exists(SavePath))
            {
                Records = new SwordRecordListDto();
                return;
            }

            string json = File.ReadAllText(SavePath);
            Records = JsonUtility.FromJson<SwordRecordListDto>(json) ?? new SwordRecordListDto();
            if (FillMissingStories())
            {
                Save();
            }
        }

        public void Save()
        {
            string directory = Path.GetDirectoryName(SavePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonUtility.ToJson(Records, true);
            File.WriteAllText(SavePath, json);
        }

        private static void ApplyStory(SwordRecordDto dto, SwordStoryResult story)
        {
            if (dto == null || story == null)
            {
                return;
            }

            dto.generatedStoryText = story.StoryText;
            dto.storyTemplateIndex = story.TemplateIndex;
            dto.bladeShape = story.BladeShape;
            dto.balanceType = story.BalanceType;
            dto.craftQuality = story.CraftQuality;
            dto.ownerType = story.OwnerType;
            dto.placeName = story.PlaceName;
            dto.eventName = story.EventName;
            dto.endingType = story.EndingType;
            dto.grade = story.Grade;
            dto.totalScore = story.TotalScore;
        }

        private bool FillMissingStories()
        {
            bool changed = false;
            if (Records == null || Records.records == null)
            {
                Records = new SwordRecordListDto();
                return true;
            }

            for (int i = 0; i < Records.records.Count; i++)
            {
                SwordRecordDto record = Records.records[i];
                if (record == null || !string.IsNullOrEmpty(record.generatedStoryText))
                {
                    continue;
                }

                ApplyStory(record, storyGenerator.Generate(record));
                changed = true;
            }

            return changed;
        }
    }
}
