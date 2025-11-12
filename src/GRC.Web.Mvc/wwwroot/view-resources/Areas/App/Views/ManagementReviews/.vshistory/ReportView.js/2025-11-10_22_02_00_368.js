ï»¿(function ($) {
    app.modals.CreateOrEditReportModal = function () {
        var _managementReviewsService = abp.services.app.managementReviews;
        var _$managementReviewInformationForm = $('form[name=ManagementReviewInformationsForm]');
        _$managementReviewInformationForm.validate();

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            debugger;

            $('#saveBtn').click(function () {

                _modalManager.setBusy(true);

                setTimeout(save(function (data) {
                    window.location = "/App/ManagementReviews";

                    //    window.location = "/App/ManagementReviews/CreateOrEdit?id=" + data;
                }), 10000);

                _modalManager.setBusy(false);

            });

            // Set the element with which we will work

        };

        $('#OpenUserLookupTableButton').click(function () {

            var agendaTask = _$agendaTaskInformationForm.serializeFormToObject();

            _AgendaTaskuserLookupTableModal.open({ id: agendaTask.assignedTo, displayName: agendaTask.userName }, function (data) {
                _$agendaTaskInformationForm.find('input[name=userName]').val(data.displayName);
                _$agendaTaskInformationForm.find('input[name=assignedTo]').val(data.id);
            });
        });

        var instance = $('.sigPad').signaturePad({
            drawOnly: true,
            validateFields: true,
            // The class applied to the new error Html element
            errorClass: 'error',
            // The error message displayed on invalid submission
            errorMessage: 'Please enter your name',
            // The error message displayed when drawOnly and no signature is drawn
            errorMessageDraw: 'Please sign the document',

            // executed before the form is validated
            onBeforeValidate: function (context, settings) {
                //  do something
            },

            // executed when the form is invalid
            onFormError: function (errors, context, settings) {
                //  do something
            },

            // executed every time the user draws a new segment in their signature
            onDraw: function () {
                //  do something
            },

            // executed whenever the user completes their drawing segment
            onDrawEnd: function () {
                //  do something
            },




            //     // What action should be highlighted first: typeIt or drawIt
            //     defaultAction: 'typeIt',

            //     // Initialize canvas for signature display only; ignore buttons and inputs
            //     displayOnly: false,

            //     // Whether the to allow a typed signature or not
            //     drawOnly: false,

            //     // Selector for selecting the canvas element
            //     canvas: 'canvas,'

            //// Parts of the signature form that require Javascript (hidden by default)
            //     sig: '.sig',

            //     // The TypeIt/DrawIt navigation (hidden by default)
            //     sigNav: '.sigNav',

            //     // The colour fill for the background of the canvas; or transparent
            //     bgColour: '#ffffff',

            //     // Colour of the drawing ink
            //     penColour: '#145394',

            //     // Thickness of the pen
            //     penWidth: 2,

            //     // Determines how the end points of each line are drawn (values: 'butt', 'round', 'square')
            //     penCap: 'round',

            //     // Colour of the signature line
            //     lineColour: '#ccc',

            //     // Thickness of the signature line
            //     lineWidth: 2,

            //     // Margin on right and left of signature line
            //     lineMargin: 5,

            //     // Distance to draw the line from the top
            //     lineTop: 35,

            //     // The input field for typing a name
            //     name: '.name',

            //     // The Html element to accept the printed name
            //     typed: '.typed',

            //     // Button for clearing the canvas
            //     clear: '.clearButton',

            //     // Button to trigger name typing actions (current by default)
            //     typeIt: '.typeIt a',

            //     // Button to trigger name drawing actions
            //     drawIt: '.drawIt a',

            //     // The description for TypeIt actions
            //     typeItDesc: '.typeItDesc',

            //     // The description for DrawIt actions (hidden by default)
            //     drawItDesc: '.drawItDesc',

            //     // The hidden input field for remembering line coordinates
            //     output: '.output',

            //     // The class used to mark items as being currently active
            //     currentClass: 'current',

            // Whether the name, draw fields should be vali<a href="https://www.jqueryscript.net/time-clock/">date</a>d
            validateFields: true,

            // The class applied to the new error Html element
            errorClass: 'error',

            // The error message displayed on invalid submission
            errorMessage: 'Please enter your name',

            // The error message displayed when drawOnly and no signature is drawn
            errorMessageDraw: 'Please sign the document'

        })
        function save(successCallback) {
            if (!_$managementReviewInformationForm.valid()) {
                return;
            }
            $('#meetingTypeId,#organizationUnitId').removeAttr('disabled');
            debugger;
       //     var sig = instance.getSignatureString();
         //   if (sig == "[]") {
           //     abp.notify.warn(app.localize('Pleasesignthedocument'));
             //   return;
      //      }
        //    $("#Signature").val(sig)
          //  $('.sigPad').signaturePad({
            //    displayOnly: true
       //     }).regenerate(sig);

            $('#templateMRM').val($('.templateMRM').html())

            var managementReview = _$managementReviewInformationForm.serializeFormToObject();
            //   var Participant = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");
            managementReview.TemplateMRM = $('.templateMRM').html();

            //$("#Participant :selected").each(function () {
            //    Participant.push(this.value);
            //});
            //debugger;
         //   managementReview.Participant = $("#Participant").val();
            if ($("#IsMeeting").val() == "true") {
                var dropDownTreeInstance = ej.base.getComponent(document.getElementById('Invitess'), 'dropdowntree');

                var selectedIds = dropDownTreeInstance.value;
                var transformedValues = selectedIds.map(function (val) {
                    var parts = val.split('-');
                    return parts.length > 1 ? parts[1] : val;
                });
                managementReview.Invitess = transformedValues;
            }
            else {
                var dropDownTreeInstance = ej.base.getComponent(document.getElementById('Participant'), 'dropdowntree');

                var selectedIds = dropDownTreeInstance.value;
                var transformedValues = selectedIds.map(function (val) {
                    var parts = val.split('-');
                    return parts.length > 1 ? parts[1] : val;
                });
                managementReview.Participant = transformedValues;

            }
            Agenda = [];
            for (i in managementReview.Repeated) {
                var json = {};
                json["Id"] = managementReview.Repeated[i].AgendaId || '0';
                json["MeetingAgenda"] = managementReview.Repeated[i].MeetingAgenda || '';
                json["Progress"] = managementReview.Repeated[i].Progress || '0';

                Agenda.push(json);
            }

            managementReview.Agenda = Agenda
            managementReview.OrganizationUnitId = $("#organizationUnitId").val();
                //managementReview.Department = $("#Department").val(),
                //managementReview.MeetingType = $("#MeetingType").val(),

                _modalManager.setBusy(true);
            _managementReviewsService.createOrEdit(
                managementReview
            ).done(function (data) {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditManagementReviewModalSaved');
                $("#Notification").show();
                $("#id").val(data);

                $(".addNote").show();

                if (typeof (successCallback) === 'function') {
                    successCallback(data);
                }
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };



    };
})(jQuery);
$(document).ready(function () {
    let graph = document.querySelector("#tempMRM");
    // Set the element's shadow style to default
    const defaultShadowStyle = window.getComputedStyle(graph).boxShadow;
    // Removing the shadow before starting html2canvas
    setShadowStyle(graph, 'none');
    // We perform all the necessary actions of html2canvas
    html2canvas(graph).then(function (canvas) {
        var base64 = canvas.toDataURL('image/jpeg');
        // console.log(base64);
        //  alert(base64)
        $('#templateMRM').val(base64)
    });
    // Return the original style of the shadow to the corresponding block
    setShadowStyle(graph, defaultShadowStyle);
});

function setShadowStyle(el, shadowStyle) {
    el.style.boxShadow = shadowStyle;
}