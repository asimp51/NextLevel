//(function ($) {
//    app.modals.CreateOrEditSalesVisitModal = function () {

//        var _salesVisitsService = abp.services.app.salesVisits;

//        var _modalManager;
//        var _$salesVisitInformationForm = null;

//        this.init = function (modalManager) {
//            _modalManager = modalManager;

//            var modal = _modalManager.getModal();
//            modal.find('.date-picker').datepicker({
//                autoclose: true,
//                format: 'yyyy-mm-dd'
//            });

//            _$salesVisitInformationForm = _modalManager.getModal().find('form[name=SalesVisitInformationsForm]');
//            _$salesVisitInformationForm.validate();
//        };

//        this.save = function () {
//            if (!_$salesVisitInformationForm.valid()) {
//                return;
//            }

//            var salesVisit = _$salesVisitInformationForm.serializeFormToObject();

//            _modalManager.setBusy(true);
//            _salesVisitsService.createOrEdit(
//                salesVisit
//            ).done(function () {
//                abp.notify.info(app.localize('SavedSuccessfully'));
//                _modalManager.close();
//                abp.event.trigger('app.createOrEditSalesVisitModalSaved');
//            }).always(function () {
//                _modalManager.setBusy(false);
//            });
//        };
//    };
//})(jQuery);


(function ($) {
    app.modals.CreateOrEditSalesVisitModal = function () {
        debugger;
        var _salesVisitsService = abp.services.app.salesVisits;
        var _modalManager;
        var _$form = null;
        debugger
        this.init = function (modalManager) {
            _modalManager = modalManager;

            // Initialize form elements
            this.initForm();

            // Initialize validation

            // Set up save handler
            this.setupSaveHandler();
        };

        this.initForm = function () {
            _$form = _modalManager.getModal().find('form[name=SalesVisitInformationsForm]');
            debugger;
            // Initialize date picker
            _$form.find('.date-picker').datepicker({
                format: 'yyyy-mm-dd',
                autoclose: true,
                todayHighlight: true
            });

        };

        this.setupSaveHandler = function () {
            _$form.find('#SaveSalesVisitButton').click(function (e) {
                e.preventDefault();
                this.save();
            }.bind(this));

            // Also handle form submission
            _$form.submit(function (e) {
                e.preventDefault();
                this.save();
            }.bind(this));
        };
        this.save = function () {
            if (!_$form.valid()) {
                _$form.validate().focusInvalid();
                return;
            }
            debugger;
            var salesVisit = _$form.serializeFormToObject();

            // Prepare serviceIds array
            salesVisit.serviceIds = _$form.find('#SalesVisit_Services').val() || [];

            // Convert outcome to number
            salesVisit.salesCompanyId = parseInt(salesVisit.salesCompanyId) || null;
            salesVisit.salesUserId = parseInt(salesVisit.salesUserId) || 0;
            salesVisit.outcome = parseInt(salesVisit.outcome);

            // Convert date string to proper DateTime format
            salesVisit.visitDate = new Date(salesVisit.visitDate).toISOString();

            _modalManager.setBusy(true);

            var savePromise;
            if (salesVisit.id > 0) {
                savePromise = _salesVisitsService.updateSalesVisit(salesVisit);
            } else {
                savePromise = _salesVisitsService.createSalesVisit(salesVisit);
            }

            savePromise
                .done(function (result) {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    _modalManager.setResult(result);
                    _modalManager.close();
                })
                .fail(function (error) {
                    abp.notify.error(error.message);
                    console.error(error);
                })
                .always(function () {
                    _modalManager.setBusy(false);
                });
        };
    };
})(jQuery);