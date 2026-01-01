using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.BCM.Dtos
{
    public class BIProcessGroupDto
    {
        public long? OrganizationUnitId { get; set; }
        public virtual string DepartmentName { get; set; }
        public List<CreateOrEditBIProcessDto> Processes { get; set; }

    }
    public class UpStreamDependencyMatrix
    {
        public int ProcessId { get; set; }
        public string ProcessTitle { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DependencyLevel { get; set; }
        public string DependencyLevelName { get; set; }
        public string Type { get; set; }
        public int? HighestUpLevel { get; set; }
    }
    public class DownStreamDependencyMatrix
    {
        public int ProcessId { get; set; }
        public string ProcessTitle { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DependencyLevel { get; set; }
        public string DependencyLevelName { get; set; }
        public string Type { get; set; }
        public int? HighestDownLevel { get; set; }
        
    }
    public class ExternalDependencyMatrix
    {
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public string ServiceName { get; set; }
        public int DependencyLevel { get; set; }       
        public string Type { get; set; }
        public int? check { get; set; }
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
    public class DynamicFormRoot
    {
        public List<DynamicPanelDto> Panels { get; set; }
    }
    public class DynamicPanelDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public bool Collapsed { get; set; }
        public List<DynamicInputDto> Inputs { get; set; }
    }
    public class DynamicInputDto
    {
        public string Id { get; set; }
        public string Type { get; set; }     // text, textarea, number, date, color, checkbox, radio, range
        public string Label { get; set; }
        public string Value { get; set; }    // For normal inputs (text, textarea, etc.)

        // Checkbox / Radio options
        public List<DynamicOptionDto> Options { get; set; }

        // For Radio type
        public string SelectedValue { get; set; }
    }
    public class DynamicOptionDto
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public bool Checked { get; set; }   // Only for checkbox; ignore for radio
        
    }
    public class RootDto
    {
        [JsonProperty("People")]
        public PeopleDto People { get; set; }
    }
    public class PeopleDto
    {
        [JsonProperty("subcategories")]
        public List<SubcategoryDto> Subcategories { get; set; }
    }
    public class SubcategoryDto
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("normalBusiness")]
        public string NormalBusiness { get; set; }

        [JsonProperty("criticalities")]
        public List<string> Criticalities { get; set; }

        [JsonProperty("customColumns")]
        public Dictionary<string, string> CustomColumns { get; set; }
    }
    /// check resource json
    public class DynamicSection
    {
        [JsonProperty("subcategories")]
        public List<DynamicSubCategory> Subcategories { get; set; }
    }

    public class DynamicSubCategory
    {
        public string Name { get; set; }
        public string NormalBusiness { get; set; }
        public List<string> Criticalities { get; set; }
        public Dictionary<string, string> CustomColumns { get; set; }
    }

    public class DynamicSectionTable
    {
        public string SectionName { get; set; }
        public List<string> Headers { get; set; }
        public List<Dictionary<string, object>> Rows { get; set; }
    }


}
