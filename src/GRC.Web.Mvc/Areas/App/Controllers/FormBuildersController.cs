using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.FormBuilders;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.IO.Extensions;
using Abp.UI;
using DinkToPdf;
using GRC.WorkManagement;
using Microsoft.AspNetCore.Http;
using System.IO;
using Abp.Domain.Repositories;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Collections.Generic;
using Azure.AI.OpenAI;
using Azure;
using GRC.MultiTenancy;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using DevExpress.Map.Native;
using System.Net.Http;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.Office.Interop.Excel;
using NetOffice.OfficeApi.Enums;
using Syncfusion.DocIORenderer;
using SkiaSharp;
using Org.BouncyCastle.Crypto.IO;
using Syncfusion.XlsIO;
using Syncfusion.XlsIORenderer;
using Syncfusion.PdfToImageConverter;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIO;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_FormBuilders)]
    public class FormBuildersController : GRCControllerBase
    {
        private readonly IFormBuildersAppService _formBuildersAppService;
		private readonly IFormEntriesAppService _formEntriesAppService;
		private readonly IRepository<GRC.DocumentControl.FormFile> _formFileRepository;
        private readonly IConfigurationRoot _appConfiguration;

        public FormBuildersController(IAppConfigurationAccessor configurationAccessor, IRepository<GRC.DocumentControl.FormFile> formFileRepository,IFormEntriesAppService formEntriesAppService,IFormBuildersAppService formBuildersAppService)
        {
            _formBuildersAppService = formBuildersAppService;
			_formEntriesAppService = formEntriesAppService;
			_formFileRepository = formFileRepository;
            _appConfiguration = configurationAccessor.Configuration;

        }

        public async Task<ActionResult> Index()
        {
            //var model = new FormBuildersViewModel
            //{
            //    FilterText = ""
            //};

            var getAllRecordGroupDto = await _formBuildersAppService.GetAllByRecordGroup();
        
            return View(getAllRecordGroupDto);
        }

        public async Task<PartialViewResult> GetFormBuilder(int rgId)
        {
            //var model = new FormBuildersViewModel
            //{
            //    FilterText = ""
            //};

            var getAllRecordGroupDto = await _formBuildersAppService.GetAllByCategory(rgId);

            return PartialView("_FileExplorer", getAllRecordGroupDto);
        }

        public async Task<PartialViewResult> GetRecords(int fbId)
        {
            //var model = new FormBuildersViewModel
            //{
            //    FilterText = ""
            //};

            var getAllRecordGroupDto = await _formBuildersAppService.GetAllByCategory(fbId);

            return PartialView("_Record", getAllRecordGroupDto);
        }
        public ActionResult Setup()
		{
			var model = new FormBuildersViewModel
			{
				FilterText = ""
			};
            //DataTable dt = new DataTable();
            //var v = dt.Compute("3 * (2+4)", "");
            return View(model);
		}

		[AbpMvcAuthorize(AppPermissions.Pages_FormBuilders_Create, AppPermissions.Pages_FormBuilders_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetFormBuilderForEditOutput getFormBuilderForEditOutput;

            if (id.HasValue)
            {
                getFormBuilderForEditOutput = await _formBuildersAppService.GetFormBuilderForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getFormBuilderForEditOutput = new GetFormBuilderForEditOutput
                {
                    FormBuilder = new CreateOrEditFormBuilderDto()
                };
            }

            var viewModel = new CreateOrEditFormBuilderViewModel()
            {
                FormBuilder = getFormBuilderForEditOutput.FormBuilder,
                OrganizationUnitDisplayName = getFormBuilderForEditOutput.OrganizationUnitDisplayName,
                FormBuilderOrganizationUnitList = await _formBuildersAppService.GetAllOrganizationUnitForTableDropdown(),
                RecordGroupName = getFormBuilderForEditOutput.RecordGroupName,
                FormBuilderRecordGroupList = await _formBuildersAppService.GetAllRecordGroupForTableDropdown(),
            };

            return View(viewModel);
        }

        public async Task<ActionResult> ViewFormBuilder(int id)
        {
            var getFormBuilderForViewDto = await _formBuildersAppService.GetFormBuilderForView(id);

            var model = new FormBuilderViewModel()
            {
                FormBuilder = getFormBuilderForViewDto.FormBuilder
                ,
                OrganizationUnitDisplayName = getFormBuilderForViewDto.OrganizationUnitDisplayName

            };

            return View(model);
        }
		public async Task<PartialViewResult> ViewformBuilderModal(int id)
		{
			var getFormBuilderForViewDto = await _formBuildersAppService.GetFormBuilderForView(id);

			var model = new FormBuilderViewModel()
			{
				FormBuilder = getFormBuilderForViewDto.FormBuilder
				,
				OrganizationUnitDisplayName = getFormBuilderForViewDto.OrganizationUnitDisplayName
            };

            return PartialView("_ViewformBuilderModal", model);
        }

		public async Task<PartialViewResult> FillformBuilderModal(int id)
		{
			var getFormBuilderForViewDto = await _formBuildersAppService.GetFormBuilderForView(id);

			var model = new FormBuilderViewModel()
			{
				FormBuilder = getFormBuilderForViewDto.FormBuilder
				,
				OrganizationUnitDisplayName = getFormBuilderForViewDto.OrganizationUnitDisplayName
			};

			return PartialView("_FillformBuilderModal", model);
		}

		[HttpPost]
		public async Task<ActionResult> AddFile(CreateOrEditFormEntryDto obj, IFormCollection Form)
		{

			//var id = await _formEntriesAppService.CreateOrEdit(obj);


			if (Request.Form.Files.Count > 0 && obj.IsFineUploader)
			{
				
					var file = Request.Form.Files[0];

					//Check input
					if (file == null)
					{
						throw new UserFriendlyException(L("File_Empty_Error"));
					}

					if (file.Length > 10000000) //10MB
					{
						throw new UserFriendlyException(L("File_SizeLimit_Error"));
					}

					byte[] fileBytes;
					using (var stream = file.OpenReadStream())
					{
						fileBytes = stream.GetAllBytes();
						//long fileSizeibKbs = fileSizeibBytes / 1024;
						//long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
					}
					GRC.DocumentControl.FormFile Ff = new GRC.DocumentControl.FormFile();

					Ff.FileExtension = Path.GetExtension(file.FileName);
					Ff.Bytes = fileBytes;
					Ff.ContentType = file.ContentType;
					Ff.FileName = file.FileName;
					Ff.FileSize = file.Length;
					Ff.FormEntryId = obj.Id;
					if (AbpSession.TenantId != null)
					{
						Ff.TenantId = (int?)AbpSession.TenantId;
					}
					await _formFileRepository.InsertAsync(Ff);
					await CurrentUnitOfWork.SaveChangesAsync();

				
			}
			else
			{
				for(int i=0; i< Request.Form.Files.Count;i++)
				{
					var file = Request.Form.Files[i];

					//Check input
					if (file == null)
					{
						throw new UserFriendlyException(L("File_Empty_Error"));
					}

					if (file.Length > 10000000) //10MB
					{
						throw new UserFriendlyException(L("File_SizeLimit_Error"));
					}

					byte[] fileBytes;
					using (var stream = file.OpenReadStream())
					{
						fileBytes = stream.GetAllBytes();
						//long fileSizeibKbs = fileSizeibBytes / 1024;
						//long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
					}
					GRC.DocumentControl.FormFile Ff = new GRC.DocumentControl.FormFile();

					Ff.FileExtension = Path.GetExtension(file.FileName);
					Ff.Bytes = fileBytes;
					Ff.ContentType = file.ContentType;
					Ff.FileName = file.FileName;
					Ff.FileSize = file.Length;
					Ff.FormEntryId = obj.Id;
					if (AbpSession.TenantId != null)
					{
						Ff.TenantId = (int?)AbpSession.TenantId;
					}
					await _formFileRepository.InsertAsync(Ff);
					await CurrentUnitOfWork.SaveChangesAsync();
				}
			}
		
			return View("Index");
		}

		public async Task<PartialViewResult> GetFilledForm(int id)
        {
            var getProjectFileForEditOutput = await _formBuildersAppService.GetAllRecords(id);

            ViewBag.FormBuilderId = id;
            return PartialView("_GetFilledForm" , getProjectFileForEditOutput);
        }
        public async Task<IActionResult> DownloadFile(int id)
        {
            var getProjectFileForEditOutput = await _formFileRepository.FirstOrDefaultAsync((int)id);

            byte[] bytes = getProjectFileForEditOutput.Bytes;
            return File(bytes, getProjectFileForEditOutput.ContentType, getProjectFileForEditOutput.FileName);
        }

        public async Task<PartialViewResult> GetSurveyModal()
        {

            return PartialView("_GetSurveyModal");
        }
        public async Task<IActionResult> GenerateForm()
        {

            if (Request.Form.Files.Count > 0)
            {
                var file = Request.Form.Files[0];
                string fileExt = Path.GetExtension(file.FileName);

                if (fileExt == ".docx")
                {
                    //using (var stream = file.OpenReadStream())
                    //{
                    //    fileBytes = stream.GetAllBytes();
                    //    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    //}
                    //Open the file as Stream
                    //  using (FileStream docStream = new FileStream(, FileMode.Open, FileAccess.Read))
                    using (var docStream = file.OpenReadStream())
                    {
                        //Loads an existing Word document
                        using (WordDocument wordDocument = new WordDocument(docStream, FormatType.Docx))
                        {
                            //Instantiation of DocIORenderer for Word to image conversion
                            using (DocIORenderer render = new DocIORenderer())
                            {
                                //Convert the first page of the Word document into an image.
                                Stream[] imageStreams = wordDocument.RenderAsImages();

                                //Combines multiple images from streams into a single image.
                                CombineImages(imageStreams, "Output.png");

                                //Dispose the image streams.
                                foreach (Stream imageStream in imageStreams)
                                    imageStream.Dispose();
                            }
                        }
                    }
                }
                else if (fileExt == ".xlsx")
                {
                    using (var excelStream = file.OpenReadStream())
                    {
                        using (ExcelEngine excelEngine = new ExcelEngine())
                        {
                            IApplication application = excelEngine.Excel;
                            application.DefaultVersion = ExcelVersion.Xlsx;
                            IWorkbook workbook = application.Workbooks.Open(excelStream, ExcelOpenType.Automatic);
                            IWorksheet sheet = workbook.Worksheets[0];

                            //Initialize XlsIORenderer
                            application.XlsIORenderer = new XlsIORenderer();

                            //Converts and save as stream
                            MemoryStream stream = new MemoryStream();
                            sheet.ConvertToImage(1, 1, 10, 20, stream);

                            //Close and Dispose
                            workbook.Close();
                            stream.Dispose();
                        }
                    }
                }
                else
                {
                    using (var pdfStream = file.OpenReadStream())
                    {
                        //Initialize PDF to Image converter.
                        PdfToImageConverter imageConverter = new PdfToImageConverter();
                        //Load the PDF document as a stream
                      //  FileStream inputStream = new FileStream("Input.pdf", FileMode.Open, FileAccess.ReadWrite);
                        imageConverter.Load(pdfStream);
                        //Convert PDF to Image.
                        Stream[] outputStream = imageConverter.Convert(0, imageConverter.PageCount - 1, false, false);
                    }
                }
                string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
                string key = _appConfiguration["AzureOpenAI:Key"];
                OpenAIClient client = null;
                //FileInfo objfile = new FileInfo(FileUpload1.PostedFile.FileName);
                //if (objfile.Extension.Equals(".xlxs"))
                //{
                //    ApplicationClass pptApplication = new Microsoft.Office.Interop.Excel.ApplicationClass();
                //    Workbook pptPresentation = pptApplication.Workbooks.Open(objfile.FullName, MsoTriState.msoFalse, MsoTriState.msoFalse, MsoTriState.msoFalse);
                //    pptPresentation.Export(objfile.FullName, "jpg", Int32.Parse(pptPresentation.SlideMaster.Width.ToString()), Int32.Parse(pptPresentation.SlideMaster.Height.ToString()));
                //}
                //else
                //{
                //    Response.Write("Please choose PowerPoint files only");
                //}

                try
                {
                    client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
                }
                catch (Exception ex)
                {

                }
                var chatCompletionsOptions = new ChatCompletionsOptions()
                {
                    DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                    Messages =
                {
                //  new ChatMessage(ChatRole.System, "assistant is an enterprise risk management specialist familiar with all risk assessment models and methodologies."),
                //    new ChatMessage(ChatRole.User, "When asked about critical risk identification, answer in a comprehensive and concise manner in a list format of up to 8 items. Do not use *"),

                        new ChatMessage(ChatRole.User, "List 3-4 concise strategic goals for " + "adasd" + "  over the next  "+ 5 +" year, horizon, aligned with our mission "+"adsd" +". Begin each goal with a number (1., 2., etc.) and limit each to a maximum of two sentences without including additional explanations."),
                },
                    MaxTokens = 400,
                    Temperature = (float)0.7,

                    NucleusSamplingFactor = (float)0.95,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0,
                };

            }
            else
            {
                string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
                string key = _appConfiguration["AzureOpenAI:Key"];
                OpenAIClient client = null;
                //FileInfo objfile = new FileInfo(FileUpload1.PostedFile.FileName);
                //if (objfile.Extension.Equals(".xlxs"))
                //{
                //    ApplicationClass pptApplication = new Microsoft.Office.Interop.Excel.ApplicationClass();
                //    Workbook pptPresentation = pptApplication.Workbooks.Open(objfile.FullName, MsoTriState.msoFalse, MsoTriState.msoFalse, MsoTriState.msoFalse);
                //    pptPresentation.Export(objfile.FullName, "jpg", Int32.Parse(pptPresentation.SlideMaster.Width.ToString()), Int32.Parse(pptPresentation.SlideMaster.Height.ToString()));
                //}
                //else
                //{
                //    Response.Write("Please choose PowerPoint files only");
                //}

                try
                {
                    client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
                }
                catch (Exception ex)
                {

                }
                var chatCompletionsOptions = new ChatCompletionsOptions()
                {
                    DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                    Messages =
                {
                //  new ChatMessage(ChatRole.System, "assistant is an enterprise risk management specialist familiar with all risk assessment models and methodologies."),
                //    new ChatMessage(ChatRole.User, "When asked about critical risk identification, answer in a comprehensive and concise manner in a list format of up to 8 items. Do not use *"),

                        new ChatMessage(ChatRole.User, "List 3-4 concise strategic goals for " + "adasd" + "  over the next  "+ 5 +" year, horizon, aligned with our mission "+"adsd" +". Begin each goal with a number (1., 2., etc.) and limit each to a maximum of two sentences without including additional explanations."),
                },
                    MaxTokens = 400,
                    Temperature = (float)0.7,

                    NucleusSamplingFactor = (float)0.95,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0,
                };

            }
            return Json("sddd");
        }
        public static void CombineImages(Stream[] imageStreams, string outputPath)
        {
            if (imageStreams == null || imageStreams.Length == 0)
                throw new ArgumentException("No images to combine.");

            // Load all images and get their dimensions
            SKBitmap[] bitmaps = new SKBitmap[imageStreams.Length];
            int maxWidth = 0;
            int totalHeight = 0;
            int margin = 20;

            for (int i = 0; i < imageStreams.Length; i++)
            {
                bitmaps[i] = SKBitmap.Decode(imageStreams[i]);
                maxWidth = Math.Max(maxWidth, bitmaps[i].Width);
                totalHeight += bitmaps[i].Height + margin;
            }

            // Add margins to the total width and height
            int combinedWidth = maxWidth + 2 * margin;
            // Add margin at the bottom
            totalHeight += margin;

            // Create a new bitmap with the combined dimensions
            using (SKBitmap combinedBitmap = new SKBitmap(combinedWidth, totalHeight))
            {
                using (SKCanvas canvas = new SKCanvas(combinedBitmap))
                {
                    // Set background color to the specified color
                    canvas.Clear(new SKColor(240, 240, 240));

                    // Draw each bitmap onto the canvas
                    int yOffset = margin;
                    for (int i = 0; i < bitmaps.Length; i++)
                    {
                        int xOffset = (combinedWidth - bitmaps[i].Width) / 2; // Center the image horizontally
                        canvas.DrawBitmap(bitmaps[i], new SKPoint(xOffset, yOffset));
                        yOffset += bitmaps[i].Height + margin; // Add margin between rows
                    }

                    // Save the combined bitmap to the output stream
                    using (SKImage image = SKImage.FromBitmap(combinedBitmap))
                    {
                        using (SKData data = image.Encode(SKEncodedImageFormat.Png, 100))
                        {
                            //using (FileStream stream = File.OpenWrite(outputPath))
                            //    data.SaveTo(stream);
                        }
                    }
                }
            }
        }


    }
}