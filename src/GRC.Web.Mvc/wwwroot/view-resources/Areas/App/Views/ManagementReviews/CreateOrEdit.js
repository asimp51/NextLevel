(function () {
    $(function () {
        var _managementReviewsService = abp.services.app.managementReviews;

        var _$managementReviewInformationForm = $('form[name=ManagementReviewInformationsForm]');
        _$managementReviewInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $(".selectpicker").selectpicker();


        $("#ManagementReview_MeetingType").on("change", function () {
            debugger;
            var id = this.value;
            $.ajax({
                url: abp.appPath + "App/ManagementReviews/GetAgenda",
                type: 'POST',
                datatype: 'html',
                data: { id: id },
                success: function (data) {
                    $("#ManagementAgenda").html("");
                    $("#ManagementAgenda").html(data);
                    $('#kt_repeater_1').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            if (confirm('Are you sure you want to delete this element?')) {
                                $(this).slideUp(deleteElement);
                            }
                        }
                    });


                }

            });

        });




        function save(successCallback) {
            if (!_$managementReviewInformationForm.valid()) {
                return;
            }

            var managementReview = _$managementReviewInformationForm.serializeFormToObject();
            var Participant = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            $("#Participant :selected").each(function () {
                Participant.push(this.value);
            });

            managementReview.Participant = Participant,
                Agenda = [];
            for (i in managementReview.Repeated0) {
                var json = {};
                json["MeetingAgenda"] = meetingAgenda.Repeated0[i].MeetingAgenda || '';
                Agenda.push(json);
            }

            managementReview.Agenda = Agenda,
                abp.ui.setBusy();
            _managementReviewsService.createOrEdit(
                managementReview
            ).done(function (data) {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditManagementReviewModalSaved');

                if (typeof (successCallback) === 'function') {
                    debugger;
                    successCallback(data);
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$managementReviewInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                debugger;

                window.location = "/App/ManagementReviews/?id=";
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