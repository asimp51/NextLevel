(function () {
    $(function () {
        var _documentManagementsService = abp.services.app.documentManagements;

        var _$documentManagementInformationForm = $('form[name=DocumentManagementInformationsForm]');
        _$documentManagementInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('input[name="documentTemplateType"]').change(function () {
            if ($(this).val() == '1') {
                debugger;
                $("#freestyle").show();
                $("#template").hide();
                $("#explorer").hide();
                // elfinder folder hash of the destination folder to be uploaded in this CKeditor 5
                const uploadTargetHash = 'l1_Lw';

                // elFinder connector URL
                const connectorUrl = '/el-finder/file-system/connector';

                // To create CKEditor 5 classic editor
                ClassicEditor
                    .create(document.querySelector('.document-editor__editable'), {
                        toolbar: ['heading', '|', 'bold', 'italic', 'link', 'bulletedList', 'numberedList', 'imageUpload', 'ckfinder', 'blockQuote', 'insertTable', 'mediaEmbed', 'undo', 'redo']
                    })
                    .then(editor => {
                        const ckf = editor.commands.get('ckfinder'),
                            fileRepo = editor.plugins.get('FileRepository'),
                            ntf = editor.plugins.get('Notification'),
                            i18 = editor.locale.t,
                            // Insert images to editor window
                            insertImages = urls => {
                                const imgCmd = editor.commands.get('imageUpload');
                                if (!imgCmd.isEnabled) {
                                    ntf.showWarning(i18('Could not insert image at the current position.'), {
                                        title: i18('Inserting image failed'),
                                        namespace: 'ckfinder'
                                    });
                                    return;
                                }
                                editor.execute('imageInsert', { source: urls });
                            },
                            // To get elFinder instance
                            getfm = open => {
                                return new Promise((resolve, reject) => {
                                    // Execute when the elFinder instance is created
                                    const done = () => {
                                        if (open) {
                                            // request to open folder specify
                                            if (!Object.keys(_fm.files()).length) {
                                                // when initial request
                                                _fm.one('open', () => {
                                                    _fm.file(open) ? resolve(_fm) : reject(_fm, 'errFolderNotFound');
                                                });
                                            } else {
                                                // elFinder has already been initialized
                                                new Promise((res, rej) => {
                                                    if (_fm.file(open)) {
                                                        res();
                                                    } else {
                                                        // To acquire target folder information
                                                        _fm.request({ cmd: 'parents', target: open }).done(e => {
                                                            _fm.file(open) ? res() : rej();
                                                        }).fail(() => {
                                                            rej();
                                                        });
                                                    }
                                                }).then(() => {
                                                    // Open folder after folder information is acquired
                                                    _fm.exec('open', open).done(() => {
                                                        resolve(_fm);
                                                    }).fail(err => {
                                                        reject(_fm, err ? err : 'errFolderNotFound');
                                                    });
                                                }).catch((err) => {
                                                    reject(_fm, err ? err : 'errFolderNotFound');
                                                });
                                            }
                                        } else {
                                            // show elFinder manager only
                                            resolve(_fm);
                                        }
                                    };

                                    // Check elFinder instance
                                    if (_fm) {
                                        // elFinder instance has already been created
                                        done();
                                    } else {
                                        // To create elFinder instance
                                        _fm = $('<div/>').dialogelfinder({
                                            // dialog title
                                            title: 'File Manager',
                                            // connector URL
                                            url: connectorUrl,
                                            // start folder setting
                                            startPathHash: open ? open : void (0),
                                            // Set to do not use browser history to un-use location.hash
                                            useBrowserHistory: false,
                                            // Disable auto open
                                            autoOpen: false,
                                            // elFinder dialog width
                                            width: '80%',
                                            // set getfile command options
                                            commandsOptions: {
                                                getfile: {
                                                    oncomplete: 'close',
                                                    multiple: true
                                                }
                                            },
                                            // Insert in CKEditor when choosing files
                                            getFileCallback: (files, fm) => {
                                                let imgs = [];
                                                fm.getUI('cwd').trigger('unselectall');
                                                $.each(files, function (i, f) {
                                                    if (f && f.mime.match(/^image\//i)) {
                                                        imgs.push(fm.convAbsUrl(f.url));
                                                    } else {
                                                        editor.execute('link', fm.convAbsUrl(f.url));
                                                    }
                                                });
                                                if (imgs.length) {
                                                    insertImages(imgs);
                                                }
                                            }
                                        }).elfinder('instance');
                                        done();
                                    }
                                });
                            };

                        // elFinder instance
                        let _fm;

                        if (ckf) {
                            // Take over ckfinder execute()
                            ckf.execute = () => {
                                getfm().then(fm => {
                                    fm.getUI().dialogelfinder('open');
                                });
                            };
                        }

                        // Make uploader
                        const uploder = function (loader) {
                            let upload = function (file, resolve, reject) {
                                getfm(uploadTargetHash).then(fm => {
                                    let fmNode = fm.getUI();
                                    fmNode.dialogelfinder('open');
                                    fm.exec('upload', { files: [file], target: uploadTargetHash }, void (0), uploadTargetHash)
                                        .done(data => {
                                            if (data.added && data.added.length) {
                                                fm.url(data.added[0].hash, { async: true }).done(function (url) {
                                                    resolve({
                                                        'default': fm.convAbsUrl(url)
                                                    });
                                                    fmNode.dialogelfinder('close');
                                                }).fail(function () {
                                                    reject('errFileNotFound');
                                                });
                                            } else {
                                                reject(fm.i18n(data.error ? data.error : 'errUpload'));
                                                fmNode.dialogelfinder('close');
                                            }
                                        })
                                        .fail(err => {
                                            const error = fm.parseError(err);
                                            reject(fm.i18n(error ? (error === 'userabort' ? 'errAbort' : error) : 'errUploadNoFiles'));
                                        });
                                }).catch((fm, err) => {
                                    const error = fm.parseError(err);
                                    reject(fm.i18n(error ? (error === 'userabort' ? 'errAbort' : error) : 'errUploadNoFiles'));
                                });
                            };

                            this.upload = function () {
                                return new Promise(function (resolve, reject) {
                                    if (loader.file instanceof Promise || (loader.file && typeof loader.file.then === 'function')) {
                                        loader.file.then(function (file) {
                                            upload(file, resolve, reject);
                                        });
                                    } else {
                                        upload(loader.file, resolve, reject);
                                    }
                                });
                            };
                            this.abort = function () {
                                _fm && _fm.getUI().trigger('uploadabort');
                            };
                        };

                        // Set up image uploader
                        fileRepo.createUploadAdapter = loader => {
                            return new uploder(loader);
                        };
                    })
                    .catch(error => {
                        console.error(error);
                    });
                //DecoupledEditor
                //    .create(document.querySelector('.document-editor__editable'))
                //    .then(editor => {
                //        const toolbarContainer = document.querySelector('.document-editor__toolbar');

                //        toolbarContainer.appendChild(editor.ui.view.toolbar.element);
                //        const ckf = editor.commands.get('ckfinder'),
                //            fileRepo = editor.plugins.get('FileRepository'),
                //            ntf = editor.plugins.get('Notification'),
                //            i18 = editor.locale.t,
                //            // Insert images to editor window
                //            insertImages = urls => {
                //                const imgCmd = editor.commands.get('imageUpload');
                //                if (!imgCmd.isEnabled) {
                //                    ntf.showWarning(i18('Could not insert image at the current position.'), {
                //                        title: i18('Inserting image failed'),
                //                        namespace: 'ckfinder'
                //                    });
                //                    return;
                //                }
                //                editor.execute('imageInsert', { source: urls });
                //            },
                //            // To get elFinder instance
                //            getfm = open => {
                //                return new Promise((resolve, reject) => {
                //                    // Execute when the elFinder instance is created
                //                    const done = () => {
                //                        if (open) {
                //                            // request to open folder specify
                //                            if (!Object.keys(_fm.files()).length) {
                //                                // when initial request
                //                                _fm.one('open', () => {
                //                                    _fm.file(open) ? resolve(_fm) : reject(_fm, 'errFolderNotFound');
                //                                });
                //                            } else {
                //                                // elFinder has already been initialized
                //                                new Promise((res, rej) => {
                //                                    if (_fm.file(open)) {
                //                                        res();
                //                                    } else {
                //                                        // To acquire target folder information
                //                                        _fm.request({ cmd: 'parents', target: open }).done(e => {
                //                                            _fm.file(open) ? res() : rej();
                //                                        }).fail(() => {
                //                                            rej();
                //                                        });
                //                                    }
                //                                }).then(() => {
                //                                    // Open folder after folder information is acquired
                //                                    _fm.exec('open', open).done(() => {
                //                                        resolve(_fm);
                //                                    }).fail(err => {
                //                                        reject(_fm, err ? err : 'errFolderNotFound');
                //                                    });
                //                                }).catch((err) => {
                //                                    reject(_fm, err ? err : 'errFolderNotFound');
                //                                });
                //                            }
                //                        } else {
                //                            // show elFinder manager only
                //                            resolve(_fm);
                //                        }
                //                    };

                //                    // Check elFinder instance
                //                    if (_fm) {
                //                        // elFinder instance has already been created
                //                        done();
                //                    } else {
                //                        // To create elFinder instance
                //                        _fm = $('<div/>').dialogelfinder({
                //                            // dialog title
                //                            title: 'File Manager',
                //                            // connector URL
                //                            url: connectorUrl,
                //                            // start folder setting
                //                            startPathHash: open ? open : void (0),
                //                            // Set to do not use browser history to un-use location.hash
                //                            useBrowserHistory: false,
                //                            // Disable auto open
                //                            autoOpen: false,
                //                            // elFinder dialog width
                //                            width: '80%',
                //                            // set getfile command options
                //                            commandsOptions: {
                //                                getfile: {
                //                                    oncomplete: 'close',
                //                                    multiple: true
                //                                }
                //                            },
                //                            // Insert in CKEditor when choosing files
                //                            getFileCallback: (files, fm) => {
                //                                let imgs = [];
                //                                fm.getUI('cwd').trigger('unselectall');
                //                                $.each(files, function (i, f) {
                //                                    if (f && f.mime.match(/^image\//i)) {
                //                                        imgs.push(fm.convAbsUrl(f.url));
                //                                    } else {
                //                                        editor.execute('link', fm.convAbsUrl(f.url));
                //                                    }
                //                                });
                //                                if (imgs.length) {
                //                                    insertImages(imgs);
                //                                }
                //                            }
                //                        }).elfinder('instance');
                //                        done();
                //                    }
                //                });
                //            };

                //        // elFinder instance
                //        let _fm;

                //        if (ckf) {
                //            // Take over ckfinder execute()
                //            ckf.execute = () => {
                //                getfm().then(fm => {
                //                    fm.getUI().dialogelfinder('open');
                //                });
                //            };
                //        }

                //        // Make uploader
                //        const uploder = function (loader) {
                //            let upload = function (file, resolve, reject) {
                //                getfm(uploadTargetHash).then(fm => {
                //                    let fmNode = fm.getUI();
                //                    fmNode.dialogelfinder('open');
                //                    fm.exec('upload', { files: [file], target: uploadTargetHash }, void (0), uploadTargetHash)
                //                        .done(data => {
                //                            if (data.added && data.added.length) {
                //                                fm.url(data.added[0].hash, { async: true }).done(function (url) {
                //                                    resolve({
                //                                        'default': fm.convAbsUrl(url)
                //                                    });
                //                                    fmNode.dialogelfinder('close');
                //                                }).fail(function () {
                //                                    reject('errFileNotFound');
                //                                });
                //                            } else {
                //                                reject(fm.i18n(data.error ? data.error : 'errUpload'));
                //                                fmNode.dialogelfinder('close');
                //                            }
                //                        })
                //                        .fail(err => {
                //                            const error = fm.parseError(err);
                //                            reject(fm.i18n(error ? (error === 'userabort' ? 'errAbort' : error) : 'errUploadNoFiles'));
                //                        });
                //                }).catch((fm, err) => {
                //                    const error = fm.parseError(err);
                //                    reject(fm.i18n(error ? (error === 'userabort' ? 'errAbort' : error) : 'errUploadNoFiles'));
                //                });
                //            };

                //            this.upload = function () {
                //                return new Promise(function (resolve, reject) {
                //                    if (loader.file instanceof Promise || (loader.file && typeof loader.file.then === 'function')) {
                //                        loader.file.then(function (file) {
                //                            upload(file, resolve, reject);
                //                        });
                //                    } else {
                //                        upload(loader.file, resolve, reject);
                //                    }
                //                });
                //            };
                //            this.abort = function () {
                //                _fm && _fm.getUI().trigger('uploadabort');
                //            };
                //        };

                //        // Set up image uploader
                //        fileRepo.createUploadAdapter = loader => {
                //            return new uploder(loader);
                //        };
                //    })
                //    .catch(error => {
                //        console.error(error);
                //    });
            }
            else if ($(this).val() == '2') {
                $("#freestyle").hide();
                $("#template").show();
                $("#explorer").hide();

            }
            else {
                $("#freestyle").hide();
                $("#template").hide();
                $("#explorer").show();
                // Documentation for client options:
                // https://github.com/Studio-42/elFinder/wiki/Client-configuration-options
                $(document).ready(function () {
                    var myCommands = elFinder.prototype._options.commands;
                    var disabled = ['callback', 'chmod', 'editor', 'netmount', 'ping', 'search', 'zipdl', 'help']; // Not yet implemented commands in elFinder.NetCore
                    elFinder.prototype.i18.en.messages.TextArea = "Edit";

                    $.each(disabled, function (i, cmd) {
                        (idx = $.inArray(cmd, myCommands)) !== -1 && myCommands.splice(idx, 1);
                    });

                    var options = {
                        url: '/el-finder/file-system/connector', // Default (Local File System)
                        //customData: { folder: '@Model.Folder', subFolder: '@Model.SubFolder' }, // customData passed in every request to the connector as query strings. These values are used in FileController's Index method.*@
                        rememberLastDir: false, // Prevent elFinder saving in the Browser LocalStorage the last visited directory
                        commands: myCommands,
                        //lang: 'pt_BR', // elFinder supports UI and messages localization. Check the folder Content\elfinder\js\i18n for all available languages. Be sure to include the corresponding .js file(s) in the JavaScript bundle.
                        uiOptions: { // UI buttons available to the user
                            toolbar: [
                                ['back', 'forward'],
                                ['reload'],
                                ['home', 'up'],
                                ['mkdir', 'mkfile', 'upload'],
                                ['open', 'download'],
                                ['undo', 'redo'],
                                ['info'],
                                ['quicklook'],
                                ['copy', 'cut', 'paste'],
                                ['rm'],
                                ['duplicate', 'rename', 'edit'],
                                ['selectall', 'selectnone', 'selectinvert'],
                                ['view', 'sort']
                            ]
                        },
                        //onlyMimes: ["image", "text/plain"] // Get files of requested mime types only
                        //lang: 'vi', // Change language
                    };
                    $('#elfinder').elfinder(options).elfinder('instance');
                });
            }
        });



        function save(successCallback) {
            if (!_$documentManagementInformationForm.valid()) {
                return;
            }

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _documentManagementsService.createOrEdit(
                documentManagement
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$documentManagementInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/DocumentManagements";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
    });
})();