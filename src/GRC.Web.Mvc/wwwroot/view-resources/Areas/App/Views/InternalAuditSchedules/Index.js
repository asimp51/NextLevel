(function () {
    $(function () {

        var _$internalAuditSchedulesTable = $('#InternalAuditSchedulesTable');
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditSchedules.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditSchedules.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditSchedules.Delete')
        };

               

		 var _viewInternalAuditScheduleModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/ViewinternalAuditScheduleModal',
            modalClass: 'ViewInternalAuditScheduleModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditSchedulesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            ajax: function (data, callback, settings) {
                debugger

                var filter = $('#TblBranchContactsSearchForm').serializeFormToObject(true);
                filter.maxResultCount = data.length;
                filter.skipCount = data.start;
                abp.ui.setBusy(_$internalAuditSchedulesTable);
                _internalAuditSchedulesService.getAll(filter).done(function (result) {
                    callback({
                        recordsTotal: result.totalCount,
                        recordsFiltered: result.totalCount,
                        data: result.items
                    });
                }).always(function () {
                    abp.ui.clearBusy(_$internalAuditSchedulesTable);
                });

            },

            //listAction: {
            //    ajaxFunction: _internalAuditSchedulesService.getAll,
            //    inputFilter: function () {
            //        return {
            //            filter: $('#InternalAuditSchedulesTableFilter').val(),
            //            identityNumFilter: $('#IdentityNumFilterId').val(),
            //            minAuditTypeIdFilter: $('#MinAuditTypeIdFilterId').val(),
            //            maxAuditTypeIdFilter: $('#MaxAuditTypeIdFilterId').val(),
            //            auditLocationFilter: $('#AuditLocationFilterId').val(),
            //            auditPurposeFilter: $('#AuditPurposeFilterId').val(),
            //            minCustomerIdFilter: $('#MinCustomerIdFilterId').val(),
            //            maxCustomerIdFilter: $('#MaxCustomerIdFilterId').val(),
            //            minDateFilter: getDateFilter($('#MinDateFilterId')),
            //            maxDateFilter: getDateFilter($('#MaxDateFilterId')),
            //            organizationNameFilter: $('#OrganizationNameFilterId').val(),
            //            minSupplierIdFilter: $('#MinSupplierIdFilterId').val(),
            //            maxSupplierIdFilter: $('#MaxSupplierIdFilterId').val()
            //        };
            //    }
            //},
            responsive: true,
            fixedHeader: true,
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
                //{

                //    width: 120,
                //    targets: 4,
                //    data: null,
                //    orderable: false,
                //    autoWidth: false,
                //    defaultContent: '',
                //    rowAction: {
                //        cssClass: 'btn btn-brand dropdown-toggle',
                //        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                //        items: [
                //            {
                //                text: app.localize('CreateNewInternalAuditPlan'),
                //                action: function (data) {
                //                    window.location = "/App/InternalAuditPlans/CreateOrEdit/?Id=&InternalAuditScheduleId=" + data.record.internalAuditSchedule.id ;
                //                }
                //            },
                //            {
                //                text: app.localize('Edit'),
                //                visible: function () {
                //                    return _permissions.edit;
                //                },
                //                action: function (data) {
                //                    window.location = "/App/InternalAuditSchedules/CreateOrEdit/" + data.record.internalAuditSchedule.id;
                //                }
                //            },
                //            {
                //                text: app.localize('Delete'),
                //                visible: function () {
                //                    return _permissions.delete;
                //                },
                //                action: function (data) {
                //                    deleteInternalAuditSchedule(data.record.internalAuditSchedule);
                //                }
                //            }]
                //    }
                //},
                //{
                //	targets: 1,
                //	 data: "internalAuditSchedule.identityNum",
                //	 name: "identityNum"   
                //},
                //{
                //	targets: 2,
                //	 data: "internalAuditSchedule.auditTypeId",
                //	 name: "auditTypeId"   
                //},
                //{
                //	targets: 3,
                //	 data: "internalAuditSchedule.auditLocation",
                //	 name: "auditLocation"   
                //},
                //{
                //	targets: 4,
                //	 data: "internalAuditSchedule.auditPurpose",
                //	 name: "auditPurpose"   
                //},
                //{
                //	targets: 5,
                //	 data: "internalAuditSchedule.customerId",
                //	 name: "customerId"   
                //},
                {
                    targets: 0,
                    data: "internalAuditSchedule.date",
                    name: "date",
                    render: function (date) {
                        if (date) {
                            return moment(date).format('MMMM Do YYYY');
                        }
                        return "";
                    }

                },
                {
                    targets: 1,
                    data: "organizationUnit",
                    name: "organizationUnit"
                },
                {
                    targets: 2,
                    data: "internalAuditSchedule.auditType",
                    name: "auditType"
                },
                {
                    targets: 3,
                    data: "auditCriteria",
                    name: "auditCriteria"
                },
                {
                    targets: -1,
                    title: 'Actions',
                    orderable: false,
                    render: function (data, type, full, meta) {

                        return `
                            <div class='d-flex demo'>
                            <a href='javascript:void(0);' class='btn btn-sm btn-outline-danger btn-icon btn-inline-block mr-1 deletedata' title='Delete Record' data-id="${full.internalAuditSchedule.id}">
                                 <i class=\"fal fa-trash\"></i>
                             </a>
                            <a  class='btn btn-sm btn-outline-primary btn-icon btn-inline-block mr-1 editdata' href='/App/InternalAuditSchedules/CreateOrEdit/${full.internalAuditSchedule.id}' title='Go to Meeting'>
                                 <i class=\"fal fa-edit\"></i>
                            </a>

                         <div class='dropdown d-inline-block' >
                         <a href = '#' class='btn btn-sm btn-outline-primary btn-icon' data-toggle='dropdown' aria - expanded='true' title = 'More options' >
                      <i class=\"fal fa-plus\"></i></a><div class='dropdown-menu'>
                       <a class='dropdown-item renotify' href='/App/InternalAuditPlans/CreateOrEdit/?Id=&InternalAuditScheduleId=${full.internalAuditSchedule.id}'>${app.localize('CreateNewInternalAuditPlan')}</a>
                        <a class='dropdown-item viewMinutes' href='javascript:void(0);' data-id="${full.internalAuditSchedule.id}">View Minutes</a>
                       </div>
                      </div>
                        </div>`;

                    }
                },

            ]
        });

        function getInternalAuditSchedules() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditSchedule(internalAuditSchedule) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditSchedulesService.delete({
                            id: internalAuditSchedule.id
                        }).done(function () {
                            getInternalAuditSchedules(true);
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
            _internalAuditSchedulesService
                .getInternalAuditSchedulesToExcel({
				filter : $('#InternalAuditSchedulesTableFilter').val(),
					minAuditTypeIdFilter: $('#MinAuditTypeIdFilterId').val(),
					maxAuditTypeIdFilter: $('#MaxAuditTypeIdFilterId').val(),
					auditLocationFilter: $('#AuditLocationFilterId').val(),
					auditPurposeFilter: $('#AuditPurposeFilterId').val(),
					minCustomerIdFilter: $('#MinCustomerIdFilterId').val(),
					maxCustomerIdFilter: $('#MaxCustomerIdFilterId').val(),
					minDateFilter:  getDateFilter($('#MinDateFilterId')),
					maxDateFilter:  getDateFilter($('#MaxDateFilterId')),
					organizationNameFilter: $('#OrganizationNameFilterId').val(),
					minSupplierIdFilter: $('#MinSupplierIdFilterId').val(),
					maxSupplierIdFilter: $('#MaxSupplierIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditScheduleModalSaved', function () {
            getInternalAuditSchedules();
        });

		$('#GetInternalAuditSchedulesButton').click(function (e) {
            e.preventDefault();
            getInternalAuditSchedules();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditSchedules();
		  }
		});
    });
})();