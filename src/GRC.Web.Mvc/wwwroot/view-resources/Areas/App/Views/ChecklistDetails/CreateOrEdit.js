(function () {
    $(function () {
        var _checklistDetailsService = abp.services.app.checklistDetails;
        var _checklistMastersService = abp.services.app.checklistMasters;
        var _checklistSubClausesService = abp.services.app.checklistSubClauses;
        var _checklistQuestionsService = abp.services.app.checklistQuestions;

        var _$checklistDetailInformationForm = $('form[name=ChecklistDetailInformationsForm]');
        _$checklistDetailInformationForm.validate();



        $(".collapse.show").each(function () {
            $(this).prev(".card-header").find(".fa").addClass("fa-minus").removeClass("fa-plus");
        });

        // Toggle plus minus icon on show hide of collapse element
        $(".collapse").on('show.bs.collapse', function () {
            $(this).prev(".card-header").find(".fa").removeClass("fa-plus").addClass("fa-minus");
        }).on('hide.bs.collapse', function () {
            $(this).prev(".card-header").find(".fa").removeClass("fa-minus").addClass("fa-plus");
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
        $(".select2").select2();
        //   $("#ChecklistMaster_ManagementSystemTypeId,.selectpicker").selectpicker()

        var $repeater = $('.repeater').repeater({
            repeaters: [{
                selector: '.inner-repeater',
                show: function () {
                    //$(this).find("select").select2()

                    //    $('.select2-container').remove();
                    //$(".sel").each(function () {

                    //    $('.sel').select2();
                    //    $('.select2-container').css('width', '100%');

                    //});

                    $(this).slideDown();
                },

                hide: function (deleteElement) {
                    debugger;
                    var params = [this];
                    var id = $(this).find("a")[1].id;

                    abp.message.confirm(
                        '',
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                debugger
                                _checklistMastersService.delete({
                                    id: checklistMaster.id
                                }).done(function () {
                                    $(this).slideUp(deleteElement);
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                });
                            }
                        }
                    );
                    //if (confirm('Are you sure you want to delete this element?')) {
                    //    $(this).slideUp(deleteElement);
                    //}
                },
                repeaters: [{
                    // (Required)
                    // Specify the jQuery selector for this nested repeater
                    selector: '.inner-repeater1',
                    ready: function () {
                        //$('.select2-container').remove();
                        //$('.sel').select2({
                        //    placeholder: "Placeholder text",
                        //    allowClear: true
                        //});
                        //  $('.select2-container').css('width', '100%');
                    },
                    show: function () {

                        // $(".selectpicker").selectpicker()
                        //$(this).find("select").select2()

                        //    $('.select2-container').remove();
                        //$(".sel").each(function () {

                        //    $('.sel').select2();
                        //    $('.select2-container').css('width', '100%');

                        //});

                        $(this).slideDown();
                        //$('.select2-container').remove();
                        //$('.sel').select2({
                        //    placeholder: "Placeholder text",
                        //    allowClear: true
                        //});
                        //$('.select2-container').css('width', '100%');
                    },

                    hide: function (deleteElement) {
                        debugger;
                        var params = [this];
                        var id = $(this).find("a")[1].id;

                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    debugger
                                    _checklistSubClausesService.delete({
                                        id: checklistSubClause.id
                                    }).done(function () {
                                        $(this).slideUp(deleteElement);
                                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    });
                                }
                            }
                        );
                        //if (confirm('Are you sure you want to delete this element?')) {
                        //    $(this).slideUp(deleteElement);
                        //}
                    },
                }]
            }],
            show: function () {


                $(this).slideDown();
            },

            hide: function (deleteElement) {
                debugger;
                var params = [this];
                var id = $(this).find("a")[1].id;

                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            debugger
                            _checklistQuestionsService.delete({
                                id: checklistQuestion.id
                            }).done(function () {
                                $(this).slideUp(deleteElement);
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );
                //if (confirm('Are you sure you want to delete this element?')) {
                //    $(this).slideUp(deleteElement);
                //}
            }
        });



        function save(successCallback) {
            if (!_$checklistDetailInformationForm.valid()) {
                return;
            }
            ChecklistMasterList = [];

            var checklistDetail = _$checklistDetailInformationForm.serializeFormToObject();
            for (i in checklistDetail.Repeated0) {
                var json = {};
                json["MainClauseTitle"] = checklistDetail.Repeated0[i].MainClauseTitle || '';
                ChecklistMasterList.push(json);
                ChecklistSubClause = [];

                for (j in checklistDetail.Repeated0[i].Repeated1) {
                    var json1 = {};
                    json1["SubClause"] = checklistDetail.Repeated0[i].Repeated1[j].ClauseNo || '';
                    ChecklistSubClause.push(json1);
                    ChecklistMasterList[i].ChecklistSubClause = ChecklistSubClause;
                    ChecklistQuestion = [];

                    for (k in checklistDetail.Repeated0[i].Repeated1[j].Repeated2) {
                        var json2 = {};
                        json2["Question"] = checklistDetail.Repeated0[i].Repeated1[j].Repeated2[k].Question || '';
                        ChecklistQuestion.push(json2);
                        ChecklistMasterList[i].ChecklistSubClause[j].ChecklistQuestion = ChecklistQuestion;
                        SelectedChecklistQuestionOrganizationProcess = [];
                        for (l in checklistDetail.Repeated0[i].Repeated1[j].Repeated2[k].OrganizationProcess) {
                            var json3 = {};
                            json3["OrganizationProcessId"] = checklistDetail.Repeated0[i].Repeated1[j].Repeated2[k].OrganizationProcess[l] || '';
                            SelectedChecklistQuestionOrganizationProcess.push(json3);
                            ChecklistMasterList[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess = SelectedChecklistQuestionOrganizationProcess;
                        }
                    }
                }
            }
            checklistDetail.ChecklistMasterList = ChecklistMasterList,
                abp.ui.setBusy();
            _checklistDetailsService.createOrEdit(
                checklistDetail
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditChecklistDetailModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$checklistDetailInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/ChecklistDetails";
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