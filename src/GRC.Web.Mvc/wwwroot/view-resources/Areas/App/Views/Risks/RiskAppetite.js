ï»¿
(function () {
    $(function () {
        var _contextOfOrganizationsService = abp.services.app.contextOfOrganizations;

        var _$contextOfOrganizationInformationForm = $('form[name=ContextOfOrganizationInformationsForm]');
        _$contextOfOrganizationInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

       
        $('a[data-toggle="pill"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("id") // activated tab
            debugger;

            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Risks/GetRiskAppetite',
                dataType: "html",
                data: { id: target },
                async: false,
                success: function (data) {
                    //debugger
                    abp.ui.clearBusy();

                    $("#v-pills-home" + target).html("");
                    $("#v-pills-home" + target).html(data);
                    // record= data;
                    $("#flipbook").turn({
                        width: 400,
                        height: 300,
                        autoCenter: true
                    });

                },
                error: function (data) {

                },
            });




        });


        function save(successCallback) {
            if (!_$contextOfOrganizationInformationForm.valid()) {
                return;
            }
            debugger;
            var contextOfOrganization = _$contextOfOrganizationInformationForm.serializeFormToObject();
            context = [];
            for (i in contextOfOrganization.Repeated) {
                var json = {};
                json["Id"] = contextOfOrganization.Repeated[i].Id || '';
                json["Question"] = contextOfOrganization.Repeated[i].question || '';
                json["Answer"] = contextOfOrganization.Repeated[i].answer || '';
                context.push(json);
            }

            abp.ui.setBusy();
            _contextOfOrganizationsService.createOrEdit(
                context
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditContextOfOrganizationModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$contextOfOrganizationInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/ContextOfOrganizations";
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