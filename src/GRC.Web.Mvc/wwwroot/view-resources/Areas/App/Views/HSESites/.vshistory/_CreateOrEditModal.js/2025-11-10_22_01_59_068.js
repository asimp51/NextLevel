ï»¿(function ($) {
    app.modals.CreateOrEditHSESiteModal = function () {

        var _hseSitesService = abp.services.app.hSESites;

        var _modalManager;
        var _$hseSiteInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$hseSiteInformationForm = _modalManager.getModal().find('form[name=HSESiteInformationsForm]');
            _$hseSiteInformationForm.validate();
            modal.find('#img1').imageUploader({
                maxSize: 2 * 1024 * 1024,
                maxFiles: 1,
                label: ""
            });
            if ($("#id").val() != "") {
                debugger;
                let preloaded = [
                    {
                        id: $("#id").val(), src: $("#FilePath").val()
                    },

                ];

                $('#HSESite_FilePath').imageUploader({
                    preloaded: preloaded,
                    imagesInputName: 'photos1',
                    preloadedInputName: 'old',
                    maxSize: 2 * 1024 * 1024,
                    maxFiles: 1
                });

            }
            else {
                $('#HSESite_FilePath').imageUploader({
                    // preloaded: preloaded,
                    imagesInputName: 'photos1',
                    preloadedInputName: 'old',
                    maxSize: 2 * 1024 * 1024,
                    maxFiles: 1
                });

            }

           
        };


        $("#HSESiteInformationsForm").submit(function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();
            if (!_$hseSiteInformationForm.valid()) {
                return;
            }

         //   var hseSite = _$hseSiteInformationForm.serializeFormToObject();
            let Form = new FormData($('form[name=HSESiteInformationsForm]')[0]);

            _modalManager.setBusy(true);

            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/HSESites/AddFile",
                datatype: 'Json',
                data: Form,
                processData: false,
                contentType: false,
                success: function (response) {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    _modalManager.close();
                    abp.event.trigger('app.createOrEditHSESiteModalSaved');
                    _modalManager.setBusy(false);
                    window.location = "/App/HSESites";

                }
            });

            //    // wrap it in a jQuery object and then invoke ajaxSubmit
            //$(this).ajaxSubmit(options);

            // !!! Important !!!
            // always return false to prevent standard browser submit and page navigation
            return false;
        });

        this.save = function () {
            if (!_$hseSiteInformationForm.valid()) {
                return;
            }

            var hseSite = _$hseSiteInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _hseSitesService.createOrEdit(
				hseSite
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditHSESiteModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);


var x = document.getElementById("location");

function getLocation() {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(showPosition, showError);
    }
    else { x.innerHTML = "Geolocation is not supported by this browser."; }
}

function showPosition(position) {
    debugger;
    var lat = position.coords.latitude;
    var lon = position.coords.longitude;
    $("#Latitude").val(lat)
    $("#Longitude").val(lon)
    var latlon = new google.maps.LatLng(lat, lon)
    var mapholder = document.getElementById('location')
    mapholder.style.height = '250px';
    mapholder.style.width = '100%';

    var myOptions = {
        center: latlon, zoom: 14,
        mapTypeId: google.maps.MapTypeId.ROADMAP,
        mapTypeControl: false,
        navigationControlOptions: { style: google.maps.NavigationControlStyle.SMALL }
    };
    var map = new google.maps.Map(document.getElementById("location"), myOptions);
    var marker = new google.maps.Marker({ position: latlon, map: map, title: "You are here!" });
}

function showError(error) {
    switch (error.code) {
        case error.PERMISSION_DENIED:
            x.innerHTML = "User denied the request for Geolocation."
            break;
        case error.POSITION_UNAVAILABLE:
            x.innerHTML = "Location information is unavailable."
            break;
        case error.TIMEOUT:
            x.innerHTML = "The request to get user location timed out."
            break;
        case error.UNKNOWN_ERROR:
            x.innerHTML = "An unknown error occurred."
            break;
    }
}