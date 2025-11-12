ï»¿(function () {
    $(function () {

        var _$internalAuditActivityDepartmentsTable = $('#InternalAuditActivityDepartmentsTable');
        var _internalAuditActivityDepartmentsService = abp.services.app.internalAuditActivityDepartments;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditActivityDepartments.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditActivityDepartments.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditActivityDepartments.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/InternalAuditActivityDepartments/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalAuditActivityDepartments/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditInternalAuditActivityDepartmentModal'
                });
                   

		 var _viewInternalAuditActivityDepartmentModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditActivityDepartments/ViewinternalAuditActivityDepartmentModal',
            modalClass: 'ViewInternalAuditActivityDepartmentModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$internalAuditActivityDepartmentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditActivityDepartmentsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalAuditActivityDepartmentsTableFilter').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					internalAuditActivityDescriptionFilter: $('#InternalAuditActivityDescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewInternalAuditActivityDepartmentModal.open({ id: data.record.internalAuditActivityDepartment.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.internalAuditActivityDepartment.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalAuditActivityDepartment(data.record.internalAuditActivityDepartment);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
					},
					{
						targets: 3,
						 data: "internalAuditActivityDescription" ,
						 name: "internalAuditActivityFk.description" 
					}
            ]
        });

        function getInternalAuditActivityDepartments() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditActivityDepartment(internalAuditActivityDepartment) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditActivityDepartmentsService.delete({
                            id: internalAuditActivityDepartment.id
                        }).done(function () {
                            getInternalAuditActivityDepartments(true);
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

        $('#CreateNewInternalAuditActivityDepartmentButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _internalAuditActivityDepartmentsService
                .getInternalAuditActivityDepartmentsToExcel({
				filter : $('#InternalAuditActivityDepartmentsTableFilter').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					internalAuditActivityDescriptionFilter: $('#InternalAuditActivityDescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditActivityDepartmentModalSaved', function () {
            getInternalAuditActivityDepartments();
        });

		$('#GetInternalAuditActivityDepartmentsButton').click(function (e) {
            e.preventDefault();
            getInternalAuditActivityDepartments();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditActivityDepartments();
		  }
		});
		
		
		
    });
})();
