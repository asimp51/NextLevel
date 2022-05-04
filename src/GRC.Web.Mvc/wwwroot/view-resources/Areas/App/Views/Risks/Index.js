(function () {
    $(function () {

        var _$risksTable = $('#RisksTable');
        var _risksService = abp.services.app.risks;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Risks.Create'),
            edit: abp.auth.hasPermission('Pages.Risks.Edit'),
            'delete': abp.auth.hasPermission('Pages.Risks.Delete')
        };



        var _viewRiskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/ViewriskModal',
            modalClass: 'ViewRiskModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$risksTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _risksService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RisksTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minRiskTypeFilter: $('#MinRiskTypeFilterId').val(),
                        maxRiskTypeFilter: $('#MaxRiskTypeFilterId').val(),
                        minRiskScopeFilter: $('#MinRiskScopeFilterId').val(),
                        maxRiskScopeFilter: $('#MaxRiskScopeFilterId').val(),
                        //minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
                        //maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                    };
                }
            },

            "fnCreatedRow": function (nRow, aData, iDataIndex) {
                $(nRow).attr('id', "Ri" + aData.risk.id);
            },
            dom:
                /*	--- Layout Structure 
                    --- Options
                    l	-	length changing input control
                    f	-	filtering input
                    t	-	The table!
                    i	-	Table information summary
                    p	-	pagination control
                    r	-	processing display element
                    B	-	buttons
                    R	-	ColReorder
                    S	-	Select

                    --- Markup
                    < and >				- div element
                    <"class" and >		- div with a class
                    <"#id" and >		- div with an ID
                    <"#id.class" and >	- div with an ID and a class

                    --- Further reading
                    https://datatables.net/reference/option/dom
                    --------------------------------------
                 */
                "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
                "<'row'<'col-sm-12'tr>>" +
                "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            buttons: [
                //{
                //    text: app.localize('CreateNewDocument'),
                //    titleAttr: app.localize('CreateNewDocument'),
                //    className: 'btn btn-success btn-sm mr-1 create'
                //},
                {
                    extend: 'colvis',
                    text: 'Column Visibility',
                    titleAttr: 'Col visibility',
                    className: 'btn-outline-default'
                },
                {
                    extend: 'pdfHtml5',
                    text: 'PDF',
                    titleAttr: 'Generate PDF',
                    className: 'btn-outline-danger btn-sm mr-1'
                },
                {
                    extend: 'excelHtml5',
                    text: 'Excel',
                    titleAttr: 'Generate Excel',
                    className: 'btn-outline-success btn-sm mr-1'
                },
                //{
                //    extend: 'csvHtml5',
                //    text: 'CSV',
                //    titleAttr: 'Generate CSV',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                //{
                //    extend: 'copyHtml5',
                //    text: 'Copy',
                //    titleAttr: 'Copy to clipboard',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                {
                    extend: 'print',
                    text: 'Print',
                    titleAttr: 'Print Table',
                    className: 'btn-outline-primary btn-sm'
                }

            ],
            columnDefs: [
                {
                    targets: 4,
                    title: 'Actions',
                    orderable: false,
                    render: function (data, type, full, meta) {

                        return `
                            <div class='d-flex'>
                            <a href='javascript:void(0);' class='btn btn-sm  btn-icon btn-inline-block mr-1 deletedata' title='Delete Record' data-id="${full.risk.id}">
                                 <i class=\"fal fa-trash\"></i>
                             </a>
                            <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='/App/Risks/CreateOrEdit/${full.risk.id}' title='Go to Meeting'>
                                 <i class=\"fal fa-edit\"></i>
                            </a>
                       
                        </div>`;

                    }
                },

                //           {
                //               width: 120,
                //               targets: 0,
                //               data: null,
                //               orderable: false,
                //               autoWidth: false,
                //               defaultContent: '',
                //               rowAction: {
                //                   cssClass: 'btn btn-brand dropdown-toggle',
                //                   text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                //                   items: [
                //	//{
                // //                          text: app.localize('View'),
                // //                          action: function (data) {
                // //                              window.location="/App/Risks/ViewRisk/" + data.record.risk.id;
                // //                          }
                // //                  },
                //	{
                //                       text: app.localize('Edit'),
                //                       visible: function () {
                //                           return _permissions.edit;
                //                       },
                //                       action: function (data) {
                //                       window.location="/App/Risks/CreateOrEdit/" + data.record.risk.id;                                
                //                       }
                //                   }, 
                //	{
                //                       text: app.localize('Delete'),
                //                       visible: function () {
                //                           return _permissions.delete;
                //                       },
                //                       action: function (data) {
                //                           deleteRisk(data.record.risk);
                //                       }
                //                   }]
                //               }
                //           },
                {
                    'targets': 0,
                    "class": 'details-control',
                    "orderable": false,
                    "data": null,
                    "defaultContent": ''

                    // 'targets': 0,

                    //'render': function (data, type, row, meta) {
                    //    if (type === 'display') {
                    //        data = '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>';
                    //    }

                    //    return data;
                    //},
                    //'checkboxes': {
                    //    'selectRow': true,
                    //    'selectAllRender': '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>'
                    //}
                },
                {
                    targets: 1,
                    data: "risk.title",
                    name: "title"
                },
                //{
                //	targets: 2,
                //	 data: "risk.description",
                //	 name: "description"   
                //},
                //{
                //	targets: 3,
                //	 data: "risk.riskType",
                //	 name: "riskType"   
                //},
                //{
                //	targets: 4,
                //	 data: "risk.riskScope",
                //	 name: "riskScope"   
                //},
                //{
                //	targets: 5,
                //	 data: "risk.dueDate",
                //	 name: "dueDate" ,
                //render: function (dueDate) {
                //	if (dueDate) {
                //		return moment(dueDate).format('L');
                //	}
                //	return "";
                //}

                //},
                {
                    targets: 2,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                {
                    targets: 3,
                    data: "risk.creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('L');
                    }
                }
            ]
        });



        $('#RisksTable tbody').on('click', 'tr.group-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable.draw(false);
        });

        $('#RisksTable tbody').on('click', 'td.details-control', function () {
            var tr = $(this).closest('tr');
            var row = dataTable.row(tr);

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            }
            else {
                if (dataTable.row('.shown').length) {
                    $('.details-control', dataTable.row('.shown').node()).click();
                }

                row.child(format(row.data())).show();
                tr.addClass('shown');

            }
        });

        function format(rowData) {
            debugger;
            var id = rowData.risk.id;
            $("#MasterRecordId").val(id);
            var record;
            var div = $('<div/>')
                .addClass('loading')
                .text('Loading...');
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Risks/GetRiskAssessment',
                dataType: "html",
                data: { RiskId: id },
                async: false,
                success: function (data) {
                    //debugger
                    div.html(data).removeClass('loading');
                    div.addClass('detaildata')
                    // record= data;


                },
                error: function (data) {

                },
            });
            return div;

        }

        function getRisks() {
            dataTable.ajax.reload();
        }

        function deleteRisk(risk) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _risksService.delete({
                            id: risk.id
                        }).done(function () {
                            getRisks(true);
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
            _risksService
                .getRisksToExcel({
                    filter: $('#RisksTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    minRiskTypeFilter: $('#MinRiskTypeFilterId').val(),
                    maxRiskTypeFilter: $('#MaxRiskTypeFilterId').val(),
                    minRiskScopeFilter: $('#MinRiskScopeFilterId').val(),
                    maxRiskScopeFilter: $('#MaxRiskScopeFilterId').val(),
                    minDueDateFilter: getDateFilter($('#MinDueDateFilterId')),
                    maxDueDateFilter: getDateFilter($('#MaxDueDateFilterId')),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskModalSaved', function () {
            getRisks();
        });

        $('#GetRisksButton').click(function (e) {
            e.preventDefault();
            getRisks();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRisks();
            }
        });



        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;

            if (target == "#tab_default-2") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Risks/GetRiskRegister',
                    dataType: "html",
                    //  data: { RiskId: id },
                    async: false,
                    success: function (data) {
                        //debugger
                        abp.ui.clearBusy();

                        $("#FullRegister").html("");
                        $("#FullRegister").html(data);
                        // record= data;


                    },
                    error: function (data) {

                    },
                });


            }

            if (target == "#tab_default-3") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Risks/GetRiskRegister',
                    dataType: "html",
                    data: { IsList: true },
                    async: false,
                    success: function (data) {
                        //debugger
                        abp.ui.clearBusy();

                        $("#SelectedRegister").html("");
                        $("#SelectedRegister").html(data);
                        // record= data;


                    },
                    error: function (data) {

                    },
                });


            }

        });

    });
})();