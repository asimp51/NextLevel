ï»¿(function () {
    $(function () {

        var _$incidentCommentsTable = $('#IncidentCommentsTable');
        var _incidentCommentsService = abp.services.app.incidentComments;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentComments.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentComments.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentComments.Delete')
        };

               

		 var _viewIncidentCommentModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentComments/ViewincidentCommentModal',
            modalClass: 'ViewIncidentCommentModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentCommentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentCommentsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentCommentsTableFilter').val(),
					commentsFilter: $('#CommentsFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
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
                                    window.location="/App/IncidentComments/ViewIncidentComment/" + data.record.incidentComment.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentComments/CreateOrEdit/" + data.record.incidentComment.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentComment(data.record.incidentComment);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentComment.comments",
						 name: "comments"   
					},
					{
						targets: 2,
						 data: "incidentIncidentName" ,
						 name: "incidentFk.incidentName" 
					}
            ]
        });

        function getIncidentComments() {
            dataTable.ajax.reload();
        }

        function deleteIncidentComment(incidentComment) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentCommentsService.delete({
                            id: incidentComment.id
                        }).done(function () {
                            getIncidentComments(true);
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
            _incidentCommentsService
                .getIncidentCommentsToExcel({
				filter : $('#IncidentCommentsTableFilter').val(),
					commentsFilter: $('#CommentsFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentCommentModalSaved', function () {
            getIncidentComments();
        });

		$('#GetIncidentCommentsButton').click(function (e) {
            e.preventDefault();
            getIncidentComments();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentComments();
		  }
		});
    });
})();