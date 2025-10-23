using System;

namespace GRC.WorkManagement.Dtos
{
    /// <summary>
    /// DTO for updating limited fields from ViewProjectFileModal
    /// Only contains editable fields to reduce data transfer
    /// </summary>
    public class UpdateViewModalDataInput
    {
        public int Id { get; set; }

        // Editable fields in view modal
        public string Notes { get; set; }
        public string Version { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
