ï»¿var SimpleKPI, $ske;
(function (n) {
    var t;
    (function (t) {
        var i = function () {
            function t() {
                var t = this;
                this.tabIndex = 0;
                this.isDataLoaded = !1;
                this.entriesModel = {
                    el: "#DataEntries",
                    data: {},
                    updated: function () {
                        $(".gs-data-entry").length != null && ($(".gs-data-entry:hidden").fadeIn(1e3).children("a.learn-more").click(function (n) {
                            return $(".gs-data-entry").hide(),
                                $(".gs-data-entry-two").show().position({
                                    my: "right+80 top+30",
                                    at: "center bottom",
                                    of: "#aUpload"
                                }).hide().fadeIn(1e3),
                                n.preventDefault(),
                                !1
                        }),
                            $("#thEntry5:visible").length ? $(".gs-data-entry").position({
                                my: "center top+85",
                                at: "center+25 bottom",
                                of: "#thEntry5"
                            }) : $(".gs-data-entry").hide());
                        t.positionSaveButton()
                    },
                    methods: {
                        periodName: function (n) {
                            var t = "";
                            return n != null && (t = $s.labels[n.PeriodName] + "<span>" + n.NoOfKPIs + "<\/span>"),
                                t
                        },
                        dateLabel: function (i) {
                            var r = t.vEntriesModel.EntryPeriodId;
                            return n.Helpers.Graph.getDateLabel(r, i, $s.financialMonth, !0)
                        },
                        thIsVisible: function (n) {
                            var f = t
                                , i = f.vEntriesModel.EntryPeriodId
                                , r = moment(n, "YYYY-MM-DD")
                                , u = moment(f.vEntriesModel.EntryDate, "YYYY-MM-DD");
                            return (i === "M" || i === "Q" || i === "Y") && (r = r.date(1),
                                u = u.date(1)),
                                r.format("YYYY-MM-DD") === u.format("YYYY-MM-DD")
                        },
                        formatValue: function (t, i) {
                            return n.Helpers.Graph.formatValueLabel(t, i.LabelFormat, i.IsPercentage)
                        },
                        tabIndex: function (n, i) {
                            var r = t;
                            return r.tabIndex += n === 0 && i > 0 ? 7 : i,
                                r.tabIndex
                        },
                        targetPercent: function (t) {
                            var u = $("<i><\/i>")
                                , i = t.Dir
                                , f = t.Values[5].Actual
                                , e = t.Values[5].Target
                                , r = n.Helpers.Graph.getTargetPerc(f, e, i);
                            return r != null && (i !== "N" && u.addClass(n.Helpers.Graph.getTargetArrowColour(r, i)),
                                u.css("color", n.Helpers.Graph.getTargetColour(r, i)),
                                u.html(n.Helpers.Graph.getTargetArrowSvg(r, i) + r.numberFormat("0%"))),
                                u.wrap("<div/>").parent().html()
                        },
                        sparkLine: function (t, i) {
                            var s, f, h, c;
                            if (t.IsCalc || i === "M")
                                return "";
                            var r = $('<span class="sparkline-holder" data-update="true"><\/span>')
                                , e = []
                                , o = []
                                , u = [];
                            for (s = 0; s < t.Values.length; s++)
                                f = t.Values[s],
                                    e.push(f.Actual),
                                    u.push(f.Actual),
                                    t.ShowTarget && (o.push(f.Target),
                                        u.push(f.Target));
                            return u.length > 0 ? (h = Math.min.apply(Math, u),
                                c = Math.max.apply(Math, u),
                                h > 0 && (h = 0),
                                r.attr("data-min", h.toString()),
                                r.attr("data-max", c.toString()),
                                e.length > 0 && (r.attr("data-actuals", JSON.stringify(e)),
                                    r.attr("data-colour-map", JSON.stringify(n.Helpers.Graph.getColourMap(e.join(), o.join(), t.Dir)))),
                                o.length > 0 && r.attr("data-targets", JSON.stringify(o)),
                                r.wrap("<div/>").parent().html()) : ""
                        },
                        importClick: function () {
                            var i = t;
                            return i.ulFiles.empty(),
                                n.Helpers.Popups.createPopup("#ImportFile"),
                                !1
                        },
                        periodClick: function (n) {
                            var i = t;
                            return i.categories = null,
                                i.vEntriesModel.EntryPeriodId = n.PK_KPIEntryPeriodID,
                                i.vEntriesModel.ShowEntries = !1,
                                $("#aSaveEntries").hide(),
                                i.setDate(0),
                                !1
                        },
                        pastClick: function () {
                            var n = t;
                            return n.setDate(-1),
                                !1
                        },
                        futureClick: function () {
                            var n = t;
                            return n.setDate(1),
                                !1
                        },
                        calendarClick: function (n) {
                            return $("#EntryDate").calendar("show"),
                                $("div.calendar").position({
                                    my: "left top",
                                    at: "left top",
                                    of: $(n.target),
                                    collision: "fit"
                                }),
                                !1
                        },
                        viewClick: function (n) {
                            var i = t;
                            return n !== i.vEntriesModel.View && (Helper.setLoader(),
                                i.vEntriesModel.View = n,
                                i.dateClasses(),
                                i.updateSparklines()),
                                Helper.clearLoader(),
                                !1
                        },
                        saveClick: function (n) {
                            function t() {
                                $("input[type='tel'].changed").length > 0 ? window.setTimeout(t, 1e3) : ($(n.currentTarget).find("span").fadeOut(2e3, function () {
                                    $(n.currentTarget).fadeIn(3e3)
                                }),
                                    Helper.clearLoader())
                            }
                            return Helper.setLoader(),
                                t(),
                                !1
                        },
                        inputKeyPress: function (n) {
                            return n.which >= 48 && n.which <= 57 || n.which === 8 || n.which === 37 || n.which === 39 || n.which === 46 || n.key === "-" || n.key === "." ? !0 : (n.preventDefault(),
                                !1)
                        },
                        inputKeyUp: function (n, t) {
                            var i = $(t.currentTarget), u = Helper.fixValue(i.val()), r;
                            return i.val(u),
                                r = i.data("ajax"),
                                r != null && r.abort != null && r.abort(),
                                i.addClass("changed"),
                                i.data("changed", !0),
                                !0
                        },
                        inputBlur: function (n, i, r, u, f) {
                            var h = t, o = $(f.currentTarget), s, e;
                            return o.length != null && o.data("changed") && (s = Helper.fixValue(o.val()),
                                e = {},
                                n[u] = s,
                                e.userId = h.vEntriesModel.UserId,
                                e.entryDate = h.vEntriesModel.EntryDates[i],
                                e.kpiId = r,
                                e.actual = null,
                                e.target = null,
                                e.setActual = !1,
                                e.setTarget = !1,
                                e.setNotes = !1,
                                e[u.toLowerCase()] = s,
                                e["set".concat(u)] = !0,
                                o.data("ajax", $.ajax({
                                    cache: !1,
                                    type: "POST",
                                    url: "/KPIEntry/_SaveKPIEntry",
                                    data: e,
                                    beforeSend: function () {
                                        return !0
                                    },
                                    complete: function () {
                                        o.data("ajax", null)
                                    },
                                    success: function (n) {
                                        n && n.remove === !0 ? o.parent().parent().remove() : (o.removeClass("changed"),
                                            o.data("changed", !1),
                                            u === "Actual" && t.showDashWizardStep())
                                    },
                                    error: function () {
                                        return !0
                                    }
                                }))),
                                !0
                        },
                        notesClick: function (i, r) {
                            var e = t, c = $(r.currentTarget), h = $('<div class="popup-overlay"><\/div>').appendTo($("body")), u = $('<div class="popup notes-popup"><\/div>').appendTo($("body")), l = $('<h2><img src="/Shared/_Icon/NoteColour" style="margin: -10px 15px 0 -20px;" /><span>' + $s.labels.Notes + '<\/span><a id="btnCloseNotesPopup" class="close-button" href="#"><svg viewBox="7 8 25 25" class="init"><path d="M20.9,20l4-4c0.2-0.2,0.2-0.6,0-0.9c-0.2-0.2-0.6-0.2-0.9,0l-4,4l-4-4c-0.2-0.2-0.6-0.2-0.9,0c-0.2,0.2-0.2,0.6,0,0.9l4,4l-4,4c-0.2,0.2-0.2,0.6,0,0.9c0.2,0.2,0.6,0.2,0.9,0l4-4l4,4c0.2,0.2,0.6,0.2,0.9,0c0.2-0.2,0.2-0.6,0-0.9L20.9,20z" xmlns="http://www.w3.org/2000/svg"><\/path><\/svg><\/a><\/h2>').appendTo(u), o, f, s;
                            return u.draggable({
                                handle: l
                            }),
                                $('<h3 style="line-height: 20px; padding: 8px 24px 0 24px;"><span style="color: #6FC0FF">'.concat(n.Helpers.Graph.getDateLabel(e.vEntriesModel.EntryPeriodId, e.vEntriesModel.EntryDate, $s.financialMonth, !0), "<\/span><br/>").concat(i.Name, "<\/h5>")).appendTo(u),
                                o = $("<div><\/div>").appendTo(u),
                                f = $('<textarea id="EditNotes" maxlength="500" cols="20" rows="5" style="margin-top: 20px" ><\/textarea>').appendTo(o),
                                o.append('<h4><a id="btnNotesSave" href="#" class="button-green">'.concat($s.labels.Save, "<\/a><\/h4>")),
                                s = {
                                    my: "center bottom",
                                    at: "center center-100",
                                    collision: "fit"
                                },
                                s.of = window,
                                u.position(s),
                                $("#btnNotesSave").click(function (n) {
                                    var t = Helper.encodeHtml($.trim(f.val()));
                                    return i.Notes !== t && e.saveNotes(c, i, t),
                                        h.remove(),
                                        u.remove(),
                                        n.preventDefault(),
                                        !1
                                }),
                                $("#btnCloseNotesPopup").click(function (n) {
                                    return h.remove(),
                                        u.remove(),
                                        n.preventDefault(),
                                        !1
                                }),
                                f.val(i.Values[5].Notes),
                                f.focus(),
                                r.preventDefault(),
                                !1
                        }
                    }
                };
                this.setDate = function (n) {
                    function f() {
                        var n = $("input[type='tel'].changed");
                        n.length != null && n.length > 0 ? window.setTimeout(f, 1e3) : i.getEntries(u, r)
                    }
                    n === void 0 && (n = 0);
                    var i = t
                        , r = []
                        , u = i.getDate(i.vEntriesModel.EntryDate, n);
                    Helper.setLoader();
                    r = i.getDatesArray(u, n);
                    f()
                }
                    ;
                this.importDone = function () {
                    t.showDashWizardStep();
                    Helper.setLoader();
                    t.setDate(0)
                }
                    ;
                this.loadChart = function () {
                    var n = $("#tbKPIEntries").find("span.sparkline-holder[data-update]");
                    if (n.length != null) {
                        n = $(n[0]);
                        n.removeAttr("data-update");
                        var t = n.data("actuals")
                            , i = n.data("targets")
                            , r = n.data("min")
                            , u = n.data("max");
                        t != null && t.length > 0 && n.sparkline(t, {
                            barWidth: "6",
                            barColor: "#90CF35",
                            negBarColor: "#90CF35",
                            type: "bar",
                            width: "80px",
                            height: "30px",
                            lineColor: "#007dfb",
                            fillColor: "#abdcf8",
                            spotColor: "#007dfb",
                            minSpotColor: "#007dfb",
                            maxSpotColor: "#007dfb",
                            normalRangeColor: "#e5e5e5",
                            chartRangeMin: n.data("min"),
                            chartRangeMax: n.data("max"),
                            colorMap: n.data("colour-map")
                        });
                        i != null && i.length > 0 && n.sparkline(i, {
                            type: "line",
                            lineColor: "#90cf35",
                            fillColor: !1,
                            spotColor: "#90cf35",
                            minSpotColor: "#90cf35",
                            maxSpotColor: "#90cf35",
                            chartRangeMin: r,
                            chartRangeMax: u,
                            composite: !0,
                            lineWidth: 2
                        });
                        setTimeout($ske.loadChart, 6)
                    }
                }
            }
            return t.prototype.init = function (t) {
                var r = this
                    , i = this;
                $(function () {
                    i.ulFiles = n.Helpers.Popups.importFiles(i.importDone);
                    (t.EntryDate == null || t.EntryDate.length <= 0) && (t.EntryDate = moment().format("YYYY-MM-DD"));
                    $(window).width() <= 1200 && (t.View = "S");
                    $(window).resize(function () {
                        $(window).width() <= 1200 && (t.View = "S");
                        i.positionSaveButton()
                    });
                    t.EntryDates = [];
                    t.EntryDateClasses = [];
                    t.Entries = {};
                    t.FilterBy = -1;
                    t.ShowEntries = !1;
                    i.entriesModel.data = t;
                    i.vEntriesModel = new Vue(i.entriesModel);
                    var u = new n.Controls.KpiSelector($("a#aChangeUser"), {
                        kpis: t.Users,
                        kpiId: i.vEntriesModel.UserId,
                        noneFoundLabel: $s.labels.No_users_found,
                        kpiRequired: !1,
                        isUsers: !0,
                        replaceHtml: !1,
                        onSelect: function (n) {
                            if (n !== i.vEntriesModel.UserId) {
                                var t = $("input#EntryDate").val()
                                    , r = "/KPIEntry/Index/".concat(n, "?entryPeriodId=").concat(i.vEntriesModel.EntryPeriodId);
                                t != null && (r += "&entryDate=".concat(t));
                                window.location.replace(r)
                            }
                        }
                    });
                    $("#imgCalender").calendar({
                        date: new Date(t.EntryDate),
                        format: "Y-m-d",
                        hide_on_select: !0,
                        change: function (n) {
                            if (n != null) {
                                var t = moment(n, "YYYY-MM-DD");
                                i.vEntriesModel.EntryDate = t.format("YYYY-MM-DD");
                                i.setDate(0)
                            }
                        }
                    });
                    i.addSort();
                    i.setDate(0);
                    $(".gs-popup a.close-button").click(function (n) {
                        return $(n.currentTarget).parent().remove(),
                            n.preventDefault(),
                            !1
                    });
                    $(".gs-data-entry").length <= 0 && r.showDashWizardStep()
                })
            }
                ,
                t.prototype.getDate = function (n, t) {
                    var r = this.vEntriesModel.EntryPeriodId
                        , i = moment(n, "YYYY-MM-DD");
                    return i = r === "W" ? i.add(t * 7, "days") : r === "M" ? i.add(t, "months") : r === "Q" ? i.add(t * 3, "months") : r === "Y" ? i.add(t, "years") : i.add(t, "days"),
                        i.format("YYYY-MM-DD")
                }
                ,
                t.prototype.getDatesArray = function (n, t) {
                    for (var r = this.vEntriesModel.EntryPeriodId, u = [], i = moment(this.getDate(this.vEntriesModel.EntryDate, t - 6), "YYYY-MM-DD"), f = 0; f < 7; f++)
                        i = r === "W" ? i.add(7, "days") : r === "M" ? i.add(1, "months") : r === "Q" ? i.add(3, "months") : r === "Y" ? i.add(1, "years") : i.add(1, "days"),
                            u.push(i.format("YYYY-MM-DD"));
                    return u
                }
                ,
                t.prototype.getEntries = function (t, i) {
                    var r = this
                        , u = {
                            id: r.vEntriesModel.UserId,
                            entryDates: i.join(),
                            entryPeriodId: r.vEntriesModel.EntryPeriodId
                        };
                    $.ajax({
                        cache: !1,
                        type: "GET",
                        url: "/KPIEntry/_KPIEntries",
                        dataType: "json",
                        data: u,
                        complete: function () {
                            Helper.clearLoader()
                        },
                        success: function (u) {
                            r.tabIndex = 0;
                            r.vEntriesModel.EntryDate = t;
                            r.vEntriesModel.EntryDates = i;
                            r.dateClasses();
                            r.vEntriesModel.Entries = u.Entries;
                            r.vEntriesModel.ShowEntries = !0;
                            r.isDataLoaded = !0;
                            r.categories == null && (u.Cats.splice(0, 0, {
                                id: -1,
                                name: $s.labels.All_KPIs
                            }),
                                r.categories = u.Cats,
                                r.ssFilterBy != null && r.ssFilterBy.destroy && r.ssFilterBy.destroy(),
                                r.vEntriesModel.FilterBy = -1,
                                r.ssFilterBy = new n.Controls.SingleSelector($("#aFilterBy"), {
                                    label: $s.labels.Sort_by,
                                    items: r.categories,
                                    id: "-1",
                                    onSelect: function (n) {
                                        r.vEntriesModel.FilterBy = Number(n)
                                    }
                                }))
                        }
                    })
                }
                ,
                t.prototype.dateClasses = function () {
                    for (var n = 0; n < this.vEntriesModel.EntryDates.length; n++)
                        Vue.set(this.vEntriesModel.EntryDateClasses, n.toString(), this.dateCssClass(this.vEntriesModel.EntryDates[n]))
                }
                ,
                t.prototype.dateCssClass = function (n) {
                    var i, t = "day", r, u, f;
                    switch (this.vEntriesModel.EntryPeriodId) {
                        case "W":
                            t = "week";
                            break;
                        case "M":
                            t = "month";
                            break;
                        case "Q":
                            t = "quarter";
                            break;
                        case "Y":
                            t = "year"
                    }
                    return this.vEntriesModel.View === "M" ? t === "week" ? (r = Helper.dateParseWeekDate(moment().format("YYYY-MM-DD")),
                        u = Helper.dateParseWeekDate(n),
                        i = r.isSame(u, "day") ? "today" : r.isBefore(u, "day") ? "future" : "past") : (f = moment(n, "YYYY-MM-DD"),
                            i = moment().isSame(f, t) ? "today" : moment().isBefore(f, t) ? "future" : "past") : i = "today",
                        i
                }
                ,
                t.prototype.saveNotes = function (n, t, i) {
                    var r = n.data("ajax"), u;
                    r != null && r.abort != null && r.abort();
                    u = {
                        userId: this.vEntriesModel.UserId,
                        entryDate: this.vEntriesModel.EntryDate,
                        kpiId: t.Id,
                        actual: null,
                        target: null,
                        setActual: !1,
                        setTarget: !1,
                        setNotes: !0,
                        notes: i
                    };
                    n.data("ajax", $.ajax({
                        cache: !1,
                        traditional: !0,
                        type: "POST",
                        url: "/KPIEntry/_SaveKPIEntry",
                        data: u,
                        beforeSend: function () {
                            return !0
                        },
                        complete: function () {
                            n.data("ajax", null)
                        },
                        success: function () {
                            t.Values[5].Notes = i
                        },
                        error: function () {
                            return !0
                        }
                    }))
                }
                ,
                t.prototype.updateSparklines = function () {
                    this.vEntriesModel.View === "S" && setTimeout(this.loadChart, 5)
                }
                ,
                t.prototype.addSort = function () {
                    var n = this;
                    $("#tbKPIEntries").sortable({
                        items: "tr",
                        handle: "img.kpi-icon",
                        forceHelperSize: !0,
                        revert: !0,
                        update: function () {
                            var t = [], i = 1, r;
                            $(this).find("tr").each(function (n, r) {
                                t.push({
                                    KpiId: $(r).data("kpi-id"),
                                    SortOrder: i
                                });
                                i++
                            });
                            r = {
                                userId: n.vEntriesModel.UserId,
                                order: JSON.stringify(t)
                            };
                            $.ajax({
                                dataType: "json",
                                method: "POST",
                                url: "/KPIEntry/_SaveKPIsOrder",
                                data: r
                            })
                        }
                    })
                }
                ,
                t.prototype.positionSaveButton = function () {
                    if (this.vEntriesModel.ShowEntries) {
                        var n = "right-313 bottom";
                        this.vEntriesModel.View === "S" && (n = "right-437 bottom");
                        $(window).width() <= 1024 && (n = "right-247 bottom");
                        $("#aSaveEntries").show().position({
                            of: ".kpi-entries-scroll",
                            at: n,
                            my: "left top+20"
                        })
                    }
                }
                ,
                t.prototype.showDashWizardStep = function () {
                    $(".gs-data-entry, .gs-data-entry-two").remove();
                    $(".gs-data-entry-three").length > 0 && $(".gs-data-entry-three:hidden").show().position({
                        my: "right+80 top+30",
                        at: "center bottom",
                        of: "#tbDashboards"
                    }).hide().fadeIn(1e3);
                    $s.setWizardStep(2)
                }
                ,
                t
        }();
        t.KpiEntry = i
    }
    )(t = n.Views || (n.Views = {}))
}
)(SimpleKPI || (SimpleKPI = {}));
$ske = new SimpleKPI.Views.KpiEntry
