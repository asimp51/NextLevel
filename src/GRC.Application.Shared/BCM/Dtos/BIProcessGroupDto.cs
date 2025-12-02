using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.BCM.Dtos
{
    public class BIProcessGroupDto
    {
        public long? OrganizationUnitId { get; set; }
        public List<CreateOrEditBIProcessDto> Processes { get; set; }

    }
    public class DependencyMatrix
    {
        public int ProcessId { get; set; }
        public string ProcessTitle { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DependencyLevel { get; set; }
        public string DependencyLevelName { get; set; }
        public string Type { get; set; }
    }
    // Root of People JSON
    public class PeopleJsonRoot
    {
        public PeopleData People { get; set; }
    }

    // People object
    public class PeopleData
    {
        public List<PeopleSubcategory> Subcategories { get; set; }
        public List<PeopleCustomColumnHeader> CustomColumnHeaders { get; set; }
    }

    // Each subcategory inside People
    public class PeopleSubcategory
    {
        public string Name { get; set; }
        public string NormalBusiness { get; set; }
        public List<string> Criticalities { get; set; }
        public Dictionary<string, string> CustomColumns { get; set; }
    }

    // Each custom column header
    public class PeopleCustomColumnHeader
    {
        public string Name { get; set; }
        public int Index { get; set; }
        public long Id { get; set; }
    }

}
