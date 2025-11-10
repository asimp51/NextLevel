ï»¿(function () {
    $(function () {
        var _hseMainsService = abp.services.app.hSEMains;

        var _$hseMainInformationForm = $('form[name=HSEMainInformationsForm]');
        _$hseMainInformationForm.validate();

        var _HSEMainhseSiteLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSEMains/HSESiteLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HSEMains/_HSEMainHSESiteLookupTableModal.js',
            modalClass: 'HSESiteLookupTableModal'
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenHSESiteLookupTableButton').click(function () {

            var hseMain = _$hseMainInformationForm.serializeFormToObject();

            _HSEMainhseSiteLookupTableModal.open({ id: hseMain.hseSiteId, displayName: hseMain.hseSiteSiteName }, function (data) {
                _$hseMainInformationForm.find('input[name=hseSiteSiteName]').val(data.displayName);
                _$hseMainInformationForm.find('input[name=hseSiteId]').val(data.id);
            });
        });

        $('#ClearHSESiteSiteNameButton').click(function () {
            _$hseMainInformationForm.find('input[name=hseSiteSiteName]').val('');
            _$hseMainInformationForm.find('input[name=hseSiteId]').val('');
        });



        function save(successCallback) {
            if (!_$hseMainInformationForm.valid()) {
                return;
            }
            if ($('#HSEMain_HSESiteId').prop('required') && $('#HSEMain_HSESiteId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('HSESite')));
                return;
            }
            var rowCount = $("#checklist tr").length;

            HSESub = [];

            for (var i = 1; i <= rowCount; i++) {
                var json = {};
                json["Id"] = $("#Id" + i).val() || '0';
                json["HSECategoryId"] = $("#Name" + i).val();
                json["Unit"] = $("#Unit" + i).val();

                HSESub.push(json);
            }

            var hseMain = _$hseMainInformationForm.serializeFormToObject();
            debugger;
            hseMain.HSESubList = HSESub;
            abp.ui.setBusy();
            _hseMainsService.createOrEdit(
                hseMain
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditHSEMainModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };




        function clearForm() {
            _$hseMainInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/HSEMains";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });

        abp.event.on('app.LoadCategory', function () {
            LoadCategory();
        });


        function LoadCategory() {
            var id = $("#id").val();
            var startdate = $("#HSEMain_ReportingPeriod").val();
            var enddate = $("#HSEMain_ReportingPeriodEnd").val();
            var site = $("#hseSiteId").val();
            $.ajax({
                dataType: "html",
                type: "post",
                url: abp.appPath + "App/HSEMains/AddCategories",
                data: { id: id, startdate: startdate, enddate: enddate, site: site },
                async: false,
                success: function (data) {
                    $("#HSESUB").html("");
                    $("#HSESUB").html(data);
                }
            });

        }


        $('#HSEMain_ReportingPeriod,#HSEMain_ReportingPeriodEnd').focusout(function () {
            abp.event.trigger('app.LoadCategory');

        });
        $('#hseSiteId').change(function () {


            abp.event.trigger('app.LoadCategory');

        });
    });
})();

$(document).ready(function () {
    abp.event.trigger('app.LoadCategory');

});