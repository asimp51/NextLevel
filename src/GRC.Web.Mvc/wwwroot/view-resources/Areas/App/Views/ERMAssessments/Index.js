ï»¿(function () {
    $(function () {

        var _$ermAssessmentsTable = $('#ERMAssessmentsTable');
        var _ermAssessmentsService = abp.services.app.ermAssessments;
		var _entityTypeFullName = 'GRC.RiskManagement.ERMAssessment';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ERMAssessments.Create'),
            edit: abp.auth.hasPermission('Pages.ERMAssessments.Edit'),
            'delete': abp.auth.hasPermission('Pages.ERMAssessments.Delete')
        };

               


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

        var dataTable = _$ermAssessmentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _ermAssessmentsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ERMAssessmentsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					teamFilter: $('#TeamFilterId').val(),
					minImmatureFilter: $('#MinImmatureFilterId').val(),
					maxImmatureFilter: $('#MaxImmatureFilterId').val(),
					minOptimisedFilter: $('#MinOptimisedFilterId').val(),
					maxOptimisedFilter: $('#MaxOptimisedFilterId').val(),
					minManagedFilter: $('#MinManagedFilterId').val(),
					maxManagedFilter: $('#MaxManagedFilterId').val(),
					minPerformedFilter: $('#MinPerformedFilterId').val(),
					maxPerformedFilter: $('#MaxPerformedFilterId').val(),
					minAwareFilter: $('#MinAwareFilterId').val(),
					maxAwareFilter: $('#MaxAwareFilterId').val(),
					notesFilter: $('#NotesFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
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
                            window.location="/App/ERMAssessments/CreateOrEdit/" + data.record.ermAssessment.id;                                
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
                                    entityId: data.record.ermAssessment.id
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
                                deleteERMAssessment(data.record.ermAssessment);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "ermAssessment.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "ermAssessment.team",
						 name: "team"   
					},
					{
						targets: 4,
						 data: "ermAssessment.immature",
						 name: "immature"   
					},
					{
						targets: 5,
						 data: "ermAssessment.optimised",
						 name: "optimised"   
					},
					{
						targets: 6,
						 data: "ermAssessment.managed",
						 name: "managed"   
					},
					{
						targets: 7,
						 data: "ermAssessment.performed",
						 name: "performed"   
					},
					{
						targets: 8,
						 data: "ermAssessment.aware",
						 name: "aware"   
					},
					{
						targets: 9,
						 data: "ermAssessment.notes",
						 name: "notes"   
					},
					{
						targets: 10,
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
					}
            ]
        });

        function getERMAssessments() {
            dataTable.ajax.reload();
        }

        function deleteERMAssessment(ermAssessment) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ermAssessmentsService.delete({
                            id: ermAssessment.id
                        }).done(function () {
                            getERMAssessments(true);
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

                

		

        abp.event.on('app.createOrEditERMAssessmentModalSaved', function () {
            getERMAssessments();
        });

		$('#GetERMAssessmentsButton').click(function (e) {
            e.preventDefault();
            getERMAssessments();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getERMAssessments();
		  }
		});
		
		
		
    });
})();
