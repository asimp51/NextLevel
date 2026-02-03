(function ($) {
    app.modals.SelectInspectionChecklistModal = function () {

        var _inspectionsService = abp.services.app.inspections;
        var _modalManager;
        var _$form;
        var _totalCount = 0;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            _$form = _modalManager.getModal().find('form[id=SelectInspectionChecklistForm]');

            // Initialize search functionality
            initializeSearch();
        };

        function initializeSearch() {
            var $searchInput = $('#checklistSearch');
            var $clearBtn = $('#clearSearch');
            var $container = $('#checklistContainer');
            var $noResults = $('#noSearchResults');
            var $countBadge = $('#checklistCount');

            _totalCount = $container.find('.checklist-card').length;

            // Search on input
            $searchInput.on('input', function () {
                var searchTerm = $(this).val().toLowerCase().trim();
                filterChecklists(searchTerm);
            });

            // Clear search
            $clearBtn.on('click', function () {
                $searchInput.val('');
                filterChecklists('');
                $searchInput.focus();
            });

            // Filter function
            function filterChecklists(searchTerm) {
                var visibleCount = 0;

                $container.find('.checklist-card').each(function () {
                    var $card = $(this);
                    var name = $card.data('name') || '';
                    var description = $card.data('description') || '';

                    if (searchTerm === '' || name.indexOf(searchTerm) !== -1 || description.indexOf(searchTerm) !== -1) {
                        $card.show();
                        visibleCount++;
                    } else {
                        $card.hide();
                    }
                });

                // Show/hide no results message
                if (visibleCount === 0 && searchTerm !== '') {
                    $noResults.show();
                } else {
                    $noResults.hide();
                }

                // Update count badge
                if (searchTerm !== '') {
                    $countBadge.text(visibleCount + ' / ' + _totalCount + ' ' + (app.localize('Items') || 'Items'));
                } else {
                    $countBadge.text(_totalCount + ' ' + (app.localize('Items') || 'Items'));
                }
            }
        }

        this.save = function () {
            var inspectionId = $('#SelectChecklist_InspectionId').val();
            var selectedChecklistId = $('input[name="selectedChecklistId"]:checked').val();

            if (!selectedChecklistId) {
                abp.message.warn(app.localize('PleaseSelectChecklist'));
                return;
            }

            _modalManager.setBusy(true);

            _inspectionsService.attachChecklist(inspectionId, selectedChecklistId)
                .done(function () {
                    abp.notify.success(app.localize('ChecklistAttachedSuccessfully'));
                    _modalManager.close();
                    abp.event.trigger('app.inspectionChecklistAttached', {
                        inspectionId: inspectionId,
                        checklistId: selectedChecklistId
                    });
                })
                .always(function () {
                    _modalManager.setBusy(false);
                });
        };
    };
})(jQuery);
