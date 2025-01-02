(function ($) {
    app.modals.CreateOrEditReportModal = function () {
        var _managementReviewsService = abp.services.app.managementReviews;
        var _$managementReviewInformationForm = $('form[name=ManagementReviewInformationsForm]');
        _$managementReviewInformationForm.validate();
       
        this.init = function (modalManager) {
            _modalManager = modalManager;
            debugger
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            debugger;
            
            $('#saveBtn').click(function () {
                save(function (data) {
                    window.location = "/App/ManagementReviews";

                    //    window.location = "/App/ManagementReviews/CreateOrEdit?id=" + data;
                });
            });
         

        };

        $('#OpenUserLookupTableButton').click(function () {

            var agendaTask = _$agendaTaskInformationForm.serializeFormToObject();

            _AgendaTaskuserLookupTableModal.open({ id: agendaTask.assignedTo, displayName: agendaTask.userName }, function (data) {
                _$agendaTaskInformationForm.find('input[name=userName]').val(data.displayName);
                _$agendaTaskInformationForm.find('input[name=assignedTo]').val(data.id);
            });
        });

        //function save(successCallback) {
        //    if (!_$managementReviewInformationForm.valid()) {
        //        return;
        //    }
        //    $('#meetingTypeId,#organizationUnitId').removeAttr('disabled');
        //    debugger;
        //    var sig = instance.getSignatureString();
        //    $('.sigPad').signaturePad({
        //        displayOnly: true
        //    }).regenerate(sig);
        //    $('#templateMRM').text($("div.templateMRM").html());

        //    var managementReview = _$managementReviewInformationForm.serializeFormToObject();
        //    var Participant = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");
        //    managementReview.TemplateMRM = $('#templateMRM').html();

        //    $("#Participant :selected").each(function () {
        //        Participant.push(this.value);
        //    });
        //    debugger;
        //    managementReview.Participant = Participant,
        //        Agenda = [];
        //    for (i in managementReview.Repeated) {
        //        var json = {};
        //        json["Id"] = managementReview.Repeated[i].AgendaId || '0';
        //        json["MeetingAgenda"] = managementReview.Repeated[i].MeetingAgenda || '';
        //        json["Progress"] = managementReview.Repeated[i].Progress || '0';

        //        Agenda.push(json);
        //    }

        //    managementReview.Agenda = Agenda,
        //        //managementReview.Department = $("#Department").val(),
        //        //managementReview.MeetingType = $("#MeetingType").val(),

        //        abp.ui.setBusy();
        //    _managementReviewsService.createOrEdit(
        //        managementReview
        //    ).done(function (data) {
        //        abp.notify.info(app.localize('SavedSuccessfully'));
        //        abp.event.trigger('app.createOrEditManagementReviewModalSaved');
        //        $("#Notification").show();
        //        $("#id").val(data);

        //        $(".addNote").show();

        //        if (typeof (successCallback) === 'function') {
        //            successCallback(data);
        //        }
        //    }).always(function () {
        //        abp.ui.clearBusy();
        //    });
        //};



    };
})(jQuery);