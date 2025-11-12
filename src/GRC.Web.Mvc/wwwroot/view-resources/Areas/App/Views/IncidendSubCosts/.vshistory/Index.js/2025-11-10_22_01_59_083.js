ï»¿(function () {
    $(function () {

        var _$incidendSubCostsTable = $('#IncidendSubCostsTable');
        var _incidendSubCostsService = abp.services.app.incidendSubCosts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidendSubCosts.Create'),
            edit: abp.auth.hasPermission('Pages.IncidendSubCosts.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidendSubCosts.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidendSubCosts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidendSubCosts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidendSubCostModal'
        });       

		 var _viewIncidendSubCostModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidendSubCosts/ViewincidendSubCostModal',
            modalClass: 'ViewIncidendSubCostModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidendSubCostsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidendSubCostsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidendSubCostsTableFilter').val(),
					minWhoFilter: $('#MinWhoFilterId').val(),
					maxWhoFilter: $('#MaxWhoFilterId').val(),
					minHowManyFilter: $('#MinHowManyFilterId').val(),
					maxHowManyFilter: $('#MaxHowManyFilterId').val(),
					minHowLongFilter: $('#MinHowLongFilterId').val(),
					maxHowLongFilter: $('#MaxHowLongFilterId').val(),
					incidentCostHeadHeadNameFilter: $('#IncidentCostHeadHeadNameFilterId').val()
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
                                    _viewIncidendSubCostModal.open({ id: data.record.incidendSubCost.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidendSubCost.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidendSubCost(data.record.incidendSubCost);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidendSubCost.who",
						 name: "who"   
					},
					{
						targets: 2,
						 data: "incidendSubCost.howMany",
						 name: "howMany"   
					},
					{
						targets: 3,
						 data: "incidendSubCost.howLong",
						 name: "howLong"   
					},
					{
						targets: 4,
						 data: "incidentCostHeadHeadName" ,
						 name: "incidentCostHeadFk.headName" 
					}
            ]
        });

        function getIncidendSubCosts() {
            dataTable.ajax.reload();
        }

        function deleteIncidendSubCost(incidendSubCost) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidendSubCostsService.delete({
                            id: incidendSubCost.id
                        }).done(function () {
                            getIncidendSubCosts(true);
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

        $('#CreateNewIncidendSubCostButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidendSubCostsService
                .getIncidendSubCostsToExcel({
				filter : $('#IncidendSubCostsTableFilter').val(),
					minWhoFilter: $('#MinWhoFilterId').val(),
					maxWhoFilter: $('#MaxWhoFilterId').val(),
					minHowManyFilter: $('#MinHowManyFilterId').val(),
					maxHowManyFilter: $('#MaxHowManyFilterId').val(),
					minHowLongFilter: $('#MinHowLongFilterId').val(),
					maxHowLongFilter: $('#MaxHowLongFilterId').val(),
					incidentCostHeadHeadNameFilter: $('#IncidentCostHeadHeadNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidendSubCostModalSaved', function () {
            getIncidendSubCosts();
        });

		$('#GetIncidendSubCostsButton').click(function (e) {
            e.preventDefault();
            getIncidendSubCosts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidendSubCosts();
		  }
		});
    });
})();