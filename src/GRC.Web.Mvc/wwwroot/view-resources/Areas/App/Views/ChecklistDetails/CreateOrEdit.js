(function () {
    $(function () {
        var _checklistDetailsService = abp.services.app.checklistDetails;
        var _checklistMastersService = abp.services.app.checklistMasters;
        var _checklistSubClausesService = abp.services.app.checklistSubClauses;
        var _checklistQuestionsService = abp.services.app.checklistQuestions;

        var _$checklistDetailInformationForm = $('form[name=ChecklistDetailInformationsForm]');
        _$checklistDetailInformationForm.validate();


        const $tableID = $('#table'); const $BTN = $('#export-btn'); const $EXPORT = $('#export');
        const newTr = `<tr class="hide">
  <td class="pt-3-half" contenteditable="true">Example</td>
  <td class="pt-3-half" contenteditable="true">Example</td>
  <td class="pt-3-half" contenteditable="true">Example</td>
  <td class="pt-3-half" contenteditable="true">Example</td>
  <td class="pt-3-half" contenteditable="true">Example</td>
  <td class="pt-3-half">
    <span class="table-up"
      ><a href="#!" class="indigo-text"
        ><i class="fas fa-long-arrow-alt-up" aria-hidden="true"></i></a
    ></span>
    <span class="table-down"
      ><a href="#!" class="indigo-text"
        ><i class="fas fa-long-arrow-alt-down" aria-hidden="true"></i></a
    ></span>
  </td>
  <td>
    <span class="table-remove"
      ><button
        type="button"
        class="btn btn-danger btn-rounded btn-sm my-0 waves-effect waves-light"
      >
        Remove
      </button></span
    >
  </td>
</tr>`;
        $('.table-add').on('click', 'i', () => {
            const $clone = $tableID.find('tbody tr').last().clone(true).removeClass('hide table-line');
            if ($tableID.find('tbody tr').length === 0) {
                $('tbody').append(newTr);
            }
            $tableID.find('table').append($clone);
        });
        $tableID.on('click', '.table-remove', function () { $(this).parents('tr').detach(); });
        $tableID.on('click', '.table-up', function () {
            const $row = $(this).parents('tr');
            if ($row.index() === 0) { return; } $row.prev().before($row.get(0));
        });
        $tableID.on('click', '.table-down', function () {
            const $row = $(this).parents('tr');
            $row.next().after($row.get(0));
        }); // A few jQuery helpers for exporting only jQuery.fn.pop = [].pop;

        jQuery.fn.shift = [].shift; $BTN.on('click', () => {
            const $rows = $tableID.find('tr:not(:hidden)'); const headers = []; const data = []; // Get the headers(add special header logic here) 
            $($rows.shift()).find('th:not(:empty)').each(function () {
                headers.push($(this).text().toLowerCase());
            }); // Turn all existing rows into a loopable array
            $rows.each(function () {
                const $td = $(this).find('td'); const h = {}; // Use the headers from earlier to name our hash keys 
                headers.forEach((header, i) => {
                    h[header] =
                        $td.eq(i).text();
                }); data.push(h);
            }); // Output the result
            $EXPORT.text(JSON.stringify(data));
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
            $('html, body').animate({
                'scrollTop': $(".anidiv").offset().top
            }, 500);
            if (!_$checklistDetailInformationForm.valid()) {
                return;
            }
            if (!(document.getElementById('IsProcess').checked) && !(document.getElementById('IsClause').checked)) {
                abp.notify.warn(app.localize('SelecttheChecklistType'));

                return;
            }
            ChecklistMasters = [];
            debugger;
            var checklistDetail = _$checklistDetailInformationForm.serializeFormToObject();
            var table = document.getElementById('checklist');
            var rowCount = $("#checklist tr").length;
            var colCount = $("#checklist tr th").length;
            var OrProcess = []
            var a = -1;
            var b = -1;
            var c = -1;
            var d = 0;
            for (var i = 0; i < 1; i++) {
                for (var jw = 6; jw < colCount; jw++) {
                    var OrProcessjson = {}

                    OrProcessjson["OrganizationProcessName"] = table.rows[i].cells[jw].innerHTML;
                    OrProcess.push(OrProcessjson);

                }
            }
            var jsonCL = {};
            var havequestions = false;

            //  json["MainClauseTitle"] = checklistDetail.Repeated0[i].MainClauseTitle || '';

            for (var i = 1; i < rowCount; i++) {

                if (table.rows[i].cells[0].innerHTML != "") {
                    checklistDetail.ChecklistName = table.rows[i].cells[0].innerHTML;
                    checklistDetail.Description = table.rows[i].cells[1].innerHTML;

                }

                for (var w = 2; w < colCount; w++) {
                    debugger;

                    if (w == 2) {
                        if (table.rows[i].cells[w].innerHTML != "") {
                            a++;
                            var jsonCM = {};
                            jsonCM["MainClauseTitle"] = table.rows[i].cells[w].innerHTML;
                            ChecklistMasters.push(jsonCM);
                            ChecklistSubClause = [];
                            b = -1;
                        }
                    }
                    if (w == 3) {
                        if (table.rows[i].cells[w].innerHTML != "") {
                            b++;
                            var jsonSC = {};
                            jsonSC["SubClause"] = table.rows[i].cells[w].innerHTML;
                            ChecklistSubClause.push(jsonSC);
                            ChecklistMasters[a].ChecklistSubClauses = ChecklistSubClause;
                            ChecklistQuestion = [];
                            c = -1
                        }
                    }
                    $('#checklist').find('tr:eq(' + i + ')').find('td:gt(4)').each(function (c, cell) {
                        if ($(cell).text() != "")
                            havequestions = true;
                    })
                    if (havequestions) {
                        if (w >= 4) {
                            //  if (table.rows[i].cells[w].innerHTML != "") {
                            var jsonQ = {};
                            if (w == 4 && table.rows[i].cells[5].innerHTML != "") {
                                jsonQ["Question"] = table.rows[i].cells[4].innerHTML;
                                jsonQ["IsClauseQuestion"] = true;

                                ChecklistQuestion.push(jsonQ);
                                ChecklistMasters[a].ChecklistSubClauses[b].ChecklistQuestions = ChecklistQuestion;
                            }
                            else if (w > 5 && table.rows[i].cells[w].innerHTML != "" && table.rows[i].cells[5].innerHTML == "") {
                                jsonQ["Question"] = table.rows[i].cells[4].innerHTML;
                                jsonQ["IsClauseQuestion"] = false;
                                ChecklistQuestion.push(jsonQ);
                                ChecklistMasters[a].ChecklistSubClauses[b].ChecklistQuestions = ChecklistQuestion;
                            }
                            SelectedChecklistQuestionOrganizationProcess = [];
                            if ((w == 4 && table.rows[i].cells[5].innerHTML != "") || (w > 5 && table.rows[i].cells[w].innerHTML != "" && table.rows[i].cells[5].innerHTML == "")) {
                                c++;

                            }
                            //  }
                        }
                        if (w > 5 && w < colCount) {
                            if (table.rows[i].cells[w].innerHTML != "") {
                                var jsonOP = {};

                                jsonOP["OrganizationProcessId"] = $("#j-" + w).data("id");
                                jsonOP["OrganizationProcessName"] = table.rows[0].cells[w].innerHTML;

                                SelectedChecklistQuestionOrganizationProcess.push(jsonOP);
                                ChecklistMasters[a].ChecklistSubClauses[b].ChecklistQuestions[c].ChecklistQuestionOrganizationProcesses = SelectedChecklistQuestionOrganizationProcess;
                            }
                        }
                    }
                    //else {
                    //    break;
                    //}
                }
            }
            //for (i in checklistDetail.Repeated0) {
            //    var json = {};
            //    json["MainClauseTitle"] = checklistDetail.Repeated0[i].MainClauseTitle || '';
            //    ChecklistMasters.push(json);
            //    ChecklistSubClause = [];

            //    for (j in checklistDetail.Repeated0[i].Repeated1) {
            //        var json1 = {};
            //        json1["SubClause"] = checklistDetail.Repeated0[i].Repeated1[j].ClauseNo || '';
            //        ChecklistSubClause.push(json1);
            //        ChecklistMasters[i].ChecklistSubClauses = ChecklistSubClause;
            //        ChecklistQuestion = [];

            //        for (k in checklistDetail.Repeated0[i].Repeated1[j].Repeated2) {
            //            var json2 = {};
            //            json2["Question"] = checklistDetail.Repeated0[i].Repeated1[j].Repeated2[k].Question || '';
            //            ChecklistQuestion.push(json2);
            //            ChecklistMasters[i].ChecklistSubClauses[j].ChecklistQuestions = ChecklistQuestion;
            //            SelectedChecklistQuestionOrganizationProcess = [];
            //            for (l in checklistDetail.Repeated0[i].Repeated1[j].Repeated2[k].OrganizationProcess) {
            //                var json3 = {};
            //                json3["OrganizationProcessId"] = checklistDetail.Repeated0[i].Repeated1[j].Repeated2[k].OrganizationProcess[l] || '';
            //                SelectedChecklistQuestionOrganizationProcess.push(json3);
            //                ChecklistMasters[i].ChecklistSubClauses[j].ChecklistQuestions[k].ChecklistQuestionOrganizationProcesses = SelectedChecklistQuestionOrganizationProcess;
            //            }
            //        }
            //    }
            //}
            checklistDetail.ChecklistMasters = ChecklistMasters;
            checklistDetail.OrganizationProcesses = OrProcess;

            //    checklistDetail.Jsonstring = JSON.stringify(ChecklistMasters);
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
                window.location = "/App/InternalAuditSchedules/Setup";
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