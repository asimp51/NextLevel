ï»¿(function () {
    $(function () {

        var _$tblHSEEnvironmentalAspectsTable = $('#TblHSEEnvironmentalAspectsTable');
        var _tblHSEEnvironmentalAspectsService = abp.services.app.tblHSEEnvironmentalAspects;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEnvironmentalAspects.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEnvironmentalAspects.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEnvironmentalAspects.Delete')
        };

               

		 var _viewTblHSEEnvironmentalAspectModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEnvironmentalAspects/ViewtblHSEEnvironmentalAspectModal',
            modalClass: 'ViewTblHSEEnvironmentalAspectModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEnvironmentalAspectsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEnvironmentalAspectsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEnvironmentalAspectsTableFilter').val(),
					environmentalAspectNameFilter: $('#EnvironmentalAspectNameFilterId').val()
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
                                    window.location="/App/TblHSEEnvironmentalAspects/ViewTblHSEEnvironmentalAspect/" + data.record.tblHSEEnvironmentalAspect.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEnvironmentalAspects/CreateOrEdit/" + data.record.tblHSEEnvironmentalAspect.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEnvironmentalAspect(data.record.tblHSEEnvironmentalAspect);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEnvironmentalAspect.environmentalAspectName",
						 name: "environmentalAspectName"   
					}
            ]
        });

        function getTblHSEEnvironmentalAspects() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEnvironmentalAspect(tblHSEEnvironmentalAspect) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEnvironmentalAspectsService.delete({
                            id: tblHSEEnvironmentalAspect.id
                        }).done(function () {
                            getTblHSEEnvironmentalAspects(true);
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
            _tblHSEEnvironmentalAspectsService
                .getTblHSEEnvironmentalAspectsToExcel({
				filter : $('#TblHSEEnvironmentalAspectsTableFilter').val(),
					environmentalAspectNameFilter: $('#EnvironmentalAspectNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEnvironmentalAspectModalSaved', function () {
            getTblHSEEnvironmentalAspects();
        });

		$('#GetTblHSEEnvironmentalAspectsButton').click(function (e) {
            e.preventDefault();
            getTblHSEEnvironmentalAspects();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEnvironmentalAspects();
		  }
		});
    });
})();