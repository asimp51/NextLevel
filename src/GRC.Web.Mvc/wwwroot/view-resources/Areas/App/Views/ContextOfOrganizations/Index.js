(function () {
    $(function () {

        GetDepartments($('#organizationUnitId').val())
        GetCompanyInfo($('#organizationUnitId').val())

        var _$contextOfOrganizationsTable = $('#ContextOfOrganizationsTable');
        var _contextOfOrganizationsService = abp.services.app.contextOfOrganizations;
        var _biProcessesService = abp.services.app.bIProcesses;
        var _$biProcessInformationForm = null;
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ContextOfOrganizations.Create'),
            edit: abp.auth.hasPermission('Pages.ContextOfOrganizations.Edit'),
            'delete': abp.auth.hasPermission('Pages.ContextOfOrganizations.Delete')
        };



        var _viewContextOfOrganizationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ContextOfOrganizations/ViewcontextOfOrganizationModal',
            modalClass: 'ViewContextOfOrganizationModal'
        });

        var _createOrEditHModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/BIProcesses/AddOrEdit',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBIProcessModal'
        });
        $(document).on("click", ".addhazard", function () {
            var id = $(this).data("id");
            var activity = $(this).data("title");

            _createOrEditHModal.open({ id: id, Activityname: activity });

        });

        $('#organizationUnitId').on('change', function (e) {

            GetDepartments(id);
            GetCompanyInfo(id)

        });
        function GetDepartments(id) {


            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ContextOfOrganizations/GetDepartments',
                dataType: "html",
                data: { Id: id },
                async: false,
                success: function (data) {
                    debugger
                    abp.ui.clearBusy();
                    $("#Departments").html("");
                    $("#Departments").html(data);

                    GetContext($('div#myTab  a.active').attr('id'), $('div#myTab  a.active').data('title'))


                },
                error: function (data) {

                },
            });
        }

        function GetCompanyInfo(id) {
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ContextOfOrganizations/GetCompanyInfo',
                dataType: "html",
                data: { Id: id },
                async: false,
                success: function (data) {
                    debugger
                    abp.ui.clearBusy();
                    $("#CompanyInfo").html("");
                    $("#CompanyInfo").html(data);
                    var text = $("#organizationUnitId option:selected").text();
                    $("#OUName").val(text);

                    $('#kt_repeater_12').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {

                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            $(this).slideUp(deleteElement);


                        }
                    });

                    $('#kt_repeater_13').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {

                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            $(this).slideUp(deleteElement);


                        }
                    });
                },
                error: function (data) {

                },
            });
        }


        $(document).on("click", ".AIbutton10", function (e) {
            e.preventDefault();



            const company = $("#organizationUnitId option:selected").text();
            const country = $("#CountryId option:selected").text();
            const scope = $("#Scope").val();
            if (scope != "") {
                abp.ui.setBusy();
                const source = new EventSource(abp.appPath + `App/ContextOfOrganizations/GetResult?Company=${company}&Scope=${scope}&Country=${country}`);

                source.onmessage = function (event) {
                    if (event.data === "stop") {
                        abp.ui.clearBusy();
                        source.close(); // Stop the event source connection
                        return;
                    }

                    // Update DOM incrementally
                    $("#tableContainerHidden").text($("#tableContainerHidden").text() + event.data);

                    if (event.data.includes("</table>")) {
                        processCompleteTable();
                    }
                };


                source.onerror = function (error) {
                    console.error("Stream error occurred: ", error);
                    abp.ui.clearBusy();
                    source.close();
                };
            }
        });

        function processCompleteTable() {
            debugger;
            // Get the encoded HTML from hidden container
            var encodedHtml = $('#tableContainerHidden').html();

            // Decode HTML entities
            var decodedHtml = $('<div>').html(encodedHtml).text();

            // Clean up the content - remove markdown code blocks and text
            var tableContent = decodedHtml.replace(/```html/g, '')
                .replace(/```/g, '')
                .replace(/^[^<]*/, ''); // Remove any text before first <

            // Create a temporary container for parsing
            var $tempContainer = $('<div>').html(tableContent);

            // Find the first (outer) table - this has your custom header with images
            var $firstTable = $tempContainer.find('table').first();
            var $firstTableRows = $firstTable.find('tbody tr');

            // Remove the first <tr> element
            $firstTable.find('tbody tr').first().remove();

            // Append the remaining rows to the #tableContainer
            $('#tableContainer tbody').append($firstTableRows);

            // Extract the second table from the first table's tbody content
            //   var secondTableHtml = $tempContainer.find('table').eq(1);
            //   var $secondTable = $tempContainer.find('table').eq(1);

            //if ($secondTable.length) {
            //    // Get all rows from second table's tbody
            //    var $secondTableRows = $secondTable.find('tbody tr');

            //    // Clear the first table's tbody (removing the nested table)
            //    $firstTable.find('tbody').empty();

            //    // Append rows to first table's tbody
            //    $firstTable.find('tbody').append($secondTableRows);

            //    // Update the target container with the merged table
            //    $('#tableContainer').empty().append($firstTable.clone());
            //} else {
            //    console.error("No valid second table found in the content");
            //    // Fallback to original behavior if no nested table found
            //    var tables = $(tableContent).filter('table');
            //    if (tables.length > 0) {
            //        $('#tableContainer').empty().append(tables.first().clone());
            //    }
            //}
            $('#tableContainer table tbody')
                .attr('contenteditable', 'true')
                .css('min-height', '100px');

            // Optional: Add cell styling
            $('#tableContainer table td').css({
                'padding': '8px',
                'border': '1px solid #eee',
                'background-color': '#fff'
            });
            $('#tableContainer').on('click', '.fal.fa-trash', function (event) {
                event.preventDefault(); // Prevent default link behavior

                // Remove the row containing the clicked delete icon
                $(this).closest('tr').remove();
            });


            // Clean up
            $tempContainer.remove();
        }

        // Add click event to "Add New Row" button
        $('#addRowButton').on('click', function (event) {
            event.preventDefault(); // Prevent default link behavior
            // Find the number of existing rows to generate the next row number
            var rowCount = $('#tableContainer tbody tr').length + 1;

            // Create a new row with editable content
            var newRow = `
        <tr>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">${rowCount}</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">New Name</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">New Description</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">New Impact</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">New Opportunities</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);"><a class="fal fa-trash" href="#"></a></td>
        </tr>
    `;

            // Append the new row to the table body
            $('#tableContainer tbody').append(newRow);
            //}
            $('#tableContainer table tbody')
                .attr('contenteditable', 'true')
                .css('min-height', '100px');
        });

        // Add click event to delete icons
        $('#tableContainer').on('click', '.fal.fa-trash', function (event) {
            event.preventDefault(); // Prevent default link behavior

            // Remove the row containing the clicked delete icon
            $(this).closest('tr').remove();
        });
        function GetContext(target, title) {
            debugger;
            //   var previousTabId = $(e.relatedTarget).attr('id');
            $('#saveDiv1').data('id', target); //setter
            $('#saveDiv1').data('title', title); //setter
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ContextOfOrganizations/ContextBook',
                dataType: "html",
                data: { id: target },
                async: false,
                success: function (data) {
                    //debugger
                    abp.ui.clearBusy();
                    //    $("#v-pills-home" + previousTabId).html("");

                    $("#v-pills-home" + target).html("");
                    $("#v-pills-home" + target).html(data);

                    _$biProcessInformationForm = $('form[name=BIProcessInformationsForm]');
                    _$biProcessInformationForm.validate();

                    $('#kt_repeater_2').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            $(this).find("div[id='ion'").hide();

                            var repeaterItems = $('span[id="incrementH"]').length;
                            $(this).find("span[id='incrementH'").text(repeaterItems);
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            var params = [this];
                            debugger
                            var id = "";
                            if ($(this).find("input").length != 0) {
                                id = $(this).find("input").val();
                            }
                            if (id != "") {
                                abp.message.confirm(
                                    '',
                                    app.localize('AreYouSure'),
                                    function (isConfirmed) {
                                        if (isConfirmed) {
                                            _biProcessesService.delete({
                                                id: id
                                            }).done(function () {
                                                $(this).slideUp(deleteElement);
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });

                                                var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                                for (let i = 0; i < repeaterItems; i++) {
                                                    if ((parseInt(this.innerText) - 1) == i) {
                                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else if ((parseInt(this.innerText) - 1) < i) {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                                    }
                                                    else {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                                    }
                                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                }
                                            });
                                        }
                                    }
                                );
                            }
                            else {
                                $(this).slideUp(deleteElement);
                                var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                for (let i = 0; i < repeaterItems; i++) {
                                    if ((parseInt(this.innerText) - 1) == i) {
                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else if ((parseInt(this.innerText) - 1) < i) {
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                    }
                                    else {
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                    }
                                }
                            }
                        }
                    });


                    // record= data;
                    //$("#flipbook").turn({
                    //    width: 400,
                    //    height: 300,
                    //    autoCenter: true
                    //});

                },
                error: function (data) {

                },
            });
        }



        $(document).on('shown.bs.tab', 'a[data-toggle="pill"]', function (e) {
            var previousTabId = $(e.relatedTarget).attr('id');
            var target = $(e.target).attr("id");// activated tab
            var title = $(e.target).data("title"); // activated tab
            $('#saveDiv1').data('id', target); //setter
            $('#saveDiv1').data('title', title); //setter

            debugger;

            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ContextOfOrganizations/ContextBook',
                dataType: "html",
                data: { id: target },
                async: false,
                success: function (data) {
                    //debugger
                    abp.ui.clearBusy();

                    $("#v-pills-home" + previousTabId).html("");

                    $("#v-pills-home" + target).html("");
                    $("#v-pills-home" + target).html(data);


                    _$biProcessInformationForm = $('form[name=BIProcessInformationsForm]');
                    _$biProcessInformationForm.validate();

                    $('#kt_repeater_2').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            $(this).find("div[id='ion'").hide();

                            var repeaterItems = $('span[id="incrementH"]').length;
                            $(this).find("span[id='incrementH'").text(repeaterItems);
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            var params = [this];
                            debugger
                            var id = "";
                            if ($(this).find("input").length != 0) {
                                id = $(this).find("input").val();
                            }
                            if (id != "") {
                                abp.message.confirm(
                                    '',
                                    app.localize('AreYouSure'),
                                    function (isConfirmed) {
                                        if (isConfirmed) {
                                            _biProcessesService.delete({
                                                id: id
                                            }).done(function () {
                                                $(this).slideUp(deleteElement);
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });

                                                var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                                for (let i = 0; i < repeaterItems; i++) {
                                                    if ((parseInt(this.innerText) - 1) == i) {
                                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else if ((parseInt(this.innerText) - 1) < i) {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                                    }
                                                    else {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                                    }
                                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                }
                                            });
                                        }
                                    }
                                );
                            }
                            else {
                                $(this).slideUp(deleteElement);
                                var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                for (let i = 0; i < repeaterItems; i++) {
                                    if ((parseInt(this.innerText) - 1) == i) {
                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else if ((parseInt(this.innerText) - 1) < i) {
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                    }
                                    else {
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                    }
                                }
                            }
                        }
                    });

                    // record= data;
                    //$("#flipbook").turn({
                    //    width: 400,
                    //    height: 300,
                    //    autoCenter: true
                    //});

                },
                error: function (data) {

                },
            });




        });

        $(document).on("click", ".save-button", function () {

            if (!_$biProcessInformationForm.valid()) {
                return;
            }
            if ($('#BIProcess_BIDepartmentId').prop('required') && $('#BIProcess_BIDepartmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BIDepartment')));
                return;
            }



            var biProcess = _$biProcessInformationForm.serializeFormToObject();

            Processes = [];
            for (i in biProcess.Repeated) {
                debugger;
                var json = {};
                json["Id"] = biProcess.Repeated[i].BIProcessId || '0';
                json["Title"] = biProcess.Repeated[i].Title || '';

                Processes.push(json);
            }

            biProcess.BIProcesses = Processes;


            abp.ui.setBusy();
            _biProcessesService.createOrEdit(
                biProcess
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                //  GetDepartments($('#organizationUnitId').val());
                // _modalManager.close();
                //  abp.event.trigger('app.createOrEditBIProcessModalSaved');
                // abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });
                // location.reload();

            }).always(function () {
                abp.ui.clearBusy();
            });
        })
        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$contextOfOrganizationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _contextOfOrganizationsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ContextOfOrganizationsTableFilter').val(),
                        questionFilter: $('#QuestionFilterId').val(),
                        answerFilter: $('#AnswerFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 0,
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
                                    window.location = "/App/ContextOfOrganizations/ViewContextOfOrganization/" + data.record.contextOfOrganization.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/ContextOfOrganizations/CreateOrEdit/" + data.record.contextOfOrganization.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteContextOfOrganization(data.record.contextOfOrganization);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "contextOfOrganization.question",
                    name: "question"
                },
                {
                    targets: 2,
                    data: "contextOfOrganization.answer",
                    name: "answer"
                }
            ]
        });

        function getContextOfOrganizations() {
            dataTable.ajax.reload();
        }

        function deleteContextOfOrganization(contextOfOrganization) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _contextOfOrganizationsService.delete({
                            id: contextOfOrganization.id
                        }).done(function () {
                            getContextOfOrganizations(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });



        $('#ExportToExcelButton').click(function () {
            _contextOfOrganizationsService
                .getContextOfOrganizationsToExcel({
                    filter: $('#ContextOfOrganizationsTableFilter').val(),
                    questionFilter: $('#QuestionFilterId').val(),
                    answerFilter: $('#AnswerFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditContextOfOrganizationModalSaved', function () {
            getContextOfOrganizations();
        });

        $('#GetContextOfOrganizationsButton').click(function (e) {
            e.preventDefault();
            getContextOfOrganizations();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getContextOfOrganizations();
            }
        });
    });

})();


(function () {
    $(function () {
        var _contextOfOrganizationsService = abp.services.app.contextOfOrganizations;

        var _$contextOfOrganizationInformationForm = $('form[name=ContextOfOrganizationInformationsForm]');
        _$contextOfOrganizationInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        //$('.repeater').repeater({
        //    initEmpty: false,



        //    show: function () {

        //        $(this).slideDown();
        //    },

        //    hide: function (deleteElement) {
        //        if (confirm('Are you sure you want to delete this element?')) {
        //            $(this).slideUp(deleteElement);
        //        }
        //    }
        //});


        function save(successCallback) {
            if (!_$contextOfOrganizationInformationForm.valid()) {
                return;
            }
            debugger;
            var contextOfOrganization = _$contextOfOrganizationInformationForm.serializeFormToObject();
            context = [];
            for (i in contextOfOrganization.Repeated) {
                var json = {};
                json["Id"] = contextOfOrganization.Repeated[i].Id || '';
                json["Question"] = contextOfOrganization.Repeated[i].question || '';
                json["Answer"] = contextOfOrganization.Repeated[i].answer || '';
                context.push(json);
            }

            abp.ui.setBusy();
            _contextOfOrganizationsService.createOrEdit(
                context
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditContextOfOrganizationModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$contextOfOrganizationInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/ContextOfOrganizations";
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