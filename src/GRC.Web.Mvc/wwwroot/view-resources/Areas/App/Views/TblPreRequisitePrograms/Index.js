ï»¿(function () {
    $(function () {

        var _$tblPreRequisiteProgramsTable = $('#TblPreRequisiteProgramsTable');
        var _tblPreRequisiteProgramsService = abp.services.app.tblPreRequisitePrograms;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblPreRequisitePrograms.Create'),
            edit: abp.auth.hasPermission('Pages.TblPreRequisitePrograms.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblPreRequisitePrograms.Delete')
        };

               

		 var _viewTblPreRequisiteProgramModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblPreRequisitePrograms/ViewtblPreRequisiteProgramModal',
            modalClass: 'ViewTblPreRequisiteProgramModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblPreRequisiteProgramsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblPreRequisiteProgramsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblPreRequisiteProgramsTableFilter').val(),
					nameofthePreRequisiteprogramFilter: $('#NameofthePreRequisiteprogramFilterId').val()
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
                                    window.location="/App/TblPreRequisitePrograms/ViewTblPreRequisiteProgram/" + data.record.tblPreRequisiteProgram.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblPreRequisitePrograms/CreateOrEdit/" + data.record.tblPreRequisiteProgram.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblPreRequisiteProgram(data.record.tblPreRequisiteProgram);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblPreRequisiteProgram.nameofthePreRequisiteprogram",
						 name: "nameofthePreRequisiteprogram"   
					}
            ]
        });

        function getTblPreRequisitePrograms() {
            dataTable.ajax.reload();
        }

        function deleteTblPreRequisiteProgram(tblPreRequisiteProgram) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblPreRequisiteProgramsService.delete({
                            id: tblPreRequisiteProgram.id
                        }).done(function () {
                            getTblPreRequisitePrograms(true);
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
            _tblPreRequisiteProgramsService
                .getTblPreRequisiteProgramsToExcel({
				filter : $('#TblPreRequisiteProgramsTableFilter').val(),
					nameofthePreRequisiteprogramFilter: $('#NameofthePreRequisiteprogramFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblPreRequisiteProgramModalSaved', function () {
            getTblPreRequisitePrograms();
        });

		$('#GetTblPreRequisiteProgramsButton').click(function (e) {
            e.preventDefault();
            getTblPreRequisitePrograms();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblPreRequisitePrograms();
		  }
		});
    });
})();