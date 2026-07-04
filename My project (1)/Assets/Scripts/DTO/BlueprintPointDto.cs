using System;

namespace BlacksmithStory.DTO
{
    [Serializable]
    public class BlueprintPointDto
    {
        public float x;
        public float y;

        public BlueprintPointDto(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }
}
