(function () {
    $(function () {
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;
        var _auditQuestionsService = abp.services.app.auditQuestions;
        var _auditFindingsService = abp.services.app.auditFindings;

        // Pagination state variables
        var currentPage = 1;
        var totalPages = 0;
        var currentSubClauseId = 0;
        var answeredPages = [];

        var config = {
            switchBarSimple: 'Basic',
            switchBarReach: 'Full',
            switchBarDefault: 'Basic',
            toolbar: 'Basic',
            extraPlugins: 'switchbar'
        };

        // Initialize tabs
        $('#parentHorizontalTab').easyResponsiveTabs({
            type: 'default',
            width: 'auto',
            fit: true,
            closed: 'accordion',
            tabidentify: 'hor_1',
            activate: function (event) {
                var $tab = $(this);
                var $info = $('#nested-tabInfo');
                var $name = $('span', $info);
                $name.text($tab.text());
                $info.show();
            }
        });

        $('.ChildVerticalTab').easyResponsiveTabs({
            type: 'vertical',
            width: 'auto',
            fit: true,
            tabidentify: 'ver_1',
            activetab_bg: '#fff',
            inactive_bg: '#F5F5F5',
            active_border_color: '#c1c1c1',
            active_content_border_color: '#5AB1D0'
        });

        // ====================================================================
        // PAGINATION FUNCTIONS
        // ====================================================================

        // Function to load answered pages from backend
        function loadAnsweredPages(checklistSubClauseId, planId, internalAuditPlanChecklistId, callback) {
            if (!checklistSubClauseId || !planId || !internalAuditPlanChecklistId) {
                return;
            }

            $.ajax({
                url: abp.appPath + "App/InternalAuditPlans/GetAnsweredQuestions",
                type: 'POST',
                data: {
                    checklistSubClauseId: checklistSubClauseId,
                    planId: planId,
                    internalAuditPlanChecklistId: internalAuditPlanChecklistId
                },
                success: function (data) {
                    answeredPages = data || [];
                    renderPaginationControls();
                    if (callback) callback();
                },
                error: function () {
                    // Silently fail - pagination will work without answered highlighting
                    answeredPages = [];
                    renderPaginationControls();
                }
            });
        }

        // Function to render pagination controls
        function renderPaginationControls() {
            var paginationHtml = '';

            // Previous button
            var hasPrevious = currentPage > 1;
            if (hasPrevious) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav-prev">';
                paginationHtml += '<i class="fal fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" disabled>';
                paginationHtml += '<i class="fal fa-chevron-left"></i> Previous';
                paginationHtml += '</button>';
            }

            // Page numbers (show 5 pages at a time)
            var startPage = Math.max(1, currentPage - 2);
            var endPage = Math.min(totalPages, currentPage + 2);

            // First page
            if (startPage > 1) {
                paginationHtml += renderPageButton(1);
                if (startPage > 2) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
            }

            // Page numbers
            for (var i = startPage; i <= endPage; i++) {
                paginationHtml += renderPageButton(i);
            }

            // Last page
            if (endPage < totalPages) {
                if (endPage < totalPages - 1) {
                    paginationHtml += '<span class="pagination-ellipsis">...</span>';
                }
                paginationHtml += renderPageButton(totalPages);
            }

            // Next button
            var hasNext = currentPage < totalPages;
            if (hasNext) {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination btn-nav-next">';
                paginationHtml += 'Next <i class="fal fa-chevron-right"></i>';
                paginationHtml += '</button>';
            } else {
                paginationHtml += '<button type="button" class="btn btn-default btn-pagination" disabled>';
                paginationHtml += 'Next <i class="fal fa-chevron-right"></i>';
                paginationHtml += '</button>';
            }

            // Update pagination container
            $('#paginationButtons').html(paginationHtml);
        }

        // Function to render individual page button
        function renderPageButton(pageNum) {
            var isCurrentPage = (pageNum === currentPage);
            var isAnswered = answeredPages.indexOf(pageNum) !== -1;

            var btnClass = 'btn-default';
            var iconHtml = '';

            if (isCurrentPage) {
                btnClass = 'btn-primary active';
            } else if (isAnswered) {
                btnClass = 'btn-answered';
                iconHtml = '<i class="fal fa-check page-check"></i>';
            }

            return '<button type="button" class="btn ' + btnClass + ' btn-pagination btn-page-num" data-page="' + pageNum + '">' +
                iconHtml + pageNum + '</button>';
        }

        // Navigate to specific page
        function navigateToPage(pageNumber) {
            var ckId = currentSubClauseId;
            var planId = $("#InternalAuditPlanId").val();
            var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val();

            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestion",
                dataType: "html",
                async: true,
                data: {
                    "PageNumber": pageNumber,
                    "ChecklistSubClauseId": ckId,
                    "InternalAuditPlanChecklistId": internalAuditPlanChecklistId,
                    "PlanId": planId,
                    "Id": 0,
                    "ChecklistMasterClauseId": 0
                },
                success: function (data) {
                    abp.ui.clearBusy();
                    $("#Qpartial" + ckId).html(data);

                    // Reinitialize CKEDITOR
                    if (CKEDITOR.instances['description']) {
                        CKEDITOR.instances['description'].destroy();
                    }
                    CKEDITOR.replace('description', {
                        height: '100px',
                    });
                },
                error: function () {
                    abp.ui.clearBusy();
                    abp.message.error('Failed to load question');
                }
            });
        }

        // ====================================================================
        // EVENT HANDLERS
        // ====================================================================

        // Listen for partial view loaded event
        $(document).on('auditQuestionPartialLoaded', function (event, paginationData) {
            if (paginationData.isView === "1") {
                return; // Skip if in view mode
            }

            // Update pagination state
            currentPage = paginationData.currentPage;
            totalPages = paginationData.totalPages;
            currentSubClauseId = paginationData.checklistSubClauseId;

            // Update hidden fields
            $("#CurrentPage").val(currentPage);
            $("#TotalPages").val(totalPages);
            $("#HasPrevious").val(paginationData.hasPrevious ? "1" : "0");
            $("#HasNext").val(paginationData.hasNext ? "1" : "0");

            // Load answered pages and render pagination
            var planId = $("#InternalAuditPlanId").val();
            var internalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val();

            loadAnsweredPages(currentSubClauseId, planId, internalAuditPlanChecklistId, function() {
                // Initialize form validation after pagination is rendered
                var questionId = paginationData.questionId;
                var _$auditQuestionInformationForm = $('form[name="AuditQuestionInformationsForm' + questionId + '"]');

                if (_$auditQuestionInformationForm.length > 0) {
                    _$auditQuestionInformationForm.validate();

                    // Bind event handlers
                    bindEventHandlers(questionId, _$auditQuestionInformationForm);
                }
            });
        });

        // Pagination button click handler
        $(document).on('click', '.btn-page-num', function () {
            var pageNumber = $(this).data('page');
            navigateToPage(pageNumber);
        });

        $(document).on('click', '.btn-nav-prev', function () {
            if (currentPage > 1) {
                navigateToPage(currentPage - 1);
            }
        });

        $(document).on('click', '.btn-nav-next', function () {
            if (currentPage < totalPages) {
                navigateToPage(currentPage + 1);
            }
        });

        // When user clicks on a sub-clause tab
        $(document).on('click touchstart', '.InnerUl li', function (e) {
            debugger;
            var subClauseId = $(this)[0].id;
            var planId = $("#InternalAuditPlanId").val();
            var planChecklistId = $("#InternalAuditPlanChecklistId").val();

            $("#SubClauseText").val($(this)[0].innerText);
            $("#ChecklistSubClauseId").val(subClauseId);
            currentSubClauseId = subClauseId;

            // Load first question of this sub-clause
            navigateToPage(1);
        });

        // ====================================================================
        // BIND EVENT HANDLERS FOR EACH QUESTION
        // ====================================================================
        function bindEventHandlers(questionId, _$auditQuestionInformationForm) {
            var ChecklistSubClauseId = $("#ChecklistSubClauseId1").val();
            var InternalAuditPlanChecklistId = $("#InternalAuditPlanChecklistId").val();

            // Event: ChecklistProgress
            abp.event.on('app.ChecklistProgress', function (data) {
                debugger;
                abp.ui.setBusy();
                $.ajax({
                    url: abp.appPath + "App/InternalAuditPlans/ChecklistProgress",
                    type: 'POST',
                    datatype: 'html',
                    data: { ChecklistSubClauseId: data.ChecklistSubClauseId, InternalAuditPlanChecklistId: data.InternalAuditPlanChecklistId, isProcess: data.isProcess, isOverall: data.isOverall },
                    success: function (dataR) {
                        abp.ui.clearBusy();
                        if (dataR) {
                            $("#chkqProg").html(dataR);
                        }
                    }
                });
            });

            // Event: AuditQuestionProfile
            abp.event.on('app.AuditQuestionProfile', function (data) {
                debugger;
                abp.ui.setBusy();
                $.ajax({
                    url: abp.appPath + "App/InternalAuditPlans/AuditQuestionProfile",
                    type: 'POST',
                    datatype: 'html',
                    data: { Id: data.Id, ChecklistSubClauseId: data.ChecklistSubClauseId, InternalAuditPlanChecklistId: data.InternalAuditPlanChecklistId, IsProcess: data.IsProcess },
                    success: function (dataR) {
                        abp.ui.clearBusy();
                        if (dataR) {
                            $("#auditQ").html(dataR);
                        }
                    }
                });
            });

            // Save function
            window['save' + questionId] = function (id) {
                if (!_$auditQuestionInformationForm.valid()) {
                    return;
                }
                var messageLength = CKEDITOR.instances.description.getData().replace(/<[^>]*>/gi, '').length;
                if (!messageLength) {
                    abp.notify.warn(app.localize('DescriptionIsRequired'));
                    return;
                }

                $("#description").val(CKEDITOR.instances.description.getData());
                $("#InternalAuditPlanChecklistId").val($("#InternalAuditPlanChecklistId1").val())
                var auditQuestion = _$auditQuestionInformationForm.serializeFormToObject();

                abp.ui.setBusy();
                _auditQuestionsService.createOrEdit(auditQuestion).done(function (data) {
                    $("#Id").val(data);
                    abp.notify.success(app.localize('SavedSuccessfully'));

                    if (id == 2) {
                        $("input[name='reportFinding']").prop("checked", true)
                        $("input[name='reportFinding']").trigger('change')
                    }

                    abp.event.trigger('app.ChecklistProgress', { ChecklistSubClauseId: ChecklistSubClauseId, InternalAuditPlanChecklistId: InternalAuditPlanChecklistId, isProcess: false, isOverall: false });
                    abp.event.trigger('app.AuditQuestionProfile', { Id: data, ChecklistSubClauseId: ChecklistSubClauseId, InternalAuditPlanChecklistId: InternalAuditPlanChecklistId, isProcess: false, isOverall: false });

                    // Reload answered pages after save
                    var planId = $("#InternalAuditPlanId").val();
                    loadAnsweredPages(currentSubClauseId, planId, InternalAuditPlanChecklistId);
                }).always(function () {
                    abp.ui.clearBusy();
                });
            };

            // Finding ID change handler
            $("input[name = 'findingId']").off('click').on('click', function (e) {
                e.stopImmediatePropagation();
                var id = this.value;
                if (id == 1 || id == 2) {
                    $("#isFinding").show();
                    var messageLength = CKEDITOR.instances.description.getData().replace(/<[^>]*>/gi, '').length;
                    if (!messageLength) {
                        CKEDITOR.instances['description'].setData($("input[name='findingId']:checked").data("label"));
                    }
                } else {
                    $("#isFinding").hide();
                    CKEDITOR.instances['description'].setData($("input[name='findingId']:checked").data("label"));
                }

                window['save' + questionId](id);
            });

            // Finish button handler
            $("button[name = 'isfinish']").off('click').on('click', function (e) {
                var Id = this.id;
                e.stopImmediatePropagation()
                abp.ui.setBusy();
                $.ajax({
                    type: "POST",
                    url: abp.appPath + "App/InternalAuditPlans/IsFinish",
                    dataType: "html",
                    data: {
                        "AuditTypeId": $("#InternalAuditPlanId").val(),
                        "IsProcess": false,
                    },
                    success: function (data) {
                        debugger;
                        abp.ui.clearBusy();
                        var obj = JSON.parse(data);
                        total = (parseInt(obj.result.clq) - parseInt(obj.result.aq));
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSureToFinish') + " " + total + " " + app.localize('outof') + " " + obj.result.clq + " " + app.localize('questionsarenotanswered'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    _internalAuditSchedulesService.createOrEdit({
                                        id: Id,
                                        status: 6
                                    }).done(function (data) {
                                        abp.ui.clearBusy();
                                        window.location = "/App/InternalAuditSchedules/";
                                    })
                                }
                            }
                        );
                    }
                });
            });

            // Report finding change handler
            var _createOrEditModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/AuditFindings/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditAuditFindingModal'
            });

            $(document).off('change', "input[name='reportFinding']").on('change', "input[name='reportFinding']", function (event, state) {
                debugger;
                event.stopImmediatePropagation();

                var planId = $("#InternalAuditPlanId").val()
                var id = $("#Id").val()
                var qId = $("#QuestionId").val()
                var SubClauseText = $("#SubClauseText").val()
                var AuditScheduleId = $("#AuditScheduleId").val()
                var ChecklistType = $("#ChecklistType").val()
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()

                if (id != "") {
                    if (event.target.checked) {
                        _createOrEditModal.open({ planid: planId, InternalAuditChecklistId: InternalAuditChecklistId, qId: qId, SubClauseText: SubClauseText, AuditScheduleId: AuditScheduleId, ChecklistType: ChecklistType });
                    } else {
                        var id = $("#QuestionId").val();
                        deleteAuditFinding(id);
                    }
                } else {
                    $("input[name='reportFinding']").prop("checked", false)
                }
            });

            function deleteAuditFinding(auditFinding) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _auditFindingsService.delete({
                                id: auditFinding
                            }).done(function () {
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        } else {
                            $("input[name='reportFinding']").prop("checked", true)
                        }
                    }
                );
            }

            $(".findingview").off('click').on('click', function () {
                debugger;
                var planId = $("#InternalAuditPlanId").val()
                var qId = $("#QuestionId").val()
                var SubClauseText = $("#SubClauseText").val()
                var AuditScheduleId = $("#AuditScheduleId").val()
                var ChecklistType = $("#ChecklistType").val()
                var InternalAuditChecklistId = $("#InternalAuditPlanChecklistId").val()

                _createOrEditModal.open({ id: this.id, InternalAuditChecklistId: InternalAuditChecklistId, planid: planId, qId: qId, SubClauseText: SubClauseText, AuditScheduleId: AuditScheduleId, ChecklistType: ChecklistType, Isview: true });
            });
        }

        var _createOrEditComment = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/UpdateCommentVC',
            modalClass: 'EditKeyResult'
        });
        $(document).on('click', '.plancomments', function (e) { /*$("").click(function () {*/
            e.stopImmediatePropagation();
            var id = this.id;
            _createOrEditComment.open({ MasterRecordId: id });
        });
    });
})();
