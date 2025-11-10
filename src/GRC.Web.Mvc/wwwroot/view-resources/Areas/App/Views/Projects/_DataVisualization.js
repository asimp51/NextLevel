ï»¿var MyTable;
var id = $("#Did").val();
var type = $("#Type1").val();
var Period = $("#Period1").val();
var pivot;
(function ($) {
    app.modals.CreateOrEditAnalyticsModal = function () {

      var _analyticsTwelvesService = abp.services.app.analyticsTwelves;

        var _$analyticsTwelveInformationForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

          

            var modal = _modalManager.getModal();
            var modalId = _modalManager.getModalId();
             _$analyticsTwelveInformationForm = _modalManager.getModal().find('form[name=AnalyticsTwelveInformationsForm]');
            _$analyticsTwelveInformationForm.validate();

            
            _args = _modalManager.getArgs();
 $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            viewMode: 'months',
            format: 'MM/YYYY',
            //    viewMode: 'months',
            minDate: new Date(),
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
            dropdownParent: $('#'+modalId)

        });
           
        };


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
            debugger;
            var fileUpload = MyTable.getJson(false);
            //  var fileUpload = jexcel.render(document.getElementById('ReportTemplate'));
            //var files = fileUpload.files;
            //fdata.append(files[0].name, files[0]);

            $("#Period1").val(fileUpload);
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
        this.save = function () {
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
    };
};
})(jQuery);