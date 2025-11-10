ï»¿(function () {
    $(function () {

        var _$tblHSEWaterWasteCompositionsTable = $('#TblHSEWaterWasteCompositionsTable');
        var _tblHSEWaterWasteCompositionsService = abp.services.app.tblHSEWaterWasteCompositions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEWaterWasteCompositions.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEWaterWasteCompositions.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEWaterWasteCompositions.Delete')
        };

               

		 var _viewTblHSEWaterWasteCompositionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEWaterWasteCompositions/ViewtblHSEWaterWasteCompositionModal',
            modalClass: 'ViewTblHSEWaterWasteCompositionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEWaterWasteCompositionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEWaterWasteCompositionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEWaterWasteCompositionsTableFilter').val(),
					waterWasteCompositionNameFilter: $('#WaterWasteCompositionNameFilterId').val()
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
                                    window.location="/App/TblHSEWaterWasteCompositions/ViewTblHSEWaterWasteComposition/" + data.record.tblHSEWaterWasteComposition.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEWaterWasteCompositions/CreateOrEdit/" + data.record.tblHSEWaterWasteComposition.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEWaterWasteComposition(data.record.tblHSEWaterWasteComposition);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEWaterWasteComposition.waterWasteCompositionName",
						 name: "waterWasteCompositionName"   
					}
            ]
        });

        function getTblHSEWaterWasteCompositions() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEWaterWasteComposition(tblHSEWaterWasteComposition) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEWaterWasteCompositionsService.delete({
                            id: tblHSEWaterWasteComposition.id
                        }).done(function () {
                            getTblHSEWaterWasteCompositions(true);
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
            _tblHSEWaterWasteCompositionsService
                .getTblHSEWaterWasteCompositionsToExcel({
				filter : $('#TblHSEWaterWasteCompositionsTableFilter').val(),
					waterWasteCompositionNameFilter: $('#WaterWasteCompositionNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEWaterWasteCompositionModalSaved', function () {
            getTblHSEWaterWasteCompositions();
        });

		$('#GetTblHSEWaterWasteCompositionsButton').click(function (e) {
            e.preventDefault();
            getTblHSEWaterWasteCompositions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEWaterWasteCompositions();
		  }
		});
    });
})();