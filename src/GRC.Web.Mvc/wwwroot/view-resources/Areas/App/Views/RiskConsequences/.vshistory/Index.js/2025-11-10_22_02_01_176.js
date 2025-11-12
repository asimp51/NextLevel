ï»¿(function () {
    $(function () {

        var _$riskConsequencesTable = $('#RiskConsequencesTable');
        var _riskConsequencesService = abp.services.app.riskConsequences;
		var _entityTypeFullName = 'GRC.RiskManagement.RiskConsequence';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskConsequences.Create'),
            edit: abp.auth.hasPermission('Pages.RiskConsequences.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskConsequences.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/RiskConsequences/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskConsequences/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditRiskConsequenceModal'
                });
                   

		 var _viewRiskConsequenceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskConsequences/ViewriskConsequenceModal',
            modalClass: 'ViewRiskConsequenceModal'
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

        var dataTable = _$riskConsequencesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _riskConsequencesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RiskConsequencesTableFilter').val(),
					consequenceFilter: $('#ConsequenceFilterId').val(),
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
                                    _viewRiskConsequenceModal.open({ id: data.record.riskConsequence.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.riskConsequence.id });                                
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
                                    entityId: data.record.riskConsequence.id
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
                                deleteRiskConsequence(data.record.riskConsequence);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "riskConsequence.consequence",
						 name: "consequence"   
					},
					{
						targets: 3,
						 data: "riskHazardDescription" ,
						 name: "riskHazardFk.description" 
					}
            ]
        });

        function getRiskConsequences() {
            dataTable.ajax.reload();
        }

        function deleteRiskConsequence(riskConsequence) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskConsequencesService.delete({
                            id: riskConsequence.id
                        }).done(function () {
                            getRiskConsequences(true);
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

        $('#CreateNewRiskConsequenceButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _riskConsequencesService
                .getRiskConsequencesToExcel({
				filter : $('#RiskConsequencesTableFilter').val(),
					consequenceFilter: $('#ConsequenceFilterId').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskConsequenceModalSaved', function () {
            getRiskConsequences();
        });

		$('#GetRiskConsequencesButton').click(function (e) {
            e.preventDefault();
            getRiskConsequences();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRiskConsequences();
		  }
		});
		
		
		
    });
})();
