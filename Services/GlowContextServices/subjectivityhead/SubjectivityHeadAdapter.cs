
using GlowCoreAPI.Models;

using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.SubjectivityHead
{
    public class SubjectivityHeadAdapter : Adapter<SubjectivityHeadDto, SubjectivityHeadEntity>
    {
        public override SubjectivityHeadDto Convert(SubjectivityHeadEntity entity)
        {
            return new SubjectivityHeadDto
            {
                id = entity.SubjectivityHeadId,
                createdBy = entity.CreatedBy,
                createdById = entity.CreatedById,
                rejectionNote = entity.RejectionNote,
                createdDate = entity.CreatedDate,
                onboardingResultId = entity.OnboardingResultId,
                updateDate = entity.UpdateDate,
                updatedBy = entity.UpdatedBy,
                updatedById = entity.UpdatedById,
            };
        }

        public override SubjectivityHeadEntity Convert(SubjectivityHeadDto dto)
        {
            return new SubjectivityHeadEntity
            {
                SubjectivityHeadId = dto.id,
                CreatedBy = dto.createdBy,
                CreatedById = dto.createdById,
                CreatedDate = dto.createdDate,
                OnboardingResultId = dto.onboardingResultId,
                RejectionNote = dto.rejectionNote,
                UpdateDate = dto.updateDate,
                UpdatedBy = dto.updatedBy,
                UpdatedById = dto.updatedById,
            };
        }
    }
}
