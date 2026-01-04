ï»¿var Helper, SimpleKPI, $s;
(function (n) {
    var t;
    (function (n) {
        "use strict";
        var t = function () {
            function n() {
                var t = this, n;
                this.setKpi = function (n, i) {
                    var r = document.createElement("b"), u, f, e;
                    r.setAttribute("data-id", n);
                    r.appendChild(document.createTextNode("[" + i + "]"));
                    t.range && t.range.isValid() || (t.range = rangy.createRangyRange());
                    u = document.createTextNode("Â ");
                    f = document.createTextNode("Â ");
                    t.range.deleteContents();
                    t.range.insertNode(u);
                    t.range.setStartAfter(u);
                    t.range.insertNode(r);
                    t.range.setStartAfter(r);
                    t.range.insertNode(f);
                    t.range.setStartAfter(f);
                    e = rangy.getSelection();
                    e.setSingleRange(t.range);
                    e.collapseToEnd()
                }
                    ;
                n = this;
                $("#formulaEditor").length && (n.input = $("#formulaEditor")[0],
                    n.input.contentEditable = "true",
                    n.input.innerHTML = "",
                    $(n.input).unbind(),
                    $("a.kpi-formula-button").unbind("click").click(function (t) {
                        var i = $(this).attr("data-value");
                        return n.setText(i),
                            t.preventDefault(),
                            !1
                    }),
                    $(n.input).keypress(function (n) {
                        var t = n.charCode ? n.charCode : n.keyCode
                            , i = new RegExp("[0-9aAvVgGmMiInNxXsSuU.\\+-/*() ]");
                        if ((n.keyCode === t || n.keyCode !== 37) && !($.inArray(n.keyCode, [8, 16, 32, 37, 39, 46]) > -1) && !i.test(String.fromCharCode(t))) {
                            n.preventDefault();
                            return
                        }
                    }),
                    $(n.input).keyup(function (t) {
                        var i = t.which != null ? t.which : t.keyCode
                            , r = rangy.getSelection();
                        n.range = r.getRangeAt(0);
                        n.range.endContainer.parentNode.nodeName === "B" && (n.range.selectNode(n.range.endContainer.parentNode),
                            r.setSingleRange(n.range),
                            (i === 8 || i === 46) && n.range.deleteContents());
                        this.input != null && this.change(this.input.innerHTML)
                    }),
                    $(n.input).click(function (t) {
                        var i = rangy.getSelection();
                        return n.range = i.getRangeAt(0),
                            n.range.endContainer.parentNode.nodeName === "B" && (n.range.selectNode(n.range.endContainer.parentNode),
                                i.setSingleRange(n.range)),
                            t.preventDefault(),
                            !1
                    }))
            }
            return n.prototype.setText = function (n) {
                var i = document.createTextNode("Â " + n + "Â "), t;
                this.range && this.range.isValid() || (this.range = rangy.createRangyRange(this.input));
                this.range.deleteContents();
                this.range.insertNode(i);
                this.range.setStartAfter(i);
                t = rangy.getSelection();
                t.setSingleRange(this.range);
                t.collapseToEnd()
            }
                ,
                n.prototype.resetToEnd = function () {
                    var n, t;
                    try {
                        n = this;
                        n.range = rangy.createRangyRange();
                        n.range.selectNodeContents(n.input);
                        t = rangy.getSelection();
                        t.setSingleRange(n.range);
                        t.collapseToEnd();
                        n.range.collapse(!1)
                    } catch (i) {
                        return
                    }
                }
                ,
                n.prototype.formula = function () {
                    $("span.rangySelectionBoundary").remove();
                    var n = $("<div />").html($(this.input).html())
                        , t = "";
                    return n != null && n.length > 0 && (n.children("b[data-id]").each(function (n, t) {
                        $(t).replaceWith("[" + $(t).attr("data-id") + "]")
                    }),
                        t = n.text()),
                        t
                }
                ,
                n
        }();
        n.FormulaEditor = t
    }
    )(t = n.Helpers || (n.Helpers = {}))
}
)(SimpleKPI || (SimpleKPI = {})),
    function (n) {
        var t;
        (function (n) {
            "use strict";
            var t = function () {
                function t() { }
                return t.setViewLabels = function (n, i) {
                    var u = $("#".concat(i)).parent(), r, f;
                    n != null && (n.name != null && n.name.length > 0 ? $(u).find("div.name").html(n.name).css("height", "") : $(u).find("div.name").html("").css("height", "5px"),
                        r = t.getViewDateLabel(n.from, n.to),
                        f = t.getViewDateLabel(n.compareFrom, n.compareTo),
                        f.length > 1 && (r += "&nbsp;&nbsp;&nbsp;(".concat(f, ")")),
                        $("#h2Date").html(r),
                        $(u).find("div.options > b").html(r))
                }
                    ,
                    t.formatValueLabel = function (n, t, i) {
                        var u = "", r;
                        return i == null && (i = !1),
                            n != null && (r = Number(n),
                                isNaN(r) || (i && (r /= 100),
                                    u = t != null ? r.numberFormat(t) : r.toString())),
                            u
                    }
                    ,
                    t.getViewDateLabel = function (t, i) {
                        var r = n.Helper.dateParse(t)
                            , u = n.Helper.dateParse(i)
                            , f = "";
                        return t != null && r.isValid() && i != null && u.isValid() && (t = r.format("D MMM YYYY"),
                            i = u.format("D MMM YYYY"),
                            f = t !== i ? t + " - " + i : t),
                            f
                    }
                    ,
                    t.getWeekNo = function (n, t) {
                        var r = n.week(), i;
                        return $s.useIsoWeek && (r = n.isoWeek()),
                            t > 1 && (i = moment().year(n.year()).month(t - 1).date(1),
                                n.month() < t - 1 && (i = moment().year(n.year() - 1).month(t - 1).date(1)),
                                i.isValid() && (i.isoWeekday() !== $s.startDayOfWeek ? i.startOf("isoWeek").isoWeekday($s.startDayOfWeek) : i.isoWeekday($s.startDayOfWeek - 7),
                                    i = i.subtract("days", 1),
                                    r = Math.round(n.diff(i, "days") / 7),
                                    $s.startDayOfWeek === 7 && (r += 1),
                                    r === 0 && (r = 1))),
                            r
                    }
                    ,
                    t.getQuarter = function (n, t, i, r) {
                        var u = n.year(), f = n.month() + 1 + (13 - t), e, o;
                        return (f > 12 && (f -= 12),
                            f > n.month() + 1 && (u -= 1),
                            e = t > 1 && i ? u.toString() + "-" + (u - 1999).toString() : u.toString(),
                            o = Math.ceil(f / 3),
                            r) ? $s.labels.Quarter + " " + o + "<br/>(" + e + ")" : $s.labels.Quarter + " " + o + " (" + e + ")"
                    }
                    ,
                    t.getDateLabel = function (n, t, i, r, u) {
                        var e, f, o;
                        u === void 0 && (u = !1);
                        e = "";
                        f = moment();
                        t != null && t.length > 0 && (f = moment(t, "YYYY-MM-DD"),
                            f = moment().year(f.year()).month(f.month()).date(f.date()));
                        switch (n) {
                            case "Y":
                                i > 1 && r ? (i > f.month() + 1 && f.subtract(1, "years"),
                                    e = f.format("YYYY") + "-" + f.add(1, "years").format("YY")) : e = f.format("YYYY");
                                break;
                            case "Q":
                                e = this.getQuarter(f, i, r, u);
                                break;
                            case "M":
                                e = f.format("MMMM YYYY");
                                break;
                            case "W":
                                while (f.isoWeekday() !== $s.startDayOfWeek)
                                    f.subtract(1, "days");
                                o = this.getWeekNo(f, i);
                                e = u ? $s.labels.Week + " " + o.toString() + "<br/>(" + f.format("DD MMM YYYY") + ")" : $s.labels.Week + " " + o.toString() + " (" + f.format("DD MMM YYYY") + ")";
                                break;
                            case "D":
                                e = f.format("YYYY-MM-DD") === moment().format("YYYY-MM-DD") ? $s.labels.Today : f.format("YYYY-MM-DD") === moment().subtract(1, "days").format("YYYY-MM-DD") ? $s.labels.Yesterday : f.format("DD MMM YYYY")
                        }
                        return e
                    }
                    ,
                    t.getMinValue = function (n) {
                        var t = null, i, r;
                        if (n != null)
                            for (i = 0; i < n.length; i++)
                                r = Number(n[i]),
                                    (t === null || r < t) && (t = r);
                        return t
                    }
                    ,
                    t.getMinChartValue = function (n, t) {
                        var i = this.getMinValue(n);
                        return t || (t = 0),
                            i && (i -= i * (t / 100)),
                            i
                    }
                    ,
                    t.getMaxChartValue = function (n, t) {
                        var i = this.getMaxValue(n);
                        return t || (t = 0),
                            i && (i += i * (t / 100)),
                            i
                    }
                    ,
                    t.getMaxValue = function (n) {
                        var t = null, i, r;
                        if (n != null)
                            for (i = 0; i < n.length; i++)
                                r = Number(n[i]),
                                    (t === null || r > t) && (t = r);
                        return t
                    }
                    ,
                    t.toNumberArray = function (n) {
                        var i = [], r, t;
                        if (n != null && n.length > 0)
                            for (r = n.split(","),
                                t = 0; t < r.length; t++)
                                i[t] = Number(r[t]),
                                    isNaN(i[t]) && (i[t] = 0);
                        return i
                    }
                    ,
                    t.formatAxisDateLabels = function (t, i, r, u) {
                        if (i === "Date" || i === "DateGroup") {
                            var f = n.Helper.dateParse(t);
                            switch (r) {
                                case "D":
                                    return f.format("D MMM YY");
                                case "W":
                                    return f.format("D MMM YY");
                                case "M":
                                    return f.format("MMM YYYY");
                                case "Q":
                                    return f.format("MMM YYYY");
                                case "Y":
                                    return $s.financialMonth > 1 && u ? f.format("YYYY") + "-" + f.add(1, "years").format("YY") : f.format("YYYY")
                            }
                        }
                        return t
                    }
                    ,
                    t.getTargetPercTitle = function (n) {
                        var t = "";
                        return n != null && ($s.calcOfTarget ? t = n === 1 ? $s.labels.on_target : $s.labels.of_target : n === 0 ? t = $s.labels.on_target : n > 0 ? t = $s.labels.above_target : n < 0 && (t = $s.labels.below_target)),
                            t
                    }
                    ,
                    t.getTargetColour = function (n, t) {
                        var i = "", r, u;
                        return n != null && t !== "N" && (r = "#b70b0b",
                            u = "#90da25",
                            $s.calcOfTarget ? n >= 1 ? i = u : n < 1 && (i = r) : n > 0 ? i = u : n < 0 && (i = r)),
                            i
                    }
                    ,
                    t.getTargetArrowSvg = function (n, t) {
                        var r = ""
                            , i = "N";
                        return n != null && t !== "N" && ($s.calcOfTarget ? n >= 1 ? i = t === "D" ? "D" : "U" : n < 1 && (i = t === "D" ? "U" : "D") : n > 0 ? i = t === "D" ? "D" : "U" : n < 0 && (i = t === "D" ? "U" : "D")),
                            i === "U" ? r = '<svg class="init"><path d="M5,8H1l7-8l7,8h-4v7H5V8z" /><\/svg>' : i === "D" && (r = '<svg class="init"><path d="M11,7h4l-7,8L1,7h4V0h6V7z" /><\/svg>'),
                            r
                    }
                    ,
                    t.getTargetArrowColour = function (n, t) {
                        var i = "";
                        return n != null && t !== "N" && ($s.calcOfTarget ? n >= 1 ? i = "green-arrow" : n < 1 && (i = "red-arrow") : n > 0 ? i = "green-arrow" : n < 0 && (i = "red-arrow")),
                            i
                    }
                    ,
                    t.targetArrowLargeClass = function (n, t) {
                        var i = "";
                        return n != null && t !== "N" && ($s.calcOfTarget ? (n >= 1 || n < 1) && (i = "white-arrow-large") : (n > 0 || n < 0) && (i = "white-arrow-large")),
                            i
                    }
                    ,
                    t.getTargetPerc = function (n, t, i) {
                        var r = null;
                        return n != null && t != null && ($s.calcOfTarget ? r = this.getOfTarget(n, t, i) : t !== 0 ? (n -= t,
                            t < 0 && (t *= -1),
                            r = Math.round(n / t * 100) / 100,
                            i === "D" && (r = r * -1)) : r = 0),
                            r
                    }
                    ,
                    t.getOfTarget = function (n, t, i) {
                        var r = null;
                        return t !== 0 && (t === n ? r = 1 : t !== 0 && (r = Math.round(n / t * 100) / 100),
                            t < 0 && i !== "D" ? r = 2 - r : t > 0 && i === "D" && (r = (r - 2) * -1)),
                            r
                    }
                    ,
                    t.getOfGoalPerc = function (n, t, i) {
                        var r = null;
                        return t !== 0 && (t === n ? r = 1 : t !== 0 && (r = Math.round(n / t * 100) / 100),
                            t < 0 && i !== "D" ? r = 2 - r : t > 0 && i === "D" && (r = (r - 2) * -1)),
                            r
                    }
                    ,
                    t.getGoalColour = function (n, t) {
                        var i = "", r, u;
                        return n != null && t !== "N" && (n >= 1 ? (r = "#90da25",
                            i = r) : n < 1 && (u = "#b70b0b",
                                i = u)),
                            i
                    }
                    ,
                    t.changePerc = function (n, t) {
                        var i = 0;
                        return n != null && t != null && (t !== 0 ? (n -= t,
                            t < 0 && (t *= -1),
                            i = Math.round(n / t * 100) / 100) : i = 0),
                            i
                    }
                    ,
                    t.changeBackColour = function (n, t) {
                        var i = "#D0D0D0", r, u;
                        return n != null && t !== "N" && (r = "#b70b0b",
                            u = "#90da25",
                            n > 0 ? i = t === "D" ? r : u : n < 0 && (i = t === "D" ? u : r)),
                            i
                    }
                    ,
                    t.changeArrowClass = function (n) {
                        var t = "";
                        return n != null && (n > 0 || n < 0) && (t = "white-arrow"),
                            t
                    }
                    ,
                    t.changeArrowSvg = function (n) {
                        var t = "";
                        return n != null && (n > 0 ? t = '<svg class="init"><path d="M5,8H1l7-8l7,8h-4v7H5V8z" /><\/svg>' : n < 0 && (t = '<svg class="init"><path d="M11,7h4l-7,8L1,7h4V0h6V7z" /><\/svg>')),
                            t
                    }
                    ,
                    t.changeArrowLargeClass = function (n) {
                        var t = "";
                        return n != null && (n > 0 || n < 0) && (t = "white-arrow-large"),
                            t
                    }
                    ,
                    t.getColourMap = function (n, t, i, r, u) {
                        var o = [], c = r != null ? r : "#62AFEA", l = u != null ? u : "#b70b0b", f = [], s = [], e, h;
                        if (n != null && (f = typeof n == "string" ? this.toNumberArray(n) : n.slice()),
                            t != null && (s = typeof t == "string" ? this.toNumberArray(t) : t.slice()),
                            f != null)
                            for (e = 0; e < f.length; e++)
                                s.length === f.length ? (h = s[e] - f[e],
                                    i === "U" && h > 0 || i === "D" && h < 0 ? o.push(l) : o.push(c)) : o.push(c);
                        return o
                    }
                    ,
                    t.getRagResult = function (n, t, i, r) {
                        var u = null;
                        if (n != null && t != null)
                            try {
                                var o = JSON.parse(t)
                                    , s = this.toNumber(o[0]) * i
                                    , f = this.toNumber(o[1]) * i
                                    , e = this.toNumber(o[2]) * i
                                    , h = this.toNumber(o[3]) * i;
                                r !== "D" ? (isNaN(s) || isNaN(f) ? !isNaN(f) && n < f && (u = "R") : n >= s && n < f && (u = "R"),
                                    isNaN(f) || isNaN(e) || n >= f && n < e && (u = "A"),
                                    isNaN(e) || isNaN(h) ? !isNaN(e) && n >= e && (u = "G") : n >= e && n <= h && (u = "G")) : (isNaN(s) || isNaN(f) ? !isNaN(f) && n > f && (u = "R") : n <= s && n > f && (u = "R"),
                                        isNaN(f) || isNaN(e) || n <= f && n > e && (u = "A"),
                                        isNaN(e) || isNaN(h) ? !isNaN(e) && n <= e && (u = "G") : n <= e && n >= h && (u = "G"))
                            } catch (c) {
                                return u
                            }
                        return u
                    }
                    ,
                    t.getRagColour = function (n, i, r, u) {
                        var f = this.getRagResult(n, i, r, u);
                        return f === "R" ? t.red : f === "A" ? t.amber : f === "G" ? t.green : null
                    }
                    ,
                    t.toNumber = function (n) {
                        var t = NaN;
                        return n != null && (typeof n == "string" && n.length > 0 ? t = Number(n) : typeof n == "number" && (t = n)),
                            t
                    }
                    ,
                    t.red = "#FF0000",
                    t.amber = "#FFAE00",
                    t.green = "#94DA2C",
                    t
            }();
            n.Graph = t
        }
        )(t = n.Helpers || (n.Helpers = {}))
    }(SimpleKPI || (SimpleKPI = {})),
    function (n) {
        var t;
        (function (n) {
            "use strict";
            var t = function () {
                function n() { }
                return n.openOAuthWindow = function (n) {
                    var t = 450
                        , i = 630
                        , u = window.screenLeft != undefined ? window.screenLeft : window.screenX
                        , f = window.screenTop != undefined ? window.screenTop : window.screenY
                        , e = window.innerWidth ? window.innerWidth : document.documentElement.clientWidth ? document.documentElement.clientWidth : screen.width
                        , o = window.innerHeight ? window.innerHeight : document.documentElement.clientHeight ? document.documentElement.clientHeight : screen.height
                        , s = e / 2 - t / 2 + u
                        , h = o / 2 - i / 1 + f
                        , r = window.open(n, "ConnectWithOAuth", "location=0,status=0,menubar=0, width=".concat(t, ", height=").concat(i, ", top=").concat(h, ", left=").concat(s));
                    return window.focus && r.focus(),
                        r
                }
                    ,
                    n.ajaxFormSubmit = function (t, i) {
                        function f(n) {
                            return n === "GET" || n === "POST"
                        }
                        var u = $(t).serializeArray() || []
                            , r = t.method || "GET";
                        r = r.toUpperCase();
                        f(r) || (r = "POST",
                            u.push({
                                name: "X-HTTP-Method-Override",
                                value: r
                            }));
                        u.push({
                            name: "X-Requested-With",
                            value: "XMLHttpRequest"
                        });
                        $.ajax({
                            type: "POST",
                            cache: !1,
                            url: t.action,
                            data: u,
                            beforeSend: function () {
                                n.setLoader()
                            },
                            complete: function () {
                                n.clearLoader()
                            },
                            success: function (t, r, u) {
                                n.clearLoader();
                                i(t, r, u)
                            }
                        })
                    }
                    ,
                    n.imageUploader = function (t, i, r) {
                        function o() {
                            u.onComplete = function (t, i, r) {
                                r.success ? e() : n.dialog(r.error)
                            }
                                ;
                            typeof qq != "undefined" && (f = new qq.FileUploader(u))
                        }
                        function e() {
                            var t, i, r, u;
                            n.clearLoader();
                            t = Date.now() - (new Date).getTimezoneOffset() * 6e4;
                            $("[data-is-logo=true]").length && (i = $("[data-is-logo=true]").css("background-image").replace(/\"\)/, ""),
                                i += "?ts=".concat(t, '")'),
                                $("[data-is-logo=true]").css("background-image", i));
                            $(".large-profile").length && (r = $(".large-profile").attr("data-item-id"),
                                $(".large-profile").attr("src", "/Shared/_ProfileImage/".concat(r, "?size=64x64&ver=").concat(t)));
                            $(".small-profile").length && (u = $(".small-profile").attr("data-item-id"),
                                $(".small-profile").attr("src", "/Shared/_ProfileImage/".concat(u, "?size=30x30&ver=").concat(t)))
                        }
                        var u = {
                            element: document.getElementById(r),
                            action: t,
                            debug: !1,
                            multiple: !1,
                            maxConnections: 1,
                            allowedExtensions: ["jpg", "png", "gif"],
                            params: {
                                id: i
                            },
                            sizeLimit: 2048576,
                            template: '<div class="qq-uploader"><div class="button-blue qq-upload-button">'.concat($s.labels.Upload_new_image, '<\/div><ul class="qq-upload-list"><\/ul><div class="qq-upload-drop-area"><\/div><\/div>'),
                            messages: {
                                typeError: $s.labels.FileUploader_typeError,
                                sizeError: $s.labels.FileUploader_sizeError,
                                minSizeError: $s.labels.FileUploader_minSizeError,
                                emptyError: $s.labels.FileUploader_emptyError
                            },
                            onSubmit: function () {
                                n.setLoader()
                            },
                            onComplete: function (n, t, i) {
                                i.success ? e() : o()
                            },
                            showMessage: function (t) {
                                n.clearLoader();
                                n.dialog(t)
                            }
                        }
                            , f = null;
                        typeof qq != "undefined" && (f = new qq.FileUploader(u))
                    }
                    ,
                    n.setLoader = function () {
                        var i = $('<div class="loader"><\/div>').appendTo("body")
                            , n = $('<div id="dvLoader"><\/div>').appendTo(i)
                            , t = {
                                my: "center top",
                                at: "center top+400"
                            };
                        t.of = window;
                        n.show().position(t);
                        n.append('<img src="/content/images/loader.gif">')
                    }
                    ,
                    n.clearLoader = function () {
                        $("div.loader").remove()
                    }
                    ,
                    n.dialog = function (n, t) {
                        if (n) {
                            $("div#dialog-message").remove();
                            var i = $('<div id="dialog-message">').appendTo($("body"));
                            i.html("<p>".concat(n, "<\/p>"));
                            i.dialog({
                                modal: !0,
                                resizable: !1,
                                width: 400,
                                buttons: {
                                    OK: function () {
                                        t && t();
                                        i.dialog("close");
                                        i.remove()
                                    }
                                },
                                position: {
                                    of: window,
                                    my: "center bottom",
                                    at: "center center"
                                },
                                closeText: "X"
                            })
                        }
                    }
                    ,
                    n.ajaxFail = function (t, i, r) {
                        if (r === void 0 && (r = !0),
                            t.status === 401)
                            n.dialog($s.labels.Your_session_has_expired, function () {
                                location.reload()
                            });
                        else if (t.status === 550) {
                            var u = t.responseText ? t.responseText : i;
                            r && n.dialog(u)
                        } else
                            n.sendError(t)
                    }
                    ,
                    n.sendError = function (t) {
                        t && n.sendErrorDetail(t.status, t.statusText, t.responseText)
                    }
                    ,
                    n.sendCatchError = function (t) {
                        if (t != null && t.name != null) {
                            var i = {
                                type: t.name,
                                message: t.message,
                                file: t.fileName,
                                line: t.lineNumber,
                                col: t.columnNumber,
                                stack: t.stack
                            };
                            n.sendErrorDetail(-1, i, window.location.href, "")
                        }
                    }
                    ,
                    n.sendErrorDetail = function (n) {
                        try {
                            n != null && n !== 200 && n !== 0 && n !== 550
                        } catch (t) {
                            return
                        }
                    }
                    ,
                    n.formSubmit = function (n, t, i) {
                        var r = $("<form />", {
                            action: n,
                            method: t,
                            style: "display: none;"
                        });
                        i != null && $.each(i, function (n, t) {
                            $("<input />", {
                                type: "hidden",
                                name: n,
                                value: t
                            }).appendTo(r)
                        });
                        r.appendTo("body").submit()
                    }
                    ,
                    n.getIeVersion = function () {
                        var n = -1, t, i;
                        return navigator.appName === "Microsoft Internet Explorer" && (t = navigator.userAgent,
                            i = new RegExp("MSIE ([0-9]{1,}[\\.0-9]{0,})"),
                            i.exec(t) !== null && (n = parseFloat(RegExp.$1))),
                            n
                    }
                    ,
                    n.dateParseWeekDate = function (n) {
                        var t = moment(n, "YYYY-MM-DD");
                        return $s.startDayOfWeek === 1 ? t.day() === 0 ? t.add(-6, "days") : t.add(1 - t.day(), "days") : t.add(-t.day(), "days")
                    }
                    ,
                    n.dateParseWeek = function (n) {
                        var t;
                        return t = $s.startDayOfWeek === 1 ? moment().day() === 0 ? moment().add(-6, "days") : moment().add(1 - moment().day(), "days") : moment().add(-moment().day(), "days"),
                            t.add(n, "days")
                    }
                    ,
                    n.dateParseMonth = function (n, t) {
                        var i = moment().date(1);
                        return i = i.add(n, "months"),
                            i.add(t, "days")
                    }
                    ,
                    n.dateParseQuarter = function (n, t) {
                        var r = Math.ceil((moment().month() + 1) / 3) - 1
                            , i = moment().month(r * 3).date(1);
                        return i = i.add(n, "months"),
                            i.add(t, "days")
                    }
                    ,
                    n.dateParseYear = function (n, t) {
                        var i = moment().month(0).date(1);
                        return i = i.add(n, "years"),
                            i.add(t, "days")
                    }
                    ,
                    n.dateParseFinancialQuarter = function (n, t) {
                        var f = $s.financialMonth - 1, i = moment(), r = i.month() + 1 + (12 - f), u;
                        return r > 12 && (r -= 12),
                            u = Math.ceil(r / 3) - 1,
                            i = this.dateParseFinancialYear(0, 0).add(u * 3, "months"),
                            i = i.add(n, "months"),
                            i.add(t, "days")
                    }
                    ,
                    n.dateParseFinancialYear = function (n, t) {
                        var r = $s.financialMonth - 1
                            , i = moment()
                            , u = i.month();
                        return i = u < r ? moment().subtract(1, "years").month(r).date(1) : moment().month(r).date(1),
                            i = i.add(n, "years"),
                            i.add(t, "days")
                    }
                    ,
                    n.dateParse = function (n) {
                        var t, u, i;
                        switch (n) {
                            case "start this week":
                                t = this.dateParseWeek(0);
                                break;
                            case "end this week":
                                t = this.dateParseWeek(6);
                                break;
                            case "start last week":
                                t = this.dateParseWeek(-7);
                                break;
                            case "end last week":
                                t = this.dateParseWeek(-1);
                                break;
                            case "start this month":
                                t = this.dateParseMonth(0, 0);
                                break;
                            case "end this month":
                                t = this.dateParseMonth(1, -1);
                                break;
                            case "start last month":
                                t = this.dateParseMonth(-1, 0);
                                break;
                            case "end last month":
                                t = this.dateParseMonth(0, -1);
                                break;
                            case "start this quarter":
                                t = this.dateParseQuarter(0, 0);
                                break;
                            case "end this quarter":
                                t = this.dateParseQuarter(3, -1);
                                break;
                            case "start last quarter":
                                t = this.dateParseQuarter(-3, 0);
                                break;
                            case "end last quarter":
                                t = this.dateParseQuarter(0, -1);
                                break;
                            case "start this year":
                                t = this.dateParseYear(0, 0);
                                break;
                            case "end this year":
                                t = this.dateParseYear(1, -1);
                                break;
                            case "start last year":
                                t = this.dateParseYear(-1, 0);
                                break;
                            case "end last year":
                                t = this.dateParseYear(0, -1);
                                break;
                            case "start this financial quarter":
                                t = this.dateParseFinancialQuarter(0, 0);
                                break;
                            case "end this financial quarter":
                                t = this.dateParseFinancialQuarter(3, -1);
                                break;
                            case "start last financial quarter":
                                t = this.dateParseFinancialQuarter(-3, 0);
                                break;
                            case "end last financial quarter":
                                t = this.dateParseFinancialQuarter(0, -1);
                                break;
                            case "start this financial year":
                                t = this.dateParseFinancialYear(0, 0);
                                break;
                            case "end this financial year":
                                t = this.dateParseFinancialYear(1, -1);
                                break;
                            case "start last financial year":
                                t = this.dateParseFinancialYear(-1, 0);
                                break;
                            case "end last financial year":
                                t = this.dateParseFinancialYear(0, -1);
                                break;
                            default:
                                if (/today|end/ig.test(n)) {
                                    t = moment();
                                    var f = /end/ig.test(n) ? -1 : 0
                                        , e = n.replace(/today|end|\s|\d|-/ig, "")
                                        , r = Number(n.replace(/\s|[a-zA-Z]/ig, ""));
                                    /days|day|d/ig.test(e) ? t.add(r + f, "days") : /weeks|week/ig.test(e) ? (r = r * 7 + f,
                                        t = this.dateParseWeek(r)) : /months|month/ig.test(e) ? t = this.dateParseMonth(r, f) : /financialquarter/ig.test(e) ? (r = r * 3,
                                            t = this.dateParseFinancialQuarter(r, f)) : /financialyear/ig.test(e) ? t = this.dateParseFinancialYear(r, f) : /quarters|quarter/ig.test(e) ? (r = r * 3,
                                                t = this.dateParseQuarter(r, f)) : /years|year/ig.test(e) && (t = this.dateParseYear(r, f))
                                } else
                                    /todate/ig.test(n) ? (t = moment(),
                                        u = n.replace(/todate|\s|\d|-/ig, ""),
                                        i = Number(n.replace(/\s|[a-zA-Z]/ig, "")),
                                        /days|day|d/ig.test(u) ? t.add(i, "days") : /weeks|week/ig.test(u) ? (i = i * 7,
                                            t.add(i, "days")) : /months|month/ig.test(u) ? t.add(i, "months") : /financialquarter/ig.test(u) ? (i = i * 3,
                                                t.add(i, "months")) : /financialyear/ig.test(u) ? t.add(i, "years") : /quarters|quarter/ig.test(u) ? (i = i * 3,
                                                    t.add(i, "months")) : /years|year/ig.test(u) && t.add(i, "years")) : t = moment(n, "YYYY-MM-DD")
                        }
                        return t
                    }
                    ,
                    n.dropDownMenu = function (n, t, i, r) {
                        i === void 0 && (i = "right bottom");
                        r === void 0 && (r = "right top");
                        var f = !1
                            , e = !0
                            , o = $(n)
                            , u = $(t);
                        $(n + "," + t).hover(function (n) {
                            return f = !0,
                                o.addClass("selected"),
                                e && u.stop().show(),
                                u.position({
                                    my: r,
                                    at: i,
                                    of: o
                                }),
                                e && u.hide(),
                                u.fadeIn(400, function () {
                                    u.position({
                                        my: r,
                                        at: i,
                                        of: o
                                    })
                                }),
                                e = !1,
                                f = !0,
                                n.preventDefault(),
                                !1
                        }, function (n) {
                            return f = !1,
                                setTimeout(function () {
                                    f || (o.removeClass("selected"),
                                        u.stop().hide(),
                                        e = !0)
                                }, 300),
                                n.preventDefault(),
                                !1
                        })
                    }
                    ,
                    n.fixValue = function (n) {
                        var r = "", t, u, i;
                        if (n == null || n.replace == null)
                            return r;
                        if (n = n.replace(/[^\d.-]/g, ""),
                            t = n.match(/[-]/g),
                            t != null && t.length > 1 && (n = n.replace(/[^\d.]/g, ""),
                                n = "-".concat(n)),
                            u = void 0,
                            u = 0,
                            t = n.match(/[.]/g),
                            t != null && t.length > 1) {
                            for (i = n.length - 1; i >= 0; i--)
                                n.charAt(i) === "." ? (u++,
                                    u <= 1 && (r += n.charAt(i))) : r += n.charAt(i);
                            n = r.split("").reverse().join("")
                        }
                        return n
                    }
                    ,
                    n.fixValueNumber = function (n) {
                        var r, t, i;
                        if (n == null || n.replace == null)
                            return null;
                        for (n = n.replace(/[^\d.-]/g, ""),
                            n.indexOf("-") > -1 && (n = n.replace(/[^\d.]/g, ""),
                                n = "-".concat(n)),
                            r = 0,
                            t = "",
                            i = n.length - 1; i >= 0; i--)
                            n.charAt(i) === "." ? (r++,
                                r <= 1 && (t += n.charAt(i))) : t += n.charAt(i);
                        return (t = t.split("").reverse().join(""),
                            t.length > 0) ? Number(t) : null
                    }
                    ,
                    n.kpiIconLink = function (n) {
                        return n.indexOf("/Shared") <= -1 ? "/Shared/_KPIIcon/".concat(n) : n
                    }
                    ,
                    n.encodeHtml = function (n) {
                        return n != null ? $("<div />").html(n).text() : ""
                    }
                    ,
                    n.decodeHtml = function (n) {
                        return n != null ? $("<div />").text(n).html() : ""
                    }
                    ,
                    n.textAreaReSize = function (n) {
                        $(n).css({
                            height: "auto",
                            "overflow-y": "hidden"
                        }).height(n.scrollHeight)
                    }
                    ,
                    n.entryBitwiseCheck = function (n, t) {
                        var i = !1
                            , r = moment(n, "YYYY-MM-DD").isoWeekday();
                        return (t == null || isNaN(t)) && (t = 254),
                            (Math.pow(2, r) & t) != 0 && (i = !0),
                            i
                    }
                    ,
                    n.parseJson = function (n) {
                        var t = null;
                        try {
                            t = JSON.parse(n)
                        } catch (i) { }
                        return t
                    }
                    ,
                    n.periodName = function (n) {
                        switch (n) {
                            case "D":
                                return $s.labels.Daily;
                            case "W":
                                return $s.labels.Weekly;
                            case "M":
                                return $s.labels.Monthly;
                            case "Q":
                                return $s.labels.Quarterly;
                            case "Y":
                                return $s.labels.Yearly;
                            default:
                                return ""
                        }
                    }
                    ,
                    n.directionName = function (n) {
                        switch (n) {
                            case "U":
                                return $s.labels.Up;
                            case "D":
                                return $s.labels.Down;
                            case "N":
                                return $s.labels.None;
                            default:
                                return ""
                        }
                    }
                    ,
                    n.aggregateName = function (n) {
                        switch (n) {
                            case "SUM":
                                return $s.labels.Sum_Total;
                            case "AVG":
                                return $s.labels.Average;
                            default:
                                return ""
                        }
                    }
                    ,
                    n
            }();
            n.Helper = t
        }
        )(t = n.Helpers || (n.Helpers = {}))
    }(SimpleKPI || (SimpleKPI = {})),
    function (n) {
        var t;
        (function (n) {
            "use strict";
            var t = function () {
                function t() { }
                return t.createPopup = function (t, i, r, u) {
                    function s() {
                        f.appendTo("body");
                        var n = {
                            my: "center top",
                            at: "center top+106"
                        };
                        n.of = window;
                        f.show().position(n);
                        $.validator.unobtrusive.parse(t)
                    }
                    var e, f, o;
                    if (i === void 0 && (i = !0),
                        r === void 0 && (r = null),
                        u === void 0 && (u = null),
                        e = this,
                        f = $(t),
                        t != null) {
                        o = $("div.popup-overlay");
                        o.length || $('<div class="popup-overlay"><\/div>').appendTo($("body"));
                        f.length || (f = $('<div id="'.concat(t.replace("#", ""), '"><\/div>')));
                        f.addClass("popup popup-form");
                        i && e.zIndex++;
                        f.css("z-index", e.zIndex);
                        f.on("click", "#btnClosePopup, a.cancel", function (n) {
                            return f.hide(),
                                $("div.popup:visible").length || $("div.popup-overlay").remove(),
                                $(".ui-kpiselector, .ui-daterangepickercontain, .ui-kpi-multi-selector, .ui-multiselector").hide(),
                                n.preventDefault(),
                                !1
                        });
                        r != null && r.length > 0 ? $.ajax({
                            url: r,
                            type: "GET",
                            cache: !1,
                            beforeSend: function () {
                                n.Helper.setLoader()
                            },
                            success: function (n) {
                                f.html(n);
                                s();
                                u != null && u()
                            },
                            complete: function () {
                                n.Helper.clearLoader()
                            },
                            error: function () {
                                e.closePopup(t)
                            }
                        }) : s()
                    }
                }
                    ,
                    t.closePopup = function (n, t) {
                        t === void 0 && (t = !1);
                        var i = $(n);
                        i.hide();
                        t && i.remove();
                        $("div.popup:visible").length || $("div.popup-overlay").remove();
                        typeof tinymce != "undefined" && tinymce.remove()
                    }
                    ,
                    t.contactSupport = function () {
                        $(function () {
                            $.validator.unobtrusive.parse("#dvContactSupportPopup")
                        })
                    }
                    ,
                    t.contactSupportSuccess = function () {
                        t.closePopup("#dvContactSupportPopup", !0);
                        n.Helper.dialog($s.labels.A_ticket_has_been_sent)
                    }
                    ,
                    t.confirmationDialog = function (t, i, r, u, f) {
                        var o, e, s;
                        u === void 0 && (u = !1);
                        f === void 0 && (f = null);
                        o = $s.labels.Yes;
                        e = $("#confirmation-dialog");
                        e.length || (e = $('<div id="confirmation-dialog" style="display: none"><\/div>').appendTo($("body")));
                        e.html("<p>".concat(i, "<\/p>"));
                        s = [];
                        f != null && (s = f);
                        u && (s.push({
                            name: "X-HTTP-Method-Override",
                            value: "DELETE"
                        }),
                            o == null && (o = $s.labels.Yes_delete_it));
                        e.dialog({
                            modal: !0,
                            resizable: !1,
                            closeText: "X",
                            position: {
                                of: window,
                                my: "center bottom",
                                at: "center center"
                            },
                            buttons: [{
                                text: o,
                                click: function () {
                                    n.Helper.setLoader();
                                    $.ajax({
                                        url: t,
                                        type: "POST",
                                        cache: !1,
                                        data: s,
                                        success: r
                                    });
                                    e.dialog("close")
                                }
                            }, {
                                text: $s.labels.No,
                                click: function () {
                                    e.dialog("close")
                                }
                            }]
                        })
                    }
                    ,
                    t.importFiles = function (t) {
                        function f(n) {
                            return typeof n != "number" ? "" : n >= 1e9 ? (n / 1e9).toFixed(2) + " GB" : n >= 1e6 ? (n / 1e6).toFixed(2) + " MB" : (n / 1e3).toFixed(2) + " KB"
                        }
                        t === void 0 && (t = null);
                        var u = $("#ulFiles")
                            , i = null
                            , r = null;
                        return $(function () {
                            $("#frmUpload").fileupload({
                                dropZone: $("#drop"),
                                add: function (t, e) {
                                    n.Helper.setLoader();
                                    u.empty();
                                    r = $('<li class="working"><input type="text" value="0" data-width="36" data-height="36" data-fgColor="#57AEE3" data-readOnly="1" data-bgColor="#FFF" /><p><\/p><\/li>');
                                    r.find("p").text(e.files[0].name).append("<i>".concat(f(e.files[0].size), "<\/i>"));
                                    i = r.appendTo(u);
                                    r.find("input").knob();
                                    e.submit()
                                },
                                progress: function (n, t) {
                                    var r = Math.floor(t.loaded / t.total * 100);
                                    i.find("input").val(r).change();
                                    r === 100 && i.removeClass("working")
                                },
                                fail: function () {
                                    n.Helper.clearLoader();
                                    r.append("<b>Import Failed<\/b>");
                                    i.addClass("error");
                                    i.find("canvas").replaceWith('<svg viewbox="8 10 24 24"><path d="M20.9,20l4-4c0.2-0.2,0.2-0.6,0-0.9c-0.2-0.2-0.6-0.2-0.9,0l-4,4l-4-4c-0.2-0.2-0.6-0.2-0.9,0c-0.2,0.2-0.2,0.6,0,0.9l4,4l-4,4c-0.2,0.2-0.2,0.6,0,0.9c0.2,0.2,0.6,0.2,0.9,0l4-4l4,4c0.2,0.2,0.6,0.2,0.9,0c0.2-0.2,0.2-0.6,0-0.9L20.9,20z"/><\/svg>')
                                },
                                done: function (u, f) {
                                    r.append("<b>Import Successful<\/b>");
                                    i.addClass("success");
                                    i.find("canvas").replaceWith('<svg viewbox="-10 -5 30 30"><path d="M3,7l3,3L16,0l2,1.9L6.6,14.3L1,9.8L3,7z" /><\/svg>');
                                    f != null && f.length > 0 && n.Helper.dialog(f);
                                    t != null ? t() : n.Helper.clearLoader()
                                }
                            });
                            $(document).on("drop dragover", function (n) {
                                n.preventDefault()
                            });
                            $("#btnFileBrowse").click(function () {
                                $("#uFile").click()
                            })
                        }),
                            u
                    }
                    ,
                    t.zIndex = 1,
                    t
            }();
            n.Popups = t
        }
        )(t = n.Helpers || (n.Helpers = {}))
    }(SimpleKPI || (SimpleKPI = {})),
    function (n) {
        var t;
        (function (t) {
            var i = function () {
                function i(n, i) {
                    var u = this, r, c, l, e, o, a, s, f, h, v, y, p, w;
                    if (this.rangeInput = n,
                        this.settings = i,
                        this.currentChange = function (n) {
                            var t = u
                                , i = t.limitPeriodAmount(n, Number(t.txtCurr.val()) - 1);
                            t.txtCurr.val((i + 1).toString());
                            n != null && n.length > 0 && i >= 0 && (i *= -1,
                                t.fromDateString = "today ".concat(i.toString(), " ").concat(n),
                                t.toDateString = n === "day" ? "today" : "end this ".concat(n),
                                t.clearSelection(t.cpCurr),
                                t.lblCurr.addClass("selected"),
                                t.isRolling = "true",
                                t.chk.setValue("true"),
                                t.setDisplay())
                        }
                        ,
                        this.previousChange = function (n) {
                            var t = u
                                , i = t.limitPeriodAmount(n, Number(t.txtPrev.val()));
                            t.txtPrev.val(i.toString());
                            n != null && n.length > 0 && i >= 0 && (i *= -1,
                                t.fromDateString = "today ".concat(i.toString(), " ").concat(n),
                                t.toDateString = n === "day" ? "today-1day" : "end last ".concat(n),
                                t.clearSelection(t.cpPrev),
                                t.lblPrev.addClass("selected"),
                                t.isRolling = "true",
                                t.chk.setValue("true"),
                                t.setDisplay())
                        }
                        ,
                        r = this,
                        r.isRolling = "true",
                        r.presetCurrent = [{
                            id: "week",
                            name: $s.labels.Week
                        }, {
                            id: "month",
                            name: $s.labels.Month
                        }, {
                            id: "quarter",
                            name: $s.labels.Quarter
                        }, {
                            id: "year",
                            name: $s.labels.Year
                        }, {
                            id: "financial quarter",
                            name: $s.labels.Financial_Quarter
                        }, {
                            id: "financial year",
                            name: $s.labels.Financial_Year
                        }],
                        r.presetLast = [{
                            id: "day",
                            name: $s.labels.Days
                        }, {
                            id: "week",
                            name: $s.labels.Weeks
                        }, {
                            id: "month",
                            name: $s.labels.Months
                        }, {
                            id: "quarter",
                            name: $s.labels.Quarters
                        }, {
                            id: "year",
                            name: $s.labels.Years
                        }, {
                            id: "financial quarter",
                            name: $s.labels.Financial_Quarters
                        }, {
                            id: "financial year",
                            name: $s.labels.Financial_Years
                        }],
                        r.presetRanges = [{
                            text: $s.labels.Today,
                            from: "today",
                            to: "today"
                        }, {
                            text: $s.labels.Yesterday,
                            from: "today-1days",
                            to: "today-1days"
                        }, {
                            text: $s.labels.Week_to_date,
                            from: "start this week",
                            to: "today"
                        }, {
                            text: $s.labels.Month_to_date,
                            from: "start this month",
                            to: "today"
                        }],
                        n.length != null && n.length > 0) {
                        r.options = $.extend({
                            from: "",
                            to: ""
                        }, i);
                        n.data("container") != null && (n.data("container").remove(),
                            n.unbind("click"),
                            n.empty());
                        c = n.data("small") != null && n.data("small");
                        r.rp = $('<div class="ui-daterangepickercontain" data-selector="true"><\/div>');
                        var b = $("<div><\/div>").appendTo(r.rp)
                            , k = $("<div><\/div>").appendTo(r.rp)
                            , d = $("<div><\/div>").appendTo(r.rp);
                        for (r.rowCell1 = $("<div><\/div>").appendTo(b),
                            l = $("<div><\/div>").appendTo(k),
                            e = $('<div class="bottom"><\/div>').appendTo(d),
                            r.presets = $('<div class="presets"><\/div>').appendTo(r.rowCell1),
                            r.custom = $('<div class="custom"><\/div>').appendTo(r.rowCell1),
                            $("<b><\/b>").appendTo(n),
                            $('<svg viewBox="0 -4 16 16" class="'.concat(c ? "arrow-small" : "arrow", '"><path d="M1.8,0c0.2,0,0.4,0.1,0.6,0.2L7.2,5l4.7-4.7c0.3-0.3,0.9-0.3,1.2,0c0.2,0.2,0.2,0.4,0.2,0.6s-0.1,0.4-0.2,0.6L7.8,6.8c-0.3,0.3-0.9,0.3-1.2,0L1.2,1.5c-0.3-0.3-0.3-0.9,0-1.2C1.4,0.1,1.6,0,1.8,0z" /><\/svg>')).appendTo(n),
                            n.data("container", r.rp),
                            $s.financialMonth === 1 && (r.presetCurrent.pop(),
                                r.presetCurrent.pop(),
                                r.presetLast.pop(),
                                r.presetLast.pop()),
                            n.attr("data-selector", "true"),
                            r.fromDateString = r.options.from,
                            r.toDateString = r.options.to,
                            r.isRolling = (!/^\d{4}-?\d{2}-?\d{2}$/ig.test(r.fromDateString)).toString(),
                            r.options.compareTo && (o = $(r.options.compareTo),
                                o.length && (a = $('<a href="#">'.concat($s.labels.Previous_Period, "<\/a>")).appendTo(r.presets),
                                    a.click(function (n) {
                                        return u.fromDateString = o.data("fromPrev").toString(),
                                            u.toDateString = o.data("toPrev").toString(),
                                            u.clearSelection(),
                                            $(n.currentTarget).addClass("selected"),
                                            u.isRolling = (!/^\d{4}-?\d{2}-?\d{2}$/ig.test(u.fromDateString)).toString(),
                                            u.chk.setValue(u.isRolling),
                                            u.setDisplay(),
                                            n.preventDefault(),
                                            !1
                                    }))),
                            s = 0; s < r.presetRanges.length; s++)
                            f = r.presetRanges[s],
                                h = $('<a href="#">'.concat(f.text, "<\/a>")).data("from", f.from).data("to", f.to).appendTo(r.presets),
                                f.from === r.fromDateString && f.to === r.toDateString && h.addClass("selected"),
                                h.click(function (n) {
                                    var t = $(n.currentTarget);
                                    return u.fromDateString = t.data("from").toString(),
                                        u.toDateString = t.data("to").toString(),
                                        u.clearSelection(),
                                        t.addClass("selected"),
                                        u.isRolling = "true",
                                        u.chk.setValue("true"),
                                        u.setDisplay(),
                                        n.preventDefault(),
                                        !1
                                });
                        r.custom.append("<h3>".concat($s.labels.Custom_period_select, "<\/h3>"));
                        r.lblCurr = $('<label style="width:50px">'.concat($s.labels.Present, "<\/label>")).appendTo(r.custom);
                        r.txtCurr = $('<input name="txtCurr" type="text" value="1" maxlength="3" />').appendTo(r.custom);
                        r.cpCurr = $('<a data-selector="true" href=""><\/a>').appendTo(r.custom);
                        v = new t.SingleSelector(r.cpCurr, {
                            items: r.presetLast,
                            id: "",
                            container: r.rp,
                            onSelect: r.currentChange
                        });
                        r.txtCurr.keyup(function () {
                            var n = v.getValue();
                            u.currentChange(n)
                        });
                        r.lblPrev = $('<label style="width:50px">'.concat($s.labels.Previous, "<\/label>")).appendTo(r.custom);
                        r.txtPrev = $('<input name="txtPrev" type="text" value="1" maxlength="3" />').appendTo(r.custom);
                        r.cpPrev = $('<a data-selector="true" href=""><\/a>').appendTo(r.custom);
                        y = new t.SingleSelector(r.cpPrev, {
                            items: r.presetLast,
                            id: "",
                            container: r.rp,
                            onSelect: r.previousChange
                        });
                        r.txtPrev.keyup(function () {
                            var n = y.getValue();
                            u.previousChange(n)
                        });
                        r.addSelector($s.labels.To_date, "start this ", "today");
                        r.cal = $('<div class="calendar"><\/div>').appendTo(l);
                        r.cal.calendar({
                            flat: !0,
                            format: "Y-m-d",
                            mode: "range",
                            calendars: 3,
                            change: function (n) {
                                n != null && (r.clearSelection(),
                                    r.fromDateString = n[0],
                                    r.toDateString = n[n.length - 1],
                                    r.setRollingDate(),
                                    r.setDisplay(!1))
                            }
                        });
                        e.append("<label>Rolling Period<\/label>");
                        p = $('<a style="width:50px" data-selector="true" href=""><\/a>').appendTo(e);
                        r.chk = new t.SingleSelector(p, {
                            items: [{
                                id: "false",
                                name: $s.labels.No
                            }, {
                                id: "true",
                                name: $s.labels.Yes
                            }],
                            id: r.isRolling,
                            container: r.rp,
                            onSelect: function (n) {
                                r.isRolling = n;
                                r.setRollingDate();
                                r.setDisplay()
                            }
                        });
                        w = $('<a href="#" class="button-green">'.concat($s.labels.Apply_date_range, "<\/a>")).appendTo(e);
                        w.click(function (n) {
                            return u.hide(),
                                n.preventDefault(),
                                !1
                        });
                        n.click(function (n) {
                            return u.toggle(),
                                n.preventDefault(),
                                !1
                        });
                        r.rp.data("state", "closed");
                        $("body").append(r.rp);
                        $(document).click(function () {
                            r.rp.is(":visible") && r.hide()
                        });
                        r.setDisplay();
                        r.rp.click(function () {
                            return !1
                        }).hide()
                    }
                }
                return i.prototype.clearSelection = function (n) {
                    n === void 0 && (n = null);
                    var t = this;
                    t.presets.children("a").removeClass("selected");
                    t.rowCell1.find("a.single-selector").not(n).children("span").html("- " + $s.labels.Select + " -");
                    t.rowCell1.find("div.custom > label").removeClass("selected")
                }
                    ,
                    i.prototype.setRollingDate = function () {
                        var n = this, f, e;
                        if (/^\d{4}-?\d{2}-?\d{2}$/ig.test(n.fromDateString) && n.isRolling === "true") {
                            var t = moment(moment().format("YYYY-MM-DD"), "YYYY-MM-DD")
                                , i = n.cal.calendar("get_date", !0)
                                , r = moment(i[0])
                                , u = moment(i[i.length - 1]);
                            t.isSame(r) ? n.fromDateString = "today" : (f = t.diff(r, "days") * -1,
                                n.fromDateString = "today".concat(f.toString(), "days"));
                            t.isSame(u) ? n.toDateString = "today" : (e = t.diff(u, "days") * -1,
                                n.toDateString = "today".concat(e.toString(), "days"))
                        }
                    }
                    ,
                    i.prototype.limitPeriodAmount = function (n, t) {
                        var i = 30;
                        return t != null ? n === "day" && t > i * 365 ? i * 365 : n === "week" && t > i * 52 ? i * 52 : n === "month" && t > i * 12 ? i * 12 : n.indexOf("quarter") >= 0 && t > i * 4 ? i * 4 : n.indexOf("year") >= 0 && t > i ? i : t : 0
                    }
                    ,
                    i.prototype.addSelector = function (n, i, r) {
                        var u = this
                            , e = $('<label style="margin-right:10px">' + n + "<\/label>").appendTo(u.custom)
                            , f = $('<a data-selector="true" href=""><\/a>').appendTo(u.custom);
                        return new t.SingleSelector(f, {
                            items: u.presetCurrent,
                            id: "",
                            container: u.rp,
                            onSelect: function (n) {
                                u.fromDateString = i + n;
                                u.toDateString = r === "today" ? "today" : r + n;
                                u.clearSelection(f);
                                e.addClass("selected");
                                u.isRolling = "true";
                                u.chk.setValue("true");
                                u.setDisplay()
                            }
                        })
                    }
                    ,
                    i.prototype.getDateArray = function () {
                        var t = []
                            , i = n.Helpers.Helper.dateParse(this.fromDateString)
                            , r = n.Helpers.Helper.dateParse(this.toDateString);
                        return i != null && i.isValid() && t.push(i.toDate()),
                            r != null && r.isValid() && t.push(r.toDate()),
                            t.length > 0 ? t : [new Date]
                    }
                    ,
                    i.prototype.setDisplay = function (t) {
                        var i, r, u, f;
                        t === void 0 && (t = !0);
                        i = this;
                        i.isRolling = i.chk.getValue();
                        t && i.cal.calendar("set_date", i.getDateArray());
                        i.isRolling === "true" ? (i.options.from = i.fromDateString,
                            i.options.to = i.toDateString) : (r = i.cal.calendar("get_date", !0),
                                i.options.from = r[0],
                                i.options.to = r[r.length - 1]);
                        u = "- " + $s.labels.Optional + " -";
                        f = n.Helpers.Graph.getViewDateLabel(i.options.from, i.options.to);
                        f.length > 0 && (u = f);
                        i.rangeInput.find("b").length ? i.rangeInput.find("b").html(u) : $(i.rangeInput).html(u);
                        i.setPreviousPeriod()
                    }
                    ,
                    i.prototype.setPreviousPeriod = function () {
                        var n = this, t, i;
                        if (n.options.compareTo == null) {
                            if (t = "",
                                i = "",
                                n.isRolling === "true")
                                if (n.options.from === "today" && n.options.to === "today")
                                    t = "today-1days",
                                        i = "today-1days";
                                else if (n.options.from === "today-1days" && n.options.to === "today-1days")
                                    t = "today-2days",
                                        i = "today-2days";
                                else if (/^start{1}\s*this/ig.test(n.options.from) && n.options.to === "today")
                                    t = n.options.from.replace(/this/ig, "last"),
                                        i = "todate -1 " + n.options.from.replace(/start|\s|this/ig, "");
                                else if (/^today{1}\s*-*\d*\s*(day|days){1}$/ig.test(n.options.from) || /^today{1}\s*-*\d*\s*(day|days){1}$/ig.test(n.options.to)) {
                                    var o = Number(n.options.from.replace(/\s|[a-zA-Z]/ig, ""))
                                        , h = Number(n.options.to.replace(/\s|[a-zA-Z]/ig, ""))
                                        , u = n.options.from.replace(/today|\s|\d|-/ig, "")
                                        , f = o - h - 1;
                                    u.length <= 0 && (u = "day");
                                    i = "end " + o.toString() + " " + u;
                                    isNaN(f) && (f = 0);
                                    f += o;
                                    t = "today " + f.toString() + " " + u
                                } else {
                                    var r = Number(n.options.from.replace(/\s|[a-zA-Z]/ig, ""))
                                        , e = n.options.from.replace(/today|\s|\d|-/ig, "")
                                        , c = /this/ig.test(n.options.to) || n.options.to === "today" ? -1 : 0;
                                    e.length <= 0 && (e = "day");
                                    i = "end " + r.toString() + " " + e;
                                    isNaN(r) && (r = 0);
                                    r = r * 2 + c;
                                    t = "today " + r.toString() + " " + e
                                }
                            else {
                                var s = moment(n.options.from, "YYYY-MM-DD")
                                    , l = moment(n.options.to, "YYYY-MM-DD")
                                    , a = l.diff(s, "days") + 1;
                                i = moment(s).subtract(1, "days").format("YYYY-MM-DD");
                                t = s.subtract(a, "days").format("YYYY-MM-DD")
                            }
                            n.rangeInput.data("fromPrev", t);
                            n.rangeInput.data("toPrev", i)
                        }
                    }
                    ,
                    i.prototype.show = function () {
                        var n = this;
                        n.rp.data("state").toString() === "closed" && ($("div[data-selector=true]").hide().data("state", "closed"),
                            $("a[data-selector=true]").removeClass("selected"),
                            n.rp.fadeIn(300).data("state", "open"),
                            n.position(),
                            n.rangeInput.addClass("selected"))
                    }
                    ,
                    i.prototype.hide = function () {
                        var n = this;
                        if (n.rp.data("state").toString() === "open") {
                            n.rp.fadeOut(300).data("state", "closed");
                            n.rangeInput.removeClass("selected");
                            n.options.onClose(n.options.from, n.options.to)
                        }
                    }
                    ,
                    i.prototype.toggle = function () {
                        var n = this;
                        n.rp.data("state").toString() === "open" ? n.hide() : n.show()
                    }
                    ,
                    i.prototype.position = function () {
                        var n = this;
                        n.rp.position({
                            my: "left top",
                            at: "left bottom",
                            of: n.rangeInput,
                            collision: "flipfit none"
                        })
                    }
                    ,
                    i
            }();
            t.DateRangePicker = i
        }
        )(t = n.Controls || (n.Controls = {}))
    }(SimpleKPI || (SimpleKPI = {})),
    function (n) {
        function t() {
            for (var n = new Date(this.toString()), t = 28, i = n.getMonth(); n.getMonth() === i;)
                ++t,
                    n.setDate(t);
            return t - 1
        }
        n.addDays = function (n) {
            this.setDate(this.getDate() + n)
        }
            ;
        n.addMonths = function (n) {
            var i = this.getDate();
            this.setDate(1);
            this.setMonth(this.getMonth() + n);
            this.setDate(Math.min(i, t.apply(this)))
        }
            ;
        n.addYears = function (n) {
            var i = this.getDate();
            this.setDate(1);
            this.setFullYear(this.getFullYear() + n);
            this.setDate(Math.min(i, t.apply(this)))
        }
            ;
        n.getDayOfYear = function () {
            var n = new Date(this.getFullYear(), this.getMonth(), this.getDate(), 0, 0, 0)
                , t = new Date(this.getFullYear(), 0, 0, 0, 0, 0)
                , i = Math.abs(n.getTime() - t.getTime());
            return Math.floor(i / 24 * 36e5)
        }
    }(Date.prototype),
    function (n) {
        function s() {
            var t = n(this).data("calendar-options"), s = this.calendar, p = Math.floor(t.calendars / 2), f = t.date, v = t.current, u, a, c, y, k = (new Date).setHours(0, 0, 0, 0), e, h, l, o, w, b;
            for (s.find(".pmu-instance > :not(nav)").remove(),
                o = 0; o < t.calendars; o++) {
                if (u = new Date(v),
                    y = s.find(".pmu-instance").eq(o),
                    s.hasClass("pmu-view-years") ? (u.addYears((o - p) * 12),
                        a = u.getFullYear() - 6 + " - " + (u.getFullYear() + 5)) : s.hasClass("pmu-view-months") ? (u.addYears(o - p),
                            a = u.getFullYear()) : s.hasClass("pmu-view-days") && (u.addMonths(o),
                                a = r(u, "B, Y")),
                    !h && t.max && (l = new Date(u),
                        t.select_day ? l.addMonths(t.calendars - 1) : t.select_month ? l.addYears(t.calendars - 1) : l.addYears((t.calendars - 1) * 12),
                        l > t.max)) {
                    --o;
                    v.addMonths(-1);
                    h = undefined;
                    continue
                }
                if (h = new Date(u),
                    !e && (e = new Date(u),
                        e.setDate(1),
                        e.addMonths(1),
                        e.addDays(-1),
                        t.min && t.min > e)) {
                    --o;
                    v.addMonths(1);
                    e = undefined;
                    continue
                }
                y.find(".pmu-month").text(a);
                c = "";
                w = function (n) {
                    return t.mode === "range" && n >= new Date(f[0]).getFullYear() && n <= new Date(f[1]).getFullYear() || t.mode === "multiple" && f.reduce(function (n, t) {
                        return n.push(new Date(t).getFullYear()),
                            n
                    }, []).indexOf(n) !== -1 || new Date(f).getFullYear() === n
                }
                    ;
                b = function (n, i) {
                    var r = new Date(f[0]).getFullYear()
                        , u = new Date(f[1]).getFullYear()
                        , e = new Date(f[0]).getMonth()
                        , o = new Date(f[1]).getMonth();
                    return t.mode === "range" && n > r && n < u || t.mode === "range" && n === r && n < u && i >= e || t.mode === "range" && n > r && n === u && i <= o || t.mode === "range" && n === r && n === u && i >= e && i <= o || t.mode === "multiple" && f.reduce(function (n, t) {
                        return t = new Date(t),
                            n.push(t.getFullYear() + "-" + t.getMonth()),
                            n
                    }, []).indexOf(n + "-" + i) !== -1 || new Date(f).getFullYear() === n && new Date(f).getMonth() === i
                }
                    ,
                    function () {
                        for (var f = [], e = u.getFullYear() - 6, o = new Date(t.min).getFullYear(), s = new Date(t.max).getFullYear(), n, r = 0; r < 12; ++r)
                            n = {
                                text: e + r,
                                class_name: []
                            },
                                t.min && n.text < o || t.max && n.text > s ? n.class_name.push("pmu-disabled") : w(n.text) && n.class_name.push("pmu-selected"),
                                n.class_name = n.class_name.join(" "),
                                f.push(n);
                        c += i.body(f, "pmu-years")
                    }(),
                    function () {
                        for (var e = [], f = u.getFullYear(), o = new Date(t.min).getFullYear(), h = new Date(t.min).getMonth(), s = new Date(t.max).getFullYear(), l = new Date(t.max).getMonth(), n, r = 0; r < 12; ++r)
                            n = {
                                text: moment.monthsShort()[r],
                                class_name: []
                            },
                                t.min && (f < o || r < h && f === o) || t.max && (f > s || r > l && f >= s) ? n.class_name.push("pmu-disabled") : b(f, r) && n.class_name.push("pmu-selected"),
                                n.class_name = n.class_name.join(" "),
                                e.push(n);
                        c += i.body(e, "pmu-months")
                    }(),
                    function () {
                        var s = [], h = u.getMonth(), r, o;
                        for (function () {
                            u.setDate(1);
                            var n = (u.getDay() - t.first_day) % 7;
                            u.addDays(-(n + (n < 0 ? 7 : 0)))
                        }(),
                            o = 0; o < 42; ++o) {
                            r = {
                                text: u.getDate(),
                                class_name: []
                            };
                            h !== u.getMonth() && r.class_name.push("pmu-not-in-month");
                            u.getDay() === 0 ? r.class_name.push("pmu-sunday") : u.getDay() === 6 && r.class_name.push("pmu-saturday");
                            var e = t.render(u) || {}
                                , f = u
                                , l = t.min && t.min > u || t.max && t.max < u;
                            e.disabled || l ? r.class_name.push("pmu-disabled") : (e.selected || t.date === f || n.inArray(f, t.date) !== -1 || t.mode === "range" && f >= t.date[0] && f <= t.date[1]) && r.class_name.push("pmu-selected");
                            f === k && r.class_name.push("pmu-today");
                            e.class_name && r.class_name.push(e.class_name);
                            r.class_name = r.class_name.join(" ");
                            s.push(r);
                            u.addDays(1)
                        }
                        c += i.body(s, "pmu-days")
                    }();
                y.append(c)
            }
            e.setDate(1);
            h.setDate(1);
            h.addMonths(1);
            h.addDays(-1);
            s.find(".pmu-prev").css("visibility", t.min && t.min >= e ? "hidden" : "visible");
            s.find(".pmu-next").css("visibility", t.max && t.max <= h ? "hidden" : "visible");
            t.fill.apply(this)
        }
        function t(i, r, u) {
            var l, f;
            if (i.constructor === Date)
                return i;
            if (i == null || !n.isArray(i))
                return new Date;
            if (l = i.split(u),
                l.length > 1)
                return l.forEach(function (i, f, e) {
                    e[f] = t(n.trim(i), r, u)
                }),
                    l;
            var e = i.split(u), y = r.split(u), a, s, h, o, v, c = new Date;
            for (f = 0; f < e.length; f++)
                switch (y[f]) {
                    case "b":
                        s = moment.monthsShort().indexOf(e[f]);
                        break;
                    case "B":
                        s = moment.months().indexOf(e[f]);
                        break;
                    case "d":
                    case "e":
                        a = parseInt(e[f], 10);
                        break;
                    case "m":
                        s = parseInt(e[f], 10) - 1;
                        break;
                    case "Y":
                    case "y":
                        h = parseInt(e[f], 10) + (h > 100 ? 0 : h < 29 ? 2e3 : 1900);
                        break;
                    case "H":
                    case "I":
                    case "k":
                    case "l":
                        o = parseInt(e[f], 10);
                        break;
                    case "P":
                    case "p":
                        /pm/i.test(e[f]) && o < 12 ? o += 12 : /am/i.test(e[f]) && o >= 12 && (o -= 12);
                        break;
                    case "M":
                        v = parseInt(e[f], 10)
                }
            return new Date(h === undefined ? c.getFullYear() : h, s === undefined ? c.getMonth() : s, a === undefined ? c.getDate() : a, o === undefined ? c.getHours() : o, v === undefined ? c.getMinutes() : v, 0)
        }
        function r(n, t) {
            var f = n.getMonth(), s = n.getDate(), l = n.getFullYear(), h = n.getDay(), r = n.getHours(), y = r >= 12, u = y ? r - 12 : r, e = n.getDayOfYear(), o;
            u === 0 && (u = 12);
            var a = n.getMinutes(), v = n.getSeconds(), c = t.split(""), i;
            for (o = 0; o < c.length; o++) {
                i = c[o];
                switch (i) {
                    case "a":
                        i = moment.weekdaysShort()[h];
                        break;
                    case "A":
                        i = moment.weekdays()[h];
                        break;
                    case "b":
                        i = moment.monthsShort()[f];
                        break;
                    case "B":
                        i = moment.months()[f];
                        break;
                    case "C":
                        i = 1 + Math.floor(l / 100);
                        break;
                    case "d":
                        i = s < 10 ? "0".concat(s) : s;
                        break;
                    case "e":
                        i = s;
                        break;
                    case "H":
                        i = r < 10 ? "0".concat(r) : r;
                        break;
                    case "I":
                        i = u < 10 ? "0".concat(u) : u;
                        break;
                    case "j":
                        i = e < 100 ? e < 10 ? "00".concat(e) : "0".concat(e) : e;
                        break;
                    case "k":
                        i = r;
                        break;
                    case "l":
                        i = u;
                        break;
                    case "m":
                        i = f < 9 ? "0".concat(1 + f) : 1 + f;
                        break;
                    case "M":
                        i = a < 10 ? "0".concat(a) : a;
                        break;
                    case "p":
                    case "P":
                        i = y ? "PM" : "AM";
                        break;
                    case "s":
                        i = Math.floor(n.getTime() / 1e3);
                        break;
                    case "S":
                        i = v < 10 ? "0".concat(v) : v;
                        break;
                    case "u":
                        i = h + 1;
                        break;
                    case "w":
                        i = h;
                        break;
                    case "y":
                        i = "".concat(l).substr(2, 2);
                        break;
                    case "Y":
                        i = l
                }
                c[o] = i
            }
            return c.join("")
        }
        function h() {
            var e = n(this), t = e.data("calendar-options"), r = t.current, i, u;
            switch (t.mode) {
                case "multiple":
                    i = r.setHours(0, 0, 0, 0);
                    n.inArray(i, t.date) !== -1 ? n.each(t.date, function (n, r) {
                        return r == i ? (t.date.splice(n, 1),
                            !1) : !0
                    }) : t.date.push(i);
                    break;
                case "range":
                    t.lastSel || (t.date[0] = r.setHours(0, 0, 0, 0));
                    i = r.setHours(0, 0, 0, 0);
                    i <= t.date[0] ? (t.date[1] = t.date[0],
                        t.date[0] = i) : t.date[1] = i;
                    t.lastSel = !t.lastSel;
                    break;
                default:
                    t.date = r
            }
            return u = f(t),
                e.is("input") && e.val(t.mode === "single" ? u[0] : u[0].join(t.separator)),
                t.change.apply(this, u),
                t.hide_on_select && (t.mode !== "range" || !t.lastSel) ? (t.binded.hide(),
                    !1) : void 0
        }
        function c(t) {
            var u = n(t.target), o;
            if (u.hasClass("pmu-button") || (u = u.closest(".pmu-button")),
                u.length) {
                if (u.hasClass("pmu-disabled"))
                    return !1;
                var s = n(this)
                    , i = s.data("calendar-options")
                    , f = u.parents(".pmu-instance").eq(0)
                    , r = f.parent()
                    , e = n(".pmu-instance", r).index(f);
                u.parent().is("nav") ? u.hasClass("pmu-month") ? (i.current.addMonths(e - Math.floor(i.calendars / 2)),
                    r.hasClass("pmu-view-years") ? (i.current = i.mode !== "single" ? new Date(i.date[i.date.length - 1]) : new Date(i.date),
                        i.select_day ? r.removeClass("pmu-view-years").addClass("pmu-view-days") : i.select_month && r.removeClass("pmu-view-years").addClass("pmu-view-months")) : r.hasClass("pmu-view-months") ? i.select_year ? r.removeClass("pmu-view-months").addClass("pmu-view-years") : i.select_day && r.removeClass("pmu-view-months").addClass("pmu-view-days") : r.hasClass("pmu-view-days") && (i.select_month ? r.removeClass("pmu-view-days").addClass("pmu-view-months") : i.select_year && r.removeClass("pmu-view-days").addClass("pmu-view-years"))) : u.hasClass("pmu-prev") ? i.binded.prev(!1) : i.binded.next(!1) : u.hasClass("pmu-disabled") || (r.hasClass("pmu-view-years") ? (i.current.setFullYear(parseInt(u.text(), 10)),
                            i.select_month ? r.removeClass("pmu-view-years").addClass("pmu-view-months") : i.select_day ? r.removeClass("pmu-view-years").addClass("pmu-view-days") : i.binded.update_date()) : r.hasClass("pmu-view-months") ? (i.current.setMonth(f.find(".pmu-months .pmu-button").index(u)),
                                i.current.setFullYear(parseInt(f.find(".pmu-month").text(), 10)),
                                i.select_day ? r.removeClass("pmu-view-months").addClass("pmu-view-days") : i.binded.update_date(),
                                i.current.addMonths(Math.floor(i.calendars / 2) - e)) : (o = parseInt(u.text(), 10),
                                    i.current.addMonths(e),
                                    u.hasClass("pmu-not-in-month") && i.current.addMonths(o > 15 ? -1 : 1),
                                    i.current.setDate(o),
                                    i.binded.update_date()));
                i.binded.fill()
            }
            return !1
        }
        function f(t) {
            var i;
            return t.mode === "single" ? (i = new Date(t.date),
                [r(i, t.format), i]) : (i = [[], []],
                    n.each(t.date, function (n, u) {
                        var f = new Date(u);
                        i[0].push(r(f, t.format));
                        i[1].push(f)
                    }),
                    i)
        }
        function e(i) {
            var u = this.calendar;
            if (i || !u.is(":visible")) {
                var o = n(this)
                    , r = o.data("calendar-options")
                    , s = o.offset()
                    , h = {
                        l: document.documentElement.scrollLeft,
                        t: document.documentElement.scrollTop,
                        w: document.documentElement.clientWidth,
                        h: document.documentElement.clientHeight
                    }
                    , f = s.top
                    , e = s.left;
                r.binded.fill();
                o.is("input") && o.calendar("set_date", t(o.val(), r.format, r.separator)).keydown(function (n) {
                    n.which === 9 && o.calendar("hide")
                });
                r.before_show();
                switch (r.position) {
                    case "top":
                        f -= u.outerHeight();
                        break;
                    case "left":
                        e -= u.outerWidth();
                        break;
                    case "right":
                        e += this.offsetWidth;
                        break;
                    case "bottom":
                        f += this.offsetHeight
                }
                if (f + u.offsetHeight > h.t + h.h && (f = s.top - u.offsetHeight),
                    f < h.t && (f = s.top + this.offsetHeight + u.offsetHeight),
                    e + u.offsetWidth > h.l + h.w && (e = s.left - u.offsetWidth),
                    e < h.l && (e = s.left + this.offsetWidth),
                    r.show() === !1)
                    return;
                u.css({
                    display: "inline-block",
                    top: f + "px",
                    left: e + "px"
                });
                n(document).on("mousedown" + r.events_namespace, r.binded.hide).on("resize" + r.events_namespace, [!0], r.binded.forced_show)
            }
        }
        function l() {
            e.call(this, !0)
        }
        function a(t) {
            if (!t || !t.target || t.target !== this && !(this.calendar.get(0).compareDocumentPosition(t.target) & 16)) {
                var r = this.calendar
                    , i = n(this).data("calendar-options");
                i.hide() !== !1 && (r.hide(),
                    n(document).off("mousedown", i.binded.hide).off("resize", i.binded.forced_show),
                    i.date[1] = i.date[0],
                    i.lastSel = !1)
            }
        }
        function v() {
            var t = n(this).data("calendar-options");
            n(document).off("mousedown", t.binded.hide).off("resize", t.binded.forced_show);
            t.binded.forced_show()
        }
        function y() {
            var t = n(this).data("calendar-options");
            t.mode !== "single" && (t.date = [],
                t.lastSel = !1,
                t.binded.fill())
        }
        function p(t) {
            n.type(t) === "undefined" && (t = !0);
            var r = this.calendar
                , i = n(this).data("calendar-options");
            r.hasClass("pmu-view-years") ? i.current.addYears(-12) : r.hasClass("pmu-view-months") ? i.current.addYears(-1) : r.hasClass("pmu-view-days") && i.current.addMonths(-1);
            t && i.binded.fill()
        }
        function w(t) {
            n.type(t) === "undefined" && (t = !0);
            var r = this.calendar
                , i = n(this).data("calendar-options");
            r.hasClass("pmu-view-years") ? i.current.addYears(12) : r.hasClass("pmu-view-months") ? i.current.addYears(1) : r.hasClass("pmu-view-days") && i.current.addMonths(1);
            t && i.binded.fill()
        }
        function b(t) {
            var e = n(this).data("calendar-options"), u = f(e), i;
            return typeof t == "string" ? (i = u[1],
                i.constructor === Date ? r(i, t) : i.map(function (n) {
                    return r(n, t)
                })) : u[t ? 0 : 1]
        }
        function k(i) {
            var r = n(this).data("calendar-options"), u;
            if (r.date = i,
                typeof r.date == "string" ? r.date = t(r.date, r.format, r.separator).setHours(0, 0, 0, 0) : r.date.constructor == Date && r.date.setHours(0, 0, 0, 0),
                r.date || (r.date = new Date,
                    r.date.setHours(0, 0, 0, 0)),
                r.mode !== "single")
                if (r.date.constructor != Array)
                    r.date = [r.date],
                        r.mode === "range" && r.date.push(new Date(r.date[0]).setHours(0, 0, 0, 0));
                else {
                    for (u = 0; u < r.date.length; u++)
                        r.date[u] = t(r.date[u], r.format, r.separator).setHours(0, 0, 0, 0);
                    r.mode === "range" && (r.date[1] = new Date(r.date[1]).setHours(0, 0, 0, 0))
                }
            else
                r.date = r.date.constructor == Array ? r.date[0] : r.date;
            r.current = new Date(r.mode !== "single" ? r.date[0] : r.date);
            r.binded.fill()
        }
        function d() {
            var t = n(this)
                , i = t.data("calendar-options");
            t.removeData("calendar-options");
            t.off(i.events_namespace);
            n(document).off(i.events_namespace);
            n(this.calendar).remove()
        }
        var o = 0, u, i;
        n.calendar = n.extend(n.calendar || {}, {
            date: new Date,
            flat: !1,
            first_day: 1,
            prev: "&#9664;",
            next: "&#9654;",
            mode: "single",
            select_year: !0,
            select_month: !0,
            select_day: !0,
            view: "days",
            calendars: 1,
            format: "d-m-Y",
            position: "bottom",
            trigger_event: "click touchstart",
            class_name: "",
            separator: " - ",
            hide_on_select: !1,
            min: null,
            max: null,
            render: function () {
                return
            },
            change: function () {
                return !0
            },
            before_show: function () {
                return !0
            },
            show: function () {
                return !0
            },
            hide: function () {
                return !0
            },
            fill: function () {
                return !0
            }
        });
        u = {
            years: "pmu-view-years",
            months: "pmu-view-months",
            days: "pmu-view-days"
        };
        i = {
            wrapper: '<div class="calendar-control" />',
            head: function (n) {
                for (var i = "", t = 0; t < 7; ++t)
                    i += "<div>".concat(n.day[t], "<\/div>");
                return '<div class="pmu-instance">\n                            <nav>\n                                <div class="pmu-prev pmu-button">'.concat(n.prev, '<\/div>\n                                <div class="pmu-month pmu-button"><\/div>\n                                <div class="pmu-next pmu-button">').concat(n.next, '<\/div>\n                            <\/nav>\n                            <nav class="pmu-day-of-week">').concat(i, "<\/nav>\n                        <\/div>")
            },
            body: function (n, t) {
                for (var r = "", i = 0; i < n.length; ++i)
                    r += '<div class="'.concat(n[i].class_name, ' pmu-button">').concat(n[i].text, "<\/div>");
                return '<div class="'.concat(t, '">').concat(r, "<\/div>")
            }
        };
        n.fn.calendar = function (r) {
            if (n.type(r) === "string") {
                var f, g = Array.prototype.slice.call(arguments, 1);
                switch (r) {
                    case "hide":
                    case "show":
                    case "clear":
                    case "update":
                    case "prev":
                    case "next":
                    case "destroy":
                        this.each(function () {
                            f = n(this).data("calendar-options");
                            f && f.binded[r]()
                        });
                        break;
                    case "get_date":
                        return f = this.data("calendar-options"),
                            f ? f.binded.get_date(g[0]) : null;
                    case "set_date":
                        this.each(function () {
                            f = n(this).data("calendar-options");
                            f && f.binded[r].apply(this, g)
                        })
                }
                return this
            }
            return this.each(function () {
                var rt = n(this), g, ut, f, nt, tt, ft, it;
                if (!rt.data("calendar-options")) {
                    f = n.extend({}, n.calendar, r || {});
                    for (g in f)
                        ut = rt.data("pmu-" + g),
                            typeof ut != "undefined" && (f[g] = ut);
                    if (f.view !== "days" || f.select_day || (f.view = "months"),
                        f.view !== "months" || f.select_month || (f.view = "years"),
                        f.view !== "years" || f.select_year || (f.view = "days"),
                        f.view !== "days" || f.select_day || (f.view = "months"),
                        f.calendars = Math.max(1, parseInt(f.calendars, 10) || 1),
                        f.mode = /single|multiple|range/.test(f.mode) ? f.mode : "single",
                        typeof f.min == "string" ? f.min = t(f.min, f.format, f.separator).setHours(0, 0, 0, 0) : f.min && f.min.constructor == Date && f.min.setHours(0, 0, 0, 0),
                        typeof f.max == "string" ? f.max = t(f.max, f.format, f.separator).setHours(0, 0, 0, 0) : f.max && f.max.constructor == Date && f.max.setHours(0, 0, 0, 0),
                        f.select_day || (f.min && (f.min = new Date(f.min),
                            f.min.setDate(1),
                            f.min = f.min),
                            f.max && (f.max = new Date(f.max),
                                f.max.setDate(1),
                                f.max = f.max)),
                        typeof f.date == "string" ? f.date = t(f.date, f.format, f.separator).setHours(0, 0, 0, 0) : f.date.constructor == Date && f.date.setHours(0, 0, 0, 0),
                        f.date || (f.date = new Date,
                            f.date.setHours(0, 0, 0, 0)),
                        f.mode !== "single") {
                        if (f.date.constructor != Array)
                            f.date = [f.date],
                                f.mode === "range" && f.date.push(new Date(f.date[0]).setHours(0, 0, 0, 0));
                        else {
                            for (g = 0; g < f.date.length; g++)
                                f.date[g] = t(f.date[g], f.format, f.separator).setHours(0, 0, 0, 0);
                            f.mode === "range" && (f.date[1] = new Date(f.date[1]).setHours(0, 0, 0, 0))
                        }
                        if (f.current = new Date(f.date[0]),
                            !f.select_day)
                            for (g = 0; g < f.date.length; ++g)
                                f.date[g] = new Date(f.date[g]),
                                    f.date[g].setDate(1),
                                    f.date[g] = f.date[g],
                                    f.mode !== "range" && f.date.indexOf(f.date[g]) !== g && (f.date.splice(g, 1),
                                        --g)
                    } else
                        f.date = f.date,
                            f.current = new Date(f.date),
                            f.select_day || (f.date = new Date(f.date),
                                f.date.setDate(1),
                                f.date = f.date);
                    for (f.current.setDate(1),
                        f.current.setHours(0, 0, 0, 0),
                        tt = n(i.wrapper),
                        this.calendar = tt,
                        f.class_name && tt.addClass(f.class_name),
                        ft = "",
                        g = 0; g < f.calendars; g++)
                        nt = f.first_day,
                            ft += i.head({
                                prev: f.prev,
                                next: f.next,
                                day: [moment.weekdaysMin()[nt++ % 7], moment.weekdaysMin()[nt++ % 7], moment.weekdaysMin()[nt++ % 7], moment.weekdaysMin()[nt++ % 7], moment.weekdaysMin()[nt++ % 7], moment.weekdaysMin()[nt++ % 7], moment.weekdaysMin()[nt++ % 7]]
                            });
                    rt.data("calendar-options", f);
                    for (g in f)
                        ["render", "change", "before_show", "show", "hide"].indexOf(g) !== -1 && (f[g] = f[g].bind(this));
                    f.binded = {
                        fill: s.bind(this),
                        update_date: h.bind(this),
                        click: c.bind(this),
                        show: e.bind(this),
                        forced_show: l.bind(this),
                        hide: a.bind(this),
                        update: v.bind(this),
                        clear: y.bind(this),
                        prev: p.bind(this),
                        next: w.bind(this),
                        get_date: b.bind(this),
                        set_date: k.bind(this),
                        destroy: d.bind(this)
                    };
                    f.events_namespace = ".calendar-" + ++o;
                    tt.on("click touchstart", f.binded.click).addClass(u[f.view]).append(ft).on(n.support.selectstart ? "selectstart" : "mousedown", function (n) {
                        n.preventDefault()
                    });
                    if (f.binded.fill(),
                        f.flat)
                        tt.appendTo(this).css({
                            position: "relative",
                            display: "inline-block"
                        });
                    else {
                        for (tt.appendTo(document.body),
                            it = f.trigger_event.split(" "),
                            g = 0; g < it.length; ++g)
                            it[g] += f.events_namespace;
                        it = it.join(" ");
                        rt.on(it, f.binded.show)
                    }
                }
            })
        }
    }(jQuery),
    function (n) {
        var t;
        (function (n) {
            var t = function () {
                function n(n, t) {
                    var u = this, i, r;
                    if (this.selector = n,
                        this.settings = t,
                        i = this,
                        i.selector.length != null && i.selector.length > 0) {
                        i.options = jQuery.extend({
                            appendTo: "body"
                        }, t);
                        i.selector.data("container") != null && (i.selector.data("container").remove(),
                            i.selector.unbind("click"),
                            i.selector.empty(),
                            i.selectedKpIs = {});
                        i.container = $('<div class="kpi-multi-selector" data-selector="true"><\/div>');
                        i.left = $('<div class="selector-left"><\/div>').appendTo(i.container);
                        i.selector.data("container", i.container);
                        i.selector.attr("data-selector", "true");
                        i.label = $("<b><\/b>").appendTo(i.selector);
                        i.selector.append('<svg viewBox="0 -4 16 16" class="arrow"><path d="M1.8,0c0.2,0,0.4,0.1,0.6,0.2L7.2,5l4.7-4.7c0.3-0.3,0.9-0.3,1.2,0c0.2,0.2,0.2,0.4,0.2,0.6s-0.1,0.4-0.2,0.6L7.8,6.8c-0.3,0.3-0.9,0.3-1.2,0L1.2,1.5c-0.3-0.3-0.3-0.9,0-1.2C1.4,0.1,1.6,0,1.8,0z" /><\/svg>');
                        i.left.append('<div class="selector-search"><svg><path d="M16.5,14.6l-4.3-4.3c0.7-1,1.1-2.3,1.1-3.6c0-3.7-3-6.6-6.6-6.6S0,3,0,6.6s3,6.6,6.6,6.6c1.3,0,2.4-0.4,3.4-1l4.3,4.3c0.4,0.4,1,0.4,1.4,0l0.6-0.6C16.8,15.6,16.8,14.9,16.5,14.6z M6.6,10.8c-2.3,0-4.1-1.8-4.1-4.1c0-2.3,1.8-4.1,4.1-4.1s4.1,1.8,4.1,4.1C10.8,8.9,8.9,10.8,6.6,10.8z" /><\/svg><input id="txtSearch" type="text" placeholder="'.concat($s.labels.Type_to_search, '" value="" class="textbox" /><div id="dvSearchList" style="display:none" class="selector-results ui-kpi-multi-selector-results-big"><\/div><\/div><p class="description">').concat($s.labels.Or_select_a_KPI_from_the_list_below, ":<\/p>"));
                        i.left.find("#txtSearch").keyup(function () {
                            i.loadSearch($(this).val())
                        });
                        i.left.find("#dvSearchList, #txtSearch").hover(function () {
                            var n = i.left.find("#txtSearch").val();
                            (!$(this).is("#txtSearch") || n.length > 0) && i.left.find("#dvSearchList").stop().css("opacity", "1").css("overflow", "auto").show()
                        }, function () {
                            u.left.find("#dvSearchList").hide()
                        });
                        i.list = $('<div id="dvKPIsAccordion" class="selector-results selector-results-big"><\/div>').appendTo(i.left);
                        r = $('<div class="selector-right"><\/div>').appendTo(i.container);
                        r.append("<h3>".concat($s.labels.Selected_KPIs, '<\/h3><p class="description" style="padding: 15px 50px 15px 5px;">').concat($s.labels.Add_and_sort_your_KPIs_in_the_list_below_before_adding, "<\/p>"));
                        i.selected = $('<div id="dvSelectedKPIs" class="selector-results"><\/div>').appendTo(r);
                        i.selected.on("click", "p > a", function (n) {
                            var r = $(this).parent()
                                , t = r.data("kpi-id");
                            return t > 0 && i.list.find("p[data-kpi-id=" + t + "]").show(),
                                i.selectedKpIs[t.toString()] = !1,
                                r.remove(),
                                i.left.find("#txtSearch").val(""),
                                n.preventDefault(),
                                !1
                        });
                        i.selected.sortable({
                            cursor: "move"
                        });
                        r.append('<div style="padding-top:20px;height:35px;"><a id="btnDone" class="button-green" href="#" style="float:right; margin:0">'.concat($s.labels.Done, '<\/a><a id="btnClear" class="button-grey cancel" href="#" style="float:right;">').concat($s.labels.clear, "<\/a><\/div>"));
                        i.container.append('<div class="clear"><\/div>');
                        r.find("#btnClear").click(function (n) {
                            return i.selectedKpIs = {},
                                i.selected.find("p").each(function (n, t) {
                                    var r = $(t)
                                        , u = r.data("kpi-id");
                                    u > 0 && i.list.find("p[data-kpi-id=".concat(u, "]")).show();
                                    r.remove()
                                }),
                                i.left.find("#txtSearch").val(""),
                                n.preventDefault(),
                                !1
                        });
                        r.find("#btnDone").click(function (n) {
                            return i.hide(),
                                i.left.find("#txtSearch").val(""),
                                n.preventDefault(),
                                !1
                        });
                        i.loadCategories();
                        i.selectedKpIs == null && (i.selectedKpIs = {});
                        i.options.kpiIds && i.setItems();
                        i.updateText();
                        i.selector.click(function () {
                            return u.toggle(),
                                !1
                        });
                        i.container.data("state", "closed");
                        $(i.options.appendTo).append(i.container);
                        $(document).click(function () {
                            u.container.is(":visible") && u.container.hide()
                        });
                        i.container.click(function () {
                            return !1
                        }).hide()
                    }
                }
                return n.prototype.loadCategories = function () {
                    for (var r, o, u, n, f, i = this, t = this, e = 0; e < t.options.categories.length; e++)
                        for (r = t.options.categories[e],
                            $('<h4 data-cat-id="'.concat(r.catId, '" class="down-arrow"><a href="#" title="').concat($s.labels.Add_all, '">+<\/a>').concat(r.catName, "<\/h4>")).appendTo(t.list).click(function (n) {
                                var t = $(n.currentTarget)
                                    , r = t.attr("data-cat-id");
                                i.list.find("> div").not("div[data-cat-id=".concat(r, "]")).slideUp();
                                i.list.find("div[data-cat-id=".concat(r, "]")).slideToggle();
                                i.list.find("> h4").not(t).removeClass("up-arrow").addClass("down-arrow");
                                t.toggleClass("down-arrow").toggleClass("up-arrow")
                            }),
                            o = $('<div data-cat-id="'.concat(r.catId, '" style="display: none;"><\/div>')).appendTo(t.list),
                            u = 0; u < t.options.kpis.length; u++)
                            n = t.options.kpis[u],
                                n.catId === r.catId && (f = '<p data-title="'.concat(n.kpiName, '" data-kpi-id="').concat(n.kpiId, '"><img src="/Shared/_KPIIcon/').concat(n.icon, '" class="kpi-icon-small" />'),
                                    f += n.kpiDesc != null && n.kpiDesc.length > 0 ? "<b>".concat(n.kpiName, "<span>").concat(n.kpiDesc, "<\/span><\/b>") : '<b style="line-height:46px">'.concat(n.kpiName, "<\/b>"),
                                    f += "<\/p>",
                                    o.append(f));
                    t.list.find("p").click(function (n) {
                        return i.selectKpi($(n.currentTarget)),
                            n.preventDefault(),
                            !1
                    });
                    t.list.find("h4 > a").click(function (n) {
                        var t = Number($(n.currentTarget).parent().data("cat-id"));
                        return i.selectKpisByCat(t),
                            n.preventDefault(),
                            !1
                    })
                }
                    ,
                    n.prototype.loadSearch = function (n) {
                        var o = this, i = $("#dvSearchList"), r, u, t, e, f;
                        if (i.empty(),
                            n.length > 1) {
                            for (r = this,
                                u = 0; u < r.options.kpis.length; u++)
                                t = r.options.kpis[u],
                                    e = !0,
                                    t.kpiId != null && (e = !r.selected.find("p[data-kpi-id=".concat(t.kpiId, "]")).length),
                                    t.kpiName.slice(0, n.length).toLowerCase() === n.toLowerCase() && e && (f = '<p data-title="'.concat(t.kpiName, '" data-kpi-id="').concat(t.kpiId, '"><img src="/Shared/_KPIIcon/').concat(t.icon, '" class="kpi-icon-small" />'),
                                        f += "<b>".concat(t.kpiName, "<\/b>"),
                                        f += "<\/p>",
                                        i.append(f));
                            i.find("p").click(function (n) {
                                var t = $(n.currentTarget)
                                    , i = t.data("kpi-id");
                                return i > 0 && o.list.find("p[data-kpi-id=".concat(i, "]")).hide(),
                                    o.selectKpi(t),
                                    n.preventDefault(),
                                    !1
                            });
                            i[0].children.length <= 0 && i.append("<i>".concat($s.labels.No_KPIs_found, "<\/i>"));
                            i.show()
                        } else
                            i.hide()
                    }
                    ,
                    n.prototype.selectKpi = function (n) {
                        var i = this, t;
                        n.length && (t = n.attr("data-kpi-id"),
                            t && t.length > 0 && i.selected.find("p[data-kpi-id=".concat(t, "]")).length <= 0 && (i.selectedKpIs[t.toString()] = !0,
                                n.hide(),
                                i.selected.append('<p data-kpi-id="'.concat(t, '"><img class="kpi-icon-small" src="').concat(n.find(" > img").attr("src"), '"/><b>').concat(n.attr("data-title"), '<\/b><a href="#">X<\/a><\/p>')),
                                i.left.find("#txtSearch").val(""),
                                i.selected.sortable("refresh")))
                    }
                    ,
                    n.prototype.selectKpisByCat = function (n) {
                        var t = this, r = t.list.find("div[data-cat-id=".concat(n, "] > p")), u, f, i;
                        if (r.length != null) {
                            for (u = 0; u < r.length; u++)
                                f = $(r[u]),
                                    i = f.data("kpi-id"),
                                    i > 0 && !t.selectedKpIs[i.toString()] && (t.selectedKpIs[i.toString()] = !0,
                                        t.selected.append('<p data-kpi-id="'.concat(i, '"><img class="kpi-icon-small" src="').concat(f.find(" > img").attr("src"), '"/><b>').concat(f.data("title"), '<\/b><a href="#">X<\/a><\/p>')));
                            t.left.find("#txtSearch").val("");
                            t.selected.sortable("refresh");
                            r.hide()
                        }
                    }
                    ,
                    n.prototype.setItems = function () {
                        var i = this, t, n, r;
                        if (i.options.kpiIds.length > 0)
                            for (t = i.options.kpiIds.split(","),
                                n = 0; n < t.length; n++)
                                t[n] != null && t[n].length > 0 && (i.selectedKpIs[t[n]] = !0,
                                    r = i.list.find("p[data-kpi-id=".concat(t[n], "]")),
                                    i.selectKpi(r))
                    }
                    ,
                    n.prototype.updateText = function () {
                        function r(n) {
                            if (n == null || n === "" || n.length < 1)
                                return !1;
                            var t = Number(n);
                            return typeof t == "number" && !isNaN(t)
                        }
                        var n = this, i = $s.labels.Select_your_KPIs, t;
                        n.options.kpiIds != null && n.options.kpiIds.length > 0 && (t = n.options.kpiIds.split(",").filter(r),
                            t.length > 0 && (i = t.length.toString() + " " + $s.labels.KPIs_selected));
                        n.label.text(i)
                    }
                    ,
                    n.prototype.toggle = function () {
                        this.container.data("state").toString() === "open" ? this.hide() : this.show()
                    }
                    ,
                    n.prototype.show = function () {
                        this.container.data("state").toString() === "closed" && ($("div[data-selector=true]").hide().data("state", "closed"),
                            $("a[data-selector=true]").removeClass("selected"),
                            this.container.fadeIn(300).data("state", "open"),
                            this.position(),
                            this.list.scrollTop(0),
                            this.selector.addClass("selected"))
                    }
                    ,
                    n.prototype.hide = function () {
                        var t = this, n;
                        if (this.container.data("state").toString() === "open" && (n = 0,
                            this.container.fadeOut(300).data("state", "closed"),
                            this.selector.removeClass("selected"),
                            this.options.kpiIds = "",
                            this.selected.find("p").each(function (i, r) {
                                var u = $(r).attr("data-kpi-id");
                                t.options.kpiIds += u + ",";
                                n++
                            }),
                            this.updateText(),
                            this.options.onClose != null))
                            this.options.onClose(this.options.kpiIds, n)
                    }
                    ,
                    n.prototype.position = function () {
                        var n = this.selector;
                        this.options.positionTo !== undefined && (n = $(this.options.positionTo));
                        this.container.position({
                            my: "left top",
                            at: "left bottom",
                            of: n,
                            collision: "flipfit none"
                        })
                    }
                    ,
                    n
            }();
            n.KpiMultiSelector = t
        }
        )(t = n.Controls || (n.Controls = {}))
    }(SimpleKPI || (SimpleKPI = {})),
    function (n) {
        var t;
        (function (n) {
            var t = function () {
                function n(n, t) {
                    var u = this, i, e, o, r, f;
                    if (this.selector = n,
                        this.settings = t,
                        i = this,
                        n.length != null && n.length > 0) {
                        if (i.options = $.extend({
                            appendTo: "body",
                            noneFoundLabel: $s.labels.No_KPIs_found,
                            isUsers: !1,
                            kpiRequired: !0,
                            replaceHtml: !0
                        }, t),
                            n.attr("data-selector", "true"),
                            n.data("container") != null && (n.data("container").remove(),
                                n.unbind("click"),
                                i.options.replaceHtml && n.empty()),
                            e = n.data("small") != null && n.data("small"),
                            i.container = $('<div class="ui-kpiselector" data-selector="true"><\/div>'),
                            o = $('<div class="ui-kpiselector-search"><svg><path d="M16.5,14.6l-4.3-4.3c0.7-1,1.1-2.3,1.1-3.6c0-3.7-3-6.6-6.6-6.6S0,3,0,6.6s3,6.6,6.6,6.6c1.3,0,2.4-0.4,3.4-1l4.3,4.3c0.4,0.4,1,0.4,1.4,0l0.6-0.6C16.8,15.6,16.8,14.9,16.5,14.6z M6.6,10.8c-2.3,0-4.1-1.8-4.1-4.1c0-2.3,1.8-4.1,4.1-4.1s4.1,1.8,4.1,4.1C10.8,8.9,8.9,10.8,6.6,10.8z" /><\/svg><\/div>').appendTo(i.container),
                            i.search = $('<input type="text" placeholder="'.concat($s.labels.Type_to_search, '" />')).appendTo(o),
                            i.list = $('<div class="ui-kpiselector-list"><\/div>').appendTo(i.container),
                            n.data("container", i.container),
                            i.options.replaceHtml && (n.append('<img class="'.concat(e ? "kpi-icon-small" : "kpi-icon", '" /><b><\/b>')),
                                n.append('<svg viewBox="0 -4 16 16" class="'.concat(e ? "arrow-small" : "arrow", '"><path d="M1.8,0c0.2,0,0.4,0.1,0.6,0.2L7.2,5l4.7-4.7c0.3-0.3,0.9-0.3,1.2,0c0.2,0.2,0.2,0.4,0.2,0.6s-0.1,0.4-0.2,0.6L7.8,6.8c-0.3,0.3-0.9,0.3-1.2,0L1.2,1.5c-0.3-0.3-0.3-0.9,0-1.2C1.4,0.1,1.6,0,1.8,0z" /><\/svg>'))),
                            i.search.keyup(function () {
                                u.loadData()
                            }),
                            i.loadData(),
                            r = null,
                            Number(i.options.kpiId) > 0 && (r = i.list.find("a[data-kpi-id=".concat(i.options.kpiId.toString(), "]"))),
                            r != null && r.length) {
                            if (f = r.data("kpi"),
                                n.children("img").attr("src", this.imageSrc(f)).show(),
                                n.find("b").html(f.kpiName),
                                i.options.onInit != null)
                                i.options.onInit(Number(f.kpiId))
                        } else if (i.options.kpiRequired ? (n.children("img").attr("src", Helper.kpiIconLink("Target")).show(),
                            n.find("b").html("- ".concat($s.labels.No_KPI_selected, " -"))) : (n.children("img").hide(),
                                n.find("b").html("- ".concat($s.labels.Optional, " -"))),
                            i.options.onInit != null)
                            i.options.onInit(null);
                        $(i.selector).click(function (n) {
                            return u.toggle(),
                                n.preventDefault(),
                                !1
                        });
                        i.container.data("state", "closed");
                        $(i.options.appendTo).append(i.container);
                        $(document).click(function () {
                            u.container.is(":visible") && u.hide()
                        });
                        i.container.click(function () {
                            return !1
                        }).hide()
                    }
                    return this
                }
                return n.prototype.imageSrc = function (n) {
                    return this.options.isUsers ? n.icon.replace("30x30", "64x64") : Helper.kpiIconLink(n.icon)
                }
                    ,
                    n.prototype.loadData = function () {
                        var r = this, t = this, f = t.search.val(), e, n, o, i, s, u;
                        for (t.list.empty(),
                            e = 0; e < t.options.kpis.length; e++)
                            n = t.options.kpis[e],
                                o = n.kpiName ? n.kpiName.toLowerCase() : "",
                                f = f ? f.toLowerCase() : "",
                                o.indexOf(f) !== -1 && (i = $("<a><\/a>"),
                                    t.options.isUsers ? (s = n.kpiDesc == null ? "ID: ".concat(n.kpiId) : n.kpiDesc,
                                        i.data("kpi", n),
                                        i.attr("data-kpi-id", n.kpiId),
                                        i.html('<img src="'.concat(n.icon, '" class="kpi-icon-small" /><b>').concat(n.kpiName, "<span>").concat(s, "<\/span><\/b>"))) : (i.data("kpi", n),
                                            i.attr("data-kpi-id", n.kpiId),
                                            u = '<img class="kpi-icon-small" src="'.concat(Helper.kpiIconLink(n.icon), '" />'),
                                            n.kpiDesc ? (u += "<b>".concat(n.kpiName),
                                                u += "<span>".concat(n.kpiDesc, "<\/span><\/b>")) : u += '<b style="line-height:46px">'.concat(n.kpiName, "<\/b>"),
                                            i.html(u)),
                                    t.list.append(i));
                        t.list.find("a").length != null ? t.list.find("a").click(function (n) {
                            var i = $(n.currentTarget), t;
                            if (i != null && i.length) {
                                t = i.data("kpi");
                                r.selector.children("img").attr("src", r.imageSrc(t)).show();
                                r.selector.find("b").html(t.kpiName);
                                r.options.onSelect(t.kpiId, t.kpiName);
                                r.hide()
                            }
                            return !1
                        }) : t.list.append('<b style="line-height:46px;font-style:italic;">'.concat(t.options.noneFoundLabel, "<\/b>"))
                    }
                    ,
                    n.prototype.show = function () {
                        var n = this;
                        n.container.data("state").toString() === "closed" && ($("div[data-selector=true]").hide().data("state", "closed"),
                            $("a[data-selector=true]").removeClass("selected"),
                            n.container.fadeIn(300).data("state", "open"),
                            n.position(),
                            n.list.scrollTop(0),
                            n.selector.addClass("selected"))
                    }
                    ,
                    n.prototype.hide = function () {
                        this.container.data("state").toString() === "open" && (this.container.fadeOut(300).data("state", "closed"),
                            this.selector.removeClass("selected"))
                    }
                    ,
                    n.prototype.toggle = function () {
                        this.container.data("state").toString() === "open" ? this.hide() : this.show()
                    }
                    ,
                    n.prototype.position = function () {
                        var n = this
                            , t = n.selector;
                        n.options.positionTo != null && (t = $(n.options.positionTo));
                        n.container.position({
                            my: "left top",
                            at: "left bottom",
                            of: t,
                            collision: "fit"
                        })
                    }
                    ,
                    n
            }();
            n.KpiSelector = t
        }
        )(t = n.Controls || (n.Controls = {}))
    }(SimpleKPI || (SimpleKPI = {})),
    function (n) {
        var t;
        (function (n) {
            var t = function () {
                function n(n, t) {
                    var r = this, i;
                    if (this.selector = n,
                        this.settings = t,
                        i = this,
                        n.length != null && i.selector.length > 0) {
                        i.options = jQuery.extend({
                            container: jQuery(document)
                        }, t);
                        i.buildSelectorAndDropDownList();
                        i.clearAndInitialiseTheSelector();
                        i.addItemsToTheList();
                        i.setValue(i.options.id);
                        $(i.selector).on("click", function (n) {
                            return r.toggle(),
                                n.preventDefault(),
                                !1
                        });
                        i.dropDown.data("state", "closed");
                        i.selector.parent().append(i.dropDown);
                        i.position();
                        i.options.container.click(function () {
                            r.dropDown.is(":visible") && r.hide()
                        });
                        i.dropDown.click(function () {
                            return !1
                        }).hide()
                    }
                }
                return n.prototype.buildSelectorAndDropDownList = function () {
                    this.dropDown = $('<div class="ui-single-selector" style="display: block;min-width: '.concat(this.selector.width().toString(), 'px" data-selector="true"><\/div>'));
                    this.dropDownList = $('<ul class="ui-widget-content"><\/ul>').appendTo(this.dropDown)
                }
                    ,
                    n.prototype.clearAndInitialiseTheSelector = function () {
                        this.selector.empty();
                        this.selector.addClass("single-selector");
                        this.selector.append("<span><\/span>");
                        this.selector.append('<svg viewBox="0 -4 16 16"><path d="M1.8,0c0.2,0,0.4,0.1,0.6,0.2L7.2,5l4.7-4.7c0.3-0.3,0.9-0.3,1.2,0c0.2,0.2,0.2,0.4,0.2,0.6s-0.1,0.4-0.2,0.6L7.8,6.8c-0.3,0.3-0.9,0.3-1.2,0L1.2,1.5c-0.3-0.3-0.3-0.9,0-1.2C1.4,0.1,1.6,0,1.8,0z" /><\/svg>')
                    }
                    ,
                    n.prototype.addItemsToTheList = function () {
                        var t = this
                            , n = this.options.items.length;
                        n > 0 && this.options.items[0].forEach(function (i) {
                            t.addItemToTheList(i, 1, n);
                            t.nestedAddItemsLoop(i.id, 1, n)
                        })
                    }
                    ,
                    n.prototype.nestedAddItemsLoop = function (n, t, i) {
                        var r = this, u;
                        t < i && (u = this.options.items[t].filter(function (t) {
                            return t.parentId === n
                        }),
                            u.forEach(function (n) {
                                r.addItemToTheList(n, t + 1, i);
                                r.nestedAddItemsLoop(n.id, t + 1, i)
                            }))
                    }
                    ,
                    n.prototype.addItemToTheList = function (n, t, i) {
                        var r = this
                            , u = $("<li>".concat(n.name, "<\/li>")).css("padding-left", "".concat(14 * t, "px")).appendTo(this.dropDownList);
                        t === i ? (u.data("item", n),
                            u.click(function (n) {
                                var t = $(n.currentTarget).data("item");
                                r.setValue(t.id);
                                r.hide();
                                t.id.length <= 0 && (t.id = null);
                                r.options.onSelect(t.id, t.name)
                            })) : u.addClass("parent")
                    }
                    ,
                    n.prototype.setValue = function (n) {
                        var t = this, i, u, r, f;
                        if (n != null && n.length > 0)
                            for (t.options.id = n,
                                i = 0; i < t.options.items.length; i++)
                                for (u = t.options.items[i],
                                    r = 0; r < u.length; r++)
                                    f = u[r],
                                        n === f.id.toString() && $(t.selector).children("span").html(f.name);
                        else
                            $(t.selector).children("span").html("- ".concat($s.labels.Select, " -"))
                    }
                    ,
                    n.prototype.getValue = function () {
                        return this.options.id
                    }
                    ,
                    n.prototype.show = function () {
                        var n = this;
                        n.dropDown.data("state").toString() === "closed" && (n.options.container.find("div[data-selector=true]").hide().data("state", "closed"),
                            n.options.container.find("a[data-selector=true]").removeClass("selected"),
                            n.position(),
                            n.dropDown.css("min-width", n.selector.width().toString() + "px").fadeIn(300).data("state", "open"),
                            n.dropDownList.scrollTop(0),
                            $(this).addClass("selected"))
                    }
                    ,
                    n.prototype.hide = function () {
                        var n = this;
                        n.dropDown.data("state").toString() === "open" && (n.dropDown.fadeOut(300).data("state", "closed"),
                            $(this).removeClass("selected"))
                    }
                    ,
                    n.prototype.toggle = function () {
                        var n = this;
                        n.dropDown.data("state").toString() === "open" ? n.hide() : n.show()
                    }
                    ,
                    n.prototype.position = function () {
                        var n = this;
                        n.dropDown.show();
                        n.dropDown.position({
                            my: "left top",
                            at: "left bottom",
                            of: n.selector
                        });
                        n.dropDown.hide()
                    }
                    ,
                    n.prototype.destroy = function () {
                        var n = this;
                        n.dropDown.remove();
                        n.options.container.unbind("click");
                        n.selector.unbind("click")
                    }
                    ,
                    n
            }();
            n.MultiLevelSelector = t
        }
        )(t = n.Controls || (n.Controls = {}))
    }(SimpleKPI || (SimpleKPI = {})),
    function (n) {
        var t;
        (function (n) {
            var t = function () {
                function n(n, t) {
                    var r = this, i, o, s, u, f, c, e, h;
                    if (this.selector = n,
                        this.settings = t,
                        this.position = function () {
                            r.container.show();
                            r.container.position({
                                my: "left top",
                                at: "left bottom",
                                of: r.selector
                            });
                            r.container.hide()
                        }
                        ,
                        i = this,
                        i.selector.length != null && i.selector.length > 0) {
                        for (i.options = jQuery.extend({
                            allWhenEmpty: !0,
                            doneButtonText: $s.labels.Done,
                            clearButtonText: $s.labels.clear,
                            isGroup: !1,
                            appendTo: "body"
                        }, t),
                            i.nms = [],
                            i.selector.attr("data-selector", "true"),
                            i.selector.data("container") != null && (i.selector.data("container").remove(),
                                i.selector.unbind("click")),
                            i.container = $('<div class="ui-multiselector" data-selector="true"><\/div>'),
                            i.lst = $('<ul class="ui-widget-content"><\/ul>').appendTo(i.container),
                            o = 0,
                            i.lstG = i.lst,
                            n.data("container", i.container),
                            n.empty(),
                            n.addClass("multi-selector"),
                            n.append("<span><\/span>"),
                            n.append('<svg viewBox="0 -4 16 16"><path d="M1.8,0c0.2,0,0.4,0.1,0.6,0.2L7.2,5l4.7-4.7c0.3-0.3,0.9-0.3,1.2,0c0.2,0.2,0.2,0.4,0.2,0.6s-0.1,0.4-0.2,0.6L7.8,6.8c-0.3,0.3-0.9,0.3-1.2,0L1.2,1.5c-0.3-0.3-0.3-0.9,0-1.2C1.4,0.1,1.6,0,1.8,0z" /><\/svg>'),
                            s = 0; s < i.options.data.length; s++)
                            u = i.options.data[s],
                                i.options.isGroup && u.groupNo !== o && (o = u.groupNo,
                                    f = $('<li class="ui-corner-all" data-group-id="'.concat(u.groupNo, '"><\/li>')).appendTo(i.lst),
                                    $('<input type="checkbox" value="'.concat(u.groupNo, '" data-item-name="').concat(u.groupName, '" data-group="true" />')).appendTo(f),
                                    c = $("<label>".concat(u.groupName, "<\/label>")).appendTo(f),
                                    i.lstG = $("<ol>").appendTo(f),
                                    f.hover(function () {
                                        $(this).addClass("hover")
                                    }, function () {
                                        $(this).removeClass("hover")
                                    }),
                                    c.click(function (n) {
                                        var t = $(n.currentTarget).parent().children(":checkbox")[0];
                                        $(n.currentTarget).parent().find(":checkbox").prop("checked", !t.checked)
                                    }),
                                    f.children(":checkbox").click(function (n) {
                                        n.stopPropagation();
                                        var t = $(n.currentTarget)[0];
                                        $(n.currentTarget).parent().find(":checkbox").prop("checked", t.checked)
                                    })),
                                e = $('<li class="ui-corner-all"><\/li>').appendTo(i.lstG),
                                i.options.isGroup && e.attr("data-item-group-id", o),
                                e.append('<input type="checkbox" value="'.concat(u.itemId, '" data-item-name="').concat(u.itemName, '"/>')),
                                e.append("<span>".concat(u.itemName, "<\/span>")),
                                e.hover(function (n) {
                                    $(n.currentTarget).addClass("hover")
                                }, function (n) {
                                    $(n.currentTarget).removeClass("hover")
                                }).click(function (n) {
                                    r.liItemClick($(n.currentTarget).children(":checkbox"), !0)
                                }),
                                e.children(":checkbox").click(function (n) {
                                    n.stopPropagation();
                                    i.liItemClick($(this), !1)
                                });
                        i.options.itemIds != null && ($.isArray(i.options.itemIds) && (i.options.itemIds = i.options.itemIds.join()),
                            i.setItems(i.options.itemIds));
                        i.setLabels(i.nms);
                        h = $('<div class="ui-buttons">').appendTo(i.container);
                        $('<button class="button-grey">'.concat(i.options.clearButtonText, "<\/button>")).click(function (n) {
                            return r.lst.find(":checked").prop("checked", !1),
                                n.preventDefault(),
                                !1
                        }).appendTo(h);
                        $('<button class="button-green">'.concat(i.options.doneButtonText, "<\/button>")).click(function (n) {
                            var u = null
                                , t = []
                                , i = [];
                            r.options.isGroup ? r.lst.find("li[data-item-group-id]").find(":checked").each(function (n, r) {
                                t.push($(r).val());
                                i.push($(r).attr("data-item-name"))
                            }) : r.lst.find(":checked").each(function () {
                                t.push($(this).val());
                                i.push($(this).attr("data-item-name"))
                            });
                            r.setLabels(i);
                            t.length > 0 && (u = t.join());
                            r.options.onDone(u);
                            return r.hide(),
                                n.preventDefault(),
                                !1
                        }).appendTo(h);
                        $(i.selector).click(function () {
                            return r.toggle(),
                                !1
                        });
                        i.container.data("state", "closed");
                        $(i.options.appendTo).append(i.container);
                        $(document).click(function () {
                            r.container.is(":visible") && r.hide()
                        });
                        i.container.click(function () {
                            return !1
                        }).hide()
                    }
                    return this
                }
                return n.prototype.liItemClick = function (n, t) {
                    var u = this, r, i;
                    u.options.isGroup && (r = $(this).attr("data-item-group-id"),
                        i = $("li[data-group-id=".concat(r, "]")),
                        n[0].checked ? i.find("ol input:checkbox").not(n).is(":checked") || i.children(":checkbox").prop("checked", !1) : i.children(":checkbox").prop("checked", !0));
                    t && n.prop("checked", !n[0].checked)
                }
                    ,
                    n.prototype.setItems = function (n) {
                        var u = this, i = [], t, r;
                        for (n != null && n.length > 0 && (i = n.split(",")),
                            t = 0; t < i.length; t++)
                            i[t] != null && i[t].length > 0 && (r = u.lst.find("input[value=".concat(i[t], "]")),
                                r.length > 0 && (r[0].checked = !0,
                                    u.nms.push(r.data("item-name").toString())))
                    }
                    ,
                    n.prototype.setLabels = function (n) {
                        var t = this;
                        n.length === 1 ? t.selector.attr("title", n.join(" | ")).children("span").html(n.length.toString() + " " + t.options.labelSingular) : n.length > 0 ? t.selector.attr("title", n.join(" | ")).children("span").html(n.length.toString() + " " + t.options.labelPlural) : t.options.allWhenEmpty ? t.selector.attr("title", t.options.labelAll).children("span").html(t.options.labelAll) : t.selector.attr("title", "0 ".concat(t.options.labelPlural)).children("span").html("0 ".concat(t.options.labelPlural))
                    }
                    ,
                    n.prototype.show = function () {
                        this.container.data("state").toString() === "closed" && (this.position(),
                            $("div[data-selector=true]").hide().data("state", "closed"),
                            $("a[data-selector=true]").removeClass("selected"),
                            this.container.fadeIn(300).data("state", "open"),
                            this.lst.scrollTop(0),
                            this.selector.addClass("selected"))
                    }
                    ,
                    n.prototype.hide = function () {
                        this.container.data("state").toString() === "open" && (this.container.fadeOut(300).data("state", "closed"),
                            this.selector.removeClass("selected"))
                    }
                    ,
                    n.prototype.toggle = function () {
                        this.container.data("state").toString() === "open" ? this.hide() : this.show()
                    }
                    ,
                    n
            }();
            n.MultiSelector = t
        }
        )(t = n.Controls || (n.Controls = {}))
    }(SimpleKPI || (SimpleKPI = {})),
    function (n) {
        var t;
        (function (n) {
            var t = function () {
                function n(n, t) {
                    var r = this, i;
                    if (this.selector = n,
                        this.settings = t,
                        i = this,
                        n.length != null && i.selector.length > 0) {
                        i.options = jQuery.extend({
                            container: jQuery(document)
                        }, t);
                        i.buildSelectorAndDropDownList();
                        i.clearAndInitialiseTheSelector();
                        i.addItemsToTheList();
                        i.setValue(i.options.id);
                        $(i.selector).on("click", function (n) {
                            return r.toggle(),
                                n.preventDefault(),
                                !1
                        });
                        i.dropDown.data("state", "closed");
                        i.selector.parent().append(i.dropDown);
                        i.position();
                        i.options.container.click(function () {
                            r.dropDown.is(":visible") && r.hide()
                        });
                        i.dropDown.click(function () {
                            return !1
                        }).hide()
                    }
                }
                return n.prototype.buildSelectorAndDropDownList = function () {
                    this.dropDown = $('<div class="ui-single-selector" style="display: block;min-width: '.concat(this.selector.width().toString(), 'px" data-selector="true"><\/div>'));
                    this.dropDownList = $('<ul class="ui-widget-content"><\/ul>').appendTo(this.dropDown)
                }
                    ,
                    n.prototype.clearAndInitialiseTheSelector = function () {
                        this.selector.empty();
                        this.selector.addClass("single-selector");
                        this.selector.append("<span><\/span>");
                        this.selector.append('<svg viewBox="0 -4 16 16"><path d="M1.8,0c0.2,0,0.4,0.1,0.6,0.2L7.2,5l4.7-4.7c0.3-0.3,0.9-0.3,1.2,0c0.2,0.2,0.2,0.4,0.2,0.6s-0.1,0.4-0.2,0.6L7.8,6.8c-0.3,0.3-0.9,0.3-1.2,0L1.2,1.5c-0.3-0.3-0.3-0.9,0-1.2C1.4,0.1,1.6,0,1.8,0z" /><\/svg>')
                    }
                    ,
                    n.prototype.addItemsToTheList = function () {
                        var n = this;
                        this.options.items.forEach(function (t) {
                            var i = $('<li class="ui-corner-all">'.concat(t.name, "<\/li>")).appendTo(n.dropDownList);
                            i.data("item", {
                                id: t.id.toString(),
                                name: t.name
                            });
                            i.click(function (t) {
                                var i = $(t.currentTarget).data("item");
                                n.setValue(i.id);
                                n.hide();
                                i.id.length <= 0 && (i.id = null);
                                n.options.onSelect(i.id, i.name)
                            })
                        })
                    }
                    ,
                    n.prototype.setValue = function (n) {
                        var t = this, i, r;
                        if (n != null && n.length > 0)
                            for (t.options.id = n,
                                i = 0; i < t.options.items.length; i++)
                                r = t.options.items[i],
                                    n === r.id.toString() && $(t.selector).children("span").html(r.name);
                        else
                            $(t.selector).children("span").html("- ".concat($s.labels.Select, " -"))
                    }
                    ,
                    n.prototype.getValue = function () {
                        return this.options.id
                    }
                    ,
                    n.prototype.show = function () {
                        var n = this;
                        n.dropDown.data("state").toString() === "closed" && (n.options.container.find("div[data-selector=true]").hide().data("state", "closed"),
                            n.options.container.find("a[data-selector=true]").removeClass("selected"),
                            n.position(),
                            n.dropDown.css("min-width", n.selector.width().toString() + "px").fadeIn(300).data("state", "open"),
                            n.dropDownList.scrollTop(0),
                            $(this).addClass("selected"))
                    }
                    ,
                    n.prototype.hide = function () {
                        var n = this;
                        n.dropDown.data("state").toString() === "open" && (n.dropDown.fadeOut(300).data("state", "closed"),
                            $(this).removeClass("selected"))
                    }
                    ,
                    n.prototype.toggle = function () {
                        this.dropDown.is(":visible") ? this.hide() : this.show()
                    }
                    ,
                    n.prototype.position = function () {
                        var n = this;
                        n.dropDown.show();
                        n.dropDown.position({
                            my: "left top",
                            at: "left bottom",
                            of: n.selector
                        });
                        n.dropDown.hide()
                    }
                    ,
                    n.prototype.destroy = function () {
                        var n = this;
                        n.dropDown.remove();
                        n.options.container.unbind("click");
                        n.selector.unbind("click")
                    }
                    ,
                    n
            }();
            n.SingleSelector = t
        }
        )(t = n.Controls || (n.Controls = {}))
    }(SimpleKPI || (SimpleKPI = {}));
Helper = SimpleKPI.Helpers.Helper,
    function (n) {
        var t;
        (function (t) {
            var i = function () {
                function t() {
                    var r = this, t, i;
                    this.wizardStep = null;
                    this.animation = !0;
                    t = this;
                    this.financialMonth = 1;
                    this.startDayOfWeek = 1;
                    this.useIsoWeek = !0;
                    i = function (t, i, r, u, f) {
                        var o = f, e;
                        return f ? (window.appInsights != null && window.appInsights.trackException(f),
                            console.error(f),
                            Helper.sendCatchError(f)) : (arguments && arguments.callee && arguments.callee.caller && (o = arguments.callee.caller()),
                                window.appInsights != null && window.appInsights.trackException(t),
                                e = {
                                    message: t,
                                    line: r,
                                    file: i,
                                    column: u,
                                    error: o
                                },
                                console.error("Message: " + e.message),
                                console.error("LineNumber: " + e.line),
                                console.error("Url: " + e.file),
                                n.Helpers.Helper.sendErrorDetail(-1, e, window.location.href, "")),
                            !0
                    }
                        ;
                    window.onerror = i;
                    $(document).ajaxError(function (n, t, i, r) {
                        if (Helper.clearLoader(),
                            t.status === 401)
                            Helper.dialog($s.labels.Your_session_has_expired, function () {
                                location.reload()
                            });
                        else if (t.status === 550) {
                            var u = t.responseText ? t.responseText : r;
                            Helper.dialog(u)
                        } else
                            Helper.sendError(t)
                    });
                    $(function () {
                        n.Helpers.Helper.dropDownMenu("a.profile", "#mnuProfile");
                        n.Helpers.Helper.dropDownMenu("a.help-support", "#mnuHelp");
                        $("#aProfileMyDetails").click(function (t) {
                            return n.Helpers.Popups.createPopup("#dvProfileMyDetailsPopup", !1, "/Shared/_Profile"),
                                t.preventDefault(),
                                !1
                        });
                        $("#aProfileChangePassword").click(function (t) {
                            return n.Helpers.Popups.createPopup("#dvProfileChangePasswordPopup", !1, "/Shared/_ChangePassword"),
                                t.preventDefault(),
                                !1
                        });
                        $("a[data-export=print]").click(function (n) {
                            return window.print(),
                                n.preventDefault(),
                                !1
                        });
                        var i = {
                            my: "center",
                            at: "center center-100px",
                            collision: "fit"
                        };
                        i.of = window;
                        $("div.helper").position(i);
                        $("div.helper > a.close").click(function (n) {
                            var t = $(n.currentTarget).attr("href");
                            return $.ajax({
                                url: t,
                                type: "POST",
                                cache: !1,
                                data: {
                                    name: "X-Requested-With",
                                    value: "XMLHttpRequest"
                                }
                            }),
                                $(n.currentTarget).parent().fadeOut(),
                                n.preventDefault(),
                                !1
                        });
                        n.Helpers.Helper.dropDownMenu("div.manage-my", "ul.manage-my");
                        $("div.column-left a.menu-button").click(function (n) {
                            return t.toggleColLeftMenu(),
                                n.preventDefault(),
                                !1
                        });
                        $(document).tooltip && $(document).tooltip({
                            show: {
                                delay: 1e3
                            },
                            position: {
                                my: "center bottom-30",
                                at: "top center",
                                using: function (n, t) {
                                    $(this).css(n);
                                    $("<div>").addClass("ui-tooltip-arrow").addClass(t.vertical).addClass(t.horizontal).appendTo(this)
                                }
                            }
                        });
                        r.dropdown()
                    })
                }
                return t.prototype.toggleColLeftMenu = function (n) {
                    var t = $("div.column-left");
                    t.width() <= 50 || n != null && n ? t.animate({
                        width: "250px"
                    }, 500, function () {
                        t.removeClass("column-left-closed").addClass("media-ignore")
                    }) : t.removeClass("media-ignore").addClass("column-left-closed").animate({
                        width: "44px"
                    })
                }
                    ,
                    t.prototype.setWizardStep = function (n) {
                        var t = this;
                        t.wizardStep != null && (t.wizardStep < n || n == null) && $.ajax({
                            url: "/Shared/_SetWizardStep",
                            type: "POST",
                            cache: !1,
                            data: [{
                                name: "X-Requested-With",
                                value: "XMLHttpRequest"
                            }, {
                                name: "step",
                                value: n
                            }],
                            success: function () {
                                t.wizardStep = n
                            }
                        })
                    }
                    ,
                    t.prototype.dropdown = function () {
                        function i(n) {
                            $("dl.dropdown dt").not(n.find("dt")).removeClass("selected");
                            $("dl.dropdown dd").not(n.children("dd")).hide();
                            n.find("dt").toggleClass("selected")
                        }
                        var t = 1e3
                            , n = null;
                        $(document).on("click", "dl.dropdown dt", function (r) {
                            n = $(r.currentTarget).parent();
                            i(n);
                            n.children("dd").toggle().css("z-index", t);
                            t++;
                            n.parent().find(".field-validation-error").hide().removeClass("field-validation-error").addClass("field-validation-valid");
                            r.stopPropagation()
                        });
                        $(document).on("keyup", "dl.dropdown", function (r) {
                            r.keyCode === 32 && (n = $(r.currentTarget),
                                i(n),
                                n.children("dd").toggle().css("z-index", t),
                                t++,
                                r.stopPropagation())
                        });
                        $(document).click(function (n) {
                            var t = $(n.currentTarget);
                            t.parents().hasClass("dropdown") || $(".dropdown dd").hide();
                            t.parents("dl.dropdown").length === 0 && $("dl.dropdown dd").hide()
                        });
                        $(document).on("click", "dl.dropdown li", function (n) {
                            var i = $(n.currentTarget)
                                , t = i.parent().parent().parent()
                                , u = i.attr("data-id");
                            if (t.children("dd").hide(),
                                t.find("dt").removeClass("selected"),
                                i.attr("data-link") != null)
                                window.location.replace(i.attr("data-link"));
                            else if (t.attr("data-formula") != null)
                                $s.editor.setKpi(u, i.attr("data-name"));
                            else if (t.find("dt > span").html(i.html()),
                                $("input#".concat(t.attr("data-input-id"))).val(u).trigger("change"),
                                t.attr("data-function") != null) {
                                for (var e = t.attr("data-name"), f = (t.attr("data-function") || "").split("."), r = window[f.shift()]; f.length > 0;)
                                    r = r[f.shift()];
                                typeof r == "function" && r(u, i.html(), e)
                            }
                            n.stopPropagation()
                        })
                    }
                    ,
                    t.onProfileSaved = function (t) {
                        n.Helpers.Popups.closePopup("#dvProfileMyDetailsPopup", !0);
                        Helper.dialog(t, function () {
                            window.location.reload()
                        })
                    }
                    ,
                    t.onChangePasswordSaved = function (t) {
                        n.Helpers.Popups.closePopup("#dvProfileChangePasswordPopup", !0);
                        Helper.dialog(t)
                    }
                    ,
                    t
            }();
            t.Shared = i
        }
        )(t = n.Views || (n.Views = {}))
    }(SimpleKPI || (SimpleKPI = {}));
$s = new SimpleKPI.Views.Shared
