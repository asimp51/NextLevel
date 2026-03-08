(function () {
    $(function () {

        var _$salesVisitServicesTable = $('#SalesVisitServicesTable');
        var _salesVisitServicesService = abp.services.app.salesVisitServices;
		var _entityTypeFullName = 'GRC.SalesVisitManager.SalesVisitService';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesVisitServices.Create'),
            edit: abp.auth.hasPermission('Pages.SalesVisitServices.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesVisitServices.Delete')
        };

         var _createOrEditModal = new app.XLModalManager({
                    viewUrl: abp.appPath + 'App/SalesVisitServices/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitServices/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSalesVisitServiceModal'
                });
                   


		        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
		        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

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

        var dataTable = _$salesVisitServicesTable.DataTable({
            paging: true,
            bFilter: false,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesVisitServicesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SalesVisitServicesTableFilter').val(),
					isDiscussedFilter: $('#IsDiscussedFilterId').val(),
					notesFilter: $('#NotesFilterId').val(),
					salesVisitNotesFilter: $('#SalesVisitNotesFilterId').val(),
					salesServiceNameFilter: $('#SalesServiceNameFilterId').val()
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
                            _createOrEditModal.open({ id: data.record.salesVisitService.id });                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            iconStyle: 'fas fa-history mr-2',
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.salesVisitService.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteSalesVisitService(data.record.salesVisitService);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "salesVisitService.isDiscussed",
						 name: "isDiscussed"  ,
						render: function (isDiscussed) {
							if (isDiscussed) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 3,
						 data: "salesVisitService.notes",
						 name: "notes"   
					},
					{
						targets: 4,
						 data: "salesVisitNotes" ,
						 name: "salesVisitFk.notes" 
					},
					{
						targets: 5,
						 data: "salesServiceName" ,
						 name: "salesServiceFk.name" 
					}
            ]
        });

        function getSalesVisitServices() {
            dataTable.ajax.reload();
        }

        function deleteSalesVisitService(salesVisitService) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesVisitServicesService.delete({
                            id: salesVisitService.id
                        }).done(function () {
                            getSalesVisitServices(true);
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

        $('#CreateNewSalesVisitServiceButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditSalesVisitServiceModalSaved', function () {
            getSalesVisitServices();
        });

		$('#GetSalesVisitServicesButton').click(function (e) {
            e.preventDefault();
            getSalesVisitServices();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSalesVisitServices();
		  }
		});
		
		
		
    });
})();
