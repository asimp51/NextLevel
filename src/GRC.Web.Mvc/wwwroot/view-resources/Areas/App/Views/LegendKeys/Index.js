ï»¿(function () {
    $(function () {

        var _$legendKeysTable = $('#LegendKeysTable');
        var _legendKeysService = abp.services.app.legendKeys;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.LegendKeys.Create'),
            edit: abp.auth.hasPermission('Pages.LegendKeys.Edit'),
            'delete': abp.auth.hasPermission('Pages.LegendKeys.Delete')
        };

               

		 var _viewLegendKeyModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LegendKeys/ViewlegendKeyModal',
            modalClass: 'ViewLegendKeyModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$legendKeysTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _legendKeysService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#LegendKeysTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					colorFilter: $('#ColorFilterId').val(),
					isActiveFilter: $('#IsActiveFilterId').val(),
					minMinFilter: $('#MinMinFilterId').val(),
					maxMinFilter: $('#MaxMinFilterId').val(),
					minMaxFilter: $('#MinMaxFilterId').val(),
					maxMaxFilter: $('#MaxMaxFilterId').val()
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
                                    window.location="/App/LegendKeys/ViewLegendKey/" + data.record.legendKey.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/LegendKeys/CreateOrEdit/" + data.record.legendKey.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteLegendKey(data.record.legendKey);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "legendKey.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "legendKey.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "legendKey.color",
						 name: "color"   
					},
					{
						targets: 4,
						 data: "legendKey.isActive",
						 name: "isActive"  ,
						render: function (isActive) {
							if (isActive) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 5,
						 data: "legendKey.min",
						 name: "min"   
					},
					{
						targets: 6,
						 data: "legendKey.max",
						 name: "max"   
					}
            ]
        });

        function getLegendKeys() {
            dataTable.ajax.reload();
        }

        function deleteLegendKey(legendKey) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _legendKeysService.delete({
                            id: legendKey.id
                        }).done(function () {
                            getLegendKeys(true);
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

                

		$('#ExportToExcelButton').click(function () {
            _legendKeysService
                .getLegendKeysToExcel({
				filter : $('#LegendKeysTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					colorFilter: $('#ColorFilterId').val(),
					isActiveFilter: $('#IsActiveFilterId').val(),
					minMinFilter: $('#MinMinFilterId').val(),
					maxMinFilter: $('#MaxMinFilterId').val(),
					minMaxFilter: $('#MinMaxFilterId').val(),
					maxMaxFilter: $('#MaxMaxFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLegendKeyModalSaved', function () {
            getLegendKeys();
        });

		$('#GetLegendKeysButton').click(function (e) {
            e.preventDefault();
            getLegendKeys();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getLegendKeys();
		  }
		});
    });
})();