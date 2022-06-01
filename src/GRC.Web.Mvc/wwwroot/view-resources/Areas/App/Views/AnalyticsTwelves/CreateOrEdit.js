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

        $('#analyticReportId').on('change', function (e) {
            debugger;
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
                dataType: "html",
                data: { id: this.value },
                async: true,
                success: function (data) {
                    debugger
                    abp.ui.clearBusy();

                    $("#ReportTemplate").html("");
                    $("#ReportTemplate").html(data);
                    // record= data;
                    var table = $('#myTable').DataTable(
                        {
                            "order": [[0, 'desc']],
                            "orderCellsTop": true,
                            "responsive": true,
                            "bPaginate": false,
                            "bLengthChange": false,
                            "bFilter": false,
                            "bInfo": false,

                            "columnDefs": [
                                {
                                    targets: [13], data: function (row, type, val, meta) {
                                        //   debugger;
                                        return parseInt(row[1], 10) + parseInt(row[2], 10) + parseInt(row[3], 10) + parseInt(row[4], 10) + parseInt(row[5], 10) + parseInt(row[6], 10) + parseInt(row[7], 10) + parseInt(row[8], 10) + parseInt(row[9], 10) + parseInt(row[10], 10) + parseInt(row[11], 10) + parseInt(row[12], 10);
                                    }
                                }
                            ],
                            "drawCallback": function (settings) {
                                var api = this.api();

                                //Sum columns
                                j = 1;//Not sum for first,second ...
                                nb_cols = api.columns().nodes().length;
                                while (j < nb_cols) {
                                    colTotal = api.column(j, { page: 'current' }).data().sum();
                                    $('#myTable thead tr:eq(1) th:eq(' + j + ')').text(Math.round(colTotal * 100) / 100);
                                    j++;
                                }

                            }
                        });
                    $("td").keypress(function (e) {
                        // alert('CLK')
                        if (isNaN(String.fromCharCode(e.which))) e.preventDefault();
                    });

                    $('td').blur(function () {
                        //  table.draw(true);
                        table.rows().invalidate().draw(false);
                        //  table.ajax.reload();
                        //if (contents != $(this).html()) {
                        //    alert('Handler for .change() called.');
                        //    contents = $(this).html();
                        //}
                    });

                },
                error: function (data) {
                    console.log(data)
                },
            });

        });

        function save(successCallback) {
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

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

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
        };

        function clearForm() {
            _$analyticsTwelveInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/AnalyticsTwelves";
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