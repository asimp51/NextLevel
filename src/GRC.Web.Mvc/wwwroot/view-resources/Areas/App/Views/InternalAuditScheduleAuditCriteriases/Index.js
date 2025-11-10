ï»¿(function () {
    $(function () {

        var _$internalAuditScheduleAuditCriteriasesTable = $('#InternalAuditScheduleAuditCriteriasesTable');
        var _internalAuditScheduleAuditCriteriasesService = abp.services.app.internalAuditScheduleAuditCriteriases;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditScheduleAuditCriteriases.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditScheduleAuditCriteriases.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditScheduleAuditCriteriases.Delete')
        };

               

		 var _viewInternalAuditScheduleAuditCriteriasModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditScheduleAuditCriteriases/ViewinternalAuditScheduleAuditCriteriasModal',
            modalClass: 'ViewInternalAuditScheduleAuditCriteriasModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditScheduleAuditCriteriasesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditScheduleAuditCriteriasesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalAuditScheduleAuditCriteriasesTableFilter').val(),
					minLTAuditCriteriaIdFilter: $('#MinLTAuditCriteriaIdFilterId').val(),
					maxLTAuditCriteriaIdFilter: $('#MaxLTAuditCriteriaIdFilterId').val(),
					minInternalAuditScheduleIdFilter: $('#MinInternalAuditScheduleIdFilterId').val(),
					maxInternalAuditScheduleIdFilter: $('#MaxInternalAuditScheduleIdFilterId').val()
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
                                    window.location="/App/InternalAuditScheduleAuditCriteriases/ViewInternalAuditScheduleAuditCriterias/" + data.record.internalAuditScheduleAuditCriterias.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InternalAuditScheduleAuditCriteriases/CreateOrEdit/" + data.record.internalAuditScheduleAuditCriterias.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalAuditScheduleAuditCriterias(data.record.internalAuditScheduleAuditCriterias);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalAuditScheduleAuditCriterias.ltAuditCriteriaId",
						 name: "ltAuditCriteriaId"   
					},
					{
						targets: 2,
						 data: "internalAuditScheduleAuditCriterias.internalAuditScheduleId",
						 name: "internalAuditScheduleId"   
					}
            ]
        });

        function getInternalAuditScheduleAuditCriteriases() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditScheduleAuditCriterias(internalAuditScheduleAuditCriterias) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditScheduleAuditCriteriasesService.delete({
                            id: internalAuditScheduleAuditCriterias.id
                        }).done(function () {
                            getInternalAuditScheduleAuditCriteriases(true);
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
            _internalAuditScheduleAuditCriteriasesService
                .getInternalAuditScheduleAuditCriteriasesToExcel({
				filter : $('#InternalAuditScheduleAuditCriteriasesTableFilter').val(),
					minLTAuditCriteriaIdFilter: $('#MinLTAuditCriteriaIdFilterId').val(),
					maxLTAuditCriteriaIdFilter: $('#MaxLTAuditCriteriaIdFilterId').val(),
					minInternalAuditScheduleIdFilter: $('#MinInternalAuditScheduleIdFilterId').val(),
					maxInternalAuditScheduleIdFilter: $('#MaxInternalAuditScheduleIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditScheduleAuditCriteriasModalSaved', function () {
            getInternalAuditScheduleAuditCriteriases();
        });

		$('#GetInternalAuditScheduleAuditCriteriasesButton').click(function (e) {
            e.preventDefault();
            getInternalAuditScheduleAuditCriteriases();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditScheduleAuditCriteriases();
		  }
		});
    });
})();