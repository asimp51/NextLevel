(function () {
    $(function () {

        var _$assetTypesTable = $('#AssetTypesTable');
        var _assetTypesService = abp.services.app.assetTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AssetTypes.Create'),
            edit: abp.auth.hasPermission('Pages.AssetTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.AssetTypes.Delete')
        };

               

		 var _viewAssetTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AssetTypes/ViewassetTypeModal',
            modalClass: 'ViewAssetTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$assetTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _assetTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#AssetTypesTableFilter').val(),
					assetTypeNameFilter: $('#AssetTypeNameFilterId').val()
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
                                    window.location="/App/AssetTypes/ViewAssetType/" + data.record.assetType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/AssetTypes/CreateOrEdit/" + data.record.assetType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteAssetType(data.record.assetType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "assetType.assetTypeName",
						 name: "assetTypeName"   
					}
            ]
        });

        function getAssetTypes() {
            dataTable.ajax.reload();
        }

        function deleteAssetType(assetType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _assetTypesService.delete({
                            id: assetType.id
                        }).done(function () {
                            getAssetTypes(true);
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
            _assetTypesService
                .getAssetTypesToExcel({
				filter : $('#AssetTypesTableFilter').val(),
					assetTypeNameFilter: $('#AssetTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAssetTypeModalSaved', function () {
            getAssetTypes();
        });

		$('#GetAssetTypesButton').click(function (e) {
            e.preventDefault();
            getAssetTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getAssetTypes();
		  }
		});
    });
})();