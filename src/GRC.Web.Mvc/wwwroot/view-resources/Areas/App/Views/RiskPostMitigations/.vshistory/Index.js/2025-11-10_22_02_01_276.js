ï»¿(function () {
    $(function () {

        var _$riskPostMitigationsTable = $('#RiskPostMitigationsTable');
        var _riskPostMitigationsService = abp.services.app.riskPostMitigations;
		var _entityTypeFullName = 'GRC.RiskManagement.RiskPostMitigation';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskPostMitigations.Create'),
            edit: abp.auth.hasPermission('Pages.RiskPostMitigations.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskPostMitigations.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/RiskPostMitigations/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskPostMitigations/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditRiskPostMitigationModal'
                });
                   

		 var _viewRiskPostMitigationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskPostMitigations/ViewriskPostMitigationModal',
            modalClass: 'ViewRiskPostMitigationModal'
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

        var dataTable = _$riskPostMitigationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _riskPostMitigationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RiskPostMitigationsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val()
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
                                    _viewRiskPostMitigationModal.open({ id: data.record.riskPostMitigation.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.riskPostMitigation.id });                                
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
                                    entityId: data.record.riskPostMitigation.id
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
                                deleteRiskPostMitigation(data.record.riskPostMitigation);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "riskPostMitigation.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "riskHazardDescription" ,
						 name: "riskHazardFk.description" 
					}
            ]
        });

        function getRiskPostMitigations() {
            dataTable.ajax.reload();
        }

        function deleteRiskPostMitigation(riskPostMitigation) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskPostMitigationsService.delete({
                            id: riskPostMitigation.id
                        }).done(function () {
                            getRiskPostMitigations(true);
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

        $('#CreateNewRiskPostMitigationButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _riskPostMitigationsService
                .getRiskPostMitigationsToExcel({
				filter : $('#RiskPostMitigationsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskPostMitigationModalSaved', function () {
            getRiskPostMitigations();
        });

		$('#GetRiskPostMitigationsButton').click(function (e) {
            e.preventDefault();
            getRiskPostMitigations();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRiskPostMitigations();
		  }
		});
		
		
		
    });
})();
