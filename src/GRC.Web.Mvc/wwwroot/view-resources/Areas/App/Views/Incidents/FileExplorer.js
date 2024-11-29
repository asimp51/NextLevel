(function ($) {
    app.modals.UploadFileModal = function () {


        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            var modalId = _modalManager.getModalId();



        };
        const e = "#kt_modal_upload_dropzone",
            t = document.querySelector(e);
        var o = t.querySelector(".dropzone-item");
        o.id = "";
        var n = o.parentNode.innerHTML;
        o.parentNode.removeChild(o);
        var r = new Dropzone(e, {
            url: "/App/Incidents/UploadFile",
            method: "Post",
            //   acceptedFiles: ".txt,.pc1",
            parallelUploads: 10,
            previewTemplate: n,
            maxFilesize: 10,
            autoProcessQueue: true,
            autoQueue: false,
            uploadMultiple: true,
            init: function () {
                debugger;
                this.on("addedfile", file => {
                    r.files.forEach((e => {
                        const t = e.previewElement.querySelector(".progress-bar");
                        t.style.opacity = "1";
                        var o = 1,
                            n = setInterval((function () {
                                o >= 100 ? (r.emit("success", e), r.emit("complete", e), clearInterval(n)) : (o++, t.style.width = o + "%")
                            }), 20)
                    }))
                    console.log("A file has been added");
                });

                //this.element.querySelector("button[type=submit]").addEventListener("click", function (e)
                //{
                //    e.preventDefault();
                //    e.stopPropagation();
                //    this.processQueue();
                //});
            },
            //   clickable: true,
            //   addRemoveLinks: true,
            //  createImageThumbnails: true,
            //autoProcessQueue: false,
            //autoDiscover: false,
            //uploadMultiple: false,
            //parallelUploads: 1,
            //maxFiles: 1,
            //paramName: name,
            //addRemoveLinks: true,
            //chunking: true,
            //retryChunks: true,
            //parallelChunkUploads: true,
            acceptedFiles: "image/*,.pdf,.xlsx,.docx,.pptx",// use this to restrict file type
            previewsContainer: e + " .dropzone-items",
            clickable: e + " .dropzone-select"
        });
        r.on("addedfile", (function (o) {
            o.previewElement.querySelector(e + " .dropzone-start").onclick = function () {
                const e = o.previewElement.querySelector(".progress-bar");
                e.style.opacity = "1";
                var t = 1,
                    n = setInterval((function () {
                        t >= 100 ? (r.emit("success", o), r.emit("complete", o), clearInterval(n)) : (t++, e.style.width = t + "%")
                    }), 20)
            }, t.querySelectorAll(".dropzone-item").forEach((e => {
                e.style.display = ""
            })), t.querySelector(".dropzone-upload").style.display = "inline-block", t.querySelector(".dropzone-remove-all").style.display = "inline-block"
        })), r.on("complete", (function (e) {
            const o = t.querySelectorAll(".dz-complete");
            setTimeout((function () {
                o.forEach((e => {
                    e.querySelector(".progress-bar").style.opacity = "0", e.querySelector(".progress").style.opacity = "0", e.querySelector(".dropzone-start").style.opacity = "0"
                }))
            }), 300)
        })), t.querySelector(".dropzone-upload").addEventListener("click", (function () {
            r.files.forEach((e => {
                const t = e.previewElement.querySelector(".progress-bar");
                t.style.opacity = "1";
                var o = 1,
                    n = setInterval((function () {
                        o >= 100 ? (r.emit("success", e), r.emit("complete", e), clearInterval(n)) : (o++, t.style.width = o + "%")
                    }), 20)
            }))
        })), t.querySelector(".dropzone-remove-all").addEventListener("click", (function () {
            Swal.fire({
                text: "Are you sure you would like to remove all files?",
                icon: "warning",
                showCancelButton: !0,
                buttonsStyling: !1,
                confirmButtonText: "Yes, remove it!",
                cancelButtonText: "No, return",
                customClass: {
                    confirmButton: "btn btn-primary",
                    cancelButton: "btn btn-active-light"
                }
            }).then((function (e) {
                e.value ? (t.querySelector(".dropzone-upload").style.display = "none", t.querySelector(".dropzone-remove-all").style.display = "none", r.removeAllFiles(!0)) : "cancel" === e.dismiss && Swal.fire({
                    text: "Your files was not removed!.",
                    icon: "error",
                    buttonsStyling: !1,
                    confirmButtonText: "Ok, got it!",
                    customClass: {
                        confirmButton: "btn btn-primary"
                    }
                })
            }))
        })), r.on("queuecomplete", (function (e) {
            t.querySelectorAll(".dropzone-upload").forEach((e => {
                e.style.display = "none"
            }))
        })), r.on("removedfile", (function (e) {
            r.files.length < 1 && (t.querySelector(".dropzone-upload").style.display = "none", t.querySelector(".dropzone-remove-all").style.display = "none")
        }))


        this.save = function () {

            debugger;
            _modalManager.setBusy(true);

            let Form = new FormData($('form[name=ProjectsForm]')[0]);
            //  Form.append('Id', $("id").val());
            r.files.forEach((file, i) => {
                //let { paramName } = myDropzone[0].dropzone.options;
                debugger
                Form.append("MyFile", file);
            });

            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Incidents/UploadFile",
                datatype: 'Json',
                data: Form,
                processData: false,
                contentType: false,
                success: function (response) {
                    _modalManager.close();
                    _modalManager.setBusy(false);

                    abp.notify.info(app.localize('SavedSuccessfully'));
                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Incidents/FileExplorer',
                        dataType: "html",
                        data: { id: $("#id").val() },
                        async: false,
                        success: function (data) {
                            //debugger
                            _modalManager.setBusy(false);

                            $("#fileExplorer").html("");
                            $("#fileExplorer").html(data);




                        },
                        error: function (data) {

                        },
                    });

                }
            });
        };


    };
})(jQuery);



