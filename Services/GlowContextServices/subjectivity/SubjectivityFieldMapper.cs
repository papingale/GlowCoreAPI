using GlowCoreJsonQuery.Helper;
using System.Collections.Generic;
using GlowCoreAPI.Models;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.Subjectivity
{
    public class SubjectivityFieldMapper : FieldMapper<SubjectivityDto, SubjectivityEntity>
    {
        public SubjectivityFieldMapper()
        {
            Dictionary<string, string> fieldMappings = new Dictionary<string, string>()
            {
                {"id","SubjectivityId"},
                {"description","Description"},
                {"dueDate","DueDate"},
                {"extendedDueDate","ExtendedDueDate"},
                {"status","Status"},
                {"subjectivityType","SubjectivityType"},
                {"createdDate","CreatedDate"},
                {"createdBy","CreatedBy"},
                {"updateDate","UpdateDate"},
                {"updatedBy","UpdatedBy"},
                {"updatedById","UpdatedById"},
                {"createdById","CreatedById"},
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
