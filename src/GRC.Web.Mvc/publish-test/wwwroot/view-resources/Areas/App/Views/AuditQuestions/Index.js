(function () {
    $(function () {

        var _$auditQuestionsTable = $('#AuditQuestionsTable');
        var _auditQuestionsService = abp.services.app.auditQuestions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AuditQuestions.Create'),
            edit: abp.auth.hasPermission('Pages.AuditQuestions.Edit'),
            'delete': abp.auth.hasPermission('Pages.AuditQuestions.Delete')
        };

               

		 var _viewAuditQuestionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditQuestions/ViewauditQuestionModal',
            modalClass: 'ViewAuditQuestionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$auditQuestionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _auditQuestionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#AuditQuestionsTableFilter').val(),
					minQuestionIdFilter: $('#MinQuestionIdFilterId').val(),
					maxQuestionIdFilter: $('#MaxQuestionIdFilterId').val(),
					minFindingIdFilter: $('#MinFindingIdFilterId').val(),
					maxFindingIdFilter: $('#MaxFindingIdFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					reportFindingFilter: $('#ReportFindingFilterId').val()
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
                                    window.location="/App/AuditQuestions/ViewAuditQuestion/" + data.record.auditQuestion.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/AuditQuestions/CreateOrEdit/" + data.record.auditQuestion.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteAuditQuestion(data.record.auditQuestion);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "auditQuestion.questionId",
						 name: "questionId"   
					},
					{
						targets: 2,
						 data: "auditQuestion.findingId",
						 name: "findingId"   
					},
					{
						targets: 3,
						 data: "auditQuestion.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "auditQuestion.filePath",
						 name: "filePath"   
					},
					{
						targets: 5,
						 data: "auditQuestion.reportFinding",
						 name: "reportFinding"  ,
						render: function (reportFinding) {
							if (reportFinding) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					}
            ]
        });

        function getAuditQuestions() {
            dataTable.ajax.reload();
        }

        function deleteAuditQuestion(auditQuestion) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _auditQuestionsService.delete({
                            id: auditQuestion.id
                        }).done(function () {
                            getAuditQuestions(true);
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
            _auditQuestionsService
                .getAuditQuestionsToExcel({
				filter : $('#AuditQuestionsTableFilter').val(),
					minQuestionIdFilter: $('#MinQuestionIdFilterId').val(),
					maxQuestionIdFilter: $('#MaxQuestionIdFilterId').val(),
					minFindingIdFilter: $('#MinFindingIdFilterId').val(),
					maxFindingIdFilter: $('#MaxFindingIdFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					reportFindingFilter: $('#ReportFindingFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAuditQuestionModalSaved', function () {
            getAuditQuestions();
        });

		$('#GetAuditQuestionsButton').click(function (e) {
            e.preventDefault();
            getAuditQuestions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getAuditQuestions();
		  }
		});
    });
})();