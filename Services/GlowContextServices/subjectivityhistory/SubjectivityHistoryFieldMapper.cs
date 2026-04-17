using GlowCoreJsonQuery.Helper;
using System.Collections.Generic;
using GlowCoreAPI.Models;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.SubjectivityHistory
{
    public class SubjectivityHistoryFieldMapper : FieldMapper<SubjectivityHistoryDto, SubjectivityHistoryEntity>
    {
        public SubjectivityHistoryFieldMapper()
        {
            Dictionary<string, string> fieldMappings = new Dictionary<string, string>()
            {
                {"id","SubjectivityHistoryId"},
                {"subjectivityId","SubjectivityId"},
                {"description","Description"},
                {"dueDate","DueDate"},
                {"extendedDueDate","ExtendedDueDate"},
                {"status","Status"},
                {"SubjectivityType","SubjectivityType"},
                {"createdDate","CreatedDate"},
                {"createdBy","CreatedBy"},
                {"updateDate","UpdateDate"},
                {"updatedBy","UpdatedBy"},
                {"updatedById","UpdatedById"},
                {"createdById","CreatedById"},
                {"operation","Operation"},
                {"external","External"},
                {"conductRisk","ConductRisk"},
                {"condition","Condition"},
                {"subjectivityHeadId","SubjectivityHeadId"},
                {"published","Published"},
                {"dynamicsRecordId","DynamicsRecordId"},
                {"dynamicsSync" , "DynamicsSync"},
                {"recordLink", "RecordLink"},
                {"sharepointFolderPath", "SharepointFolderPath"},
                {"inLifeEventId","InLifeEventId"},
                {"isActive","IsActive"},
            };
            RegisterFieldMapping(fieldMappings);
        }
    }
}
