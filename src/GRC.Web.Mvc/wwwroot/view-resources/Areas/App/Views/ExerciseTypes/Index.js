ï»¿(function () {
    $(function () {

        var _$exerciseTypesTable = $('#ExerciseTypesTable');
        var _exerciseTypesService = abp.services.app.exerciseTypes;
		var _entityTypeFullName = 'GRC.BCM.ExerciseType';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ExerciseTypes.Create'),
            edit: abp.auth.hasPermission('Pages.ExerciseTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.ExerciseTypes.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/ExerciseTypes/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ExerciseTypes/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditExerciseTypeModal'
                });
                   


		        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
		        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$exerciseTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _exerciseTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ExerciseTypesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.exerciseType.id });                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            iconStyle: 'fas fa-history mr-2',
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.exerciseType.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteExerciseType(data.record.exerciseType);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "exerciseType.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "exerciseType.description",
						 name: "description"   
					}
            ]
        });

        function getExerciseTypes() {
            dataTable.ajax.reload();
        }

        function deleteExerciseType(exerciseType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _exerciseTypesService.delete({
                            id: exerciseType.id
                        }).done(function () {
                            getExerciseTypes(true);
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

        $('#CreateNewExerciseTypeButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditExerciseTypeModalSaved', function () {
            getExerciseTypes();
        });

		$('#GetExerciseTypesButton').click(function (e) {
            e.preventDefault();
            getExerciseTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getExerciseTypes();
		  }
		});
		
		
		
    });
})();
