using GlowCoreJsonQuery.Helper;
using System.Collections.Generic;
using GlowCoreAPI.Models;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.SubjectivityView
{
    public class SubjectivityViewFieldMapper : FieldMapper<SubjectivityViewDto, SubjectivityViewEntity>
    {
        public SubjectivityViewFieldMapper()
        {
            Dictionary<string, string> fieldMappings = new Dictionary<string, string>()
            {
                {"id","SubjectivityHeadId"},
                {"subjectivityId","SubjectivityId"},
                {"bupaCode","BupaCode"},
                {"description","Description"},
                {"dueDate","DueDate"},
                {"extendedDueDate","ExtendedDueDate"},
                {"subjectivityStatus","SubjectivityStatus"},
                {"subjectivityType","SubjectivityType"},
                {"step", "Step"},
                {"createdDate","CreatedDate"},
                {"createdBy","CreatedBy"},
                {"updateDate","UpdateDate"},
                {"updatedBy","UpdatedBy"},
                {"updatedById","UpdatedById"},
                {"createdById","CreatedById"},
                {"external","External"},
                {"conductRisk","ConductRisk"},
                {"attachmentCount","AttachmentCount"},
                {"commentCount","CommentCount"},
                {"taskCount","TaskCount"},
                {"noteCount","NoteCount"},
                {"onboardingResultId","OnboardingResultId"},
                {"onboardingId","OnboardingId"},
                {"condition","Condition"},
                {"onboardingResultStatus","OnboardingResultStatus"},
                {"published","Published"},
                {"assigneeName","AssigneeName"},
                {"assigneeId","AssigneeId"},
                {"agentDisplayName","AgentDisplayName"},
                {"abmNotified","AbmNotified"},
                {"mgaNotified","MgaNotified"},
                {"obcNotified","ObcNotified"},
                {"notificationBatchHistoryId","NotificationBatchHistoryId"},
                {"onboardingState","OnboardingState"},
                {"dynamicsRecordId","DynamicsRecordId"},
                {"agentId","AgentId"},
                {"dynamicsSync" , "DynamicsSync"},
                {"agentState","AgentState"},
                {"subjectivityApprovalStates","SubjectivityApprovalStates" },
                {"approvalCount","ApprovalCount" },
                {"recordLink", "RecordLink"},
                {"sharepointFolderPath", "SharepointFolderPath"},
                {"inLifeEventId","InLifeEventId"},
                {"tenantGuid","TenantGuid"},
            };
            RegisterFieldMapping(fieldMappings);
        }
    }
}