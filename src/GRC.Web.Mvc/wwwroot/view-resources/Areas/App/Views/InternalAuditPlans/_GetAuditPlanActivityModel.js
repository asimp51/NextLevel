var CreateOrEditAuditActivityModal = (function ($) {
    debugger;
    app.modals.CreateOrEditAuditActivityModal = function () {

        var _modalManager;
        var _internalAuditActivitiesService = abp.services.app.internalAuditActivities;

        var _$internalAuditActivityInformationForm =null


        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            _$internalAuditActivityInformationForm = modal.find('form[name=InternalAuditActivityInformationsForm]');
            _$internalAuditActivityInformationForm .validate();
            //modal.find('.date-time-picker').datetimepicker({
            //    locale: abp.localization.currentLanguage.name,
            //    format: 'L'
            //});
            modal.find('#InternalAuditActivity_StartTime,#InternalAuditActivity_EndTime').timepicker({
                locale: abp.localization.currentLanguage.name,
                minuteStep: 15,
                defaultTime: 'current',
                modalBackdrop: true,
                showSeconds: false,
                showMeridian: false,
                icons: {
                    up: 'la la-angle-up',
                    down: 'la la-angle-down'
                }
            });
            modal.find("#MemberedActivityAuditor,#MemberedActivityAuditTeam").select2()

            modal.find(".modal-title").append(" - " + $("#hfInternalAuditPlanActivity_DayDate").val())

        //    var $subscriptionEndDateDiv = modal.find('input[name=SubscriptionEndDateUtc]').parent('div');
        //    var isUnlimitedInput = modal.find('#CreateTenant_IsUnlimited');
          

        //    var $isInTrialPeriodInputDiv = modal.find('#EditTenant_IsInTrialPeriod').closest('div');
        //    var $isInTrialPeriodInput = modal.find('#EditTenant_IsInTrialPeriod');
        //    function toggleIsInTrialPeriod() {
        //        if (isUnlimitedInput.is(':checked')) {
        //            $isInTrialPeriodInputDiv.slideUp('fast');
        //            $isInTrialPeriodInput.prop("checked", false);
        //        } else {
        //            $isInTrialPeriodInputDiv.slideDown('fast');
        //        }
        //    }

        //    isUnlimitedInput.change(function () {
        //        toggleSubscriptionEndDateDiv();
        //        toggleIsInTrialPeriod();
        //    });

        //    var $editionCombobox = modal.find('#EditionId');
        //    var $isInTrialCheckbox = modal.find('#EditTenant_IsInTrialPeriod');
        //    $editionCombobox.change(function () {
        //        var isFree = $('option:selected', this).attr('data-isfree') === "True";
        //        var selectedValue = $('option:selected', this).val();
        //        if (isFree) {
        //            $isInTrialCheckbox.closest('div').slideUp('fast');
        //        } else {
        //            $isInTrialCheckbox.closest('div').slideDown('fast');
        //        }

        //        if (selectedValue <= 0) {
        //            modal.find('.subscription-component').slideUp('fast');
        //            if (!isUnlimitedInput.is(':checked')) {
        //                $subscriptionEndDateDiv.slideDown('fast');
        //            }
        //        } else {
        //            modal.find('.subscription-component').slideDown('fast');
        //        }
        //    });

        //    $editionCombobox.trigger('change');
        //    toggleSubscriptionEndDateDiv();
        //    toggleIsInTrialPeriod();
        //};

            function save(successCallback) {
                debugger;
            if (!_$internalAuditActivityInformationForm.valid()) {
                return;
            }
                debugger;
                var MemberedActivityAuditor = [];// $('#MemberedOrganizationUnits').find('option').map(function () { return this.value }).get().join(", ");
                var MemberedActivityAuditTeam = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

                $("#MemberedActivityAuditor :selected").each(function () {
                    MemberedActivityAuditor.push(this.value);
                });
                $("#MemberedActivityAuditTeam :selected").each(function () {
                    MemberedActivityAuditTeam.push(this.value);
                });

                var internalAuditActivity = _$internalAuditActivityInformationForm.serializeFormToObject();
                internalAuditActivity.InternalAuditPlanId = $("#InternalAuditPlan_Id").val();
                internalAuditActivity.StartT = $("#InternalAuditActivity_StartTime").val();
                internalAuditActivity.EndT = $("#InternalAuditActivity_EndTime").val();
                internalAuditActivity.MemberedActivityAuditor = MemberedActivityAuditor;
                internalAuditActivity.MemberedActivityAuditTeam = MemberedActivityAuditTeam;

                internalAuditActivity.DayDate = $("#hfInternalAuditPlanActivity_DayDate").val();

            _modalManager.setBusy(true);
            _internalAuditActivitiesService.createOrEdit(
                internalAuditActivity
            ).done(function (data) {
                abp.notify.info(app.localize('SavedSuccessfully'));
              //  _modalManager.close();
                abp.event.trigger('app.createOrEditInternalAuditActivityModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        }

            $('#saveBtnA').click(function () {
                save(function () {
                 //   window.location = "/App/InternalAuditActivities";
                });
            });

            $('#saveAndNewBtnA').click(function () {
                save(function () {
                    if (!$('input[name=id]').val()) {//if it is create page
                        clearForm();
                    }
                });
            });
        };

           
    };
})(jQuery);