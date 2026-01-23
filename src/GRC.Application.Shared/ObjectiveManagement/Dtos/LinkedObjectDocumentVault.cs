using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.ObjectiveManagement.Dtos
{
    public class LinkedObjectDocumentVault
    {
        public List<ObjectiveDto> Linkedobjective { get; set; } = new List<ObjectiveDto>();
        public List<DocumentVault> DocumentVaults { get; set; } = new List<DocumentVault>();
    }
}
