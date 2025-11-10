ï»¿(function () {
    $(function () {

        var _$objectiveHintsTable = $('#ObjectiveHintsTable');
        var _objectiveHintsService = abp.services.app.objectiveHints;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ObjectiveHints.Create'),
            edit: abp.auth.hasPermission('Pages.ObjectiveHints.Edit'),
            'delete': abp.auth.hasPermission('Pages.ObjectiveHints.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ObjectiveHints/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ObjectiveHints/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditObjectiveHintModal'
        });       

		 var _viewObjectiveHintModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ObjectiveHints/ViewobjectiveHintModal',
            modalClass: 'ViewObjectiveHintModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$objectiveHintsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _objectiveHintsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ObjectiveHintsTableFilter').val(),
					hintFilter: $('#HintFilterId').val()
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
                                    _viewObjectiveHintModal.open({ id: data.record.objectiveHint.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.objectiveHint.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteObjectiveHint(data.record.objectiveHint);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "objectiveHint.hint",
						 name: "hint"   
					}
            ]
        });

        function getObjectiveHints() {
            dataTable.ajax.reload();
        }

        function deleteObjectiveHint(objectiveHint) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _objectiveHintsService.delete({
                            id: objectiveHint.id
                        }).done(function () {
                            getObjectiveHints(true);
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

        $('#CreateNewObjectiveHintButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _objectiveHintsService
                .getObjectiveHintsToExcel({
				filter : $('#ObjectiveHintsTableFilter').val(),
					hintFilter: $('#HintFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditObjectiveHintModalSaved', function () {
            getObjectiveHints();
        });

		$('#GetObjectiveHintsButton').click(function (e) {
            e.preventDefault();
            getObjectiveHints();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getObjectiveHints();
		  }
		});
    });
})();