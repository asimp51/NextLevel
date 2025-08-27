(function () {
    $(function () {
       
        var _$salesVisitsTable = $('#SalesVisitsTable');
        var _salesVisitsService = abp.services.app.salesVisits;
		var _entityTypeFullName = 'GRC.SalesVisitManager.SalesVisit';
        debugger;
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesVisits.Create'),
            edit: abp.auth.hasPermission('Pages.SalesVisits.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesVisits.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/SalesVisits/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisits/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSalesVisitModal'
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

        var dataTable = _$salesVisitsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,
            listAction: {
                ajaxFunction: _salesVisitsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SalesVisitsTableFilter').val(),
					minVisitDateFilter:  getDateFilter($('#MinVisitDateFilterId')),
					maxVisitDateFilter:  getMaxDateFilter($('#MaxVisitDateFilterId')),
					minVisitTypeFilter: $('#MinVisitTypeFilterId').val(),
					maxVisitTypeFilter: $('#MaxVisitTypeFilterId').val(),
					minOutcomeFilter: $('#MinOutcomeFilterId').val(),
					maxOutcomeFilter: $('#MaxOutcomeFilterId').val(),
					notesFilter: $('#NotesFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					salesCompanyNameFilter: $('#SalesCompanyNameFilterId').val()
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
                            _createOrEditModal.open({ id: data.record.salesVisit.id });                                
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
                                    entityId: data.record.salesVisit.id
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
                                deleteSalesVisit(data.record.salesVisit);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "salesVisit.visitDate",
						 name: "visitDate" ,
					render: function (visitDate) {
						if (visitDate) {
							return moment(visitDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 3,
						 data: "salesVisit.visitType",
						 name: "visitType"   
					},
					{
						targets: 4,
						 data: "salesVisit.outcome",
						 name: "outcome"   
					},
					{
						targets: 5,
						 data: "salesVisit.notes",
						 name: "notes"   
					},
					{
						targets: 6,
						 data: "userName" ,
						 name: "userFk.name" 
					},
					{
						targets: 7,
						 data: "salesCompanyName" ,
						 name: "salesCompanyFk.name" 
					}
            ]
        });

        function getSalesVisits() {
            dataTable.ajax.reload();
        }

        function deleteSalesVisit(salesVisit) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesVisitsService.delete({
                            id: salesVisit.id
                        }).done(function () {
                            getSalesVisits(true);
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

        $('#CreateNewSalesVisitButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditSalesVisitModalSaved', function () {
            getSalesVisits();
        });

		$('#GetSalesVisitsButton').click(function (e) {
            e.preventDefault();
            getSalesVisits();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSalesVisits();
		  }
		});
		
		
		
    });
})();
