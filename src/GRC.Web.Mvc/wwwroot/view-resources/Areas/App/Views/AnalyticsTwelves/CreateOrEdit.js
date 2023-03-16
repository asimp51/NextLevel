var MyTable;
var id = $("#id").val();
var type = $("#Type1").val();
var Period = $("#Period1").val();
var pivot;

(function () {
    $(function () {
        var _analyticsTwelvesService = abp.services.app.analyticsTwelves;

        var _$analyticsTwelveInformationForm = $('form[name=AnalyticsTwelveInformationsForm]');
        _$analyticsTwelveInformationForm.validate();

        var _AnalyticsTwelveuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        }); var _AnalyticsTwelveorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        }); var _AnalyticsTwelvehseSiteLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/HSESiteLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveHSESiteLookupTableModal.js',
            modalClass: 'HSESiteLookupTableModal'
        }); var _AnalyticsTwelveanalyticReportLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/AnalyticReportLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveAnalyticReportLookupTableModal.js',
            modalClass: 'AnalyticReportLookupTableModal'
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            viewMode: 'months',
            format: 'MM/YYYY',
            //    viewMode: 'months',
            minDate: new Date(),
        });

        $('#OpenUserLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelveuserLookupTableModal.open({ id: analyticsTwelve.userId, displayName: analyticsTwelve.userName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=userName]').val(data.displayName);
                _$analyticsTwelveInformationForm.find('input[name=userId]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$analyticsTwelveInformationForm.find('input[name=userName]').val('');
            _$analyticsTwelveInformationForm.find('input[name=userId]').val('');
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelveorganizationUnitLookupTableModal.open({ id: analyticsTwelve.organizationUnitId, displayName: analyticsTwelve.organizationUnitDisplayName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$analyticsTwelveInformationForm.find('input[name=organizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$analyticsTwelveInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$analyticsTwelveInformationForm.find('input[name=organizationUnitId]').val('');
        });

        $('#OpenHSESiteLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelvehseSiteLookupTableModal.open({ id: analyticsTwelve.hseSiteId, displayName: analyticsTwelve.hseSiteSiteName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=hseSiteSiteName]').val(data.displayName);
                _$analyticsTwelveInformationForm.find('input[name=hseSiteId]').val(data.id);
            });
        });

        $('#ClearHSESiteSiteNameButton').click(function () {
            _$analyticsTwelveInformationForm.find('input[name=hseSiteSiteName]').val('');
            _$analyticsTwelveInformationForm.find('input[name=hseSiteId]').val('');
        });

        $('#OpenAnalyticReportLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelveanalyticReportLookupTableModal.open({ id: analyticsTwelve.analyticReportId, displayName: analyticsTwelve.analyticReportReportName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=analyticReportReportName]').val(data.displayName);
                _$analyticsTwelveInformationForm.find('input[name=analyticReportId]').val(data.id);
            });
        });

        $('#ClearAnalyticReportReportNameButton').click(function () {
            _$analyticsTwelveInformationForm.find('input[name=analyticReportReportName]').val('');
            _$analyticsTwelveInformationForm.find('input[name=analyticReportId]').val('');
        });
        function formatState(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
            );
            return $state;

        }



        $(".select2-employee").select2({
            templateResult: formatState,
            templateSelection: formatState,

        });



        $(document).on('click', "#showBtn", function (e) {
            debugger;
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
                dataType: "html",
                data: { Id: $("#id").val() },
                async: true,
                success: function (data) {
                    debugger
                    abp.ui.clearBusy();

                    $("#ChartTemplate").html("");
                    $("#ChartTemplate").html(data);


                },
                error: function (data) {
                    console.log(data)
                },
            });

        });
        function save() {


            var spreadsheetObj = ej.base.getComponent(document.getElementById('spreadsheet'), 'spreadsheet');
            spreadsheetObj.saveAsJson().then((Json) => {
                debugger;
                var formData = new FormData($('form[name=AnalyticsTwelveInformationsForm]')[0]);
                formData.append("Period", JSON.stringify(Json.jsonObject.Workbook));
                fetch(abp.appPath + '/AnalyticsTwelves/Save', {
                    method: 'POST',

                    body: formData // send the filename, json data, content type, version type from client to server
                })
                    .then((response) => response.json())
                    .then((data) => {
                        console.log(data);
                    })

            });
        }

        //function save() { 


        //       var spreadsheetObj = ej.base.getComponent(document.getElementById('spreadsheet'), 'spreadsheet'); 
        //       spreadsheetObj.saveAsJson().then((Json) => { 
        //                       var formData = new FormData($('form[name=AnalyticsTwelveInformationsForm]')[0]);
        //                       formData.append("JSData",JSON.stringify(response.jsonObject.Workbook));
        //           $.ajax({ 
        //               type: "POST", 
        //               data: { id: $("#id").val(),title: $("#AnalyticsTwelve_Title").val(),description: $("#AnalyticsTwelve_Description").val(),userId: $("#userId").val(), JsonData: jsonData, ContentType: "Xlsx", VersionType: "Xlsx" }, 
        //               url: abp.appPath + '/AnalyticsTwelves/Save', 
        //               success: function (data) { 
        //                   debugger;
        //                   if (data == "Success") { 
        //                       alert("File Has Been Saved Successfully!"); 
        //                   } 
        //                   else { 
        //                       alert("Error: Failed to Save File!"); 
        //                   } 
        //               }, 
        //               error: function (jqXHR, exception) { 
        //                   console.log(jqXHR); 
        //                   alert("Error: Failed to Save File!"); 
        //               } 
        //           }); 
        //       }); 
        //   } 




        function clearForm() {
            _$analyticsTwelveInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function (result) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
                    dataType: "html",
                    data: { Id: result },
                    async: true,
                    success: function (data) {
                        debugger

                        $("#ChartTemplate").html("");
                        $("#ChartTemplate").html(data);


                    },
                    error: function (data) {
                        console.log(data)
                    },
                });
                //   window.location="/App/AnalyticsTwelves";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
    });
})();





