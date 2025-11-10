ï»¿(function () {
    $(function () {

        var _$difficultyTypesTable = $('#DifficultyTypesTable');
        var _difficultyTypesService = abp.services.app.difficultyTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DifficultyTypes.Create'),
            edit: abp.auth.hasPermission('Pages.DifficultyTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.DifficultyTypes.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/DifficultyTypes/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DifficultyTypes/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditDifficultyTypeModal'
                });
                   


		
		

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

        var dataTable = _$difficultyTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _difficultyTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#DifficultyTypesTableFilter').val(),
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
                            _createOrEditModal.open({ id: data.record.difficultyType.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteDifficultyType(data.record.difficultyType);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "difficultyType.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "difficultyType.description",
						 name: "description"   
					}
            ]
        });

        function getDifficultyTypes() {
            dataTable.ajax.reload();
        }

        function deleteDifficultyType(difficultyType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _difficultyTypesService.delete({
                            id: difficultyType.id
                        }).done(function () {
                            getDifficultyTypes(true);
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

        $('#CreateNewDifficultyTypeButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditDifficultyTypeModalSaved', function () {
            getDifficultyTypes();
        });

		$('#GetDifficultyTypesButton').click(function (e) {
            e.preventDefault();
            getDifficultyTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getDifficultyTypes();
		  }
		});
		
		
		
    });
})();
