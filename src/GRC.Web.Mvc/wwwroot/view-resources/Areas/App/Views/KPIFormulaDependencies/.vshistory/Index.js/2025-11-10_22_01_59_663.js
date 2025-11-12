ï»¿(function () {
    $(function () {

        var _$kpiFormulaDependenciesTable = $('#KPIFormulaDependenciesTable');
        var _kpiFormulaDependenciesService = abp.services.app.kpiFormulaDependencies;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.KPIFormulaDependencies.Create'),
            edit: abp.auth.hasPermission('Pages.KPIFormulaDependencies.Edit'),
            'delete': abp.auth.hasPermission('Pages.KPIFormulaDependencies.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/KPIFormulaDependencies/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIFormulaDependencies/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditKPIFormulaDependencyModal'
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

        var dataTable = _$kpiFormulaDependenciesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _kpiFormulaDependenciesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#KPIFormulaDependenciesTableFilter').val(),
					kpiKPINameFilter: $('#KPIKPINameFilterId').val(),
					kpiKPIName2Filter: $('#KPIKPIName2FilterId').val()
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
                            _createOrEditModal.open({ id: data.record.kpiFormulaDependency.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteKPIFormulaDependency(data.record.kpiFormulaDependency);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "kpiKPIName" ,
						 name: "parentKPIFk.kpiName" 
					},
					{
						targets: 3,
						 data: "kpiKPIName2" ,
						 name: "dependentKPIFk.kpiName" 
					}
            ]
        });

        function getKPIFormulaDependencies() {
            dataTable.ajax.reload();
        }

        function deleteKPIFormulaDependency(kpiFormulaDependency) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _kpiFormulaDependenciesService.delete({
                            id: kpiFormulaDependency.id
                        }).done(function () {
                            getKPIFormulaDependencies(true);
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

        $('#CreateNewKPIFormulaDependencyButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditKPIFormulaDependencyModalSaved', function () {
            getKPIFormulaDependencies();
        });

		$('#GetKPIFormulaDependenciesButton').click(function (e) {
            e.preventDefault();
            getKPIFormulaDependencies();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getKPIFormulaDependencies();
		  }
		});
		
		
		
    });
})();
