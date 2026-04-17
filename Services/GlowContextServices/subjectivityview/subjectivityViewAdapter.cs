
using GlowCoreAPI.Models;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.SubjectivityView
{
    public class SubjectivityViewAdapter : Adapter<SubjectivityViewDto, SubjectivityViewEntity>
    {
        public override SubjectivityViewDto Convert(SubjectivityViewEntity entity)
        {
            return new SubjectivityViewDto
            {
                id = entity.SubjectivityHeadId,
                subjectivityId = entity.SubjectivityId,
                bupaCode = entity.BupaCode,
                createdBy = entity.CreatedBy,
                createdById = entity.CreatedById,
                description = entity.Description,
                createdDate = entity.CreatedDate,
                dueDate = entity.DueDate,
                extendedDueDate = entity.ExtendedDueDate,
                subjectivityStatus = entity.SubjectivityStatus,
                subjectivityType = entity.SubjectivityType,
                step = entity.Step,
                updateDate = entity.UpdateDate,
                updatedBy = entity.UpdatedBy,
                updatedById = entity.UpdatedById,
                external = entity.External,
                attachmentCount = entity.AttachmentCount,
                commentCount = entity.CommentCount,
                taskCount = entity.TaskCount,
                noteCount = entity.NoteCount,
                conductRisk = entity.ConductRisk,
                onboardingResultId = entity.OnboardingResultId,
                onboardingId = entity.OnboardingId,
                condition = entity.Condition,
                onboardingResultStatus = entity.OnboardingResultStatus,
                published = entity.Published,
                assigneeName = entity.AssigneeName,
                assigneeId = entity.AssigneeId,
                agentDisplayName = entity.AgentDisplayName,
                abmNotified = entity.AbmNotified,
                mgaNotified = entity.MgaNotified,
                obcNotified = entity.ObcNotified,
                notificationBatchHistoryId = entity.NotificationBatchHistoryId,
                onboardingState = entity.OnboardingState,
                dynamicsRecordId = entity.DynamicsRecordId,
                agentId = entity.AgentId,
                agentState = entity.AgentState,
                dynamicsSync = entity.DynamicsSync,
                subjectivityApprovalStates = entity.SubjectivityApprovalStates,
                approvalCount = entity.ApprovalCount,
                recordLink = entity.RecordLink,
                sharepointFolderPath = entity.SharepointFolderPath,
                inLifeEventId = entity.InLifeEventId,
                tenantGuid = entity.TenantGuid,
            };
        }

        public override SubjectivityViewEntity Convert(SubjectivityViewDto dto)
        {
            return new SubjectivityViewEntity
            {
                BupaCode = dto.bupaCode,
                SubjectivityHeadId = dto.id,
                SubjectivityId = dto.subjectivityId,
                CreatedBy = dto.createdBy,
                CreatedById = dto.createdById,
                CreatedDate = dto.createdDate,
                Description = dto.description,
                DueDate = dto.dueDate,
                ExtendedDueDate = dto.extendedDueDate,
                SubjectivityStatus = dto.subjectivityStatus,
                SubjectivityType = dto.subjectivityType,
                Step = dto.step,
                UpdateDate = dto.updateDate,
                UpdatedBy = dto.updatedBy,
                UpdatedById = dto.updatedById,
                External = dto.external,
                AttachmentCount = dto.attachmentCount,
                CommentCount = dto.commentCount,
                TaskCount = dto.taskCount,
                NoteCount = dto.noteCount,
                ConductRisk = dto.conductRisk,
                OnboardingResultId = dto.onboardingResultId,
                OnboardingId = dto.onboardingId,
                Condition = dto.condition,
                OnboardingResultStatus = dto.onboardingResultStatus,
                Published = dto.published,
                AgentDisplayName = dto.agentDisplayName,
                AssigneeId = dto.assigneeId,
                AssigneeName = dto.assigneeName,
                ObcNotified = dto.obcNotified,
                MgaNotified = dto.mgaNotified,
                AbmNotified = dto.abmNotified,
                NotificationBatchHistoryId = dto.notificationBatchHistoryId,
                OnboardingState = dto.onboardingState,
                DynamicsRecordId = dto.dynamicsRecordId,
                AgentId = dto.agentId,
                AgentState = dto.agentState,
                DynamicsSync = dto.dynamicsSync,
                SubjectivityApprovalStates = dto.subjectivityApprovalStates,
                ApprovalCount = dto.approvalCount,
                RecordLink = dto.recordLink,
                SharepointFolderPath = dto.sharepointFolderPath,
                InLifeEventId = dto.inLifeEventId,
                TenantGuid = dto.tenantGuid,
            };
        }
    }
}
