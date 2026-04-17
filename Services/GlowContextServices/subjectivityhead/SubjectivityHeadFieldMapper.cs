using GlowCoreJsonQuery.Helper;
using System.Collections.Generic;
using GlowCoreAPI.Models;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.SubjectivityHead
{
    public class SubjectivityHeadFieldMapper : FieldMapper<SubjectivityHeadDto, SubjectivityHeadEntity>
    {
        public SubjectivityHeadFieldMapper()
        {
            Dictionary<string, string> fieldMappings = new Dictionary<string, string>()
            {
                {"id","SubjectivityHeadId"},
                {"rejectionNote","RejectionNote"},
                {"onboardingResultId","OnboardingResultId"},
                {"createdDate","CreatedDate"},
                {"createdBy","CreatedBy"},
                {"updateDate","UpdateDate"},
                {"updatedBy","UpdatedBy"},
                {"updatedById","UpdatedById"},
                {"createdById","CreatedById"},
            };
            RegisterFieldMapping(fieldMappings);
        }
    }
}
