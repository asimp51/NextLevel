namespace GRC.Web.Areas.App.PredefinedReports
{
    partial class ObjectiveReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ObjectiveReport));
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrSubreport1 = new DevExpress.XtraReports.UI.XRSubreport();
            this.objDescriptionId = new DevExpress.XtraReports.Parameters.Parameter();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.xrTableOfContents1 = new DevExpress.XtraReports.UI.XRTableOfContents();
            this.xrLabel40 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPictureBox3 = new DevExpress.XtraReports.UI.XRPictureBox();
            this.xrLabel32 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrPictureBox1 = new DevExpress.XtraReports.UI.XRPictureBox();
            this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();
            this.label21 = new DevExpress.XtraReports.UI.XRLabel();
            this.pageInfo2 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.pageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.TenantId = new DevExpress.XtraReports.Parameters.Parameter();
            this.UserId = new DevExpress.XtraReports.Parameters.Parameter();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrLabel61 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrTable6 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell12 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrPictureBox7 = new DevExpress.XtraReports.UI.XRPictureBox();
            this.culture = new DevExpress.XtraReports.Parameters.Parameter();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrSubreport1});
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrSubreport1
            // 
            this.xrSubreport1.Name = "xrSubreport1";
            this.xrSubreport1.ParameterBindings.Add(new DevExpress.XtraReports.UI.ParameterBinding("objId", this.objDescriptionId));
            this.xrSubreport1.ReportSource = new GRC.Web.Areas.App.PredefinedReports.ObjectiveKeyResultSubReport();
            // 
            // objDescriptionId
            // 
            this.objDescriptionId.Name = "objDescriptionId";
            this.objDescriptionId.Type = typeof(int);
            this.objDescriptionId.ValueInfo = "0";
            // 
            // TopMargin
            // 
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTableOfContents1,
            this.xrLabel40,
            this.xrPictureBox3,
            this.xrLabel32,
            this.xrPictureBox1});
            this.ReportHeader.Name = "ReportHeader";
            // 
            // xrTableOfContents1
            // 
            this.xrTableOfContents1.LevelDefault.Height = 58.41646F;
            this.xrTableOfContents1.LevelDefault.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.xrTableOfContents1.LevelTitle.Height = 89.66667F;
            this.xrTableOfContents1.LevelTitle.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 40, 0, 100F);
            this.xrTableOfContents1.Name = "xrTableOfContents1";
            // 
            // xrLabel40
            // 
            this.xrLabel40.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", resources.GetString("xrLabel40.ExpressionBindings"))});
            this.xrLabel40.ForeColor = System.Drawing.Color.Gray;
            this.xrLabel40.Multiline = true;
            this.xrLabel40.Name = "xrLabel40";
            this.xrLabel40.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel40.StylePriority.UseFont = false;
            this.xrLabel40.StylePriority.UseForeColor = false;
            this.xrLabel40.StylePriority.UseTextAlignment = false;
            this.xrLabel40.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrPictureBox3
            // 
            this.xrPictureBox3.ImageSource = new DevExpress.XtraPrinting.Drawing.ImageSource("img", resources.GetString("xrPictureBox3.ImageSource"));
            this.xrPictureBox3.Name = "xrPictureBox3";
            this.xrPictureBox3.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            // 
            // xrLabel32
            // 
            this.xrLabel32.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif(?culture == \'en\', \'Objective\',\'الهدف\')\n \n\n")});
            this.xrLabel32.ForeColor = System.Drawing.Color.Black;
            this.xrLabel32.Multiline = true;
            this.xrLabel32.Name = "xrLabel32";
            this.xrLabel32.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel32.StylePriority.UseFont = false;
            this.xrLabel32.StylePriority.UseForeColor = false;
            this.xrLabel32.StylePriority.UseTextAlignment = false;
            this.xrLabel32.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrPictureBox1
            // 
            this.xrPictureBox1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ImageUrl", "\'https://localhost:44302/TenantCustomization/GetLogo?tenantId=\'+ ?TenantId\n+ \'&Us" +
                    "erId=\' + ?UserId\n\n\n")});
            this.xrPictureBox1.Name = "xrPictureBox1";
            this.xrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            // 
            // PageFooter
            // 
            this.PageFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.label21,
            this.pageInfo2,
            this.pageInfo1});
            this.PageFooter.Name = "PageFooter";
            // 
            // label21
            // 
            this.label21.Multiline = true;
            this.label21.Name = "label21";
            this.label21.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.label21.StylePriority.UseFont = false;
            this.label21.StylePriority.UseTextAlignment = false;
            this.label21.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // pageInfo2
            // 
            this.pageInfo2.Name = "pageInfo2";
            this.pageInfo2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.pageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
            this.pageInfo2.StylePriority.UseFont = false;
            this.pageInfo2.StylePriority.UseTextAlignment = false;
            this.pageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // pageInfo1
            // 
            this.pageInfo1.Name = "pageInfo1";
            this.pageInfo1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.pageInfo1.StylePriority.UseFont = false;
            this.pageInfo1.StylePriority.UseTextAlignment = false;
            this.pageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // TenantId
            // 
            this.TenantId.Name = "TenantId";
            this.TenantId.Type = typeof(int);
            this.TenantId.ValueInfo = "0";
            this.TenantId.Visible = false;
            // 
            // UserId
            // 
            this.UserId.Name = "UserId";
            this.UserId.Type = typeof(int);
            this.UserId.ValueInfo = "0";
            this.UserId.Visible = false;
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel61,
            this.xrTable6,
            this.xrPictureBox7});
            this.PageHeader.Name = "PageHeader";
            // 
            // xrLabel61
            // 
            this.xrLabel61.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif(?culture == \'en\', \'Objective\',\'الهدف\')\n")});
            this.xrLabel61.Multiline = true;
            this.xrLabel61.Name = "xrLabel61";
            this.xrLabel61.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel61.StylePriority.UseFont = false;
            this.xrLabel61.StylePriority.UseTextAlignment = false;
            this.xrLabel61.TextAlignment = DevExpress.XtraPrinting.TextAlignment.BottomLeft;
            // 
            // xrTable6
            // 
            this.xrTable6.Name = "xrTable6";
            this.xrTable6.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
            this.xrTable6.StylePriority.UseFont = false;
            // 
            // xrTableRow1
            // 
            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell12});
            this.xrTableRow1.Name = "xrTableRow1";
            // 
            // xrTableCell12
            // 
            this.xrTableCell12.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "Iif(?culture == \'en\', \'Objective AutoCode:\'+[AutoCode],\'رمز الهدف التلقائي:\'+[Aut" +
                    "oCode])\n\n\n")});
            this.xrTableCell12.Multiline = true;
            this.xrTableCell12.Name = "xrTableCell12";
            this.xrTableCell12.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrTableCell12.StylePriority.UseFont = false;
            this.xrTableCell12.StylePriority.UsePadding = false;
            this.xrTableCell12.StylePriority.UseTextAlignment = false;
            this.xrTableCell12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrPictureBox7
            // 
            this.xrPictureBox7.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "ImageUrl", "\'https://localhost:44302/TenantCustomization/GetLogo?tenantId=\'+?TenantId\n+ \'&Use" +
                    "rId=\' + ?UserId\n")});
            this.xrPictureBox7.Name = "xrPictureBox7";
            this.xrPictureBox7.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            // 
            // culture
            // 
            this.culture.AllowNull = true;
            this.culture.Name = "culture";
            this.culture.Visible = false;
            // 
            // ObjectiveReport
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader,
            this.PageFooter,
            this.PageHeader});
            this.LocalizationItems.AddRange(new DevExpress.XtraReports.Localization.LocalizationItem[] {
            new DevExpress.XtraReports.Localization.LocalizationItem(this.BottomMargin, "Default", "HeightF", 6.700473F),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.culture, "Default", "Description", "Culture"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.Detail, "Default", "HeightF", 246.912F),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.label21, "Default", "Font", new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.label21, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(24.16667F, 22.03386F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.label21, "Default", "SizeF", new System.Drawing.SizeF(95.13924F, 23F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.label21, "Default", "Text", "Printed Date:"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.label21, "ar", "Text", " تاريخ الطباعة:"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.objDescriptionId, "Default", "Description", "Title"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this, "Default", "Font", new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))),
            new DevExpress.XtraReports.Localization.LocalizationItem(this, "Default", "Margins", new System.Drawing.Printing.Margins(100, 100, 49, 7)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this, "Default", "PaperKind", System.Drawing.Printing.PaperKind.LetterExtra),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.PageFooter, "Default", "HeightF", 72.98304F),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.pageInfo1, "Default", "Font", new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.pageInfo1, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(640.023F, 22.03389F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.pageInfo1, "Default", "SizeF", new System.Drawing.SizeF(61.11115F, 23F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.pageInfo2, "Default", "Font", new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.pageInfo2, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(119.3059F, 22.03386F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.pageInfo2, "Default", "SizeF", new System.Drawing.SizeF(109.0278F, 23F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.pageInfo2, "Default", "TextFormatString", "{0:dd/MM/yy / HH:mm}"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.ReportHeader, "Default", "HeightF", 1050.757F),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.ReportHeader, "ar", "HeightF", 1034.785F),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.TenantId, "Default", "Description", "TenantId"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.TopMargin, "Default", "HeightF", 48.61111F),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.UserId, "Default", "Description", "UserId"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel32, "Default", "Font", new System.Drawing.Font("Calibri", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)))),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel32, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(0F, 101.3889F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel32, "Default", "SizeF", new System.Drawing.SizeF(727F, 61.19444F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel32, "Default", "Text", "Objective"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel32, "ar", "Text", "الهدف"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel40, "Default", "Font", new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel40, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(42.12502F, 749.6172F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel40, "Default", "SizeF", new System.Drawing.SizeF(629.9988F, 23F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel40, "Default", "Text", resources.GetString("$this.LocalizationItems")),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel61, "Default", "Font", new System.Drawing.Font("Calibri Light", 8F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel61, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(0F, 14.84854F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrLabel61, "Default", "SizeF", new System.Drawing.SizeF(201.46F, 20.83299F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrPictureBox1, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(165.2175F, 25F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrPictureBox1, "Default", "SizeF", new System.Drawing.SizeF(394.4246F, 76.38889F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrPictureBox3, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(0F, 162.5833F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrPictureBox3, "Default", "SizeF", new System.Drawing.SizeF(727F, 533.923F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrPictureBox7, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(562.5427F, 13.13239F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrPictureBox7, "Default", "SizeF", new System.Drawing.SizeF(161.3885F, 52.17129F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrSubreport1, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(0F, 0F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrSubreport1, "Default", "SizeF", new System.Drawing.SizeF(727F, 246.912F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTable6, "Default", "Font", new System.Drawing.Font("Calibri Light", 12F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTable6, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(0F, 35.68154F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTable6, "Default", "SizeF", new System.Drawing.SizeF(399.376F, 19.727F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTableCell12, "Default", "Font", new System.Drawing.Font("Calibri Light", 8F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTableCell12, "Default", "Text", "tableCell3"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTableCell12, "Default", "Weight", 3D),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTableOfContents1, "Default", "LevelTitle.Font", new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)))),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTableOfContents1, "Default", "LevelTitle.Text", "Table of Contents"),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTableOfContents1, "Default", "LevelTitle.TextAlignment", DevExpress.XtraPrinting.TextAlignment.MiddleCenter),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTableOfContents1, "Default", "LocationFloat", new DevExpress.Utils.PointFloat(0F, 867.756F)),
            new DevExpress.XtraReports.Localization.LocalizationItem(this.xrTableRow1, "Default", "Weight", 1D)});
            this.PageHeight = 1200;
            this.PageWidth = 927;
            this.ParameterPanelLayoutItems.AddRange(new DevExpress.XtraReports.Parameters.ParameterPanelLayoutItem[] {
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.objDescriptionId, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.TenantId, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.UserId, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.culture, DevExpress.XtraReports.Parameters.Orientation.Horizontal)});
            this.Parameters.AddRange(new DevExpress.XtraReports.Parameters.Parameter[] {
            this.objDescriptionId,
            this.TenantId,
            this.UserId,
            this.culture});
            this.Version = "22.1";
            ((System.ComponentModel.ISupportInitialize)(this.xrTable6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.ReportHeaderBand ReportHeader;
        private DevExpress.XtraReports.UI.XRPictureBox xrPictureBox3;
        private DevExpress.XtraReports.UI.XRLabel xrLabel32;
        private DevExpress.XtraReports.UI.XRPictureBox xrPictureBox1;
        private DevExpress.XtraReports.UI.XRLabel xrLabel40;
        private DevExpress.XtraReports.UI.PageFooterBand PageFooter;
        private DevExpress.XtraReports.UI.XRLabel label21;
        private DevExpress.XtraReports.UI.XRPageInfo pageInfo2;
        private DevExpress.XtraReports.UI.XRPageInfo pageInfo1;
        private DevExpress.XtraReports.Parameters.Parameter objDescriptionId;
        private DevExpress.XtraReports.UI.XRSubreport xrSubreport1;
        private DevExpress.XtraReports.Parameters.Parameter TenantId;
        private DevExpress.XtraReports.Parameters.Parameter UserId;
        private DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        private DevExpress.XtraReports.UI.XRLabel xrLabel61;
        private DevExpress.XtraReports.UI.XRTable xrTable6;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow1;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell12;
        private DevExpress.XtraReports.UI.XRPictureBox xrPictureBox7;
        private DevExpress.XtraReports.UI.XRTableOfContents xrTableOfContents1;
        private DevExpress.XtraReports.Parameters.Parameter culture;
    }
}
