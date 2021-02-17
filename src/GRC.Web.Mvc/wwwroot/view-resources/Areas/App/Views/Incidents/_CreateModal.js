(function ($) {
    app.modals.CreateIncidentModal = function () {
            debugger;

            var _incidentsService = abp.services.app.incidents;

            var _modalManager;
            var _$incidentInformationForm = null;



           this.init = function (modalManager) {
                _modalManager = modalManager;
               debugger;
              //  var modal = _modalManager.getModal();
                _$incidentInformationForm = _modalManager.getModal().find('form[name=IncidentInformationsForm]');

           };



            //this.save = function () {
            //    if (!_$incidentInformationForm.valid()) {
            //        return;
            //    }

            //    var incident = _$incidentInformationForm.serializeFormToObject();

            //    _modalManager.setBusy(true);
            //    _incidentsService.createOrEdit(
            //        incident
            //    ).done(function () {
            //        abp.notify.info(app.localize('SavedSuccessfully'));
            //        _modalManager.close();
            //        abp.event.trigger('app.createOrEditIncidentModalSaved');
            //    }).always(function () {
            //        _modalManager.setBusy(false);
            //    });
            //};
      

        function save(successCallback) {
          
            debugger;            

            var incident = _$incidentInformationForm.serializeFormToObject();

            _modalManager.setBusy(true);
            _incidentsService.createOrEdit(
                incident
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();

                abp.event.trigger('app.createOrEditIncidentModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };

var KTWizard4 = function () {
    var e, r, t;
    return {
        init: function () {
            var i;
            KTUtil.get("kt_wizard_v4"), e = $("#kt_form"), (t = new KTWizard("kt_wizard_v4", {
                startStep: 1,
                clickableSteps: !0
            })).on("beforeNext", function (e) {
                !0 !== r.form() && e.stop()
            }), t.on("beforePrev", function (e) {
                !0 !== r.form() && e.stop()
            }), t.on("change", function (e) {
                KTUtil.scrollTop()
            }), r = e.validate({
                ignore: ":hidden",
                //rules: {
                //    fname: {
                //        required: !0
                //    },
                //    lname: {
                //        required: !0
                //    },
                //    phone: {
                //        required: !0
                //    },
                //    emaul: {
                //        required: !0,
                //        email: !0
                //    },
                //    address1: {
                //        required: !0
                //    },
                //    postcode: {
                //        required: !0
                //    },
                //    city: {
                //        required: !0
                //    },
                //    state: {
                //        required: !0
                //    },
                //    country: {
                //        required: !0
                //    },
                //    ccname: {
                //        required: !0
                //    },
                //    ccnumber: {
                //        required: !0,
                //        creditcard: !0
                //    },
                //    ccmonth: {
                //        required: !0
                //    },
                //    ccyear: {
                //        required: !0
                //    },
                //    cccvv: {
                //        required: !0,
                //        minlength: 2,
                //        maxlength: 3
                //    }
                //},
                //invalidHandler: function (e, r) {
                //    KTUtil.scrollTop(), swal.fire({
                //        title: "",
                //        text: "There are some errors in your submission. Please correct them.",
                //        type: "error",
                //        confirmButtonClass: "btn btn-secondary"
                //    })
                //},
                submitHandler: function (e) { }
            }), (i = e.find('[data-ktwizard-type="action-submit"]')).on("click", function (t) {
                t.preventDefault(), r.form() && (KTApp.progress(i), save())
            })
        }
    }
}();
    KTWizard4.init()
    };
})(jQuery);