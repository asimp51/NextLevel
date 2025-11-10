ï»¿(function () {
    $(function () {

        var _$organizationProcessesTable = $('#OrganizationProcessesTable');
        var _organizationProcessesService = abp.services.app.organizationProcesses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.OrganizationProcesses.Create'),
            edit: abp.auth.hasPermission('Pages.OrganizationProcesses.Edit'),
            'delete': abp.auth.hasPermission('Pages.OrganizationProcesses.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/OrganizationProcesses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/OrganizationProcesses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditOrganizationProcessModal'
        });       

		 var _viewOrganizationProcessModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/OrganizationProcesses/VieworganizationProcessModal',
            modalClass: 'ViewOrganizationProcessModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$organizationProcessesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _organizationProcessesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#OrganizationProcessesTableFilter').val(),
					organizationProcessNameFilter: $('#OrganizationProcessNameFilterId').val()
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
                                    _viewOrganizationProcessModal.open({ id: data.record.organizationProcess.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.organizationProcess.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteOrganizationProcess(data.record.organizationProcess);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "organizationProcess.organizationProcessName",
						 name: "organizationProcessName"   
					}
            ]
        });

        function getOrganizationProcesses() {
            dataTable.ajax.reload();
        }

        function deleteOrganizationProcess(organizationProcess) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _organizationProcessesService.delete({
                            id: organizationProcess.id
                        }).done(function () {
                            getOrganizationProcesses(true);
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

        $('#CreateNewOrganizationProcessButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _organizationProcessesService
                .getOrganizationProcessesToExcel({
				filter : $('#OrganizationProcessesTableFilter').val(),
					organizationProcessNameFilter: $('#OrganizationProcessNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditOrganizationProcessModalSaved', function () {
            getOrganizationProcesses();
        });

		$('#GetOrganizationProcessesButton').click(function (e) {
            e.preventDefault();
            getOrganizationProcesses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getOrganizationProcesses();
		  }
		});
    });
})();