
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class ChecklistQuestionDto : AuditedEntityDto , IEquatable<ChecklistQuestionDto>
    {
		public int ChecklistSubClauseId { get; set; }

		public string Question { get; set; }
        public bool IsClauseQuestion { get; set; }

        public int Count { get; set; }

        public List<ChecklistQuestionOrganizationProcessDto> ChecklistQuestionOrganizationProcesses { get; set; }
        public bool Equals(ChecklistQuestionDto other)
        {
            if (Question == other.Question && ChecklistSubClauseId == other.ChecklistSubClauseId)
                return true;

            return false;
        }

        public override int GetHashCode()
        {
            int hashFirstName = Question == null ? 0 : Question.GetHashCode();
            int hashLastName = ChecklistSubClauseId == null ? 0 : ChecklistSubClauseId.GetHashCode();

            return hashFirstName ^ hashLastName;
        }
    }
}