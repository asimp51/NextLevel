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
            if ($tableID.find('tbody tr').length === 0)
            {
                $('tbody').append(newTr);
            }
            $tableID.find('table').append($clone);
    });
    $tableID.on('click', '.table-remove', function () { $(this).parents('tr').detach(); });
    $tableID.on('click', '.table-up', function () {
        const $row = $(this).parents('tr');
        if($row.index() === 0) { return; } $row.prev().before($row.get(0));
    });
        $tableID.on('click','.table-down', function () {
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
            if (!_$checklistDetailInformationForm.valid()) {
                return;
            }
            ChecklistMasters = [];

            var checklistDetail = _$checklistDetailInformationForm.serializeFormToObject();
            var table = document.getElementById('checklist');
            var rows = table.getElementsByTagName('tr');
            for (var i = 1; i < rows.length; i++) {

                rows[i].i = i;
                rows[i].onclick = function () {

                    ocb = table.rows[this.i].cells[0].innerHTML;
                    area = table.rows[this.i].cells[1].innerHTML;
                    name = table.rows[this.i].cells[2].innerHTML;
                    cell = table.rows[this.i].cells[3].innerHTML;
                    nick = table.rows[this.i].cells[4].innerHTML;
                    alert('ocb: ' + ocb + ' area: ' + area + ' name: ' + name + ' cell: ' + cell + ' nick: ' + nick);
                };
            }
            for (i in checklistDetail.Repeated0) {
                var json = {};
                json["MainClauseTitle"] = checklistDetail.Repeated0[i].MainClauseTitle || '';
                ChecklistMasters.push(json);
                ChecklistSubClause = [];

                for (j in checklistDetail.Repeated0[i].Repeated1) {
                    var json1 = {};
                    json1["SubClause"] = checklistDetail.Repeated0[i].Repeated1[j].ClauseNo || '';
                    ChecklistSubClause.push(json1);
                    ChecklistMasters[i].ChecklistSubClauses = ChecklistSubClause;
                    ChecklistQuestion = [];

                    for (k in checklistDetail.Repeated0[i].Repeated1[j].Repeated2) {
                        var json2 = {};
                        json2["Question"] = checklistDetail.Repeated0[i].Repeated1[j].Repeated2[k].Question || '';
                        ChecklistQuestion.push(json2);
                        ChecklistMasters[i].ChecklistSubClauses[j].ChecklistQuestions = ChecklistQuestion;
                        SelectedChecklistQuestionOrganizationProcess = [];
                        for (l in checklistDetail.Repeated0[i].Repeated1[j].Repeated2[k].OrganizationProcess) {
                            var json3 = {};
                            json3["OrganizationProcessId"] = checklistDetail.Repeated0[i].Repeated1[j].Repeated2[k].OrganizationProcess[l] || '';
                            SelectedChecklistQuestionOrganizationProcess.push(json3);
                            ChecklistMasters[i].ChecklistSubClauses[j].ChecklistQuestions[k].ChecklistQuestionOrganizationProcesses = SelectedChecklistQuestionOrganizationProcess;
                        }
                    }
                }
            }
            checklistDetail.ChecklistMasters = ChecklistMasters,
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