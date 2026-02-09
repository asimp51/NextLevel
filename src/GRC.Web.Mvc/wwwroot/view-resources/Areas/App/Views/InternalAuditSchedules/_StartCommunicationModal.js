(function ($) {
    app.modals.StartCommunicationModal = function () {
        var _modalManager;
        var modalId;
        var _auditQuestionJsonService = abp.services.app.auditQuestionJson;
        var _$form = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });
            _$form = _modalManager.getModal().find('form');
        };

        this.shown = function () {
            // Modal shown event
        };

        this.save = function () {
            var internalAuditPlanChecklistId = $('#InternalAuditPlanChecklistId').val();
            var rawQuestionGuids = $('#SelectedQuestionGuids').val();
            var selectedQuestionGuids = rawQuestionGuids.split(',').filter(g => g);
            var message = $('#Message').val();

            // Debug logging
            console.log('Raw question GUIDs from hidden field:', rawQuestionGuids);
            console.log('Parsed question GUIDs:', selectedQuestionGuids);
            console.log('Number of questions:', selectedQuestionGuids.length);

            // Get selected users from EJS DropdownTree
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('UserIds'), 'dropdowntree');
            var selectedUserIds = dropDownTreeInstance.value;

            console.log('Selected user IDs:', selectedUserIds);

            // Validation
            if (!selectedUserIds || selectedUserIds.length === 0) {
                abp.message.warn(app.localize('PleaseSelectAtLeastOneUser'));
                return;
            }

            if (!message || message.trim() === '') {
                abp.message.warn(app.localize('PleaseEnterMessage'));
                return;
            }

            if (selectedQuestionGuids.length === 0) {
                abp.message.warn(app.localize('NoQuestionsSelected'));
                return;
            }

            // Get files (if any)
            var files = $('#Files')[0].files;
            var filesArray = [];

            // TODO: Handle file upload separately if needed
            // For now, we'll process without files

            abp.message.confirm(
                app.localize('SendCommunicationConfirmMessage', selectedQuestionGuids.length, selectedUserIds.length),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        sendCommunications(internalAuditPlanChecklistId, selectedQuestionGuids, selectedUserIds, message, filesArray);
                    }
                }
            );
        };

        async function sendCommunications(checklistId, questionGuids, userIds, message, files) {
            abp.ui.setBusy();

            console.log('sendCommunications called with:');
            console.log('  checklistId:', checklistId);
            console.log('  questionGuids:', questionGuids);
            console.log('  userIds:', userIds);

            var totalToSend = questionGuids.length * userIds.length;
            var sentCount = 0;

            console.log('Total communications to send (sequentially):', totalToSend);

            try {
                // Send communications SEQUENTIALLY to avoid race condition
                // Each request must complete before the next one starts
                for (var i = 0; i < questionGuids.length; i++) {
                    var questionGuid = questionGuids[i];
                    for (var j = 0; j < userIds.length; j++) {
                        var userId = userIds[j];
                        var receiverId = parseInt(userId.split("-").pop());
                        console.log('Creating communication for question:', questionGuid, 'to user:', receiverId);

                        var input = {
                            internalAuditPlanChecklistId: parseInt(checklistId),
                            questionGuid: questionGuid,
                            receiverId: receiverId,
                            message: message,
                            files: files // File handling to be implemented
                        };

                        // Wait for each communication to complete before sending the next
                        await _auditQuestionJsonService.addCommunication(input);
                        sentCount++;
                        console.log('Communication sent:', sentCount, '/', totalToSend);
                    }
                }

                abp.notify.success(app.localize('CommunicationsSentSuccessfully', sentCount));

                // Trigger event to refresh data
                abp.event.trigger('app.auditCommunicationStarted', {
                    checklistId: checklistId,
                    questionCount: questionGuids.length,
                    userCount: userIds.length
                });

                _modalManager.close();

                // Optionally switch to Conversation Timeline tab
                $('a[href="#tab_direction-3"]').tab('show');
            } catch (error) {
                console.error('Error sending communications:', error);
                abp.message.error(app.localize('ErrorSendingCommunications'));
            } finally {
                abp.ui.clearBusy();
            }
        }
    };
})(jQuery);
