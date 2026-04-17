
using GlowCoreAPI.Models;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.SubjectivityHistoryView
{
    public class SubjectivityHistoryViewAdapter : Adapter<SubjectivityHistoryViewDto, SubjectivityHistoryViewEntity>
    {
        public override SubjectivityHistoryViewDto Convert(SubjectivityHistoryViewEntity entity)
        {
            return new SubjectivityHistoryViewDto
            {
                createdBy = entity.CreatedBy,
                createdDate = entity.CreatedDate,
                createdById = entity.CreatedById,
                details = entity.Details,
                linkedId = entity.LinkedId,
                operation = entity.Operation,
                subjectivityId = entity.SubjectivityId, 
                origin = entity.Origin,
                updateDate = entity.UpdateDate,
                updatedBy = entity.UpdatedBy,
                updatedById = entity.UpdatedById,
            };
        }

        public override SubjectivityHistoryViewEntity Convert(SubjectivityHistoryViewDto dto)
        {
            return new SubjectivityHistoryViewEntity
            {
                CreatedBy = dto.createdBy,
                CreatedById = dto.createdById,
                CreatedDate = dto.createdDate,
                Details = dto.details,
                LinkedId = dto.linkedId,
                Operation = dto.operation,
                Origin = dto.origin,
                SubjectivityId = dto.subjectivityId,
                UpdateDate = dto.updateDate,
                UpdatedBy = dto.updatedBy,
                UpdatedById = dto.updatedById,
            };
        }
    }
}