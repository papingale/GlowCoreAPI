
using GlowCoreAPI.Models;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.SubjectivityHistory
{
    public class SubjectivityHistoryAdapter : Adapter<SubjectivityHistoryDto, SubjectivityHistoryEntity>
    {
        public override SubjectivityHistoryDto Convert(SubjectivityHistoryEntity entity)
        {
            return new SubjectivityHistoryDto
            {
                id = entity.SubjectivityHistoryId,
                subjectivityId = entity.SubjectivityId,
                createdBy = entity.CreatedBy,
                createdById = entity.CreatedById,
                description = entity.Description,
                createdDate = entity.CreatedDate,
                dueDate = entity.DueDate,
                extendedDueDate = entity.ExtendedDueDate,
                status = entity.Status,
                SubjectivityType = entity.SubjectivityType,
                updateDate = entity.UpdateDate,
                updatedBy = entity.UpdatedBy,
                updatedById = entity.UpdatedById,
                operation = entity.Operation,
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

        public override SubjectivityHistoryEntity Convert(SubjectivityHistoryDto dto)
        {
            return new SubjectivityHistoryEntity
            {
                SubjectivityHistoryId = dto.id,
                CreatedBy = dto.createdBy,
                CreatedById = dto.createdById,
                CreatedDate = dto.createdDate,
                Description = dto.description,
                DueDate = dto.dueDate,
                ExtendedDueDate = dto.extendedDueDate,
                Status = dto.status,
                SubjectivityType = dto.SubjectivityType,
                UpdateDate = dto.updateDate,
                UpdatedBy = dto.updatedBy,
                UpdatedById = dto.updatedById,
                Operation = dto.operation,
                SubjectivityId = dto.subjectivityId,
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
