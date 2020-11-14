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
            $('.button-voice button').on('click', function (e) {
                e.preventDefault();
                startVoiceRecognition();
            });
            /** SPEECH WEB API **/
            if (!('webkitSpeechRecognition' in window)) {
                $('.button-voice').hide();
            } else {
                $('.button-voice').fadeOut('slow/400/fast', function () {
                    $('.button-voice').fadeIn('slow/400/fast', function () {

                    });
                });

                const SpeechRecognition = webkitSpeechRecognition;
                const SpeechGrammarList = webkitSpeechGrammarList;
                const SpeechRecognitionEvent = webkitSpeechRecognitionEvent;
                const recognition = new SpeechRecognition();
                const speechRecognitionList = new SpeechGrammarList();

                recognition.lang = abp.localization.currentLanguage.name; //(language == 'bh-en') ? 'en' : 'ar';
                recognition.interimResults = true;
                recognition.continuous = true; 
                recognition.maxAlternatives = 1;
                recognition.onresult = function (e) {
                    const result = e.results[e.results.length - 1][0].transcript;
                    updateResult(result);
                }
                recognition.onerror = function (e) {
                    //console.error(e);
                    updateErrorResult(e);
                }

                recognition.onend = function (e) {
                    //console.log('recognition end.');
                }

                var updateResult = function (result) {
                    $("#InternalAuditActivity_Description").val(result);
               //     showSearchResults(result);
                }
                var updateErrorResult = function (result) {
                    //$(searchBoxSelector).val('Please Try again');
                }

                var startVoiceRecognition = function () {
                    recognition.start();
                }
            }



            modal.find("#MemberedActivityAuditor,#MemberedActivityAuditTeam").selectpicker()

            modal.find(".modal-title").append(" - " + $("#hfInternalAuditPlanActivity_DayDate").val())

     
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
                }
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