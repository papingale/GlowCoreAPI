using GlowCoreJsonQuery.Helper;
using System.Collections.Generic;
using GlowCoreAPI.Models;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.SubjectivityHistoryView
{
    public class SubjectivityHistoryViewFieldMapper : FieldMapper<SubjectivityHistoryViewDto, SubjectivityHistoryViewEntity>
    {
        public SubjectivityHistoryViewFieldMapper()
        {
            Dictionary<string, string> fieldMappings = new Dictionary<string, string>()
            {
                {"createdBy","CreatedBy"},
                {"createdDate","CreatedDate"},
                {"createdById","CreatedById"},
                {"details","Details"},
                {"linkedId","LinkedId"},
                {"operation","Operation"},
                {"subjectivityId","SubjectivityId"},
                {"origin","Origin"},
                {"updateDate","UpdateDate"},
                {"updatedBy","UpdatedBy"},
                {"updatedById","UpdatedById"},
            };
            RegisterFieldMapping(fieldMappings);
        }
    }
}