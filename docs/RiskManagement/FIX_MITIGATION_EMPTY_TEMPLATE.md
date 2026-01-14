# Fix Mitigation Empty Template - Default.cshtml

## Location
**File**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/Components/Risk/Default.cshtml`
**Lines**: Around 1699-1719

## Problem
The mitigation else block (empty template for new mitigations) still has the old 3-radio button system that needs to be replaced with badge + evaluate button.

## Find This Code (Lines 1699-1719):
```cshtml
                            <div class="col-md-2">
                                <div class="d-flex flex-wrap js-update-hdr-color radiobx">

                                    <div class="col-md-2 custom-control custom-radio radio radiobtn cl1" data-toggle="tooltip" data-placement="auto" title="" data-original-title="Weak (33%): The control is implemented but has significant deficiencies. It provides a minimal reduction in risk but is not reliable or consistent.">
                                        <input type="radio" id="customRadio4" name="controlLimit" value="3" data-Id="@Model.RiskHazard.Id" class="custom-control-input ctrl" @*@Html.Raw(it.ControlLimit == 3 ? "checked=\"checked\"" : "")*@>
                                        <label class="custom-control-label" for="customRadio4"></label>
                                    </div>

                                    <div class="col-md-2 custom-control custom-radio radio radiobtn cl2" data-toggle="tooltip" data-placement="auto" title="" data-original-title="Satisfactory (67%): The control is in place and functioning as intended most of the time. It reduces risk to a considerable extent but may have minor shortcomings.">
                                        <input type="radio" id="customRadio5" name="controlLimit" value="2" data-Id="@Model.RiskHazard.Id" class="custom-control-input ctrl" @*@Html.Raw(it.ControlLimit == 2 ? "checked=\"checked\"" : "")*@>
                                        <label class="custom-control-label" for="customRadio5"></label>
                                    </div>


                                    <div class="col-md-2 custom-control custom-radio radio radiobtn cl3" data-toggle="tooltip" data-placement="auto" title="" data-original-title="Strong (100%): The control is fully implemented, operates as designed, and consistently manages the risk effectively with no known deficiencies.">
                                        <input type="radio" id="customRadio6" name="controlLimit" value="1" data-Id="@Model.RiskHazard.Id" class="custom-control-input ctrl" @*@Html.Raw(it.ControlLimit == 1 ? "checked=\"checked\"" : "")*@>
                                        <label class="custom-control-label" for="customRadio6"></label>
                                    </div>
                                </div>

                            </div>
```

## Replace With:
```cshtml
                            <div class="col-md-2">
                                @* Effectiveness Display (Badge + Evaluate Button) for NEW Mitigations *@
                                <div class="d-flex flex-column align-items-center">
                                    @* Effectiveness Badge *@
                                    <div class="effectivenessBadge mb-2">
                                        <span class="badge badge-secondary" style="font-size: 0.85rem; padding: 0.4rem 0.6rem;">
                                            Not Evaluated
                                        </span>
                                    </div>

                                    @* Evaluate Button *@
                                    <button type="button" class="btn btn-sm btn-info evaluate-control-btn"
                                            data-control-id="0"
                                            data-is-mitigation="true">
                                        <i class="fal fa-clipboard-check"></i> Evaluate
                                    </button>
                                </div>
                            </div>
```

## Key Points:
1. **Use class `effectivenessBadge`** not ID (since it's a template, no specific ID)
2. **`data-control-id="0"`** - Indicates new mitigation
3. **`data-is-mitigation="true"`** - Very important!
4. Shows "Not Evaluated" badge by default

## Manual Steps:
1. Open Default.cshtml in Visual Studio
2. Press Ctrl+G and go to line 1699
3. Select lines 1699-1719 (the entire radio button section)
4. Delete
5. Paste the new code above
6. Save

Done!
