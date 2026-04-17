
using GlowCoreAPI.Domain.Interfaces;

public class SubjectivityHistoryDto : IBusinessObject<int>
{
    // ✅ Required by IBusinessObject<TKey>
    public int Key
    {
        get => id;
        set => id = value;
    }

    // ✅ Existing API-facing property
    public int id { get; set; }

    public int? subjectivityId { get; set; }
    public string description { get; set; }
    public DateTime? dueDate { get; set; }
    public int? extendedDueDate { get; set; }
    public string status { get; set; }
    public string SubjectivityType { get; set; }
    public DateTime? createdDate { get; set; }
    public string createdBy { get; set; }
    public DateTime? updateDate { get; set; }
    public string updatedBy { get; set; }
    public string updatedById { get; set; }
    public string createdById { get; set; }
    public string operation { get; set; }
    public int? external { get; set; }
    public int? conductRisk { get; set; }
    public int? condition { get; set; }
    public int? subjectivityHeadId { get; set; }
    public int? published { get; set; }
    public string dynamicsRecordId { get; set; }
    public string dynamicsSync { get; set; }
    public string recordLink { get; set; }
    public string sharepointFolderPath { get; set; }
    public int? inLifeEventId { get; set; }
    public int? isActive { get; set; }
}

