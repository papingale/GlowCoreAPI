
using GlowCoreAPI.Domain;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Models;

namespace GlowCoreAPI.Services.Subjectivity
{
    public class SubjectivityAdapter : Adapter<SubjectivityDto, SubjectivityEntity>
    {
        public override SubjectivityDto Convert(SubjectivityEntity entity)
        {
            return new SubjectivityDto
            {
                id = entity.SubjectivityId,
                createdBy = entity.CreatedBy,
                createdById = entity.CreatedById,
                description = entity.Description,
                createdDate = entity.CreatedDate,
                dueDate = entity.DueDate,
                extendedDueDate = entity.ExtendedDueDate,
                status = entity.Status,
                subjectivityType = entity.SubjectivityType,
                updateDate = entity.UpdateDate,
                updatedBy = entity.UpdatedBy,
                updatedById = entity.UpdatedById,
                external = entity.External,
                conductRisk = entity.ConductRisk,
                condition = entity.Condition,
                subjectivityHeadId = entity.SubjectivityHeadId,
                published = entity.Published,
                dynamicsRecordId = entity.DynamicsRecordId,
                dynamicsSync = entity.DynamicsSync,
                recordLink = entity.RecordLink,
                sharepointFolderPath = entity.SharepointFolderPath,
                inLifeEventId = entity.InLifeEventId,
                isActive = entity.IsActive,
            };
        }

        public override SubjectivityEntity Convert(SubjectivityDto dto)
        {
            return new SubjectivityEntity
            {
                SubjectivityId = dto.id,
                CreatedBy = dto.createdBy,
                CreatedById = dto.createdById,
                CreatedDate = dto.createdDate,
                Description = dto.description,
                DueDate = dto.dueDate,
                ExtendedDueDate = dto.extendedDueDate,
                Status = dto.status,
                SubjectivityType = dto.subjectivityType,
                UpdateDate = dto.updateDate,
                UpdatedBy = dto.updatedBy,
                UpdatedById = dto.updatedById,
                External = dto.external,
                ConductRisk = dto.conductRisk,
                Condition = dto.condition,
                SubjectivityHeadId = dto.subjectivityHeadId,
                Published = dto.published,
                DynamicsRecordId = dto.dynamicsRecordId,
                DynamicsSync = dto.dynamicsSync,
                RecordLink = dto.recordLink,
                SharepointFolderPath = dto.sharepointFolderPath,
                InLifeEventId = dto.inLifeEventId,
                IsActive = dto.isActive,
            };
        }
    }
}
