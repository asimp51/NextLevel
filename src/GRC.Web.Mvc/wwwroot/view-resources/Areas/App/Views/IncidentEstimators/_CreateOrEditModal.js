ï»¿(function ($) {
    app.modals.CreateOrEditIncidentEstimatorModal = function () {

        var _incidentEstimatorsService = abp.services.app.incidentEstimators;

        var _modalManager;
        var _$incidentEstimatorInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            debugger;
  
            modal.find('.date-picker').timeDurationPicker({
                years: false,
                months: false,
                days: true,
                hours: true,
                minutes: true,
                seconds: false,
                //defaultValue: function () {
                //    // The function must return either a String in ISO 8601 format (preferable)
                //    // (see https://en.wikipedia.org/wiki/ISO_8601#Durations),
                //    // or a Number - number of seconds

                //    return $("#duration").val(); // return parseInt($('#seconds').val(), 10);
                //},
                onSelect: function (element, seconds, duration, text) {
                    debugger;

                    $(element).next().next().val(seconds); // Number of seconds
                    $(element).next().val(duration); // ISO 8601 (PnYnMnDTnHnMnS)
                    $(element).val(text); // Human-readable duration
                }
            });
            _$incidentEstimatorInformationForm = _modalManager.getModal().find('form[name=IncidentEstimatorInformationsForm]');
            _$incidentEstimatorInformationForm.validate();
            $('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },

                show: function () {
                    debugger;
                    //  var id = $(this).find("a")[1].id;
                    $('.date-picker').timeDurationPicker({
                        years: false,
                        months: false,
                        days: true,
                        hours: true,
                        minutes: true,
                        seconds: false,
                        //defaultValue: function () {
                        //    // The function must return either a String in ISO 8601 format (preferable)
                        //    // (see https://en.wikipedia.org/wiki/ISO_8601#Durations),
                        //    // or a Number - number of seconds

                        //    return $("#duration").val(); // return parseInt($('#seconds').val(), 10);
                        //},
                        onSelect: function (element, seconds, duration, text) {
                            debugger;

                            $(element).next().next().val(seconds); // Number of seconds
                            $(element).next().val(duration); // ISO 8601 (PnYnMnDTnHnMnS)
                            $(element).val(text); // Human-readable duration
                        }
                    });

                  

                    //var repeaterItems = $('span[id="increment"]').length;
                    //$(this).find("span[id='increment'").text(repeaterItems);
                    //var id = $(this).find("a")[1].id;
                    //$(this).find("a[id='" + id + "'").attr('id', "0");

                    //  $(this).find("a[class='addNote'").val(0);

                    $(this).slideDown();
                },

                hide: function (deleteElement) {
                    var params = [this];
                    var id = $(this).find("a")[1].id;
                    var repeaterItems = $(".repeat").find('span[id="increment"]').length;
                    var innettext = this.innerText;
                    abp.message.confirm(
                        '',
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                _managementReviewAgendasService.delete({
                                    id: id
                                }).done(function () {
                                    $(this).slideUp(deleteElement);
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    for (let i = 0; i < repeaterItems; i++) {
                                        if ((parseInt(innettext) - 1) == i) {
                                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else if ((parseInt(innettext) - 1) < i) {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                        }
                                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                    }
                                });
                            }
                        }
                    );

                }
            });

            $('#kt_repeater_2').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },

                show: function () {
                    debugger;
                    //  var id = $(this).find("a")[1].id;



                    //var repeaterItems = $('span[id="increment"]').length;
                    //$(this).find("span[id='increment'").text(repeaterItems);
                    //var id = $(this).find("a")[1].id;
                    //$(this).find("a[id='" + id + "'").attr('id', "0");

                    //  $(this).find("a[class='addNote'").val(0);

                    $(this).slideDown();
                },

                hide: function (deleteElement) {
                    var params = [this];
                    var id = $(this).find("a")[1].id;
                    var repeaterItems = $(".repeat").find('span[id="increment"]').length;
                    var innettext = this.innerText;
                    abp.message.confirm(
                        '',
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                _managementReviewAgendasService.delete({
                                    id: id
                                }).done(function () {
                                    $(this).slideUp(deleteElement);
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    for (let i = 0; i < repeaterItems; i++) {
                                        if ((parseInt(innettext) - 1) == i) {
                                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else if ((parseInt(innettext) - 1) < i) {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                        }
                                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                    }
                                });
                            }
                        }
                    );

                }
            });

        };

		  

        this.save = function () {
            if (!_$incidentEstimatorInformationForm.valid()) {
                return;
            }

            var incidentEstimator = _$incidentEstimatorInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentEstimatorsService.createOrEdit(
				incidentEstimator
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentEstimatorModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);