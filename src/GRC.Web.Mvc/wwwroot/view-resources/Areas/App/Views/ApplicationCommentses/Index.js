(function () {
    $(function () {

        var _$applicationCommentsesTable = $('#ApplicationCommentsesTable');
        var _applicationCommentsesService = abp.services.app.applicationCommentses;
		var _entityTypeFullName = 'GRC.Common.ApplicationComments';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ApplicationCommentses.Create'),
            edit: abp.auth.hasPermission('Pages.ApplicationCommentses.Edit'),
            'delete': abp.auth.hasPermission('Pages.ApplicationCommentses.Delete')
        };

               

		 var _viewApplicationCommentsModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ApplicationCommentses/ViewapplicationCommentsModal',
            modalClass: 'ViewApplicationCommentsModal'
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

        var dataTable = _$applicationCommentsesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _applicationCommentsesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ApplicationCommentsesTableFilter').val(),
					commentFilter: $('#CommentFilterId').val(),
					latitudeFilter: $('#LatitudeFilterId').val(),
					longitudeFilter: $('#LongitudeFilterId').val(),
					coordinatesFilter: $('#CoordinatesFilterId').val(),
					minReadStateFilter: $('#MinReadStateFilterId').val(),
					maxReadStateFilter: $('#MaxReadStateFilterId').val(),
					minReceiverReadStateFilter: $('#MinReceiverReadStateFilterId').val(),
					maxReceiverReadStateFilter: $('#MaxReceiverReadStateFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val()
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
                                    window.location="/App/ApplicationCommentses/ViewApplicationComments/" + data.record.applicationComments.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ApplicationCommentses/CreateOrEdit/" + data.record.applicationComments.id;                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.applicationComments.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteApplicationComments(data.record.applicationComments);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "applicationComments.comment",
						 name: "comment"   
					},
					{
						targets: 2,
						 data: "applicationComments.masterRecordId",
						 name: "masterRecordId"   
					},
					{
						targets: 3,
						 data: "applicationComments.moduleName",
						 name: "moduleName"   
					},
					{
						targets: 4,
						 data: "applicationComments.moduleId",
						 name: "moduleId"   
					},
					{
						targets: 5,
						 data: "applicationComments.filePath",
						 name: "filePath"   
					},
					{
						targets: 6,
						 data: "applicationComments.parentId",
						 name: "parentId"   
					},
					{
						targets: 7,
						 data: "applicationComments.latitude",
						 name: "latitude"   
					},
					{
						targets: 8,
						 data: "applicationComments.longitude",
						 name: "longitude"   
					},
					{
						targets: 9,
						 data: "applicationComments.coordinates",
						 name: "coordinates"   
					},
					{
						targets: 10,
						 data: "applicationComments.readState",
						 name: "readState"   
					},
					{
						targets: 11,
						 data: "applicationComments.receiverReadState",
						 name: "receiverReadState"   
					},
					{
						targets: 12,
						 data: "userName" ,
						 name: "userFk.name" 
					},
					{
						targets: 13,
						 data: "userName2" ,
						 name: "targetUserFk.name" 
					}
            ]
        });

        function getApplicationCommentses() {
            dataTable.ajax.reload();
        }

        function deleteApplicationComments(applicationComments) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _applicationCommentsesService.delete({
                            id: applicationComments.id
                        }).done(function () {
                            getApplicationCommentses(true);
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
            _applicationCommentsesService
                .getApplicationCommentsesToExcel({
				filter : $('#ApplicationCommentsesTableFilter').val(),
					commentFilter: $('#CommentFilterId').val(),
					latitudeFilter: $('#LatitudeFilterId').val(),
					longitudeFilter: $('#LongitudeFilterId').val(),
					coordinatesFilter: $('#CoordinatesFilterId').val(),
					minReadStateFilter: $('#MinReadStateFilterId').val(),
					maxReadStateFilter: $('#MaxReadStateFilterId').val(),
					minReceiverReadStateFilter: $('#MinReceiverReadStateFilterId').val(),
					maxReceiverReadStateFilter: $('#MaxReceiverReadStateFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditApplicationCommentsModalSaved', function () {
            getApplicationCommentses();
        });

		$('#GetApplicationCommentsesButton').click(function (e) {
            e.preventDefault();
            getApplicationCommentses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getApplicationCommentses();
		  }
		});
    });
})();