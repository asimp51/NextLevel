using System;

namespace GRC.SalesVisitManager.Dtos
{
    public class PendingActionItemDto
    {
        public int SalesVisitId { get; set; }
        public int ActionIndex { get; set; }
        public int ActionType { get; set; }
        public int ActionCategory { get; set; }
        public string Description { get; set; }
        public string DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public string CompanyName { get; set; }
        public int? SalesCompanyId { get; set; }
        public DateTime? VisitDate { get; set; }
        public string Status { get; set; }
    }

    public class MarkActionCompletedInput
    {
        public int SalesVisitId { get; set; }
        public int ActionIndex { get; set; }
    }

    public class FollowUpSuggestionDto
    {
        public int SalesCompanyId { get; set; }
        public string CompanyName { get; set; }
        public string FollowUpDate { get; set; }
        public int ActionCategory { get; set; }
        public string Description { get; set; }
    }
}
