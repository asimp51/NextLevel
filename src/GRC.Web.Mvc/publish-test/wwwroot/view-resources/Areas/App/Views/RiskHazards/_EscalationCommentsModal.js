(function ($) {
    app.modals.EscalationCommentsModal = function () {
        var _riskHazardsService = abp.services.app.riskHazards;
        var _modalManager;
        var _$form = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            _$form = _modalManager.getModal().find('form');

            _$form.validate({
                rules: {
                    comments: {
                        maxlength: 1000
                    }
                }
            });

            _$form.on('submit', function (e) {
                e.preventDefault();

                if (!_$form.valid()) {
                    return;
                }

                var riskHazardId = $('#RiskHazardId').val();
                var comments = $('#Comments').val();

                var input = {
                    id: parseInt(riskHazardId),
                    comments: comments
                };

                abp.ui.setBusy(_$form);

                _riskHazardsService.escalateRisk(input)
                    .done(function () {
                        abp.notify.success(app.localize('RiskEscalatedSuccessfully'));
                        _modalManager.close();
                        abp.event.trigger('riskEscalated', { riskHazardId: riskHazardId });
                    })
                    .always(function () {
                        abp.ui.clearBusy(_$form);
                    });
            });
        };
    };
})(jQuery);
