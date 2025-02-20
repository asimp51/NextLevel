using DevExpress.XtraPrinting;
using DevExpress.XtraReports.Web.WebDocumentViewer.DataContracts;
using DevExpress.XtraReports.Web.WebDocumentViewer;
using MailKit.Security;
using System.IO;
using System;
using Abp.Domain.Repositories;
using GRC.MRM;
using Abp.Dependency;
using Abp.BackgroundJobs;
using Abp.ObjectMapping;
using GRC.MRM.Dtos;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Abp.Runtime.Session;
using GRC.Authorization.Users.Importing;
using GRC.Authorization.Users.Dto;
using System.Linq;
using NPOI.HPSF;

namespace GRC.Web.Areas.App
{
    public class CustomDocumentOperationService : DocumentOperationService, ITransientDependency
    {
        private readonly IRepository<ManagementReview> _managementReviewRepository;
        protected readonly IBackgroundJobManager BackgroundJobManager;
        public IObjectMapper ObjectMapper { get; set; }
        private readonly IAbpSession _session;

        public CustomDocumentOperationService(IAbpSession session,IRepository<ManagementReview> managementReviewRepository, IBackgroundJobManager backgroundJobManager)
        {
            _managementReviewRepository = managementReviewRepository;
            BackgroundJobManager = backgroundJobManager;
            _session = session;
        }

        public override bool CanPerformOperation(DocumentOperationRequest request)
        {
            return true;
        }

        public override async Task<DocumentOperationResponse> PerformOperationAsync(DocumentOperationRequest request,
            PrintingSystemBase initialPrintingSystem,
            PrintingSystemBase printingSystemWithEditingFields)
        {
            SearchResult data = JsonConvert.DeserializeObject<SearchResult>(request.CustomData);
           
            if (data.Type == "Notification")
            {
                var MRM = await _managementReviewRepository.FirstOrDefaultAsync(data.Id);
                MRM.IsNotify = true;
                if(MRM.Status!=3)
                MRM.Status = 2;
                MRM.NotificationDate = DateTime.Now;
                await _managementReviewRepository.UpdateAsync(MRM);
                System.Net.Mail.Attachment attachedDoc;
                byte[] attachmentData ;
                string fileName ;
                string mimeType ;
                using (var stream = new MemoryStream())
                {
                    //System.Net.Mail.MailMessage mMessage =
                    //    printingSystemWithEditingFields.ExportToMail(request.CustomData,
                    //    "john.doe@test.com",
                    //    "John Doe");

                    // Create a new attachment and add the PDF document.
                    printingSystemWithEditingFields.ExportToPdf(stream);
                    stream.Seek(0, System.IO.SeekOrigin.Begin);
                    //attachedDoc =
                    //    new System.Net.Mail.Attachment(stream, "MeetingNotification.pdf", "application/pdf");
                     attachmentData = stream.ToArray();
                     fileName = "MeetingNotification.pdf";
                     mimeType = "application/pdf";
                  }


                try
                {
                    await BackgroundJobManager.EnqueueAsync<MeetingNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
                    {
                        TenantId = _session.TenantId,
                        UserIds = data.UserIds.ToList(),
                        Id = data.Id,
                        attachmentData = attachmentData,
                        fileName= fileName,
                        mimeType= mimeType,
                        Type = data.Type,
                        Body = data.Body,
                        UserId = _session.UserId,
                        ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(MRM)
                    });
                    return new DocumentOperationResponse
                    {
                        Succeeded = true,
                        Message = "Mail was sent successfully",
                        DocumentId = printingSystemWithEditingFields.Document.Name
                    };
                }
                catch (Exception ex)
                {
                    return new DocumentOperationResponse
                    {
                        Message = ex.Message,
                        Succeeded = false,
                    };
                }
            }
            else if(data.Type == "Minutes")
            {
                
                    var MRM = await _managementReviewRepository.FirstOrDefaultAsync(data.Id);
                    MRM.IsCompleted = true;
                    MRM.Status = 3;
                    MRM.CompletedDate = DateTime.Now;
                    await _managementReviewRepository.UpdateAsync(MRM);
                    System.Net.Mail.Attachment attachedDoc;
                    byte[] attachmentData;
                    string fileName;
                    string mimeType;
                    using (var stream = new MemoryStream())
                    {
                        //System.Net.Mail.MailMessage mMessage =
                        //    printingSystemWithEditingFields.ExportToMail(request.CustomData,
                        //    "john.doe@test.com",
                        //    "John Doe");

                        // Create a new attachment and add the PDF document.
                        printingSystemWithEditingFields.ExportToPdf(stream);
                        stream.Seek(0, System.IO.SeekOrigin.Begin);
                        //attachedDoc =
                        //    new System.Net.Mail.Attachment(stream, "MeetingNotification.pdf", "application/pdf");
                        attachmentData = stream.ToArray();
                        fileName = "MeetingMinutes.pdf";
                        mimeType = "application/pdf";
                    }


                    try
                    {
                        await BackgroundJobManager.EnqueueAsync<MeetingNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
                        {
                            TenantId = _session.TenantId,
                            UserIds = data.UserIds.ToList(),
                            Id = data.Id,
                            attachmentData = attachmentData,
                            fileName = fileName,
                            mimeType = mimeType,
                            Body = data.Body,
                            Type = data.Type,
                            UserId = _session.UserId,
                            ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(MRM)
                        });
                        return new DocumentOperationResponse
                        {
                            Succeeded = true,
                            Message = "Mail was sent successfully",
                            DocumentId = printingSystemWithEditingFields.Document.Name
                        };
                    }
                    catch (Exception ex)
                    {
                        return new DocumentOperationResponse
                        {
                            Message = ex.Message,
                            Succeeded = false,
                        };
                    }
                }
            else if(data.Type == "TaskReport")
            {

                System.Net.Mail.Attachment attachedDoc;
                byte[] attachmentData;
                string fileName;
                string mimeType;
                using (var stream = new MemoryStream())
                {
                    //System.Net.Mail.MailMessage mMessage =
                    //    printingSystemWithEditingFields.ExportToMail(request.CustomData,
                    //    "john.doe@test.com",
                    //    "John Doe");

                    // Create a new attachment and add the PDF document.
                    printingSystemWithEditingFields.ExportToPdf(stream);
                    stream.Seek(0, System.IO.SeekOrigin.Begin);
                    //attachedDoc =
                    //    new System.Net.Mail.Attachment(stream, "MeetingNotification.pdf", "application/pdf");
                    attachmentData = stream.ToArray();
                    fileName = "TaskReport.pdf";
                    mimeType = "application/pdf";
                }
                try
                {
                    await BackgroundJobManager.EnqueueAsync<MeetingNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
                    {
                        TenantId = _session.TenantId,
                        UserIds = data.UserIds.ToList(),
                        Id = data.Id,
                        attachmentData = attachmentData,
                        fileName = fileName,
                        mimeType = mimeType,
                        Body = data.Body,
                        Type = data.Type,
                        UserId = _session.UserId,
                  //      ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(MRM)
                    });
                    return new DocumentOperationResponse
                    {
                        Succeeded = true,
                        Message = "Mail was sent successfully",
                        DocumentId = printingSystemWithEditingFields.Document.Name
                    };
                }
                catch (Exception ex)
                {
                    return new DocumentOperationResponse
                    {
                        Message = ex.Message,
                        Succeeded = false,
                    };
                }
            }
            else if(data.Type== "RiskReport")
            {

                System.Net.Mail.Attachment attachedDoc;
                byte[] attachmentData;
                string fileName;
                string mimeType;
                using (var stream = new MemoryStream())
                {
                    //System.Net.Mail.MailMessage mMessage =
                    //    printingSystemWithEditingFields.ExportToMail(request.CustomData,
                    //    "john.doe@test.com",
                    //    "John Doe");

                    // Create a new attachment and add the PDF document.
                    printingSystemWithEditingFields.ExportToPdf(stream);
                    stream.Seek(0, System.IO.SeekOrigin.Begin);
                    //attachedDoc =
                    //    new System.Net.Mail.Attachment(stream, "MeetingNotification.pdf", "application/pdf");
                    attachmentData = stream.ToArray();
                    fileName = "RiskReport.pdf";
                    mimeType = "application/pdf";
                }
                try
                {
                    await BackgroundJobManager.EnqueueAsync<MeetingNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
                    {
                        TenantId = _session.TenantId,
                        UserIds = data.UserIds.ToList(),
                        Id = data.Id,
                        attachmentData = attachmentData,
                        fileName = fileName,
                        mimeType = mimeType,
                        Body = data.Body,
                        Type = data.Type,
                        UserId = _session.UserId,
                   //     ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(MRM)
                    });
                    return new DocumentOperationResponse
                    {
                        Succeeded = true,
                        Message = "Mail was sent successfully",
                        DocumentId = printingSystemWithEditingFields.Document.Name
                    };
                }
                catch (Exception ex)
                {
                    return new DocumentOperationResponse
                    {
                        Message = ex.Message,
                        Succeeded = false,
                    };
                }
            }
            else if (data.Type == "AuditPlan")
            {

                System.Net.Mail.Attachment attachedDoc;
                byte[] attachmentData;
                string fileName;
                string mimeType;
                using (var stream = new MemoryStream())
                {
                    //System.Net.Mail.MailMessage mMessage =
                    //    printingSystemWithEditingFields.ExportToMail(request.CustomData,
                    //    "john.doe@test.com",
                    //    "John Doe");

                    // Create a new attachment and add the PDF document.
                    printingSystemWithEditingFields.ExportToPdf(stream);
                    stream.Seek(0, System.IO.SeekOrigin.Begin);
                    //attachedDoc =
                    //    new System.Net.Mail.Attachment(stream, "MeetingNotification.pdf", "application/pdf");
                    attachmentData = stream.ToArray();
                    fileName = "AuditPlan.pdf";
                    mimeType = "application/pdf";
                }
                try
                {
                    await BackgroundJobManager.EnqueueAsync<MeetingNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
                    {
                        TenantId = _session.TenantId,
                        UserIds = data.UserIds.ToList(),
                        Id = data.Id,
                        attachmentData = attachmentData,
                        fileName = fileName,
                        mimeType = mimeType,
                        Body = data.Body,
                        Type = data.Type,
                        UserId = _session.UserId,
                   //     ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(MRM)
                    });
                    return new DocumentOperationResponse
                    {
                        Succeeded = true,
                        Message = "Mail was sent successfully",
                        DocumentId = printingSystemWithEditingFields.Document.Name
                    };
                }
                catch (Exception ex)
                {
                    return new DocumentOperationResponse
                    {
                        Message = ex.Message,
                        Succeeded = false,
                    };
                }
            }
            else if (data.Type == "AuditReport")
            {

                System.Net.Mail.Attachment attachedDoc;
                byte[] attachmentData;
                string fileName;
                string mimeType;
                using (var stream = new MemoryStream())
                {
                    //System.Net.Mail.MailMessage mMessage =
                    //    printingSystemWithEditingFields.ExportToMail(request.CustomData,
                    //    "john.doe@test.com",
                    //    "John Doe");

                    // Create a new attachment and add the PDF document.
                    printingSystemWithEditingFields.ExportToPdf(stream);
                    stream.Seek(0, System.IO.SeekOrigin.Begin);
                    //attachedDoc =
                    //    new System.Net.Mail.Attachment(stream, "MeetingNotification.pdf", "application/pdf");
                    attachmentData = stream.ToArray();
                    fileName = "AuditReport.pdf";
                    mimeType = "application/pdf";
                }
                try
                {
                    await BackgroundJobManager.EnqueueAsync<MeetingNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
                    {
                        TenantId = _session.TenantId,
                        UserIds = data.UserIds.ToList(),
                        Id = data.Id,
                        attachmentData = attachmentData,
                        fileName = fileName,
                        mimeType = mimeType,
                        Body = data.Body,
                        Type = data.Type,
                        UserId = _session.UserId,
                  //      ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(MRM)
                    });
                    return new DocumentOperationResponse
                    {
                        Succeeded = true,
                        Message = "Mail was sent successfully",
                        DocumentId = printingSystemWithEditingFields.Document.Name
                    };
                }
                catch (Exception ex)
                {
                    return new DocumentOperationResponse
                    {
                        Message = ex.Message,
                        Succeeded = false,
                    };
                }
            }
            else if (data.Type == "IncidentReport")
            {

                System.Net.Mail.Attachment attachedDoc;
                byte[] attachmentData;
                string fileName;
                string mimeType;
                using (var stream = new MemoryStream())
                {
                    //System.Net.Mail.MailMessage mMessage =
                    //    printingSystemWithEditingFields.ExportToMail(request.CustomData,
                    //    "john.doe@test.com",
                    //    "John Doe");

                    // Create a new attachment and add the PDF document.
                    printingSystemWithEditingFields.ExportToPdf(stream);
                    stream.Seek(0, System.IO.SeekOrigin.Begin);
                    //attachedDoc =
                    //    new System.Net.Mail.Attachment(stream, "MeetingNotification.pdf", "application/pdf");
                    attachmentData = stream.ToArray();
                    fileName = "IncidentReport.pdf";
                    mimeType = "application/pdf";
                }
                try
                {
                    await BackgroundJobManager.EnqueueAsync<MeetingNotificationJob, EmailNotificationJobArgs>(new EmailNotificationJobArgs
                    {
                        TenantId = _session.TenantId,
                        UserIds = data.UserIds.ToList(),
                        Id = data.Id,
                        attachmentData = attachmentData,
                        fileName = fileName,
                        mimeType = mimeType,
                        Body = data.Body,
                        Type = data.Type,
                        UserId = _session.UserId,
                   //     ManagementReview = ObjectMapper.Map<CreateOrEditManagementReviewDto>(MRM)
                    });
                    return new DocumentOperationResponse
                    {
                        Succeeded = true,
                        Message = "Mail was sent successfully",
                        DocumentId = printingSystemWithEditingFields.Document.Name
                    };
                }
                catch (Exception ex)
                {
                    return new DocumentOperationResponse
                    {
                        Message = ex.Message,
                        Succeeded = false,
                    };
                }
            }
            else
            {
                try
                {
                   
                    return new DocumentOperationResponse
                    {
                        Succeeded = true,
                        Message = "Mail was sent successfully",
                        DocumentId = printingSystemWithEditingFields.Document.Name
                    };
                }
                catch (Exception ex)
                {
                    return new DocumentOperationResponse
                    {
                        Message = ex.Message,
                        Succeeded = false,
                    };
                }
            }
        }

        protected string RemoveNewLineSymbols(string value)
        {
            return value;
        }
    }

    public class SearchResult
    {
        public long[] UserIds { get; set; }
        public int Id { get; set; }

        public string Type { get; set; }
        public string Body { get; set; }
    }
}
