(function ($) {
    app.modals.CreateOrEditSkillSetResultModal = function () {

        var _skillSetResultsService = abp.services.app.skillSetResults;
        var _trainingRequiredsService = abp.services.app.trainingRequireds;
        debugger
        var _modalManager;
        var _$skillSetResultInformationForm = null;
        // Add these as instance variables
        var selfAllFiles = [];
        var managerAllFiles = [];
		
		
        function formatState(item) {
        
            if (!item.id) {
                return item.text;
            }
            var profileId = (item.element.title == "" ? null : item.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
            );
            return $state;

        }
        function formatState2(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId;
            if (state.id == 1) {
                profileId = '<span><span style="background-color: rgb(167,166,167);color: white" class="badge1 mr-1">0</span> ' + state.text + '</span>'

            }
            else if (state.id == 2) {
                profileId = '<span> <span style="background-color: rgb(181,7,7);color: white" class="badge1 mr-1">1</span>' + state.text + '</span>'

            }
            else if (state.id == 3) {
                profileId = '<span> <span style="background-color: rgb(233,144,19);color: white" class="badge1 mr-1">2</span>' + state.text + '</span>'

            }
            else if (state.id == 4) {
                profileId = '<span> <span style="background-color: rgb(98,195,46);color: white" class="badge1 mr-1">3</span>' + state.text + '</span>'

            }
            else if (state.id == 5) {
                profileId = '<span> <span style="background-color: rgb(106,50,156);color: white" class="badge1 mr-1">4</span>' + state.text + '</span>'

            }



            var $state = $(
                profileId
            );
            return $state;

        }


     

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            
            modalId = _modalManager.getModalId();

            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$skillSetResultInformationForm = _modalManager.getModal().find('form[name=SkillSetResultInformationsForm]');
            
            _$skillSetResultInformationForm.validate();
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });

            $('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },
               
                show: function () {
                    debugger
                    $(this).slideDown();
                    var newItem = $(this);

                    // Copy values from the last item (or any default values)
                    var lastItem = $('#kt_repeater_1 [data-repeater-item]').first();
                    newItem.find('input[id="SkillSetId"]').val(lastItem.find('input[id="SkillSetId"]').val());
                    newItem.find('input[id="UserId"]').val(lastItem.find('input[id="UserId"]').val());
                    newItem.find('input[Id="Id"]').attr("id", "");
                    $(this).find(".deletebutton").attr("id", "");



                    // Show the new item
                    newItem.show();

                 

                },

                hide: function (deleteElement) {
                    debugger
                    var id = "";
                    if ($(this).find(".deletebutton").length != 0) {
                        id = $(this).find(".deletebutton")[0].id;
                    }
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    abp.ui.setBusy();

                                    _trainingRequiredsService.delete({
                                        id: id
                                    }).done(function () {
                                        abp.ui.clearBusy();
                                        $(this).slideUp(deleteElement);
                                        abp.notify.success(app.localize('SuccessfullyDeleted'));

                                        

                                    });
                                }
                            }
                        );
                    }
                    else  {
                        $(this).slideUp(deleteElement);
                    }
                },
                //  isFirstItemUndeletable: true


            });

            //$('#customFile').on('change', function () {
            //    debugger;
            //    var id = $(this).data("id");
            //    var userId = $("#userId").val();

                
            //    UploadMyEviddence(id, userId)
            //})

            //$(document).on('click', '.delFile', function () {

            //    var id = this.id;
            //    abp.message.confirm(
            //        '',
            //        app.localize('AreYouSure'),
            //        function (isConfirmed) {
            //            if (isConfirmed) {
            //                $(this).remove();

            //                $.ajax({
            //                    type: "POST",
            //                    dataType: 'json',
            //                    url: abp.appPath + 'App/SkillSetResults/DeleteFile',
            //                    data: { url: this.id },
            //                    success: function (response) {
            //                        debugger;
            //                        abp.ui.clearBusy();
            //                        abp.notify.success(app.localize('SuccessfullyDeleted'));


            //                    },
            //                    error: function (e) {
            //                        abp.ui.clearBusy();

            //                    }
            //                });  
                           
            //            }
            //        }
            //    );
            //});


            //function UploadMyEviddence(id, userId) {
            //    abp.ui.setBusy();


            //    var fdata = new FormData();
            //    fdata.append("userId", userId);

            //    if (id != "")
            //        fdata.append("id", id);

            //    var fileUpload = $("#customFile").get(0);
            //    for (const file of fileUpload.files) {
            //        fdata.append(file.name, file);

            //    }
            //    //    var files = fileUpload.files;
            //    //   fdata.append(files[0].name, files[0]);
            //    $.ajax({
            //        type: "POST",
            //        dataType: 'html',
            //        url: abp.appPath + 'App/SkillSetResults/UploadMyEvidence',
            //        //beforeSend: function (xhr) {
            //        //    xhr.setRequestHeader("XSRF-TOKEN",
            //        //        $('input:hidden[name="__RequestVerificationToken"]').val());
            //        //},
            //        data: fdata,
            //        contentType: false,
            //        processData: false,
            //        success: function (response) {
            //            debugger;
            //            abp.ui.clearBusy();
            //            $("#MyEvidence").html("");
            //            $("#MyEvidence").html(response);

            //            //if (response)
            //            //    window.location = "/App/ChecklistDetails/CreateOrEdit/";
            //            //else {
            //            //    alert('Some error occured while uploading');

            //            //}
            //        },
            //        error: function (e) {
            //            abp.ui.clearBusy();

            //            $('#divPrint').html(e.responseText);
            //        }
            //    });

            //}
            //$('#customFile1').on('change', function () {
            //    debugger
            //    var id = $(this).data("id");
            //    var userId = $("#userId").val();

            //    UploadManagerEviddence(id, userId);
            //})

            //function UploadManagerEviddence(id, userId)
            //{
            //    abp.ui.setBusy();


            //    var fdata = new FormData();
            //    fdata.append("userId", userId);

            //    if (id != "")
            //        fdata.append("id", id);
            //    var fileUpload = $("#customFile1").get(0);
            //    for (const file of fileUpload.files) {
            //        fdata.append(file.name, file);

            //    }
            //    //    var files = fileUpload.files;
            //    //   fdata.append(files[0].name, files[0]);
            //    $.ajax({
            //        type: "POST",
            //        dataType: 'html',
            //        url: abp.appPath + 'App/SkillSetResults/UploadManagerEvidence',
            //        //beforeSend: function (xhr) {
            //        //    xhr.setRequestHeader("XSRF-TOKEN",
            //        //        $('input:hidden[name="__RequestVerificationToken"]').val());
            //        //},
            //        data: fdata,
            //        contentType: false,
            //        processData: false,
            //        success: function (response) {
            //            debugger;
            //            abp.ui.clearBusy();
            //            $("#ManagerEvidence").html("");
            //            $("#ManagerEvidence").html(response);

            //            //if (response)
            //            //    window.location = "/App/ChecklistDetails/CreateOrEdit/";
            //            //else {
            //            //    alert('Some error occured while uploading');

            //            //}
            //        },
            //        error: function (e) {
            //            abp.ui.clearBusy();

            //            $('#divPrint').html(e.responseText);
            //        }
            //    });

            //}

            //$("#managerId").select2({
            //    templateResult: formatState,
            //    templateSelection: formatState,
            //    dropdownParent: $('#' + modalId)


            //});
            $(".assessmentList").select2({
                templateResult: formatState2,
                templateSelection: formatState2,
                dropdownParent: $('#' + modalId)


            });


            // Pass the appropriate array to each panel
            setupAttachmentPanel(
                '#selfUploadArea',
                '#MyEvidenceFiles',
                '#MyEvidencePreview',
                selfAllFiles  // Pass the instance variable
            );

            setupAttachmentPanel(
                '#managerUploadArea',
                '#ManagerEvidenceFiles',
                '#ManagerEvidencePreview',
                managerAllFiles  // Pass the instance variable
            );


            // Remove file (existing or new)
            // In your init function:

            // Remove existing files (those with URLs)
            $(document).on('click', '.file-item[data-url] .delete-cross', function (e) {
                e.preventDefault();
                var $item = $(this).closest('.file-item');
                var url = $item.data('url');

                abp.message.confirm(
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            abp.ui.setBusy();
                            $.ajax({
                                url: abp.appPath + 'App/SkillSetResults/DeleteFile',
                                type: 'POST',
                                data: { url: url },
                                success: function (result) {
                                    if (result) {
                                        $item.remove();
                                    }
                                },
                                complete: function () {
                                    abp.ui.clearBusy();
                                }
                            });
                        }
                    }
                );
            });
        };

        function setupAttachmentPanel(areaSelector, inputSelector, previewSelector, filesArray) {
            var $area = $(areaSelector);
            var $input = $(inputSelector);
            var $preview = $(previewSelector);

            // This array will hold all selected files
         //   var allFiles = [];

            // Prevent recursion: stop click bubbling from input to area
            $input.on('click', function (e) {
                e.stopPropagation();
            });

            // Attach file selection handlers
            $area.on('click', function () { $input.click(); });

            // Drag and drop handlers
            $area.on('dragover', function (e) {
                e.preventDefault();
                $area.addClass('highlight');
            });

            $area.on('dragleave', function () {
                $area.removeClass('highlight');
            });

            $area.on('drop', function (e) {
                e.preventDefault();
                $area.removeClass('highlight');
                var newFiles = Array.from(e.originalEvent.dataTransfer.files);
                addFiles(newFiles);
            });

            $input.on('change', function () {
                var newFiles = Array.from(this.files);
                addFiles(newFiles);
                // Clear the input so the same file can be selected again if needed
                $input.val('');
            });

            // Event delegation for new file delete
            //$preview.on('click', '.delete-cross[data-file-idx]', function () {
            //    var fileIdx = parseInt($(this).attr('data-file-idx'));
            //    allFiles.splice(fileIdx, 1);
            //    renderPreviews(allFiles, $preview);
            //    updateInputFiles();
            //});

            function addFiles(newFiles) {
                var MAX_SIZE = 20 * 1024 * 1024; // 20MB
                newFiles.forEach(function (file) {
                    if (!isValidFileType(file)) {
                        abp.notify.warn("File type not allowed: " + file.name);
                        return;
                    }
                    if (file.size > MAX_SIZE) {
                        abp.notify.warn("File too large (max 20MB): " + file.name);
                        return;
                    }
                    // Avoid duplicates by name+size
                    var alreadyExists = filesArray.some(f => f.name === file.name && f.size === file.size);
                    if (!alreadyExists) {
                        filesArray.push(file); // Use filesArray instead of allFiles
                    }
                });
                renderPreviews(filesArray, $preview);
                updateInputFiles();
            }

            function updateInputFiles() {
                var dt = new DataTransfer();
                filesArray.forEach(function (file) { // Use filesArray instead of allFiles
                    dt.items.add(file);
                });
                $input[0].files = dt.files;
            }

            // Update event delegation for new file delete
            $preview.on('click', '.delete-cross[data-file-idx]', function () {
                var fileIdx = parseInt($(this).attr('data-file-idx'));
                filesArray.splice(fileIdx, 1); // Use filesArray instead of allFiles
                renderPreviews(filesArray, $preview);
                updateInputFiles();
            });

        }
  
        function renderPreviews(files, $preview) {
            debugger
            $preview.empty();
            Array.from(files).forEach(function (file, idx) {
                var ext = file.name.split('.').pop().toLowerCase();
                var isImage = ['jpg', 'jpeg', 'png', 'gif', 'bmp', 'webp'].indexOf(ext) !== -1;
                var iconClass = getFileIconClass(ext);

                var $item = $('<div class="file-item"></div>');
                $item.append('<button type="button" class="delete-cross" data-file-idx="' + idx + '">&times;</button>');
                var $previewDiv = $('<div class="file-preview"></div>');
                if (isImage) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        $previewDiv.append('<img src="' + e.target.result + '" alt="' + file.name + '"/>');
                    };
                    reader.readAsDataURL(file);
                } else {
                    $previewDiv.append('<i class="' + iconClass + '"></i>');
                }
                $item.append($previewDiv);
                $item.append('<span class="file-name" data-fullname="' + file.name + '">' +
                    (file.name.length > 20 ? file.name.substring(0, 17) + "..." : file.name) +
                    '</span>');
                $preview.append($item);
            });
        }

        // Helper function to get the Font Awesome icon class based on file extension
        function getFileIconClass(ext) {
            switch (ext) {
                case 'pdf': return 'fas fa-file-pdf text-danger';
                case 'doc':
                case 'docx': return 'fas fa-file-word text-primary';
                case 'xls':
                case 'xlsx': return 'fas fa-file-excel text-success';
                case 'ppt':
                case 'pptx': return 'fas fa-file-powerpoint text-warning';
                case 'zip':
                case 'rar': return 'fas fa-file-archive text-secondary';
                case 'txt': return 'fas fa-file-alt text-muted';
                case 'csv': return 'fas fa-file-csv text-success';
                case 'mp3':
                case 'wav': return 'fas fa-file-audio text-info';
                case 'mp4':
                case 'avi':
                case 'mov': return 'fas fa-file-video text-info';
                case 'jpg':
                case 'jpeg':
                case 'png':
                case 'gif':
                case 'bmp':
                case 'webp': return 'fas fa-file-image text-info';
                default: return 'fas fa-file text-secondary';
            }
        }

        function isValidFileType(file) {
            // Define exact MIME types we want to accept
            const allowedTypes = {
                // Images
                'image/jpeg': true,
                'image/png': true,
                'image/gif': true,
                // Documents
                'application/pdf': true,
                'application/msword': true,
                'application/vnd.openxmlformats-officedocument.wordprocessingml.document': true, // .docx
                'application/vnd.ms-excel': true,
                'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': true, // .xlsx
                'application/vnd.ms-powerpoint': true,
                'application/vnd.openxmlformats-officedocument.presentationml.presentation': true // .pptx
            };

            // Check both MIME type and file extension
            const extension = file.name.toLowerCase().split('.').pop();
            const allowedExtensions = {
                'jpg': true, 'jpeg': true, 'png': true, 'gif': true,
                'pdf': true,
                'doc': true, 'docx': true,
                'xls': true, 'xlsx': true,
                'ppt': true, 'pptx': true
            };

            if (!allowedTypes[file.type] && !allowedExtensions[extension]) {
                abp.notify.warn('File type not allowed: ' + file.name + '\nOnly images, PDF, Word, Excel, and PowerPoint files are allowed.');
                return false;
            }

            // Check file size (20MB)
            const maxSize = 20 * 1024 * 1024; // 20MB in bytes
            if (file.size > maxSize) {
                abp.notify.warn('File too large (max 20MB): ' + file.name);
                return false;
            }

            return true;
        }        function getAllTasks(objective) {
            var Tasks = [];
            $.each(objective, function (i, val) {
                if (val.Id == "")
                    val.Id = 0;
                if (val.title != "")
                    Tasks.push(val);
            });
            return Tasks;
        }

        function updateInputFiles(inputSelector, filesArray) {
            var input = document.querySelector(inputSelector);
            if (!input) return;
            var dt = new DataTransfer();
            filesArray.forEach(function (file) {
                dt.items.add(file);
            });
            input.files = dt.files;
        }

        function copyURL(url) {
            const fullURL = location.origin + url;
            navigator.clipboard.writeText(fullURL)
                .then(() => abp.notify.success('URL copied to clipboard!'))
                .catch(() => abp.notify.error('Failed to copy URL.'));
        }

       

        $(document).on("click", ".toggleMenu", function (event) {
            document.querySelectorAll('.dropdown-container.show').forEach(container => {
                if (container !== this.closest('.dropdown-container')) {
                    container.classList.remove('show');
                }
            });

            // Toggle current menu
            var container = this.closest('.dropdown-container');
            container.classList.toggle('show');

            // Stop event propagation
            event.stopPropagation();

        })

        function deleteFile(link) {
            var $item = $(link).closest('.file-item');
            var url = $item.data('url');
            abp.message.confirm(
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy();
                        $.ajax({
                            url: abp.appPath + 'App/SkillSetResults/DeleteFile',
                            type: 'POST',
                            data: { url: url },
                            success: function (result) {
                                if (result) {
                                    $item.remove();
                                }
                            },
                            complete: function () {
                                abp.ui.clearBusy();
                            }
                        });
                    }
                }
            );
        }

        // Hide dropdowns when clicking outside
        document.addEventListener('click', function (e) {
            if (!e.target.closest('.dropdown-container')) {
                document.querySelectorAll('.dropdown-container.show').forEach(container => {
                    container.classList.remove('show');
                });
            }
        });

        this.save = function () {
            if (!_$skillSetResultInformationForm.valid()) {
                return;
            }
            updateInputFiles('#MyEvidenceFiles', selfAllFiles);
            updateInputFiles('#ManagerEvidenceFiles', managerAllFiles);
            debugger;

            var form = _$skillSetResultInformationForm[0];
            var formData = new FormData(form);

            // 2. Compute TrainingRequired and managerId as before
            var skillSetResult = _$skillSetResultInformationForm.serializeFormToObject();
            skillSetResult.TrainingRequired = getAllTasks(skillSetResult.Repeated);

            // Add TrainingRequired as JSON string (if needed by backend)
            formData.append('TrainingRequired', JSON.stringify(skillSetResult.TrainingRequired));

            // Handle managerId from dropdowntree
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('managerId'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = data.find(item => item.id == dropDownTreeInstance.value).id.split("-");
                formData.set('managerId', selectedItem[1]);
            }


			 _modalManager.setBusy(true);
			// _skillSetResultsService.createOrEdit(
			//	skillSetResult
			// ).done(function () {
   //            abp.notify.info(app.localize('SavedSuccessfully'));
   //            _modalManager.close();
   //              abp.event.trigger('app.createOrEditSkillSetModalSaved');
			// }).always(function () {
   //            _modalManager.setBusy(false);
            //});

            $.ajax({
                url: abp.appPath + 'App/SkillSetResults/CreateOrEditWithFiles',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (result) {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    _modalManager.close();
                    abp.event.trigger('app.createOrEditSkillSetModalSaved');
                },
                error: function () {
                    abp.notify.error(app.localize('ErrorSaving'));
                },
                complete: function () {
                    _modalManager.setBusy(false);
                }
            });
        };
        
        
    };
})(jQuery);