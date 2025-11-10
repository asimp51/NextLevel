ï»¿(function () {
    $(function () {

        var _$tblHSESpecialInstructionsTable = $('#TblHSESpecialInstructionsTable');
        var _tblHSESpecialInstructionsService = abp.services.app.tblHSESpecialInstructions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSESpecialInstructions.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSESpecialInstructions.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSESpecialInstructions.Delete')
        };

               

		 var _viewTblHSESpecialInstructionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSESpecialInstructions/ViewtblHSESpecialInstructionModal',
            modalClass: 'ViewTblHSESpecialInstructionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSESpecialInstructionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSESpecialInstructionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSESpecialInstructionsTableFilter').val(),
					specialInstructionNameFilter: $('#SpecialInstructionNameFilterId').val()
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
                                    window.location="/App/TblHSESpecialInstructions/ViewTblHSESpecialInstruction/" + data.record.tblHSESpecialInstruction.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSESpecialInstructions/CreateOrEdit/" + data.record.tblHSESpecialInstruction.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSESpecialInstruction(data.record.tblHSESpecialInstruction);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSESpecialInstruction.specialInstructionName",
						 name: "specialInstructionName"   
					}
            ]
        });

        function getTblHSESpecialInstructions() {
            dataTable.ajax.reload();
        }

        function deleteTblHSESpecialInstruction(tblHSESpecialInstruction) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSESpecialInstructionsService.delete({
                            id: tblHSESpecialInstruction.id
                        }).done(function () {
                            getTblHSESpecialInstructions(true);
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
            _tblHSESpecialInstructionsService
                .getTblHSESpecialInstructionsToExcel({
				filter : $('#TblHSESpecialInstructionsTableFilter').val(),
					specialInstructionNameFilter: $('#SpecialInstructionNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSESpecialInstructionModalSaved', function () {
            getTblHSESpecialInstructions();
        });

		$('#GetTblHSESpecialInstructionsButton').click(function (e) {
            e.preventDefault();
            getTblHSESpecialInstructions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSESpecialInstructions();
		  }
		});
    });
})();