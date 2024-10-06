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

                $("#organizationUnitId").select2();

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
            if (!_$analyticsTwelveInformationForm.valid()) {
                return;
            }
            if ($('#AnalyticsTwelve_UserId').prop('required') && $('#AnalyticsTwelve_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#AnalyticsTwelve_OrganizationUnitId').prop('required') && $('#AnalyticsTwelve_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#AnalyticsTwelve_HSESiteId').prop('required') && $('#AnalyticsTwelve_HSESiteId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('HSESite')));
                return;
            }
            if ($('#AnalyticsTwelve_AnalyticReportId').prop('required') && $('#AnalyticsTwelve_AnalyticReportId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('AnalyticReport')));
                return;
            }
            json = [];
            var obj = {};
            var ssObj = ej.base.getComponent(document.getElementById('spreadsheet'), 'spreadsheet');
            var usedRange = ssObj.getActiveSheet().usedRange;
            var isFirstRow = true;

            var firstRowKeys = [];
            var selIndex = [0, 0, usedRange.rowIndex, usedRange.colIndex];
            var range =
                ssObj.getActiveSheet().name +
                "!" +
                ejs.spreadsheet.getRangeAddress([0, 0, selIndex[2] - 1, selIndex[3]]);
            ssObj.getData(range).then(

                (value) => {

                    (value).forEach(

                        (cell, key) => {

                            if (cell) {

                                // constructing the key value object

                                var indexes = ejs.spreadsheet.getRangeIndexes(key);
                                console.log(ssObj.getDisplayText(cell))
                                if (isFirstRow) {
                                    //   obj[cell.value] = cell.value;

                                    firstRowKeys.push(cell.value); // store the 1st row key values in a seperate array

                                }

                                else obj[firstRowKeys[indexes[1]]] = ssObj.getDisplayText(cell);

                                if (indexes[1] === selIndex[3]) {

                                    // row last index
                                    if (!isFirstRow) {
                                        json.push(obj);
                                    }
                                    isFirstRow = false;



                                    obj = {};

                                }

                            }

                        }

                    );

                    console.log(json);
                    debugger;
                    $("#Period1").val(JSON.stringify(json));
                    var dropDownTreeInstance = ej.base.getComponent(document.getElementById('userId'), 'dropdowntree');
                    var selectedItem = dropDownTreeInstance.value[0].split("-");  
                    var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();
                    analyticsTwelve.userId = selectedItem[1];

                    analyticsTwelve.organizationUnitId = $("#organizationUnitId").val();
                    abp.ui.setBusy();
                    _analyticsTwelvesService.createOrEdit(
                        analyticsTwelve
                    ).done(function () {
                        abp.notify.info(app.localize('SavedSuccessfully'));
                        abp.event.trigger('app.createOrEditAnalyticsTwelveModalSaved');

                        if (typeof (successCallback) === 'function') {
                            successCallback();
                        }
                    }).always(function () {
                        abp.ui.clearBusy();
                    });
                })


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
})(jQuery);





