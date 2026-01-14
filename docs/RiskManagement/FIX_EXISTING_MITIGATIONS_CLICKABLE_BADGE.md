# Fix Existing Mitigations - Make Badge Clickable

## Location
**File**: `src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/Components/Risk/Default.cshtml`
**Lines**: Around 1454-1474

## Problem
The existing mitigations section (foreach loop) still has the old 3-radio button system that needs to be replaced with clickable effectiveness badge.

## Find This Code (Lines 1454-1474):
```cshtml
                                <div class="col-md-2">
                                    <div class="d-flex flex-wrap js-update-hdr-color radiobx">

                                        <div class="col-md-2 custom-control custom-radio radio radiobtn cl1" data-toggle="tooltip" data-placement="auto" title="" data-original-title="Weak (33%): The control is implemented but has significant deficiencies. It provides a minimal reduction in risk but is not reliable or consistent.">
                                            <input type="radio" id="customRadio4@(it.Id)" name="controlLimit" value="3" data-Id="@Model.RiskHazard.Id" class="custom-control-input ctrl" @Html.Raw(it.ControlLimit == 3 ? "checked=\"checked\"" : "")>
                                            <label class="custom-control-label" for="customRadio4@(it.Id)"></label>
                                        </div>

                                        <div class="col-md-2 custom-control custom-radio radio radiobtn cl2" data-toggle="tooltip" data-placement="auto" title="" data-original-title="Satisfactory (67%): The control is in place and functioning as intended most of the time. It reduces risk to a considerable extent but may have minor shortcomings.">
                                            <input type="radio" id="customRadio5@(it.Id)" name="controlLimit" value="2" data-Id="@Model.RiskHazard.Id" class="custom-control-input ctrl" @Html.Raw(it.ControlLimit == 2 ? "checked=\"checked\"" : "")>
                                            <label class="custom-control-label" for="customRadio5@(it.Id)"></label>
                                        </div>


                                        <div class="col-md-2 custom-control custom-radio radio radiobtn cl3" data-toggle="tooltip" data-placement="auto" title="" data-original-title="Strong (100%): The control is fully implemented, operates as designed, and consistently manages the risk effectively with no known deficiencies.">
                                            <input type="radio" id="customRadio6@(it.Id)" name="controlLimit" value="1" data-Id="@Model.RiskHazard.Id" class="custom-control-input ctrl" @Html.Raw(it.ControlLimit == 1 ? "checked=\"checked\"" : "")>
                                            <label class="custom-control-label" for="customRadio6@(it.Id)"></label>
                                        </div>
                                    </div>

                                </div>
```

## Replace With:
```cshtml
                                <div class="col-md-2">
                                    @* Effectiveness Display (Clickable Badge) for Existing Mitigations *@
                                    <div class="d-flex flex-column align-items-center">
                                        @* Clickable Effectiveness Badge *@
                                        <div id="effectivenessBadge_@it.Id" class="effectivenessBadge evaluate-control-btn"
                                             data-control-id="@it.Id"
                                             data-is-mitigation="true">
                                            @{
                                                var mitigationRatingText = "";
                                                var mitigationScore = 0;
                                                var mitigationBadgeColor = "";

                                                // 4-level system: 4=Strong, 3=Moderate, 2=Weak, 1=Ineffective
                                                if (it.ControlLimit == 4) { mitigationRatingText = "Strong"; mitigationScore = 4; mitigationBadgeColor = "success"; }
                                                else if (it.ControlLimit == 3) { mitigationRatingText = "Moderate"; mitigationScore = 3; mitigationBadgeColor = "warning"; }
                                                else if (it.ControlLimit == 2) { mitigationRatingText = "Weak"; mitigationScore = 2; mitigationBadgeColor = "orange"; }
                                                else if (it.ControlLimit == 1) { mitigationRatingText = "Ineffective"; mitigationScore = 1; mitigationBadgeColor = "danger"; }

                                                if (!string.IsNullOrEmpty(mitigationRatingText))
                                                {
                                                    <span class="badge badge-@mitigationBadgeColor" style="font-size: 0.85rem; padding: 0.4rem 0.6rem;">
                                                        @mitigationRatingText (@mitigationScore/4)
                                                    </span>
                                                }
                                                else
                                                {
                                                    <span class="badge badge-secondary" style="font-size: 0.85rem; padding: 0.4rem 0.6rem;">
                                                        Not Evaluated
                                                    </span>
                                                }
                                            }
                                        </div>
                                    </div>
                                </div>
```

## Key Points:
1. **Use ID `effectivenessBadge_@it.Id`** - For existing mitigations with IDs
2. **Add classes `effectivenessBadge` and `evaluate-control-btn`** - Makes it clickable
3. **`data-control-id="@it.Id"`** - Pass mitigation ID
4. **`data-is-mitigation="true"`** - Very important! Indicates this is a mitigation, not a control
5. Shows current rating if exists, or "Not Evaluated" badge

## Manual Steps:
1. Open Default.cshtml in Visual Studio
2. Press Ctrl+F and search for: `customRadio4@(it.Id)`
3. Find the one inside the mitigation foreach loop (around line 1458)
4. Select the entire radio button section (lines 1455-1474, from `<div class="d-flex flex-wrap` to the closing `</div>` of col-md-2)
5. Delete
6. Paste the new code above
7. Save

Done!

## Note:
There may be special characters in the file making automated Edit difficult. This is why manual edit is needed.
