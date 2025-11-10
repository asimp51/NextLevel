ï»¿(function () {
    $(function () {

        var _$documentActivitiesTable = $('#DocumentActivitiesTable');
        var _documentActivitiesService = abp.services.app.documentActivities;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DocumentActivities.Create'),
            edit: abp.auth.hasPermission('Pages.DocumentActivities.Edit'),
            'delete': abp.auth.hasPermission('Pages.DocumentActivities.Delete')
        };

               

		 var _viewDocumentActivityModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentActivities/ViewdocumentActivityModal',
            modalClass: 'ViewDocumentActivityModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$documentActivitiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _documentActivitiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#DocumentActivitiesTableFilter').val(),
					activityFilter: $('#ActivityFilterId').val(),
					responsibilityNameFilter: $('#ResponsibilityNameFilterId').val(),
					recordsFilter: $('#RecordsFilterId').val(),
					controlsFilter: $('#ControlsFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					subSectionNoFilter: $('#SubSectionNoFilterId').val(),
					documentProcessProcessNameFilter: $('#DocumentProcessProcessNameFilterId').val(),
					ltDesignationDesignationTitleFilter: $('#LTDesignationDesignationTitleFilterId').val()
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
                                    window.location="/App/DocumentActivities/ViewDocumentActivity/" + data.record.documentActivity.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/DocumentActivities/CreateOrEdit/" + data.record.documentActivity.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteDocumentActivity(data.record.documentActivity);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "documentActivity.activity",
						 name: "activity"   
					},
					{
						targets: 2,
						 data: "documentActivity.responsibilityName",
						 name: "responsibilityName"   
					},
					{
						targets: 3,
						 data: "documentActivity.records",
						 name: "records"   
					},
					{
						targets: 4,
						 data: "documentActivity.controls",
						 name: "controls"   
					},
					{
						targets: 5,
						 data: "documentActivity.filePath",
						 name: "filePath"   
					},
					{
						targets: 6,
						 data: "documentActivity.subSectionNo",
						 name: "subSectionNo"   
					},
					{
						targets: 7,
						 data: "documentProcessProcessName" ,
						 name: "documentProcessFk.processName" 
					},
					{
						targets: 8,
						 data: "ltDesignationDesignationTitle" ,
						 name: "designationFk.designationTitle" 
					}
            ]
        });

        function getDocumentActivities() {
            dataTable.ajax.reload();
        }

        function deleteDocumentActivity(documentActivity) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _documentActivitiesService.delete({
                            id: documentActivity.id
                        }).done(function () {
                            getDocumentActivities(true);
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
            _documentActivitiesService
                .getDocumentActivitiesToExcel({
				filter : $('#DocumentActivitiesTableFilter').val(),
					activityFilter: $('#ActivityFilterId').val(),
					responsibilityNameFilter: $('#ResponsibilityNameFilterId').val(),
					recordsFilter: $('#RecordsFilterId').val(),
					controlsFilter: $('#ControlsFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					subSectionNoFilter: $('#SubSectionNoFilterId').val(),
					documentProcessProcessNameFilter: $('#DocumentProcessProcessNameFilterId').val(),
					ltDesignationDesignationTitleFilter: $('#LTDesignationDesignationTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditDocumentActivityModalSaved', function () {
            getDocumentActivities();
        });

		$('#GetDocumentActivitiesButton').click(function (e) {
            e.preventDefault();
            getDocumentActivities();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getDocumentActivities();
		  }
		});
    });
})();