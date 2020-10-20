(function () {
    $(function () {
        var _checklistMastersService = abp.services.app.checklistMasters;

        var _$checklistMasterInformationForm = $('form[name=ChecklistMasterInformationsForm]');
        _$checklistMasterInformationForm.validate();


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

        $("#ChecklistMaster_ManagementSystemTypeId").select2()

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
                    if (confirm('Are you sure you want to delete this element?')) {
                        $(this).slideUp(deleteElement);
                    }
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
                        if (confirm('Are you sure you want to delete this element?')) {
                            $(this).slideUp(deleteElement);
                        }
                    },
                }]
            }],
            show: function () {


                $(this).slideDown();
            },

            hide: function (deleteElement) {
                if (confirm('Are you sure you want to delete this element?')) {
                    $(this).slideUp(deleteElement);
                }
            }
        });

        //var $repeater = $('.repeater').repeater({
        //    repeaters: [{
        //        selector: '.inner-repeater',
        //        repeaters: [{
        //            selector: '.deep-inner-repeater'
        //        }]
        //    }]
        //});

        //$repeater.setList([
        //    {
        //        'text-input': 'Clothing',
        //        'inner-list': [
        //            {
        //                'inner-text-input': 'Shirts',
        //                'deep-inner-list': [
        //                    {
        //                        'inner-text-input': 'Red Shirts'
        //                    },
        //                    {
        //                        'inner-text-input': 'Green Shirts'
        //                    }
        //                ]
        //            },
        //            {
        //                'inner-text-input': 'Trousers',
        //                'deep-inner-list': [
        //                    {
        //                        'inner-text-input': 'Long Trousers'
        //                    },
        //                    {
        //                        'inner-text-input': 'Short Trousers'
        //                    }
        //                ]
        //            }
        //        ]
        //    },
        //    {
        //        'text-input': 'Accessories',
        //        'inner-list': [
        //            {
        //                'inner-text-input': 'Hats',
        //                'deep-inner-list': [
        //                    {
        //                        'inner-text-input': 'Cowboy Hats'
        //                    },
        //                    {
        //                        'inner-text-input': 'Animal Fur Hats'
        //                    }
        //                ]
        //            }
        //        ]
        //    },
        //]);

        function save(successCallback) {
            if (!_$checklistMasterInformationForm.valid()) {
                return;
            }
            debugger;
            ChecklistMasterList = [];
            ChecklistSubClause = [];
            ChecklistQuestion = [];
            SelectedChecklistQuestionOrganizationProcess = [];


            var checklistMaster = _$checklistMasterInformationForm.serializeFormToObject();


            // converting to formname:formvalue format
            //$.each(_$checklistMasterInformationForm.serializeArray(), function (i, field) {
            //    json[field.name] = field.value || '';
            //});
            checklistMaster.ManagementSystemTypeId = $("#ChecklistMaster_ManagementSystemTypeId").val();
            for (i in checklistMaster.Repeated0) {
                var json = {};
                json["MainClauseTitle"] = checklistMaster.Repeated0[i].MainClause || '';
                json["ManagementSystemTypeId"] = checklistMaster.ManagementSystemTypeId || '';
                json["Count"] = i || '';

                ChecklistMasterList.push(json);
                for (j in checklistMaster.Repeated0[i].Repeated1) {
                    var json1 = {};
                    json1["SubClause"] = checklistMaster.Repeated0[i].Repeated1[j].ClauseNo || '';
                    json1["Count"] = i || ''
                    ChecklistSubClause.push(json1);
                    for (k in checklistMaster.Repeated0[i].Repeated1[j].Repeated2) {
                        var json2 = {};
                        json2["Question"] = checklistMaster.Repeated0[i].Repeated1[j].Repeated2[k].Question || '';
                        json2["Count"] = j || '';
                        ChecklistQuestion.push(json2);
                        for (l in checklistMaster.Repeated0[i].Repeated1[j].Repeated2[k].OrganizationProcess) {
                            var json3 = {};
                            json3["OrganizationProcessId"] = checklistMaster.Repeated0[i].Repeated1[j].Repeated2[k].OrganizationProcess[l] || '';
                            json3["Count"] = k || '';
                            SelectedChecklistQuestionOrganizationProcess.push(json2);
                        }
                    }
                }
            }
            checklistMaster.ChecklistMasterList = ChecklistMasterList,
                checklistMaster.ChecklistSubClause = ChecklistSubClause,
                checklistMaster.ChecklistQuestion = ChecklistQuestion,
                checklistMaster.SelectedChecklistQuestionOrganizationProcess = SelectedChecklistQuestionOrganizationProcess,
                abp.ui.setBusy();
            _checklistMastersService.createOrEdit(
                checklistMaster

            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditChecklistMasterModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$checklistMasterInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/ChecklistMasters";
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