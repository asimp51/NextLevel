Ã¯Â»Â¿window.dxDemo = window.dxDemo || {};

dxDemo.colorSchemeIcon = '<svg id="colorSchemeIcon" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><defs><style>.dx_gray{fill:#7b7b7b;}</style></defs><title>Themes copy</title><path class="dx_gray" d="M12,3a9,9,0,0,0,0,18c7,0,1.35-3.13,3-5,1.4-1.59,6,4,6-4A9,9,0,0,0,12,3ZM5,10a2,2,0,1,1,2,2A2,2,0,0,1,5,10Zm3,7a2,2,0,1,1,2-2A2,2,0,0,1,8,17Zm3-8a2,2,0,1,1,2-2A2,2,0,0,1,11,9Zm5,1a2,2,0,1,1,2-2A2,2,0,0,1,16,10Z" /></svg>';

dxDemo.State = {
    isMobileView: false,
    isDesignerMode: false,
    getColorSchema: function () {
        var query = window.location.search.substring(1);
        var vars = query.split("&");
        for(var i = 0; i < vars.length; i++) {
            var pair = vars[i].split("=");
            if(pair[0] === "colorSchema") { return pair[1]; }
        }
        return "light";
    }
};

dxDemo.Navigation = {
    replaceUrlValue: function(uri, key, value) {
        var re = new RegExp("([?&])" + key + "=.*?(&|$)", "i");
        var separator = uri.indexOf('?') !== -1 ? "&" : "?";
        var newParameterValue = value ? key + "=" + encodeURIComponent(value) : "";
        var newUrl;
        if(uri.match(re)) {
            var separator = !!newParameterValue ? '$1' : "";
            newUrl = uri.replace(re, separator + newParameterValue + '$2');
        }
        else if(!!newParameterValue) {
            newUrl = uri + separator + newParameterValue;
        }
        return newUrl;
    },
    saveToUrl: function (key, value) {
        var uri = location.href;
        var newUrl = this.replaceUrlValue(uri, key, value);
        if(newUrl) {
            if(newUrl.length > 2000) {
                newUrl = this.replaceUrlValue(uri, key, null);
            }
            window.history.replaceState({}, "", newUrl);
        }
    },
    navigate: function (baseLink) {
        window.location = baseLink + window.location.search;
        window.event.preventDefault ? window.event.preventDefault() : (window.event.returnValue = false);
        return false;
    }
};

dxDemo.UI = {
    setButtonCaption: function () {
        var buttonTextElement = document.getElementById("designer-mode-button-text");
     //   var modeTitle = document.getElementById("working-mode-title");
        var text = "", title = "";
        if(!buttonTextElement) {
            return;
        }
        if(dxDemo.State.isMobileView) {
            return;
        }
        var dashboardControl = getDashboardControl();
        if(dashboardControl) {
            text = dashboardControl.isDesignMode() ? "Switch to Viewer" : "Edit in Designer";
          //  title = dashboardControl.isDesignMode() ? "Designer Mode" : "Viewer Mode";
        }
        buttonTextElement.innerText = text;
       // modeTitle.innerText = title;
    }
};

function onDashboardTitleToolbarUpdated(args) {
    var colorSchemaList = {
        "light": "Light",
        "dark": "Dark",
        "carmine": "Carmine",
        "darkmoon": "Dark Moon",
        "greenmist": "Green Mist",
        "darkviolet": "Dark Violet",
        "softblue": "Soft Blue",

        "light.compact": "Light Compact",
        "dark.compact": "Dark Compact",
        //"carmine.compact": "Carmine Compact",
        //"darkmoon.compact": "Dark Moon Compact",
        //"greenmist.compact": "Green Mist Compact",
        //"darkviolet.compact": "Dark Violet Compact",
        //"softblue.compact": "Soft Blue Compact"

        "light-blue": "Light Blue (Custom Theme)",
        "dark-blue": "Dark Blue (Custom Theme)",
    };

    if(dxDemo.Sidebar && DevExpress.devices.real().phone) {        
        args.options.actionItems.unshift(dxDemo.Sidebar.getToolbarItem(args.component));
    } 

    args.options.actionItems.unshift({
        type: "menu",
        icon: "colorSchemeIcon",
        hint: "Theme",
        menu: {
            items: Object.keys(colorSchemaList).map(function(key) { return colorSchemaList[key] }),
            type: 'list',
            selectionMode: 'single',
            selectedItems: [colorSchemaList[dxDemo.State.getColorSchema()]],
            itemClick: function(data, element, index) {
                var newTheme = Object.keys(colorSchemaList)[index];
                dxDemo.Navigation.saveToUrl("colorSchema", newTheme);
                location.reload();
            },
            itemTemplate: function(itemData, itemIndex, itemElement) {
                let theme = Object.keys(colorSchemaList)[itemIndex];
                let container = document.createElement('div');
                container.classList.add('dx-dashboard-flex-parent');

                let imageDiv = document.createElement('div');
                let colorScheme = theme.split(".")[0];
                let sizeScheme = theme.split(".")[1];
                let themeClass = 'dx-dashboard-' + colorScheme;
                imageDiv.classList.add('dx-dashboard-fixed');
                imageDiv.classList.add('dx-dashboard-circle');
                imageDiv.classList.add(themeClass);
                if(sizeScheme === 'compact') {
                    imageDiv.classList.add("dx-dashboard-compact");
                }

                container.appendChild(imageDiv);

                let textDiv = document.createElement('div');
                textDiv.innerText = colorSchemaList[theme];
                container.appendChild(textDiv);

                return container;
            }
        }
    });
}


function onBeforeRender(dashboardControl) {
    DevExpress.Dashboard.ResourceManager.registerIcon(dxDemo.colorSchemeIcon);
    dxDemo.UI.setButtonCaption();
    dxDemo.Navigation.saveToUrl("mode", dashboardControl.isDesignMode() ? "designer" : "viewer");

    dashboardControl.isDesignMode.subscribe(function (isDesignValue) {
        dxDemo.Navigation.saveToUrl("mode", isDesignValue ? "designer" : "viewer");
        dxDemo.UI.setButtonCaption();
        dxDemo.State.isDesignerMode = isDesignValue;
    });

    var panelExtension = new DevExpress.Dashboard.DashboardPanelExtension(dashboardControl, { dashboardThumbnail: "./Content/DashboardThumbnail/{0}.png" });
    dashboardControl.registerExtension(new SaveAsDashboardExtension(dashboardControl));
    dashboardControl.registerExtension(new DeleteDashboardExtension(dashboardControl));
   // dashboardControl.registerExtension(new DevExpress.Dashboard.DashboardPanelExtension(dashboardControl));

    dashboardControl.registerExtension(panelExtension);
    panelExtension.allowSwitchToDesigner(false);

    //var viewerApiExtension = dashboardControl.findExtension('viewerApi');
    //if (viewerApiExtension)
    //    viewerApiExtension.on('itemClick', onItemClick);

    //$("#myPopup").dxPopup({
    //    width: 800, height: 600,
    //    title: "Details",
    //    showCloseButton: true
    //});


    //var viewerApiExtension = dashboardControl.findExtension("viewer-api");

    //if (viewerApiExtension)
    //    viewerApiExtension.on("dashboardTitleToolbarUpdated", onDashboardTitleToolbarUpdated);

    if(!dashboardControl.findExtension("text-box-item-editor")) {
        dashboardControl.registerExtension(new DevExpress.Dashboard.Designer.TextBoxItemEditorExtension(dashboardControl))
    }
    /* Custom Properties Extension */
    dashboardControl.registerExtension(new ChartLineOptionsExtension(dashboardControl));
    /*          Custom Item Extensions         */
    dashboardControl.registerExtension(new FunnelD3ItemExtension(dashboardControl));
    dashboardControl.registerExtension(new WebPageItemExtension(dashboardControl));
    dashboardControl.registerExtension(new OnlineMapItemExtension(dashboardControl));
    dashboardControl.registerExtension(new SimpleTableCustomItem(dashboardControl));
    dashboardControl.registerExtension(new PolarChartCustomItem(dashboardControl));
    dashboardControl.registerExtension(new ParameterCustomItem(dashboardControl));
    dashboardControl.registerExtension(new GanttCustomItem(dashboardControl));
    dashboardControl.registerExtension(new TreeViewCustomItem(dashboardControl));
}



function onDashboardChanged(args) {
    var dashboardControl = args.component,
        dashboardId = args.dashboardId;
    if(dashboardId === "CustomItemExtensions") {
        !dashboardControl.findExtension("save-as") && dashboardControl.registerExtension(new SaveAsDashboardExtension(dashboardControl));
    } else {
        dashboardControl.unregisterExtension("save-as");
    }

    dxDemo.Sidebar && dxDemo.Sidebar.viewModel && dxDemo.Sidebar.viewModel.feedback && dxDemo.Sidebar.viewModel.feedback.init(dashboardId);    
}


//function onDashboardTitleToolbarUpdated(e) {
//    e.options.actionItems.splice(0, 0, {
//        type: "button",
//        icon: "email-image",
//        hint: "Email",
//        click: function () {
//          //  alert("hello")
//        //    $.ajax({
//        //        url: "@Url.Page("/Index")?handler=Email",
//        //        type: "POST",
//        //        data: { dashboardID: dashboardControl.getDashboardId(), dashboardState: dashboardControl.getDashboardState() },
//        //        beforeSend: function (xhr) {
//        //            xhr.setRequestHeader("XSRF-TOKEN", $('input:hidden[name="__RequestVerificationToken"]').val());
//        //        },
//        //        success: function (data) {
//        //            DevExpress.ui.notify("Email was sent", "info");
//        //        },
//        //        error: function (xhr, textStatus, errorThrown) {
//        //            alert('Request Status: ' + xhr.status + '; Status Text: ' + textStatus + '; Error: ' + errorThrown);
//        //        }
//        //    });
//        }
//    });
//}

function onItemClick(args) {
    if (args.itemName == "cardDashboardItem1") {
        var clientData = [],
            clientDataTable = [],
            clickedItemData,
            delta;
        var sparklineAxis = "Sparkline",
            defaultAxis = "Default";

        clientData = args.getData();
        clickedPoint = args.getAxisPoint(defaultAxis);
        clickedItemData = clientData.getSlice(clickedPoint);
        delta = args.getDeltas()[0];

        for (var i = 0; i < clickedItemData.getAxis(sparklineAxis).getPoints().length; i++) {
            var dataTableRow = {},
                axisPoint = clickedItemData.getSlice(clickedItemData.getAxis(sparklineAxis).getPoints()[i]);

            dataTableRow["Argument"] = clickedItemData.getAxis(sparklineAxis).getPoints()[i].getValue();
            if (axisPoint.getDeltaValue(delta.id).getActualValue().getValue() != null &&
                axisPoint.getDeltaValue(delta.id).getTargetValue().getValue() != null) {
                dataTableRow["Actual"] = axisPoint.getDeltaValue(delta.id).getActualValue().getValue();
                dataTableRow["Target"] = axisPoint.getDeltaValue(delta.id).getTargetValue().getValue();
            }
            else {
                dataTableRow["Actual"] = 0;
                dataTableRow["Target"] = 0;
            }
            clientDataTable.push(dataTableRow);
        }

        var $chart = $('<div/>');
        $chart.dxChart({
            height: 500,
            dataSource: clientDataTable,
            series: [{
                valueField: 'Actual', name: 'Actual'
            }, {
                valueField: 'Target', name: 'Target'
            }
            ],
            commonSeriesSettings: {
                type: 'splineArea',
                argumentField: 'Argument',
                ignoreEmptyPoints: true
            },
            argumentAxis: {
                showZero: false,
                type: 'discrete'
            },
            valueAxis: {
                showZero: false,
                type: 'continuous',
                label: { format: 'currency' }
            }
        });

        var popup = $("#myPopup").data("dxPopup");
        popup.option('title', clickedPoint.getValue() + " - Details");
        $popupContent = popup.content();
        $popupContent.empty();
        $popupContent.append($chart);
        popup.show();
    };
}


document.addEventListener("DOMContentLoaded", function (event) {
    var designModeButton = document.getElementById("designer-mode-button"),
        hasDemoToolbar = designModeButton;    

    dxDemo.State.isMobileView = document.querySelector(".phone-wrapper") !== null;

    if(hasDemoToolbar) {
        designModeButton.addEventListener("click", function () {
            var dashboardControl = getDashboardControl();
            if(dashboardControl.isDesignMode()) {
                dashboardControl.switchToViewer();
            } else {
                dashboardControl.switchToDesigner();
            }
        });

      
    }
   
});