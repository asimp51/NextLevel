ï»¿(function () {
    $(function () {

        var _$followUpsTable = $('#FollowUpsTable');
        var _followUpsService = abp.services.app.followUps;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.FollowUps.Create'),
            edit: abp.auth.hasPermission('Pages.FollowUps.Edit'),
            'delete': abp.auth.hasPermission('Pages.FollowUps.Delete')
        };

               

		 var _viewFollowUpModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FollowUps/ViewfollowUpModal',
            modalClass: 'ViewFollowUpModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$followUpsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _followUpsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#FollowUpsTableFilter').val(),
					minObjectiveIdFilter: $('#MinObjectiveIdFilterId').val(),
					maxObjectiveIdFilter: $('#MaxObjectiveIdFilterId').val(),
					commentsFilter: $('#CommentsFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minNextFollowUpDateFilter:  getDateFilter($('#MinNextFollowUpDateFilterId')),
					maxNextFollowUpDateFilter:  getDateFilter($('#MaxNextFollowUpDateFilterId')),
					minCommentedByFilter: $('#MinCommentedByFilterId').val(),
					maxCommentedByFilter: $('#MaxCommentedByFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val()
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
                                    window.location="/App/FollowUps/ViewFollowUp/" + data.record.followUp.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/FollowUps/CreateOrEdit/" + data.record.followUp.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteFollowUp(data.record.followUp);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "followUp.objectiveId",
						 name: "objectiveId"   
					},
					{
						targets: 2,
						 data: "followUp.comments",
						 name: "comments"   
					},
					{
						targets: 3,
						 data: "followUp.filePath",
						 name: "filePath"   
					},
					{
						targets: 4,
						 data: "followUp.nextFollowUpDate",
						 name: "nextFollowUpDate" ,
					render: function (nextFollowUpDate) {
						if (nextFollowUpDate) {
							return moment(nextFollowUpDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 5,
						 data: "followUp.commentedBy",
						 name: "commentedBy"   
					},
					{
						targets: 6,
						 data: "followUp.progress",
						 name: "progress"   
					}
            ]
        });

        function getFollowUps() {
            dataTable.ajax.reload();
        }

        function deleteFollowUp(followUp) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _followUpsService.delete({
                            id: followUp.id
                        }).done(function () {
                            getFollowUps(true);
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
            _followUpsService
                .getFollowUpsToExcel({
				filter : $('#FollowUpsTableFilter').val(),
					minObjectiveIdFilter: $('#MinObjectiveIdFilterId').val(),
					maxObjectiveIdFilter: $('#MaxObjectiveIdFilterId').val(),
					commentsFilter: $('#CommentsFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minNextFollowUpDateFilter:  getDateFilter($('#MinNextFollowUpDateFilterId')),
					maxNextFollowUpDateFilter:  getDateFilter($('#MaxNextFollowUpDateFilterId')),
					minCommentedByFilter: $('#MinCommentedByFilterId').val(),
					maxCommentedByFilter: $('#MaxCommentedByFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditFollowUpModalSaved', function () {
            getFollowUps();
        });

		$('#GetFollowUpsButton').click(function (e) {
            e.preventDefault();
            getFollowUps();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getFollowUps();
		  }
		});
    });
})();