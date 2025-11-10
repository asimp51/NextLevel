ï»¿(function () {
    $(function () {

        var _$riskHazardsTable = $('#RiskHazardsTable');
        var _riskHazardsService = abp.services.app.riskHazards;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskHazards.Create'),
            edit: abp.auth.hasPermission('Pages.RiskHazards.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskHazards.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskHazardModal'
        });       

		 var _viewRiskHazardModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/ViewriskHazardModal',
            modalClass: 'ViewRiskHazardModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$riskHazardsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _riskHazardsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RiskHazardsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minIsLegelConcernFilter: $('#MinIsLegelConcernFilterId').val(),
					maxIsLegelConcernFilter: $('#MaxIsLegelConcernFilterId').val(),
					existingControlsFilter: $('#ExistingControlsFilterId').val(),
					baseRiskRatingNameFilter: $('#BaseRiskRatingNameFilterId').val(),
					baseRiskRatingColorFilter: $('#BaseRiskRatingColorFilterId').val(),
					minBaseRiskMatrixToolIdFilter: $('#MinBaseRiskMatrixToolIdFilterId').val(),
					maxBaseRiskMatrixToolIdFilter: $('#MaxBaseRiskMatrixToolIdFilterId').val(),
					minIsBaseRiskAcceptableFilter: $('#MinIsBaseRiskAcceptableFilterId').val(),
					maxIsBaseRiskAcceptableFilter: $('#MaxIsBaseRiskAcceptableFilterId').val(),
					minIsContigencyPlanFilter: $('#MinIsContigencyPlanFilterId').val(),
					maxIsContigencyPlanFilter: $('#MaxIsContigencyPlanFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					contigencyPlanFilter: $('#ContigencyPlanFilterId').val(),
					residualRiskRatingNameFilter: $('#ResidualRiskRatingNameFilterId').val(),
					residualRiskRatingColorFilter: $('#ResidualRiskRatingColorFilterId').val(),
					minResidualRiskMatrixToolIdFilter: $('#MinResidualRiskMatrixToolIdFilterId').val(),
					maxResidualRiskMatrixToolIdFilter: $('#MaxResidualRiskMatrixToolIdFilterId').val(),
					minIsResidualRiskAcceptableFilter: $('#MinIsResidualRiskAcceptableFilterId').val(),
					maxIsResidualRiskAcceptableFilter: $('#MaxIsResidualRiskAcceptableFilterId').val(),
					riskImpactTitleFilter: $('#RiskImpactTitleFilterId').val(),
					riskTypeTitleFilter: $('#RiskTypeTitleFilterId').val(),
					riskActivityActivityFilter: $('#RiskActivityActivityFilterId').val()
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
                                    _viewRiskHazardModal.open({ id: data.record.riskHazard.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.riskHazard.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRiskHazard(data.record.riskHazard);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "riskHazard.description",
						 name: "description"   
					},
					{
						targets: 2,
						 data: "riskHazard.isLegelConcern",
						 name: "isLegelConcern"   
					},
					{
						targets: 3,
						 data: "riskHazard.existingControls",
						 name: "existingControls"   
					},
					{
						targets: 4,
						 data: "riskHazard.baseRiskRatingName",
						 name: "baseRiskRatingName"   
					},
					{
						targets: 5,
						 data: "riskHazard.baseRiskRatingColor",
						 name: "baseRiskRatingColor"   
					},
					{
						targets: 6,
						 data: "riskHazard.baseRiskMatrixToolId",
						 name: "baseRiskMatrixToolId"   
					},
					{
						targets: 7,
						 data: "riskHazard.isBaseRiskAcceptable",
						 name: "isBaseRiskAcceptable"   
					},
					{
						targets: 8,
						 data: "riskHazard.isContigencyPlan",
						 name: "isContigencyPlan"   
					},
					{
						targets: 9,
						 data: "riskHazard.filePath",
						 name: "filePath"   
					},
					{
						targets: 10,
						 data: "riskHazard.contigencyPlan",
						 name: "contigencyPlan"   
					},
					{
						targets: 11,
						 data: "riskHazard.residualRiskRatingName",
						 name: "residualRiskRatingName"   
					},
					{
						targets: 12,
						 data: "riskHazard.residualRiskRatingColor",
						 name: "residualRiskRatingColor"   
					},
					{
						targets: 13,
						 data: "riskHazard.residualRiskMatrixToolId",
						 name: "residualRiskMatrixToolId"   
					},
					{
						targets: 14,
						 data: "riskHazard.isResidualRiskAcceptable",
						 name: "isResidualRiskAcceptable"   
					},
					{
						targets: 15,
						 data: "riskImpactTitle" ,
						 name: "riskImpactFk.title" 
					},
					{
						targets: 16,
						 data: "riskTypeTitle" ,
						 name: "riskTypeFk.title" 
					},
					{
						targets: 17,
						 data: "riskActivityActivity" ,
						 name: "riskActivityFk.activity" 
					}
            ]
        });

        function getRiskHazards() {
            dataTable.ajax.reload();
        }

        function deleteRiskHazard(riskHazard) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskHazardsService.delete({
                            id: riskHazard.id
                        }).done(function () {
                            getRiskHazards(true);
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

        $('#CreateNewRiskHazardButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _riskHazardsService
                .getRiskHazardsToExcel({
				filter : $('#RiskHazardsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minIsLegelConcernFilter: $('#MinIsLegelConcernFilterId').val(),
					maxIsLegelConcernFilter: $('#MaxIsLegelConcernFilterId').val(),
					existingControlsFilter: $('#ExistingControlsFilterId').val(),
					baseRiskRatingNameFilter: $('#BaseRiskRatingNameFilterId').val(),
					baseRiskRatingColorFilter: $('#BaseRiskRatingColorFilterId').val(),
					minBaseRiskMatrixToolIdFilter: $('#MinBaseRiskMatrixToolIdFilterId').val(),
					maxBaseRiskMatrixToolIdFilter: $('#MaxBaseRiskMatrixToolIdFilterId').val(),
					minIsBaseRiskAcceptableFilter: $('#MinIsBaseRiskAcceptableFilterId').val(),
					maxIsBaseRiskAcceptableFilter: $('#MaxIsBaseRiskAcceptableFilterId').val(),
					minIsContigencyPlanFilter: $('#MinIsContigencyPlanFilterId').val(),
					maxIsContigencyPlanFilter: $('#MaxIsContigencyPlanFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					contigencyPlanFilter: $('#ContigencyPlanFilterId').val(),
					residualRiskRatingNameFilter: $('#ResidualRiskRatingNameFilterId').val(),
					residualRiskRatingColorFilter: $('#ResidualRiskRatingColorFilterId').val(),
					minResidualRiskMatrixToolIdFilter: $('#MinResidualRiskMatrixToolIdFilterId').val(),
					maxResidualRiskMatrixToolIdFilter: $('#MaxResidualRiskMatrixToolIdFilterId').val(),
					minIsResidualRiskAcceptableFilter: $('#MinIsResidualRiskAcceptableFilterId').val(),
					maxIsResidualRiskAcceptableFilter: $('#MaxIsResidualRiskAcceptableFilterId').val(),
					riskImpactTitleFilter: $('#RiskImpactTitleFilterId').val(),
					riskTypeTitleFilter: $('#RiskTypeTitleFilterId').val(),
					riskActivityActivityFilter: $('#RiskActivityActivityFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskHazardModalSaved', function () {
            getRiskHazards();
        });

		$('#GetRiskHazardsButton').click(function (e) {
            e.preventDefault();
            getRiskHazards();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRiskHazards();
		  }
		});
    });
})();