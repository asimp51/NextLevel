ï»¿(function ($) {
    app.modals.AddImageModal = function () {

        var _modalManager;
        var $jcropApi = null;
        var uploadedFileToken = null;
        var contentType = null;
        var organizationUnitId = null;
        var Id = null;
        var fileExtention = null;
        var fileName = null;

        var _todolistsService = abp.services.app.todolists;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            $('#ChangeProfilePictureModalForm input[name=ProfilePicture]').change(function () {
                $('#ChangeProfilePictureModalForm').submit();
            });

            $('#ChangeProfilePictureModalForm').ajaxForm({
                beforeSubmit: function (formData, jqForm, options) {
                    debugger
                    var $fileInput = $('#ChangeProfilePictureModalForm input[name=ProfilePicture]');
                    var files = $fileInput.get()[0].files;

                    if (!files.length) {
                        return false;
                    }

                    var file = files[0];
                    var type = '.'+file.type.slice(file.type.lastIndexOf('/') + 1);
                    //File type check
                    var type1 = '|' + file.type.slice(file.type.lastIndexOf('/') + 1) + '|';
                    if ('|jpg|jpeg|png|gif|'.indexOf(type1) === -1) {
                        abp.message.warn(app.localize('ProfilePicture_Warn_FileType'));
                        return false;
                    }

                    //File size check
                    if (file.size > 1240000) //1MB
                    {
                        abp.message.warn(app.localize('ProfilePicture_Warn_SizeLimit', app.maxProfilPictureBytesUserFriendlyValue));
                        return false;
                    }
                    type
                    var mimeType = _.filter(formData, {name: 'ProfilePicture'})[0].value.type;
                    formData.push({name: 'FileType', value: mimeType});
                    formData.push({name: 'FileName', value: 'ProfilePicture'});
                    formData.push({name: 'FileToken', value: app.guid()});
                    formData.push({ name: 'Id', value: $("#ImgTaskId").val() });
                    formData.push({ name: 'FileExtention', value: type });

                    return true;
                },
                success: function (response) {
                    if (response.success) {
                        var $profilePictureResize = $('#ProfilePictureResize');
                        debugger
                        var profileFilePath = abp.appPath + 'File/DownloadTempFile?fileToken=' + response.result.fileToken + '&fileName=' + response.result.fileName + '&fileType=' + response.result.fileType + '&v=' + new Date().valueOf();
                        uploadedFileToken = response.result.fileToken;
                        contentType = response.result.contentType;
                        fileName = response.result.fileName;
                        fileType = response.result.fileType;
                        fileExtention = response.result.fileExtention;
                        Id = response.result.id;
                        if ($jcropApi) {
                            $jcropApi.destroy();
                        }

                        $profilePictureResize.show();
                        $profilePictureResize.attr('src', profileFilePath);
                        $profilePictureResize.attr('originalWidth', response.result.width);
                        $profilePictureResize.attr('originalHeight', response.result.height);

                        $profilePictureResize.Jcrop({
                            setSelect: [0, 0, 100, 100],
                            aspectRatio: 1,
                            boxWidth: 400,
                            boxHeight: 400
                        }, function () {
                            $jcropApi = this;
                        });

                    } else {
                        abp.message.error(response.error.message);
                    }
                }
            });

            $('#ProfilePictureResize').hide();

            //$('#Profile_UseGravatarProfilePicture').change(function () {
            //    var useGravatarProfilePicture = $(this).is(":checked");
            //    var $modal = _modalManager.getModal();
            //    debugger
            //    if (useGravatarProfilePicture) {
            //        $('[name="ProfilePicture"]').attr("disabled", "disabled");
            //        $modal.find(".jcrop-active").hide();
            //    } else {
            //        $('[name="ProfilePicture"]').removeAttr("disabled");
            //        $modal.find(".jcrop-active").show();
            //    }
            //});
        };

        this.save = function () {
            var input = {};
            debugger
           
                if (!uploadedFileToken) {
                    abp.notify.warn(app.localize("PleaseSelectAPicture"));
                    return;
                }

                var resizeParams = {};
                if ($jcropApi) {
                    resizeParams = $jcropApi.getSelection();
                }

                var containerWidth = $jcropApi.getContainerSize()[0];
                var containerHeight = $jcropApi.getContainerSize()[1];

                var originalWidth = containerWidth;
                var originalHeight = containerHeight;

                if ($('#ProfilePictureResize')) {
                    originalWidth = parseInt($('#ProfilePictureResize').attr("originalWidth"));
                    originalHeight = parseInt($('#ProfilePictureResize').attr("originalHeight"));
                }

                var widthRatio = originalWidth / containerWidth;
                var heightRatio = originalHeight / containerHeight;

                input = {
                    fileToken: uploadedFileToken,
                    x: parseInt(resizeParams.x * widthRatio),
                    y: parseInt(resizeParams.y * heightRatio),
                    width: parseInt(resizeParams.w * widthRatio),
                    height: parseInt(resizeParams.h * heightRatio),
                    Id: Id,
                    fileName: fileName,
                    fileType: fileType,
                    fileExtention: fileExtention,
                    contentType: contentType,
                };
            
            
            _todolistsService.uploadImage(input).done(function () {
                if($jcropApi){
                    $jcropApi.destroy();
                    $jcropApi = null;
                }
                abp.event.trigger('app.UpdateKanbanBoard');

               // $('.profile-image').attr('src', app.getLogoPicturePath());
                _modalManager.close();
            });
        };
    };
})(jQuery);