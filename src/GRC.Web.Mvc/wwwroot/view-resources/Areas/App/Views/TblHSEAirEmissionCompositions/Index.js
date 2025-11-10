ï»¿(function () {
    $(function () {

        var _$tblHSEAirEmissionCompositionsTable = $('#TblHSEAirEmissionCompositionsTable');
        var _tblHSEAirEmissionCompositionsService = abp.services.app.tblHSEAirEmissionCompositions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEAirEmissionCompositions.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEAirEmissionCompositions.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEAirEmissionCompositions.Delete')
        };

               

		 var _viewTblHSEAirEmissionCompositionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEAirEmissionCompositions/ViewtblHSEAirEmissionCompositionModal',
            modalClass: 'ViewTblHSEAirEmissionCompositionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEAirEmissionCompositionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEAirEmissionCompositionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEAirEmissionCompositionsTableFilter').val(),
					airEmissionCompositionNameFilter: $('#AirEmissionCompositionNameFilterId').val()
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
                                    window.location="/App/TblHSEAirEmissionCompositions/ViewTblHSEAirEmissionComposition/" + data.record.tblHSEAirEmissionComposition.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEAirEmissionCompositions/CreateOrEdit/" + data.record.tblHSEAirEmissionComposition.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEAirEmissionComposition(data.record.tblHSEAirEmissionComposition);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEAirEmissionComposition.airEmissionCompositionName",
						 name: "airEmissionCompositionName"   
					}
            ]
        });

        function getTblHSEAirEmissionCompositions() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEAirEmissionComposition(tblHSEAirEmissionComposition) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEAirEmissionCompositionsService.delete({
                            id: tblHSEAirEmissionComposition.id
                        }).done(function () {
                            getTblHSEAirEmissionCompositions(true);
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
            _tblHSEAirEmissionCompositionsService
                .getTblHSEAirEmissionCompositionsToExcel({
				filter : $('#TblHSEAirEmissionCompositionsTableFilter').val(),
					airEmissionCompositionNameFilter: $('#AirEmissionCompositionNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEAirEmissionCompositionModalSaved', function () {
            getTblHSEAirEmissionCompositions();
        });

		$('#GetTblHSEAirEmissionCompositionsButton').click(function (e) {
            e.preventDefault();
            getTblHSEAirEmissionCompositions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEAirEmissionCompositions();
		  }
		});
    });
})();