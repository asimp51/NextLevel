(function () {
    $(function () {

        var _$checklistQuestionsTable = $('#ChecklistQuestionsTable');
        var _checklistQuestionsService = abp.services.app.checklistQuestions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ChecklistQuestions.Create'),
            edit: abp.auth.hasPermission('Pages.ChecklistQuestions.Edit'),
            'delete': abp.auth.hasPermission('Pages.ChecklistQuestions.Delete')
        };

               

		 var _viewChecklistQuestionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ChecklistQuestions/ViewchecklistQuestionModal',
            modalClass: 'ViewChecklistQuestionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$checklistQuestionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _checklistQuestionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ChecklistQuestionsTableFilter').val(),
					minChecklistMasterIdFilter: $('#MinChecklistMasterIdFilterId').val(),
					maxChecklistMasterIdFilter: $('#MaxChecklistMasterIdFilterId').val(),
					questionFilter: $('#QuestionFilterId').val(),
					clauseNoFilter: $('#ClauseNoFilterId').val()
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
                                    window.location="/App/ChecklistQuestions/ViewChecklistQuestion/" + data.record.checklistQuestion.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ChecklistQuestions/CreateOrEdit/" + data.record.checklistQuestion.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteChecklistQuestion(data.record.checklistQuestion);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "checklistQuestion.checklistMasterId",
						 name: "checklistMasterId"   
					},
					{
						targets: 2,
						 data: "checklistQuestion.question",
						 name: "question"   
					},
					{
						targets: 3,
						 data: "checklistQuestion.clauseNo",
						 name: "clauseNo"   
					}
            ]
        });

        function getChecklistQuestions() {
            dataTable.ajax.reload();
        }

        function deleteChecklistQuestion(checklistQuestion) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _checklistQuestionsService.delete({
                            id: checklistQuestion.id
                        }).done(function () {
                            getChecklistQuestions(true);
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
            _checklistQuestionsService
                .getChecklistQuestionsToExcel({
				filter : $('#ChecklistQuestionsTableFilter').val(),
					minChecklistMasterIdFilter: $('#MinChecklistMasterIdFilterId').val(),
					maxChecklistMasterIdFilter: $('#MaxChecklistMasterIdFilterId').val(),
					questionFilter: $('#QuestionFilterId').val(),
					clauseNoFilter: $('#ClauseNoFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditChecklistQuestionModalSaved', function () {
            getChecklistQuestions();
        });

		$('#GetChecklistQuestionsButton').click(function (e) {
            e.preventDefault();
            getChecklistQuestions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getChecklistQuestions();
		  }
		});
    });
})();