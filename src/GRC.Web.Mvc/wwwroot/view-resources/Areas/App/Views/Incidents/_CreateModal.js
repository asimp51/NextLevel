ï»¿(function ($) {
    Dropzone.autoDiscover = false;
    Dropzone.options.myDropzone = false;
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

        const dropzones = []
        $('.dropzoneI').each(function (i, el) {
            const name = 'g_' + $(el).data('field')
            var myDropzone = new Dropzone(el, {
                url: "/App/Incidents/AddReportFile",
                autoProcessQueue: false,
                uploadMultiple: true,
                parallelUploads: 10,
                maxFiles: 10,
                paramName: name,
                addRemoveLinks: true,
                init: function () {
                    debugger;
                    var thisDropzone = this;

                    //Call the action method to load the images from the server
                    if ($("#id").val() != "") {
                        $.getJSON(abp.appPath + "App/Incidents/GetAttachments/?id=" + $("#id").val()).done(function (data) {
                            if (data.result != '') {
                                debugger;
                                $.each(data.result, function (index, item) {
                                    //// Create the mock file:
                                    var mockFile = {
                                        name: item.fileName,
                                        size: item.fileSize,
                                    };
                                    if (el.id == "myDropzone" && item.status == 1) {
                                        // Call the default addedfile event handler
                                        thisDropzone.emit("addedfile", mockFile);

                                        // And optionally show the thumbnail of the file:
                                        thisDropzone.emit("thumbnail", mockFile, item.filePath);
                                        // the following line already exists
                                        if (thisDropzone.options.addRemoveLinks) {

                                            /* NEW PART */
                                            mockFile._openLink = el.createElement("<a class=\"dz-open\" href=\"javascript:undefined;\">Open File</a>");
                                            mockFile._openLink.addEventListener("click", function (e) {
                                                e.preventDefault();
                                                e.stopPropagation();
                                                window.open(abp.appPath + item.filePath);
                                            });
                                        }
                                    }
                                    /* END OF NEW PART */

                                    // the following lines already exist
                                    //        file._removeLink = Dropzone.createElement("<a class=\"dz-remove\" href=\"javascript:undefined;\">" + this.options.dictRemoveFile + "</a>");
                                    //       file._removeLink.addEventListener("click", function (e) {
                                    // If you use the maxFiles option, make sure you adjust it to the
                                    // correct amount:
                                    //var existingFileCount = 1; // The number of files already uploaded
                                    //myDropzone.options.maxFiles = myDropzone.options.maxFiles - existingFileCount;
                                });
                            }
                        });
                    }
                }



            })
            dropzones.push(myDropzone)
        })



        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {

                $(this).slideDown();
            },

            hide: function (deleteElement) {
                var params = [this];
                $(this).slideUp(deleteElement);



            }
        });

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

        $("#IncidentInformationsForm").submit(function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();
            debugger;
            if (!_$correctiveActionInformationForm.valid()) {
                return;
            }

          
            abp.ui.setBusy();

            let Form = new FormData($('form[name=IncidentInformationsForm]')[0]);

            dropzones.forEach(dropzone => {
                let { paramName } = dropzone.options
                dropzone.files.forEach((file, i) => {
                    debugger;

                    Form.append(paramName + '[' + i + ']', file)
                })
            })


            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Incidents/AddFile",
                datatype: 'Json',
                data: Form,
                processData: false,
                contentType: false,

            }).done(function () {
                debugger;

                abp.notify.info(app.localize('SavedSuccessfully'));
                window.location = "/App/CorrectiveActions";
            }).always(function () {
                abp.ui.clearBusy();
            });

      
            return false;
        });

    };

})(jQuery);