using GRC.DocumentControl.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using Abp.Organizations;
using GRC.Authorization.Users;
using GRC.DocumentControl;

namespace GRC.Web.Areas.App.Models.DocumentManagements
{
    public class CreateOrEditDocumentManagementViewModel
    {
       public CreateOrEditDocumentManagementDto DocumentManagement { get; set; }

        public List<OrganizationUnit> Department { get; set; }
        public List<DocumentCategory> DocumentCategory { get; set; }

        public List<DocumentType> DocumentType { get; set; }

        public List<User> User { get; set; }



        public List<long> MemberedReviewer { get; set; }


        public List<long> MemberedViewer { get; set; }

        public List<long> MemberedEditor { get; set; }
        public bool IsEditMode => DocumentManagement.Id.HasValue;
    }
}