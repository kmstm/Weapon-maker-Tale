using System;
using System.Collections.Generic;
using System.Text;
using BlacksmithStory.Data;
using BlacksmithStory.DTO;
using UnityEngine;

namespace BlacksmithStory.Calculators
{
    public class SwordStoryGenerator
    {
        private readonly string[] templates =
        {
            "e1N3b3JkTmFtZX3snYAge01hdGVyaWFsTmFtZX3roZwg66eM65Ok7Ja07KeEIHtCbGFkZVNoYXBlfSDqsoDsnbTsl4jri6QuIHtCYWxhbmNlVHlwZX0g6reg7ZiV6rO8IHtDcmFmdFF1YWxpdHl9IOuniOqwkCDrlYzrrLjsl5AsIOydtCDqsoDsnYAge093bmVyVHlwZX3snZgg7IaQ7JeQIOuTpOyWtOqwlOuLpC4g7ZuX64KgIHtQbGFjZU5hbWV97JeQ7IScIOuyjOyWtOynhCB7RXZlbnROYW1lfSDsnbTtm4QsIOydtCDqsoDsnYAge0VuZGluZ1R5cGV9Lg==",
            "e1N3b3JkTmFtZX3snZgg7LKr7J247IOB7J2AIOyZhOuyve2VqOqzvOuKlCDqsbDrpqzqsIAg7J6I7JeI64ukLiDqt7jrn6zrgpgge0NyYWZ0UXVhbGl0eX0g7KCc7J6RIO2dlOyggeqzvCB7QmxhZGVTaGFwZX0g7Iuk66Oo7Jej7J2AIOydtOyDge2VmOqyjOuPhCDrs7TripQg7J207J2YIOyLnOyEoOydhCDrtpnsnqHslZjri6QuIOyCrOuejOuTpOydgCDsnbQg6rKA7J20IHtPd25lclR5cGV97JeQ6rKMIOyWtOyauOumsOuLpOqzoCDrp5Dtlojqs6AsIOqysOq1rSB7UGxhY2VOYW1lfeydmCB7RXZlbnROYW1lfeyXkCDslr3tnojqsowg65CY7JeI64ukLg==",
            "64yA7J6l6rCE7J2EIOuWoOuCnCB7U3dvcmROYW1lfeydgCDqs6cge093bmVyVHlwZX3snZgg6rKA7J20IOuQmOyXiOuLpC4ge01hdGVyaWFsTmFtZX0g7Yq57Jyg7J2YIOu5m+qzvCB7QmFsYW5jZVR5cGV9IOustOqyjOqwkOydgCDsnbQg6rKA7J2EIOyJveqyjCDsnortnojsp4Ag7JWK6rKMIO2WiOuLpC4g7ZWY7KeA66eMIHtFdmVudE5hbWV97J20IOuBneuCnCDrkqQsIOqygOydmCDsmrTrqoXsnYAge0VuZGluZ1R5cGV9Lg==",
            "e1N3b3JkTmFtZX3snYAg7Iuk7KCE7Jqp7J2065286riw67O064ukIOq4sOyWteydhCDrgqjquLDquLAg7JyE7ZWcIOqygOyXkCDqsIDquYzsm6Dri6QuIHtCbGFkZVNoYXBlfSDrgqDqs7wge0NyYWZ0UXVhbGl0eX0g7IaQ7KeI7J2AIOygnOyekeyekOydmCDqs6Dsp5HsnYQg67O07Jes7KO87JeI64ukLiDsnbTtm4Qg7J20IOqygOydgCB7UGxhY2VOYW1lfeyXkOyEnCB7T3duZXJUeXBlfeydmCDsg4Hsp5Xsspjrn7wg7Jes6rKo7KGM64ukLg==",
            "7IKs656M65Ok7J2AIHtTd29yZE5hbWV97J2EIOuztOqzoCDsoovsnYAg6rKA7J247KeAIOuCmOyBnCDqsoDsnbjsp4Ag7Im96rKMIO2MkOuLqO2VmOyngCDrqrvtlojri6QuIHtCYWxhbmNlVHlwZX0g6reg7ZiVLCB7Q3JhZnRRdWFsaXR5fSDrp4jqsJAsIOq3uOumrOqzoCB7QmxhZGVTaGFwZX0g7ZiV7YOc6rCAIOyEnOuhnCDrrJjtlZjqsowg7Ja06riL64KYIOyeiOyXiOq4sCDrlYzrrLjsnbTri6QuIOq3uOufrOuCmCDqt7gg67aI7JmE7KCE7ZWoIOuVjOusuOyXkCDsnbQg6rKA7J2AIOyYpOuemCDquLDslrXrkJjsl4jri6Qu",
            "e1N3b3JkTmFtZX3snYAge0dyYWRlfSDrk7HquInsnZgg6rKA7Jy866GcIOq4sOuhneuQmOyXiOuLpC4g7IiY7LmY66Gc64qUIHtUb3RhbFNjb3JlfeygkOyXkCDrtojqs7ztlojsp4Drp4wsIHtPd25lclR5cGV97JeQ6rKM64qUIOq3uCDsnbTsg4HsnZgg7J2Y66+46rCAIOyeiOyXiOuLpC4ge1BsYWNlTmFtZX3sl5DshJzsnZgge0V2ZW50TmFtZX0g7J207ZuELCDsnbQg6rKA7J2AIOuLqOyInO2VnCDrrLzqsbTsnbQg7JWE64uI6528IO2VnCDsi5zrjIDsnZgg7Z2U7KCB7J20IOuQmOyXiOuLpC4=",
            "e01hdGVyaWFsTmFtZX3roZwg67K866Ck7KeEIHtTd29yZE5hbWV97J2AIOywqOqwgOyatCDruZvsnYQg7ZKI6rOgIOyeiOyXiOuLpC4ge0JsYWRlU2hhcGV9IOqygOyLoOqzvCB7QmFsYW5jZVR5cGV9IOykkeyLrOydgCDsoJzsnpHsnpDsnZgg7J2Y64+E66W8IOuTnOufrOuDiOuLpC4g7J20IOqygOydgCDtm5frgqAge093bmVyVHlwZX3snZgg7IaQ7J2EIOqxsOyzkCB7RW5kaW5nVHlwZX0u",
            "e1N3b3JkTmFtZX3snYAg7ZmU66Ck7ZWY7KeAIOyViuyVmOuLpC4g7ZWY7KeA66eMIHtDcmFmdFF1YWxpdHl9IOygnOyekSDrsKnsi53qs7wge0JsYWRlU2hhcGV9IOuCoOydgCDrtoTrqoXtlZwg6rCc7ISx7J2EIOqwgOyngOqzoCDsnojsl4jri6QuIHtPd25lclR5cGV964qUIOydtCDqsoDsnYQg65Ok6rOgIHtQbGFjZU5hbWV966GcIO2Wpe2WiOqzoCwg6re46rOz7JeQ7IScIHtFdmVudE5hbWV97J2YIOq4sOuhneyXkCDsnbTrpoTsnYQg64Ko6rK864ukLg==",
            "7JmE7ISxIOuLueyLnCB7U3dvcmROYW1lfeydgCDqt7jsoIAg7ZWY64KY7J2YIOqygOydtOyXiOuLpC4g6re465+s64KYIHtQbGFjZU5hbWV97JeQ7IScIOuyjOyWtOynhCB7RXZlbnROYW1lfSDsnbTtm4QsIOyCrOuejOuTpOydgCDsnbQg6rKA7J2EIOuLpOultOqyjCDrtoDrpbTquLAg7Iuc7J6R7ZaI64ukLiB7QmFsYW5jZVR5cGV9IOq3oO2YleqzvCB7TWF0ZXJpYWxOYW1lfeydmCDtnZTsoIHsnYAg7JWE7KeB64+EIOqygOyXkCDrgqjslYQg7J6I64uk6rOgIOyghO2VtOynhOuLpC4=",
            "e1N3b3JkTmFtZX3snYAg7KCc7J6R7J6Q7J2YIOyGkOyXkOyEnCDtg5zslrTrgpwg65KkIOyYpOueq+uPmeyViCDso7zsnbjsnYQg6riw64uk66C464ukLiB7Q3JhZnRRdWFsaXR5fSDrp4jqsJAsIHtCbGFkZVNoYXBlfSDrgqAsIHtCYWxhbmNlVHlwZX0g66y06rKM7KSR7Ius7J2AIOuqqOuRkCDtj4nrspTtlZjsp4Ag7JWK7JWY64ukLiDrp4jsuajrgrQge093bmVyVHlwZX3qsIAg7J20IOqygOydhCDshKDtg53tlojqs6AsIOq3uCDrgZ3snYAge0VuZGluZ1R5cGV9Lg=="
        };

        private readonly string[] ownerTypes =
        {
            Decode("7Jes7ZaJ7J6Q"),
            Decode("66eI7J2EIOyImO2YuOyekA=="),
            Decode("66qw65297ZWcIOq3gOyhsQ=="),
            Decode("65ag64+M7J20IOyLnOyduA=="),
            Decode("7KCK7J2AIOyInOuhgOyekA=="),
            Decode("7Jik656Y65CcIOyImOynkeqwgA==")
        };

        private readonly string[] placeNames =
        {
            Decode("67aB7Kq9IOq0gOusuA=="),
            Decode("67mEIOyYpOuKlCDtla3qtaw="),
            Decode("7J6K7Z6MIOyYiOuwsOuLuQ=="),
            Decode("7JmV64+EIOyZuOqzvSDsi5zsnqU="),
            Decode("7IKw6ri47J2YIOyXrOq0gA=="),
            Decode("6rCV6rCA7J2YIOyekeydgCDrp4jsnYQ=")
        };

        private readonly string[] eventNames =
        {
            Decode("6ri0IOuwpOydmCDtlonroKw="),
            Decode("7IKs65287KeEIOydmOuisOyduOydmCDqt4DtmZg="),
            Decode("7J2066aEIOyXhuuKlCDstpXsoJw="),
            Decode("66eI7KeA66eJIOqyveunpA=="),
            Decode("7KGw7Jqp7ZWcIOyekeuzhA=="),
            Decode("67aI6ri47ZWcIOyGjOusuA==")
        };

        private readonly string[] endingTypes =
        {
            Decode("7J6R7J2AIOyghOyEpOuhnCDrgqjslZjri6Q="),
            Decode("7KO87J247J2YIOuwqSDrsr3sl5Ag6rG466C464uk"),
            Decode("7Ja064qQIOq4sOuhneyepSDsho3snLzroZwg7IKs65287KGM64uk"),
            Decode("64uk7IucIOuMgOyepeqwhOycvOuhnCDrj4zslYTsmZTri6Q="),
            Decode("7J2066aE66eMIOuCqOq4sOqzoCDtlonrsKnsnbQg66yY7Jew7ZW07KGM64uk")
        };

        public SwordStoryResult Generate(ForgedSwordData sword, IReadOnlyList<Vector2> blueprintPoints)
        {
            if (sword == null)
            {
                return new SwordStoryResult();
            }

            SwordStats stats = sword.Stats;
            int totalScore = stats != null ? stats.Power + stats.Durability + stats.Elegance + stats.StoryValue : 0;
            int seed = BuildSeed(sword, blueprintPoints, totalScore);
            int templateIndex = PositiveModulo(seed, templates.Length);

            SwordStoryResult result = new SwordStoryResult();
            result.TemplateIndex = templateIndex;
            result.SwordName = string.IsNullOrWhiteSpace(sword.SwordName) ? "Unnamed Sword" : sword.SwordName;
            result.MaterialName = sword.Material != null ? sword.Material.MaterialName : "unknown material";
            result.BladeShape = PickBladeShape(blueprintPoints);
            result.BalanceType = PickBalanceType(stats);
            result.CraftQuality = PickCraftQuality(stats);
            result.OwnerType = Pick(ownerTypes, seed + 17);
            result.PlaceName = Pick(placeNames, seed + 31);
            result.EventName = Pick(eventNames, seed + 47);
            result.EndingType = Pick(endingTypes, seed + 59);
            result.Grade = PickGrade(totalScore);
            result.TotalScore = totalScore;

            string story = Decode(templates[templateIndex]);
            story = story.Replace("{SwordName}", result.SwordName);
            story = story.Replace("{MaterialName}", result.MaterialName);
            story = story.Replace("{BladeShape}", result.BladeShape);
            story = story.Replace("{BalanceType}", result.BalanceType);
            story = story.Replace("{CraftQuality}", result.CraftQuality);
            story = story.Replace("{OwnerType}", result.OwnerType);
            story = story.Replace("{PlaceName}", result.PlaceName);
            story = story.Replace("{EventName}", result.EventName);
            story = story.Replace("{EndingType}", result.EndingType);
            story = story.Replace("{Grade}", result.Grade);
            story = story.Replace("{TotalScore}", result.TotalScore.ToString());
            result.StoryText = story;

            return result;
        }

        public SwordStoryResult Generate(SwordRecordDto record)
        {
            if (record == null)
            {
                return new SwordStoryResult();
            }

            MaterialChoice material = new MaterialChoice(record.materialName, 0, 0, 0);
            CommissionData commission = new CommissionData(record.clientName, "", record.intendedUse, 0, 0, 0);
            SwordStats stats = new SwordStats(record.power, record.durability, record.elegance, record.storyValue);
            ForgedSwordData sword = new ForgedSwordData(
                record.swordName,
                record.makerSignature,
                record.colorName,
                commission,
                material,
                stats,
                record.evaluationText);

            List<Vector2> points = new List<Vector2>();
            if (record.blueprintPoints != null)
            {
                for (int i = 0; i < record.blueprintPoints.Count; i++)
                {
                    BlueprintPointDto point = record.blueprintPoints[i];
                    points.Add(new Vector2(point.x, point.y));
                }
            }

            return Generate(sword, points);
        }

        private static string Decode(string base64)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
        }

        private static int BuildSeed(ForgedSwordData sword, IReadOnlyList<Vector2> blueprintPoints, int totalScore)
        {
            unchecked
            {
                int seed = 17;
                seed = seed * 31 + (sword.SwordName ?? "").GetHashCode();
                seed = seed * 31 + (sword.Material != null ? sword.Material.MaterialName.GetHashCode() : 0);
                seed = seed * 31 + totalScore;
                seed = seed * 31 + (blueprintPoints != null ? blueprintPoints.Count : 0);
                return seed;
            }
        }

        private static string Pick(string[] values, int seed)
        {
            return values[PositiveModulo(seed, values.Length)];
        }

        private static int PositiveModulo(int value, int length)
        {
            if (length <= 0)
            {
                return 0;
            }

            int result = value % length;
            return result < 0 ? result + length : result;
        }

        private static string PickBladeShape(IReadOnlyList<Vector2> blueprintPoints)
        {
            int count = blueprintPoints != null ? blueprintPoints.Count : 0;
            if (count <= 4)
            {
                return Decode("6rOn6rKMIOu7l+ydgA==");
            }

            if (count <= 10)
            {
                return Decode("6rCA64qY6rOgIOq4tA==");
            }

            if (count <= 18)
            {
                return Decode("67mE64yA7Lmt7J2Y");
            }

            return Decode("64Kv7ISgIOqzoeyEoOydhCDqsIDsp4Q=");
        }

        private static string PickBalanceType(SwordStats stats)
        {
            if (stats == null)
            {
                return Decode("67aI7JWI7KCV7ZWc");
            }

            if (stats.Power > stats.Elegance + 4)
            {
                return Decode("64ST6rOgIOusteynge2VnA==");
            }

            if (stats.Elegance > stats.Power + 4)
            {
                return Decode("7ISs7IS47ZWc");
            }

            if (Mathf.Abs(stats.Power - stats.Elegance) <= 2)
            {
                return Decode("6reg7ZiVIOyeoe2ejA==");
            }

            return Decode("67aI7JWI7KCV7ZWc");
        }

        private static string PickCraftQuality(SwordStats stats)
        {
            if (stats == null)
            {
                return Decode("6rGw7Lmc");
            }

            int average = (stats.Power + stats.Durability + stats.Elegance) / 3;
            if (average >= 20)
            {
                return Decode("7KCV7KCc65Cc");
            }

            if (average >= 14)
            {
                return Decode("7Yis67CV7ZWc");
            }

            return Decode("6rGw7Lmc");
        }

        private static string PickGrade(int totalScore)
        {
            if (totalScore >= 75)
            {
                return Decode("66qF7J6R");
            }

            if (totalScore >= 55)
            {
                return Decode("7IiY7J6R");
            }

            if (totalScore >= 35)
            {
                return Decode("6riw66yY7ZWcIOyeke2SiA==");
            }

            return Decode("7Iq17J6R");
        }
    }

    public class SwordStoryResult
    {
        public int TemplateIndex;
        public string StoryText;
        public string SwordName;
        public string MaterialName;
        public string BladeShape;
        public string BalanceType;
        public string CraftQuality;
        public string OwnerType;
        public string PlaceName;
        public string EventName;
        public string EndingType;
        public string Grade;
        public int TotalScore;
    }
}
