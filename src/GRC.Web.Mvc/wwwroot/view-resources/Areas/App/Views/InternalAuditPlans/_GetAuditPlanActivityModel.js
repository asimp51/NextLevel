var CreateOrEditAuditActivityModal = (function ($) {
    debugger;
    app.modals.CreateOrEditAuditActivityModal = function () {

        var _modalManager;
        var _$internalAuditActivitiesTable = $('#InternalAuditActivitiesTable');

        var _internalAuditActivitiesService = abp.services.app.internalAuditActivities;

        var _$internalAuditActivityInformationForm =null
        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditActivities.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditActivities.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditActivities.Delete')
        };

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
            modal.find("#MemberedActivityAuditor,#MemberedActivityAuditTeam").selectpicker()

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
                if (typeof (successCallback) === 'function') {
                    debugger;
                    successCallback();
            }).always(function () {
                _modalManager.setBusy(false);
            });
        }

            $('#saveBtnA').click(function () {
                save(function () {
                    getInternalAuditActivities()
                 //   window.location = "/App/InternalAuditActivities";
                });
            });

            $('#saveAndNewBtnA').click(function () {
                save(function () {
                    getInternalAuditActivities()
                    if (!$('input[name=id]').val()) {//if it is create page
                        clearForm();
                    }
                });
            });



            //var getDateFilter = function (element) {
            //    if (element.data("DateTimePicker").date() == null) {
            //        return null;
            //    }
            //    return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
            //}

            var dataTable = _$internalAuditActivitiesTable.DataTable({
                paging: true,
                serverSide: true,
                responsive: true,
                processing: true,
                order: [[0, "asc"]],
                listAction: {
                    ajaxFunction: _internalAuditActivitiesService.getAll,
                    inputFilter: function () {
                        return {
                            InternalAuditPlanIdFilter:$('#InternalAuditPlan_Id').val()
                    //        filter: $('#InternalAuditActivitiesTableFilter').val(),
                    //        minStartTimeFilter: getDateFilter($('#MinStartTimeFilterId')),
                    //        maxStartTimeFilter: getDateFilter($('#MaxStartTimeFilterId')),
                    //        minEndTimeFilter: getDateFilter($('#MinEndTimeFilterId')),
                    //        maxEndTimeFilter: getDateFilter($('#MaxEndTimeFilterId')),
                    //        descriptionFilter: $('#DescriptionFilterId').val(),
                    //        minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
                    //        maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val()
                        };
                    }
                },
                order: [[0, 'asc']],
                rowGroup: {
                    dataSrc: 0
                },
                columnDefs: [
                    {
                       // width: 120,
                        targets: -1,
                        data: null,
                        orderable: false,
                        autoWidth: false,
                        defaultContent: '',
                        rowAction: {
                            cssClass: 'btn btn-brand dropdown-toggle',
                            text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                            items: [
                                {

                                    text: app.localize('View'),
                                    action: function (data) {
                                        window.location = "/App/InternalAuditActivities/ViewInternalAuditActivity/" + data.record.internalAuditActivity.id;
                                    }
                                },
                                {
                                    text: app.localize('Edit'),
                                    visible: function () {
                                        return _permissions.edit;
                                    },
                                    action: function (data) {
                                        window.location = "/App/InternalAuditActivities/CreateOrEdit/" + data.record.internalAuditActivity.id;
                                    }
                                },
                                {
                                    text: app.localize('Delete'),
                                    visible: function () {
                                        return _permissions.delete;
                                    },
                                    action: function (data) {
                                        deleteInternalAuditActivity(data.record.internalAuditActivity);
                                    }
                                }]
                        }
                    },
                    {
                        targets: 0,
                        visible:false,
                        data: "internalAuditActivity.dayDate",
                        name: "dayDate",
                        render: function (dayDate) {
                            if (dayDate) {
                                return moment(dayDate).format('MMMM Do YYYY');
                            }
                            return "";
                        }
                    },
                    {
                        targets: 1,
                        data: "internalAuditActivity.startTime",
                        name: "startTime",
                        format: 'HH:mm A'
                        //render: function (startTime) {
                        //    debugger;
                        //    if (startTime) {
                        //        return moment(startTime).format('HH:mm');
                        //    }
                        //    return "";
                        //}

                    },
                    {
                        targets: 2,
                        data: "internalAuditActivity.endTime",
                        name: "endTime",
                        format: 'HH:mm A'
                        //render: function (endTime) {
                        //    if (endTime) {
                        //        return moment(endTime).format('hh:mm');
                        //    }
                        //    return "";
                        //}

                    },
                    {
                        targets: 3,
                        data: "internalAuditActivity.description",
                        name: "description"
                    },
                 
                ],

                // drawCallback: function (settings) {
                //    var api = this.api();
                //    var rows = api.rows({ page: 'current' }).nodes();
                //    var last = null;

                //     api.column(0, { page: 'current' }).data().each(function (group, i) {
                //         debugger;
                //        if (last !== group) {

                //            $(rows).eq(i).before(
                //                '<tr class="group"><td colspan="4" style="BACKGROUND-COLOR:#9B784E;font-weight:700;color:#FFF;">' + moment(group).format('MMMM Do YYYY')  + '</td></tr>'
                //            );

                //            last = group;
                //        }
                //    });
                //}
            });

            function getInternalAuditActivities() {
                dataTable.ajax.reload();
            }

            function deleteInternalAuditActivity(internalAuditActivity) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _internalAuditActivitiesService.delete({
                                id: internalAuditActivity.id
                            }).done(function () {
                                getInternalAuditActivities(true);
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );
            }
        };

           
    };
})(jQuery);