(function ($) {
    app.modals.ImportPreviewModal = function () {

        var _salesCompaniesService = abp.services.app.salesCompanies;
        var _modalManager;
        var _rows = [];

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            // Make modal wider for table display
            modal.find('.modal-dialog').addClass('modal-xl');

            // Read data from global bridge
            _rows = window._importPreviewData || [];
            window._importPreviewData = null;

            // Render the table immediately
            renderTable();

            // Remove all duplicates button
            modal.find('#removeAllDupsBtn').on('click', function () {
                modal.find('#importPreviewBody tr[data-status="duplicate"]').remove();
                refreshFromDom();
            });

            // Confirm import button
            modal.find('#confirmImportBtn').on('click', function () {
                var remaining = [];
                modal.find('#importPreviewBody tr').each(function () {
                    var $tr = $(this);
                    var status = $tr.data('status');
                    if (status === 'new') {
                        remaining.push({
                            name: $tr.data('name'),
                            address: $tr.data('address'),
                            contactPerson: $tr.data('contact'),
                            designation: $tr.data('designation'),
                            phone: $tr.data('phone'),
                            email: $tr.data('email'),
                            webAddress: $tr.data('web'),
                            areaName: $tr.data('area'),
                            typeName: $tr.data('type'),
                            contactsJson: $tr.attr('data-contactsjson') || ''
                        });
                    }
                });

                if (remaining.length === 0) {
                    abp.notify.warn(app.localize('NoRecordsToImport'));
                    return;
                }

                _modalManager.setBusy(true);
                _salesCompaniesService.importValidatedCompanies({
                    companies: remaining
                }).done(function (result) {
                    _modalManager.setBusy(false);
                    var msg = app.localize('ImportSuccessCount').replace('{0}', result.successCount);
                    if (result.errorCount > 0) {
                        msg += '\n' + app.localize('ImportErrors') + ': ' + result.errorCount;
                    }
                    abp.notify.success(msg);
                    _modalManager.close();
                    abp.event.trigger('app.importCompaniesCompleted');
                }).fail(function () {
                    _modalManager.setBusy(false);
                    abp.notify.error(app.localize('ImportErrors'));
                });
            });
        };

        function renderTable() {
            var modal = _modalManager.getModal();
            var $body = modal.find('#importPreviewBody');
            $body.empty();

            var newCount = 0, dupCount = 0, errCount = 0;

            for (var i = 0; i < _rows.length; i++) {
                var r = _rows[i];
                var statusBadge = '';
                var bgColor = '';

                if (r.status === 'new') {
                    statusBadge = '<span class="badge" style="background:#28a745;color:#fff;font-size:11px;padding:4px 8px;border-radius:10px;"><i class="fas fa-check mr-1"></i>' + app.localize('New') + '</span>';
                    bgColor = '';
                    newCount++;
                } else if (r.status === 'duplicate') {
                    statusBadge = '<span class="badge" style="background:#e67e22;color:#fff;font-size:11px;padding:4px 8px;border-radius:10px;"><i class="fas fa-exclamation-triangle mr-1"></i>' + app.localize('Duplicate') + '</span>';
                    bgColor = 'background:#fff3e0;';
                    dupCount++;
                } else {
                    statusBadge = '<span class="badge" style="background:#dc3545;color:#fff;font-size:11px;padding:4px 8px;border-radius:10px;" title="' + escapeHtml(r.errorMessage || '') + '"><i class="fas fa-times mr-1"></i>' + app.localize('Error') + '</span>';
                    bgColor = 'background:#fce4e4;';
                    errCount++;
                }

                var deleteBtn = (r.status !== 'new')
                    ? '<button class="btn btn-sm btn-outline-danger remove-row-btn" title="' + app.localize('Delete') + '"><i class="fas fa-trash-alt"></i></button>'
                    : '';

                // Build contacts display
                var contactsDisplay = '';
                var contacts = r.contacts || [];
                var contactCount = contacts.length;
                if (contactCount > 0) {
                    var tooltipNames = contacts.map(function (c) { return (c.name || '') + (c.phone ? ' (' + c.phone + ')' : ''); }).join('\n');
                    var badgeColor = contactCount > 1 ? '#17a2b8' : '#6c757d';
                    contactsDisplay = '<span class="badge" style="background:' + badgeColor + ';color:#fff;font-size:11px;padding:4px 8px;border-radius:10px;cursor:help;" title="' + escapeAttr(tooltipNames) + '"><i class="fas fa-users mr-1"></i>' + contactCount + ' ' + (contactCount === 1 ? app.localize('Contact') : app.localize('Contacts')) + '</span>';
                    // Show first contact name below badge
                    if (contacts[0] && contacts[0].name) {
                        contactsDisplay += '<br><small class="text-muted">' + escapeHtml(contacts[0].name) + '</small>';
                    }
                } else if (r.contactPerson) {
                    contactsDisplay = escapeHtml(r.contactPerson);
                }

                var contactsJsonAttr = r.contactsJson ? escapeAttr(r.contactsJson) : '';

                var $tr = $('<tr data-status="' + r.status + '" data-name="' + escapeAttr(r.name) + '" data-address="' + escapeAttr(r.address) + '" data-contact="' + escapeAttr(r.contactPerson) + '" data-designation="' + escapeAttr(r.designation) + '" data-phone="' + escapeAttr(r.phone) + '" data-email="' + escapeAttr(r.email) + '" data-web="' + escapeAttr(r.webAddress) + '" data-area="' + escapeAttr(r.areaName) + '" data-type="' + escapeAttr(r.typeName) + '" data-contactsjson="' + contactsJsonAttr + '" style="' + bgColor + '">' +
                    '<td>' + r.rowIndex + '</td>' +
                    '<td><strong>' + escapeHtml(r.name || '') + '</strong></td>' +
                    '<td>' + escapeHtml(r.address || '') + '</td>' +
                    '<td>' + contactsDisplay + '</td>' +
                    '<td>' + escapeHtml(r.webAddress || '') + '</td>' +
                    '<td>' + escapeHtml(r.areaName || '') + '</td>' +
                    '<td>' + escapeHtml(r.typeName || '') + '</td>' +
                    '<td class="text-center">' + statusBadge + '</td>' +
                    '<td class="text-center">' + deleteBtn + '</td>' +
                    '</tr>');

                $body.append($tr);
            }

            updateSummary(newCount, dupCount, errCount);

            // Per-row delete
            $body.off('click', '.remove-row-btn').on('click', '.remove-row-btn', function () {
                $(this).closest('tr').remove();
                refreshFromDom();
            });
        }

        function refreshFromDom() {
            var modal = _modalManager.getModal();
            var newCount = modal.find('#importPreviewBody tr[data-status="new"]').length;
            var dupCount = modal.find('#importPreviewBody tr[data-status="duplicate"]').length;
            var errCount = modal.find('#importPreviewBody tr[data-status="error"]').length;
            updateSummary(newCount, dupCount, errCount);
        }

        function updateSummary(n, d, e) {
            var modal = _modalManager.getModal();
            modal.find('#summaryNew .count').text(n);
            modal.find('#summaryDuplicate .count').text(d);
            modal.find('#summaryError .count').text(e);
        }

        function escapeHtml(str) {
            if (!str) return '';
            return str.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
        }

        function escapeAttr(str) {
            if (!str) return '';
            return str.replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/'/g, '&#39;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
        }
    };
})(jQuery);
