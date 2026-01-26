using GRC.WorkManagement.Dtos;

namespace GRC.MOC.Dtos
{
    public class SendMOCForApprovalInput
    {
        public int ManagementOfChangeId { get; set; }

        public string ApprovalTitle { get; set; }

        public WorkflowDefinitionDto WorkflowDefinition { get; set; }
    }
}
