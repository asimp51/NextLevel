using GRC.MRM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ManagementReviewAgendas
{
    public class CreateOrEditManagementReviewAgendaViewModel
    {
       public CreateOrEditManagementReviewAgendaDto ManagementReviewAgenda { get; set; }

	   
       
	   public bool IsEditMode => ManagementReviewAgenda.Id.HasValue;
    }
}