using System;
using System.Collections.Generic;

namespace BlacksmithStory.DTO
{
    [Serializable]
    public class SwordRecordListDto
    {
        public List<SwordRecordDto> records = new List<SwordRecordDto>();
    }
}
