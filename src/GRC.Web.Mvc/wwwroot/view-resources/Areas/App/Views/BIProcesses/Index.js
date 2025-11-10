(function () {
    $(function () {

        var _$biProcessesTable = $('#BIProcessesTable');
        var _biProcessesService = abp.services.app.biProcesses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BIProcesses.Create'),
            edit: abp.auth.hasPermission('Pages.BIProcesses.Edit'),
            'delete': abp.auth.hasPermission('Pages.BIProcesses.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/BIProcesses/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditBIProcessModal'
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

        var dataTable = _$biProcessesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _biProcessesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#BIProcessesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					businessImpactTitleFilter: $('#BusinessImpactTitleFilterId').val()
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
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.biProcess.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteBIProcess(data.record.biProcess);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "biProcess.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "biProcess.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
					},
					{
						targets: 5,
						 data: "businessImpactTitle" ,
						 name: "businessImpactFk.title" 
					}
            ]
        });

        function getBIProcesses() {
            dataTable.ajax.reload();
        }

        function deleteBIProcess(biProcess) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _biProcessesService.delete({
                            id: biProcess.id
                        }).done(function () {
                            getBIProcesses(true);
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

        $('#CreateNewBIProcessButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditBIProcessModalSaved', function () {
            getBIProcesses();
        });

		$('#GetBIProcessesButton').click(function (e) {
            e.preventDefault();
            getBIProcesses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getBIProcesses();
		  }
		});
		
		
		
    });
})();
